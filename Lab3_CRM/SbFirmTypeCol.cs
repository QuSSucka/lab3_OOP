using System;
using System.Collections;
using System.Collections.Generic;

namespace Lab3_CRM
{
    // Коллекция доступных типов подразделений.
    // По методичке (рис. 5) класс сам реализует IEnumerator<SbFirmType> с помощью
    // внутреннего списка, а GetEnumerator (IEnumerable) позволяет обходить его в цикле foreach.
    public class SbFirmTypeCol : IEnumerable<SbFirmType>, IEnumerator<SbFirmType>
    {
        private readonly List<SbFirmType> _lst;
        private int _position = -1;   // текущая позиция обхода; -1 — перед первым элементом

        public SbFirmTypeCol()
        {
            _lst = new List<SbFirmType>();
        }

        // Количество типов подразделений
        public int Count { get { return _lst.Count; } }

        // Тип подразделения по номеру. Неверный номер — ArgumentOutOfRangeException.
        public SbFirmType this[int index]
        {
            get { return _lst[index]; }
        }

        // Добавить тип подразделения. null — ArgumentNullException,
        // второй Основной тип — InvalidOperationException.
        public void Add(SbFirmType type)
        {
            if (type == null)
                throw new ArgumentNullException(nameof(type));
            if (type.IsMain && _lst.Exists(t => t.IsMain))
                throw new InvalidOperationException("Основной тип подразделения может быть только один.");
            _lst.Add(type);
        }

        // Основной тип (IsMain == true). Его нет — null.
        public SbFirmType GetMainType()
        {
            return _lst.Find(t => t.IsMain);
        }

        // ===== IEnumerable =====

        // foreach вызывает GetEnumerator: обход начинается заново с первого элемента
        public IEnumerator<SbFirmType> GetEnumerator()
        {
            Reset();
            return this;
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // ===== IEnumerator =====

        // Текущий элемент обхода
        public SbFirmType Current
        {
            get
            {
                if (_position < 0 || _position >= _lst.Count)
                    throw new InvalidOperationException("Обход не начат или уже завершён.");
                return _lst[_position];
            }
        }

        object IEnumerator.Current { get { return Current; } }

        // Переход к следующему элементу; false — элементы закончились
        public bool MoveNext()
        {
            _position++;
            return _position < _lst.Count;
        }

        // Вернуться в начало (перед первым элементом)
        public void Reset()
        {
            _position = -1;
        }

        // Освобождать нечего; после обхода позиция сбрасывается
        public void Dispose()
        {
            Reset();
        }
    }
}
