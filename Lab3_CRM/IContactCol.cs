using System.Collections.Generic;

namespace Lab3_CRM
{
    // Контракт контейнера контактов подразделения.
    // Подразделение работает только с этим интерфейсом и не зависит от способа хранения.
    public interface IContactCol
    {
        // Количество контактов
        int Count { get; }

        // Контакты только для чтения
        IReadOnlyList<Contact> Items { get; }

        // Добавить контакт. null — ArgumentNullException.
        void Add(Contact contact);

        // Есть ли такой контакт (сравнение по значению)
        bool Exist(Contact contact);

        // Хранимый контакт, равный образцу по значению. Нет такого — KeyNotFoundException.
        Contact Get(Contact sample);

        // Все хранимые контакты заданного типа (их может быть несколько).
        IReadOnlyList<Contact> GetByType(ContType type);
    }
}
