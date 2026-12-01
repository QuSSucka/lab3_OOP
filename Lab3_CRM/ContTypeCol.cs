using System;
using System.Collections.Generic;

namespace Lab3_CRM
{
    // Коллекция доступных типов контактов (Звонок, Email, Встреча...).
    // Знает, какие типы контактов есть в системе, и позволяет их обойти
    // через Count и индексатор.
    public class ContTypeCol
    {
        private readonly List<ContType> _lst;

        public ContTypeCol()
        {
            _lst = new List<ContType>();
        }

        // Количество типов контактов
        public int Count { get { return _lst.Count; } }

        // Тип контакта по номеру. Неверный номер — ArgumentOutOfRangeException.
        public ContType this[int index]
        {
            get { return _lst[index]; }
        }

        // Добавить тип контакта. null — ArgumentNullException,
        // тип с таким именем уже есть — ArgumentException.
        public void Add(ContType type)
        {
            if (type == null)
                throw new ArgumentNullException(nameof(type));
            if (_lst.Exists(t => t.Name == type.Name))
                throw new ArgumentException($"Тип контакта «{type.Name}» уже есть.", nameof(type));
            _lst.Add(type);
        }

        // Удалить все типы контактов
        public void Clear()
        {
            _lst.Clear();
        }
    }
}
