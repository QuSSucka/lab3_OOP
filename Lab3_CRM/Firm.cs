using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab3_CRM
{
    public class Firm
    {
        // Адресная информация фирмы
        private string _name;      // Наименование фирмы
        private string _country;   // Страна
        private string _region;    // Регион (область)
        private string _town;      // Город
        private string _street;    // Улица
        private string _postInx;   // Почтовый индекс
        private DateTime _dateIn;  // Дата ввода фирмы (начало взаимоотношений)
        private string _email;     // Почтовый адрес фирмы
        private string _web;       // URL-адрес сайта

        // Контейнеры скрыты и заданы через интерфейсы: фирма не знает, как они устроены внутри,
        // поэтому способ хранения можно сменить, не переписывая класс Firm.
        private ISbFirmCol _sbFirms;
        private IUsrFieldCol _usrFields;

        public string Name { get { return _name; } set { _name = value; } }
        public string Country { get { return _country; } set { _country = value; } }
        public string Region { get { return _region; } set { _region = value; } }
        public string Town { get { return _town; } set { _town = value; } }
        public string Street { get { return _street; } set { _street = value; } }
        public string PostInx { get { return _postInx; } set { _postInx = value; } }
        public DateTime DateIn { get { return _dateIn; } set { _dateIn = value; } }
        public string Email { get { return _email; } set { _email = value; } }
        public string Web { get { return _web; } set { _web = value; } }

        // Количество подразделений фирмы (вместе с Основным)
        public int SbFirmsCount { get { return _sbFirms.Count; } }

        // Доступ к пользовательскому полю по имени: firm["Field1"] = "VIP".
        // Поля нет — KeyNotFoundException.
        public string this[string fieldName]
        {
            get { return GetField(fieldName); }
            set { SetField(fieldName, value); }
        }

        // Подразделения наружу не отдаются — с ними работают только через функции фирмы
        // (AddSubFirm, GetMain, GetSbFirm, GetSbFirmByType, ExistContact...).

        // internal — фирму может создать только фабрика (FirmFactory) из этой же сборки.
        // Фабрика же решает, какие реализации контейнеров использовать.
        internal Firm(string name, string town, DateTime dateIn, IUsrFieldCol usrFields, ISbFirmCol sbFirms)
        {
            if (usrFields == null) throw new ArgumentNullException(nameof(usrFields));
            if (sbFirms == null) throw new ArgumentNullException(nameof(sbFirms));

            _name = name;
            _town = town;
            _dateIn = dateIn;
            _usrFields = usrFields;
            _sbFirms = sbFirms;
        }

        // ===== Подразделения =====

        public void AddSubFirm(SubFirm subFirm)
        {
            _sbFirms.Add(subFirm);
        }

        public SubFirm GetMain()
        {
            return _sbFirms.GetMain();
        }

        // Подразделение по имени — сам объект, не копия. Нет такого — KeyNotFoundException.
        public SubFirm GetSbFirm(string name)
        {
            return _sbFirms.GetByName(name);
        }

        // Подразделение по типу — сам объект, не копия. Нет такого — KeyNotFoundException.
        public SubFirm GetSbFirmByType(SbFirmType type)
        {
            return _sbFirms.GetByType(type);
        }

        // ===== Контакты =====

        // Контакт фирмы добавляется её Основному подразделению.
        public void AddContact(Contact contact)
        {
            GetMain().AddContact(contact);
        }

        // Добавление контакта всем подразделениям заданного типа.
        // Каждое подразделение сохраняет собственную копию контакта-образца.
        // Возвращает количество подразделений, которым добавлен контакт.
        public int AddContToSbFirm(Contact contact, SbFirmType type)
        {
            if (contact == null) throw new ArgumentNullException(nameof(contact));
            if (type == null) throw new ArgumentNullException(nameof(type));

            int count = 0;
            foreach (var subFirm in _sbFirms.Items)
            {
                if (subFirm.IsYourType(type))
                {
                    subFirm.AddContact(contact);
                    count++;
                }
            }
            return count;
        }

        // Хранимый в фирме контакт, равный образцу по значению (копия, а не сам образец).
        // Ни в одном подразделении такого нет — KeyNotFoundException.
        public Contact GetContact(Contact sample)
        {
            foreach (var subFirm in _sbFirms.Items)
            {
                if (subFirm.ExistContact(sample))
                    return subFirm.GetContact(sample);
            }
            throw new KeyNotFoundException("Такого контакта у фирмы нет.");
        }

        // Все контакты фирмы заданного типа — из всех её подразделений.
        // Контактов одного типа обычно несколько, поэтому возвращается список.
        public IReadOnlyList<Contact> GetContactsByType(ContType type)
        {
            return _sbFirms.Items.SelectMany(s => s.GetContactsByType(type)).ToList().AsReadOnly();
        }

        // Есть ли такой контакт хотя бы в одном подразделении фирмы
        public bool ExistContact(Contact contact)
        {
            return _sbFirms.Items.Any(s => s.ExistContact(contact));
        }

        // Есть ли хотя бы в одном подразделении контакт заданного типа
        public bool ExistContactType(ContType type)
        {
            return _sbFirms.Items.Any(s => s.ExistContactType(type));
        }

        // Есть ли хотя бы в одном подразделении контакт, целиком попадающий в период
        public bool ExistContactInPeriod(DateTime start, DateTime end)
        {
            return _sbFirms.Items.Any(s => s.ExistContactInPeriod(start, end));
        }

        // ===== Пользовательские поля =====
        // Фирма передаёт работу контейнеру; при неверном обращении исключение
        // выбрасывает контейнер, и оно уходит вызывающему коду (ошибки не скрываются).

        public void AddField(string fieldName)
        {
            _usrFields.Add(fieldName);
        }

        public bool ExistField(string fieldName)
        {
            return _usrFields.Exist(fieldName);
        }

        public string GetField(string fieldName)
        {
            return _usrFields.Get(fieldName);
        }

        public void SetField(string fieldName, string value)
        {
            _usrFields.Set(fieldName, value);
        }

        public void RenameField(string oldName, string newName)
        {
            _usrFields.Rename(oldName, newName);
        }

        public void ChangeUsrFieldCol(IUsrFieldCol newCol)
        {
            if (newCol == null) throw new ArgumentNullException(nameof(newCol));

            foreach (var name in _usrFields.Names.ToList())
            {
                newCol.Add(name);
                newCol.Set(name, _usrFields.Get(name));
            }
            _usrFields = newCol;
        }

        public void ChangeSbFirmCol(ISbFirmCol newCol)
        {
            if (newCol == null) throw new ArgumentNullException(nameof(newCol));

            foreach (var subFirm in _sbFirms.Items.ToList())
            {
                newCol.Add(subFirm);
            }
            _sbFirms = newCol;
        }
    }
}
