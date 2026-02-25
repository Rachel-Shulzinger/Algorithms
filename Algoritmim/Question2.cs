using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Algoritmim
{
    internal class Question2<TKey, TValue>  
    {
        private class MyObj
        {
            public TValue Value { get; set; }
            public long Time { get; set; }
        }

        private readonly Dictionary<TKey, MyObj> _table = new Dictionary<TKey, MyObj>();

        private long _currentTimer = 0;
        private long _lastSetAllTime = -1;
        private TValue _setAllValue;

        public void Set(TKey key, TValue val)
        {
            _currentTimer++;
            if (_table.ContainsKey(key))
            {
                _table[key].Value = val;
                _table[key].Time = _currentTimer;
            }
            else
            {
                _table[key] = new MyObj { Value = val, Time = _currentTimer };
            }
        }

        public TValue Get(TKey key)
        {
            if (!_table.ContainsKey(key))
            {
                Console.WriteLine("the key does not exist.");
                return default;
            }
            return _table[key].Time < _lastSetAllTime ? _setAllValue : _table[key].Value;
        }

        public void SetAll(TValue val)
        {
            _currentTimer++;
            _setAllValue = val;
            _lastSetAllTime = _currentTimer;
        }
    }
}
