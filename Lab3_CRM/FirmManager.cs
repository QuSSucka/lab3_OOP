using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab3_CRM
{
    // Менеджер фирм: хранит список фирм, делает выборки по условиям
    // и выполняет групповые операции над фирмами, попавшими в выборку.
    public class FirmManager
    {
        private readonly List<Firm> _firms;

        public FirmManager()
        {
            _firms = new List<Firm>();
        }

        // Добавить фирму в менеджер
        public void AddFirm(Firm firm)
        {
            if (firm == null)
                throw new ArgumentNullException(nameof(firm));
            _firms.Add(firm);
        }

        // Все фирмы. Наружу — только чтение; добавлять фирмы можно только методом AddFirm.
        public IReadOnlyList<Firm> GetAll()
        {
            return _firms.AsReadOnly();
        }

        // ===== Выборки =====

        // Фильтр по городу
        public List<Firm> FilterByTown(string town)
        {
            return _firms.Where(f => f.Town == town).ToList();
        }

        // Фильтр по значению одного пользовательского поля
        public List<Firm> FilterByField(string fieldName, string value)
        {
            return _firms.Where(f => f.ExistField(fieldName) && f.GetField(fieldName) == value).ToList();
        }

        // Фильтр по значениям нескольких пользовательских полей одновременно:
        // фирма попадает в выборку, только если совпали ВСЕ заданные поля.
        public List<Firm> FilterByFields(IDictionary<string, string> conditions)
        {
            if (conditions == null)
                throw new ArgumentNullException(nameof(conditions));

            return _firms.Where(f => conditions.All(c =>
                f.ExistField(c.Key) && f.GetField(c.Key) == c.Value)).ToList();
        }

        // Фильтр по наличию контакта заданного типа
        public List<Firm> FilterByContactType(ContType type)
        {
            return _firms.Where(f => f.ExistContactType(type)).ToList();
        }

        // Фильтр по отсутствию контакта заданного типа
        public List<Firm> FilterWithoutContactType(ContType type)
        {
            return _firms.Where(f => !f.ExistContactType(type)).ToList();
        }

        // Фильтр по наличию контакта в заданный период
        public List<Firm> FilterByContactPeriod(DateTime start, DateTime end)
        {
            return _firms.Where(f => f.ExistContactInPeriod(start, end)).ToList();
        }

        // ===== Групповые операции над выборкой =====

        // Проставить значение пользовательского поля для списка фирм
        public void SetFieldForFirms(IEnumerable<Firm> firms, string fieldName, string value)
        {
            if (firms == null)
                throw new ArgumentNullException(nameof(firms));

            foreach (var firm in firms)
            {
                firm.SetField(fieldName, value);
            }
        }

        // Добавить контакт сразу нескольким фирмам: каждая фирма получает
        // свою копию контакта-образца (клонирование выполняет подразделение).
        public void AddContactToFirms(IEnumerable<Firm> firms, Contact contactTemplate)
        {
            if (firms == null)
                throw new ArgumentNullException(nameof(firms));
            if (contactTemplate == null)
                throw new ArgumentNullException(nameof(contactTemplate));

            foreach (var firm in firms)
            {
                firm.AddContact(contactTemplate);
            }
        }
    }
}
