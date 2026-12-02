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

        public int AddContact(Contact contact, SbFirmType type)
        {
            int count = 0;
            foreach (var subFirm in _sbFirms)
            {
                if (subFirm.IsYourType(type))
                {
                    subFirm.AddContact(contact);
                    count++;
                }
            }
            return count;
        }

        public Contact GetContact(Contact sample)
        {
            foreach (var subFirm in _sbFirms)
            {
                if (subFirm.ExistContact(sample))
                    return subFirm.GetContact(sample);
            }
            throw new KeyNotFoundException("Такого контакта у фирмы нет.");
        }

        public IReadOnlyList<Contact> GetContactsByType(ContType type)
        {
            return _sbFirms.SelectMany(s => s.GetContactsByType(type)).ToList().AsReadOnly();
        }

        public bool ExistContact(Contact contact)
        {
            return _sbFirms.Any(s => s.ExistContact(contact));
        }

        public bool ExistContactType(ContType type)
        {
            return _sbFirms.Any(s => s.ExistContactType(type));
        }

        public bool ExistContactInPeriod(DateTime start, DateTime end)
        {
            return _sbFirms.Any(s => s.ExistContactInPeriod(start, end));
        }

        public void CopyTo(ISbFirmCol target)
        {
            if (target == null)
                throw new ArgumentNullException(nameof(target));

            foreach (var subFirm in _sbFirms)
            {
                target.Add(subFirm);
            }
        }
    }
}
