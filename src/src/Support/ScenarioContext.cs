using System.Collections.Generic;

namespace DemandStreamAutomation.Support
{
    public class ScenarioContext
    {
        private readonly Dictionary<string, object> _context;

        public ScenarioContext()
        {
            _context = new Dictionary<string, object>();
        }

        public void Set<T>(string key, T value)
        {
            _context[key] = value;
        }

        public T Get<T>(string key)
        {
            return _context.ContainsKey(key) ? (T)_context[key] : default;
        }

        public bool ContainsKey(string key)
        {
            return _context.ContainsKey(key);
        }

        public void Clear()
        {
            _context.Clear();
        }
    }
}