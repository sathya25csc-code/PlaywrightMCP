using System;
using System.Collections.Generic;

namespace DemandStreamAutomation.Drivers
{
    public class ContextManager
    {
        private readonly Dictionary<string, object> _context;

        public ContextManager()
        {
            _context = new Dictionary<string, object>();
        }

        public void SetValue(string key, object value)
        {
            if (_context.ContainsKey(key))
            {
                _context[key] = value;
            }
            else
            {
                _context.Add(key, value);
            }
        }

        public T GetValue<T>(string key)
        {
            if (_context.TryGetValue(key, out var value))
            {
                return (T)value;
            }
            throw new KeyNotFoundException($"Key '{key}' not found in context.");
        }

        public void Clear()
        {
            _context.Clear();
        }
    }
}