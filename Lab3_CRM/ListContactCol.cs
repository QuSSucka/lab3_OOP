using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab3_CRM
{
    // Реализация контейнера контактов на основе List.
    public class ListContactCol : IContactCol
    {
        private readonly List<Contact> _conts = new List<Contact>();

        public int Count { get { return _conts.Count; } }

        public IReadOnlyList<Contact> Items { get { return _conts.AsReadOnly(); } }

        public void Add(Contact contact)
        {
            if (contact == null)
                throw new ArgumentNullException(nameof(contact));
            _conts.Add(contact);
        }

        public bool Exist(Contact contact)
        {
            return _conts.Contains(contact);
        }

        public Contact Get(Contact sample)
        {
            Contact contact = _conts.Find(c => c == sample);
            if (contact == null)
                throw new KeyNotFoundException("Такого контакта нет.");
            return contact;
        }

        public IReadOnlyList<Contact> GetByType(ContType type)
        {
            return _conts.Where(c => c.Tpy == type).ToList().AsReadOnly();
        }
    }
}
