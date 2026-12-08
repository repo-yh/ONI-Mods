using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace laz_yh.Commons
{
    /// <summary>
    /// 订阅 handle 的按实例托管存储：扩展方法包装官方 Subscribe/Unsubscribe，
    /// 把 Subscribe 返回的 handle 按「被扩展对象 + hash」存进弱引用表，
    /// 调用方无需再手写字段保存，退订只凭 hash。
    /// 对象被 GC 回收时表条目随之消失（ConditionalWeakTable 弱引用 key），不泄漏。
    /// </summary>
    public static class KMonoBehaviourExtensions
    {
        // key=组件实例（弱引用），value=hash→handle 映射
        private static readonly ConditionalWeakTable<KMonoBehaviour, Dictionary<int, int>> Handles = new();

        /// <summary>订阅并记录 handle；同一实例同一 hash 重复订阅会覆盖旧 handle 记录（旧订阅仍在，需自行管理）。</summary>
        public static int SubscribeTracked(this KMonoBehaviour self, int hash, Action<object, object> handler, object context)
        {
            int id = self.Subscribe(hash, handler, context);
            var map = Handles.GetOrCreateValue(self);
            map[hash] = id;
            return id;
        }

        /// <summary>按 hash 退订此前经 SubscribeTracked 记录的订阅（若无记录则不动）。</summary>
        public static void UnsubscribeTracked(this KMonoBehaviour self, int hash)
        {
            if (Handles.TryGetValue(self, out var map) && map.TryGetValue(hash, out int id))
            {
                self.Unsubscribe(id);
                map.Remove(hash);
            }
        }

        /// <summary>退订该实例上所有经 SubscribeTracked 记录的订阅（OnCleanUp 兜底用）。</summary>
        public static void UnsubscribeAllTracked(this KMonoBehaviour self)
        {
            if (Handles.TryGetValue(self, out var map))
            {
                foreach (var kv in map)
                {
                    self.Unsubscribe(kv.Value);
                }
                map.Clear();
            }
        }
    }
}
