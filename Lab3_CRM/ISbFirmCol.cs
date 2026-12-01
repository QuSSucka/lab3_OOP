using System.Collections.Generic;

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
    }
}
