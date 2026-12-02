using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Lab3_CRM
{
    // Альтернативная реализация контейнера пользовательских полей на основе Hashtable.
    // Показывает, что способ хранения можно заменить, не трогая класс Firm.
    // Hashtable при чтении отсутствующего ключа возвращает null, а не выбрасывает исключение,
    // поэтому, чтобы выполнить контракт IUsrFieldCol, исключения здесь выбрасываются явно.
    public class HashUsrFieldCol : IUsrFieldCol
    {
        private readonly Hashtable _fields = new Hashtable();

        public int Count { get { return _fields.Count; } }

        public IEnumerable<string> Names { get { return _fields.Keys.Cast<string>(); } }

        public void Add(string name)
        {
            _fields.Add(name, "");                    // дубль — ArgumentException
        }

        public bool Exist(string name)
        {
            return _fields.ContainsKey(name);
        }

        public string Get(string name)
        {
            RequireField(name);
            return (string)_fields[name];
        }

        public void Set(string name, string value)
        {
            RequireField(name);
            _fields[name] = value;
        }

        public void Rename(string oldName, string newName)
        {
            RequireField(oldName);
            object value = _fields[oldName];
            _fields.Add(newName, value);              // новое занято — ArgumentException
            _fields.Remove(oldName);
        }

        private void RequireField(string name)
        {
            if (!_fields.ContainsKey(name))
                throw new KeyNotFoundException($"Пользовательского поля «{name}» нет.");
        }
        public void CopyTo(IUsrFieldCol target)
        {
            if (target == null)
                throw new System.ArgumentNullException(nameof(target));

            foreach (DictionaryEntry field in _fields)
            {
                target.Add((string)field.Key);
                target.Set((string)field.Key, (string)field.Value);
            }
        }
    }
}
