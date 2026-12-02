using System.Collections.Generic;

namespace Lab3_CRM
{
    // Реализация контейнера пользовательских полей на основе Dictionary.
    // Dictionary сам выбрасывает исключения при неверном обращении:
    //   индексатор (чтение) — KeyNotFoundException, Add — ArgumentException.
    public class DictUsrFieldCol : IUsrFieldCol
    {
        private readonly Dictionary<string, string> _fields = new Dictionary<string, string>();

        public int Count { get { return _fields.Count; } }

        public IEnumerable<string> Names { get { return _fields.Keys; } }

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
            return _fields[name];                     // нет поля — KeyNotFoundException
        }

        public void Set(string name, string value)
        {
            // Индексатор при ЗАПИСИ не выбрасывает исключение, а молча создаёт новое поле,
            // поэтому здесь исключение выбрасывается явно.
            if (!_fields.ContainsKey(name))
                throw new KeyNotFoundException($"Пользовательского поля «{name}» нет.");
            _fields[name] = value;
        }

        public void Rename(string oldName, string newName)
        {
            string value = _fields[oldName];          // нет старого — KeyNotFoundException
            _fields.Add(newName, value);              // новое занято — ArgumentException
            _fields.Remove(oldName);                  // старое удаляется только после успешного добавления
        }

        public void CopyTo(IUsrFieldCol target)
        {
            if (target == null)
                throw new System.ArgumentNullException(nameof(target));

            foreach (var field in _fields)
            {
                target.Add(field.Key);
                target.Set(field.Key, field.Value);
            }
        }
    }
}
