using System.Collections.Generic;

namespace Lab3_CRM
{
    // Контракт контейнера пользовательских полей фирмы.
    // Фирма работает ТОЛЬКО с этим интерфейсом и не знает, как поля хранятся внутри
    // (Dictionary, Hashtable, база данных...). Чтобы сменить способ хранения,
    // достаточно написать новый класс, реализующий интерфейс, — класс Firm не меняется.
    //
    // Ошибки не скрываются: при неверном обращении контейнер выбрасывает исключение.
    public interface IUsrFieldCol
    {
        // Количество полей
        int Count { get; }

        // Имена всех полей
        IEnumerable<string> Names { get; }

        // Добавить поле с пустым значением. Поле уже есть — ArgumentException.
        void Add(string name);

        // Есть ли поле с таким именем
        bool Exist(string name);

        // Значение поля. Поля нет — KeyNotFoundException.
        string Get(string name);

        // Изменить значение поля. Поля нет — KeyNotFoundException.
        void Set(string name, string value);

        // Переименовать поле с сохранением значения.
        // Старого поля нет — KeyNotFoundException; новое имя занято — ArgumentException.
        void Rename(string oldName, string newName);


        // Перенести все поля (имена и значения) в другой контейнер
        // (используется при смене способа хранения). Занятое имя в целевом — ArgumentException.
        void CopyTo(IUsrFieldCol target);
    }
}
