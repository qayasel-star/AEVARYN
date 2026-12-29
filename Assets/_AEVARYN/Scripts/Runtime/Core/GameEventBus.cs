using System;
using System.Collections.Generic;

namespace AEVARYN.Core
{
    public sealed class GameEventBus
    {
        private readonly Dictionary<Type, Delegate> _handlers = new Dictionary<Type, Delegate>();

        public void Subscribe<T>(Action<T> handler)
        {
            if (handler == null) throw new ArgumentNullException(nameof(handler));
            var type = typeof(T);
            _handlers[type] = _handlers.TryGetValue(type, out var current)
                ? Delegate.Combine(current, handler)
                : handler;
        }

        public void Unsubscribe<T>(Action<T> handler)
        {
            if (handler == null) return;
            var type = typeof(T);
            if (!_handlers.TryGetValue(type, out var current)) return;
            var updated = Delegate.Remove(current, handler);
            if (updated == null) _handlers.Remove(type);
            else _handlers[type] = updated;
        }

        public void Publish<T>(T message)
        {
            if (_handlers.TryGetValue(typeof(T), out var handlers))
                ((Action<T>)handlers).Invoke(message);
        }

        public void Clear() => _handlers.Clear();
    }
}
