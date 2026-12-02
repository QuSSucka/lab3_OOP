using System.Collections.Generic;
using System;

namespace Lab3_CRM
{
    // Контракт контейнера подразделений фирмы.
    // Фирма работает только с этим интерфейсом; способ хранения (List, словарь по имени и т.д.)
    // можно заменить новым классом-реализацией, не меняя класс Firm.
    public interface ISbFirmCol
    {
        // Количество подразделений
        int Count { get; }

        // Подразделения только для чтения
        IReadOnlyList<SubFirm> Items { get; }

        // Есть ли Основное подразделение
        bool HasMain { get; }

        // Добавить подразделение.
        // null — ArgumentNullException; второе Основное — InvalidOperationException;
        // подразделение с таким именем уже есть — ArgumentException.
        void Add(SubFirm subFirm);

        // Основное подразделение. Его нет — InvalidOperationException.
        SubFirm GetMain();

        // Подразделение по имени (сам объект, не копия). Нет такого — KeyNotFoundException.
        SubFirm GetByName(string name);

        // Подразделение заданного типа (сам объект, не копия). Нет такого — KeyNotFoundException.
        SubFirm GetByType(SbFirmType type);


        // Добавить контакт всем подразделениям заданного типа (каждое хранит свою копию).
        // Возвращает количество подразделений, которым добавлен контакт.
        int AddContact(Contact contact, SbFirmType type);

        // Хранимый контакт, равный образцу по значению, из любого подразделения.
        // Нет такого — KeyNotFoundException.
        Contact GetContact(Contact sample);

        // Все контакты заданного типа из всех подразделений.
        IReadOnlyList<Contact> GetContactsByType(ContType type);

        // Есть ли такой контакт хотя бы в одном подразделении
        bool ExistContact(Contact contact);

        // Есть ли хотя бы в одном подразделении контакт заданного типа
        bool ExistContactType(ContType type);

        // Есть ли хотя бы в одном подразделении контакт, целиком попадающий в период
        bool ExistContactInPeriod(DateTime start, DateTime end);

        // Перенести все подразделения в другой контейнер (используется при смене способа хранения).
        void CopyTo(ISbFirmCol target);
    }
}
