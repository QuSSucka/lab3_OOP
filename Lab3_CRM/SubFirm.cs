using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab3_CRM
{
    public class SubFirm
    {
        private string _name;
        private string _bossName;
        private string _ofcBossName;
        private string _tel;
        private string _email;
        private readonly SbFirmType _tpy;

        // Контейнер контактов задан через интерфейс: способ хранения можно сменить,
        // не переписывая класс SubFirm.
        private readonly IContactCol _conts;

        // Свойства
        public string Name { get { return _name; } set { _name = value; } }
        public string BossName { get { return _bossName; } set { _bossName = value; } }
        public string OfcBossName { get { return _ofcBossName; } set { _ofcBossName = value; } }
        public string Tel { get { return _tel; } set { _tel = value; } }
        public string Email { get { return _email; } set { _email = value; } }
        public int ContactsCount { get { return _conts.Count; } }

        // Тип подразделения задаётся только при создании и потом не меняется
        // (иначе обычный отдел можно было бы сделать вторым Основным).
        public SbFirmType Tpy { get { return _tpy; } }

        // Обычный конструктор: контакты хранятся в стандартном контейнере.
        public SubFirm(string name, SbFirmType tpy) : this(name, tpy, new ListContactCol())
        {
        }

        // Конструктор с выбором контейнера контактов (любая реализация IContactCol).
        public SubFirm(string name, SbFirmType tpy, IContactCol conts)
        {
            if (tpy == null) throw new ArgumentNullException(nameof(tpy));
            if (conts == null) throw new ArgumentNullException(nameof(conts));
            _name = name;
            _tpy = tpy;
            _conts = conts;
        }

        // Подразделение хранит СВОЮ копию контакта: изменения исходного объекта снаружи
        // не затрагивают данные подразделения.
        public void AddContact(Contact contact)
        {
            if (contact == null) throw new ArgumentNullException(nameof(contact));
            _conts.Add(contact.Clone());
        }

        // Хранимый контакт, равный образцу по значению (это копия, а не сам образец).
        // Нет такого — KeyNotFoundException.
        public Contact GetContact(Contact sample)
        {
            return _conts.Get(sample);
        }

        // Все контакты подразделения заданного типа (копии, хранимые подразделением).
        public IReadOnlyList<Contact> GetContactsByType(ContType type)
        {
            return _conts.GetByType(type);
        }

        // Контакты наружу не отдаются — с ними работают только через функции подразделения.

        public bool ExistContact(Contact contact)
        {
            return _conts.Exist(contact);
        }

        // Есть ли контакт заданного типа
        public bool ExistContactType(ContType type)
        {
            return _conts.Items.Any(c => c.Tpy == type);
        }

        // Есть ли контакт, целиком попадающий в период
        public bool ExistContactInPeriod(DateTime start, DateTime end)
        {
            return _conts.Items.Any(c => c.BeginDt >= start && c.EndDt <= end);
        }

        public bool IsMain()
        {
            return _tpy.IsMain;
        }

        // Проверка принадлежности подразделения заданному типу
        public bool IsYourType(SbFirmType type)
        {
            return _tpy == type;
        }
    }
}
