using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab3_CRM
{
    // Реализация контейнера подразделений на основе List.
    public class ListSbFirmCol : ISbFirmCol
    {
        private readonly List<SubFirm> _sbFirms = new List<SubFirm>();

        public int Count { get { return _sbFirms.Count; } }

        public IReadOnlyList<SubFirm> Items { get { return _sbFirms.AsReadOnly(); } }

        public bool HasMain { get { return _sbFirms.Any(s => s.IsMain()); } }

        public void Add(SubFirm subFirm)
        {
            if (subFirm == null)
                throw new ArgumentNullException(nameof(subFirm));
            if (subFirm.IsMain() && HasMain)
                throw new InvalidOperationException("У фирмы может быть только одно Основное подразделение.");
            if (_sbFirms.Any(s => s.Name == subFirm.Name))
                throw new ArgumentException($"Подразделение «{subFirm.Name}» уже есть.", nameof(subFirm));
            _sbFirms.Add(subFirm);
        }

        public SubFirm GetMain()
        {
            return _sbFirms.First(s => s.IsMain());   // нет Основного — InvalidOperationException
        }

        public SubFirm GetByName(string name)
        {
            SubFirm subFirm = _sbFirms.Find(s => s.Name == name);
            if (subFirm == null)
                throw new KeyNotFoundException($"Подразделения «{name}» нет.");
            return subFirm;
        }

        public SubFirm GetByType(SbFirmType type)
        {
            SubFirm subFirm = _sbFirms.Find(s => s.IsYourType(type));
            if (subFirm == null)
                throw new KeyNotFoundException($"Подразделения типа «{type?.Name}» нет.");
            return subFirm;
        }
    }
}
