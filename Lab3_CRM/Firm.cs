using System;
using System.Collections.Generic;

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

        // Подразделения и пользовательские поля хранит сама фирма.
        private List<SubFirm> _sbFirms = new List<SubFirm>();
        private Dictionary<string, string> _usrFields = new Dictionary<string, string>();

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
        internal Firm(string name, string town, DateTime dateIn)
        {
            _name = name;
            _town = town;
            _dateIn = dateIn;
        }

        // ===== Подразделения =====

        // null — ArgumentNullException; второе Основное — InvalidOperationException;
        // подразделение с таким именем уже есть — ArgumentException.
        public void AddSubFirm(SubFirm subFirm)
        {
            if (subFirm == null)
                throw new ArgumentNullException(nameof(subFirm));
            if (subFirm.IsMain() && _sbFirms.Exists(s => s.IsMain()))
                throw new InvalidOperationException("У фирмы может быть только одно Основное подразделение.");
            if (_sbFirms.Exists(s => s.Name == subFirm.Name))
                throw new ArgumentException($"Подразделение «{subFirm.Name}» уже есть.", nameof(subFirm));

            _sbFirms.Add(subFirm);
        }

        // Основное подразделение. Его нет — InvalidOperationException.
        public SubFirm GetMain()
        {
            SubFirm main = _sbFirms.Find(s => s.IsMain());
            if (main == null)
                throw new InvalidOperationException("У фирмы нет Основного подразделения.");
            return main;
        }

        // Подразделение по имени — сам объект, не копия. Нет такого — KeyNotFoundException.
        public SubFirm GetSbFirm(string name)
        {
            SubFirm subFirm = _sbFirms.Find(s => s.Name == name);
            if (subFirm == null)
                throw new KeyNotFoundException($"Подразделения «{name}» нет.");
            return subFirm;
        }

        // Подразделение по типу — сам объект, не копия. Нет такого — KeyNotFoundException.
        public SubFirm GetSbFirmByType(SbFirmType type)
        {
            SubFirm subFirm = _sbFirms.Find(s => s.IsYourType(type));
            if (subFirm == null)
                throw new KeyNotFoundException($"Подразделения типа «{type?.Name}» нет.");
            return subFirm;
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

            List<SubFirm> targets = _sbFirms.FindAll(s => s.IsYourType(type));
            targets.ForEach(s => s.AddContact(contact));
            return targets.Count;
        }

        // Хранимый в Основном подразделении контакт, равный образцу по значению (копия, а не сам образец).
        // В Основном подразделении такого нет — KeyNotFoundException.
        public Contact GetContact(Contact sample)
        {
            return GetMain().GetContact(sample);
        }

        // Хранимый в фирме контакт, равный образцу по значению, — ищется во ВСЕХ подразделениях
        // (копия, а не сам образец). Ни в одном подразделении такого нет — KeyNotFoundException.
        public Contact AllGetContact(Contact sample)
        {
            SubFirm owner = _sbFirms.Find(s => s.ExistContact(sample));
            if (owner == null)
                throw new KeyNotFoundException("Такого контакта у фирмы нет.");
            return owner.GetContact(sample);
        }

        // Все контакты фирмы заданного типа — из всех её подразделений.
        public List<Contact> GetContactsByType(ContType type)
        {
            var result = new List<Contact>();
            _sbFirms.ForEach(s => result.AddRange(s.GetContactsByType(type)));
            return result;
        }

        // Есть ли такой контакт хотя бы в одном подразделении фирмы
        public bool ExistContact(Contact contact)
        {
            return _sbFirms.Exists(s => s.ExistContact(contact));
        }

        // Есть ли хотя бы в одном подразделении контакт заданного типа
        public bool ExistContactType(ContType type)
        {
            return _sbFirms.Exists(s => s.ExistContactType(type));
        }

        // Есть ли хотя бы в одном подразделении контакт, целиком попадающий в период
        public bool ExistContactInPeriod(DateTime start, DateTime end)
        {
            return _sbFirms.Exists(s => s.ExistContactInPeriod(start, end));
        }
        // Общее количество контактов фирмы (по всем её подразделениям)
        public int ContactsCount
        {
            get
            {
                int count = 0;
                _sbFirms.ForEach(s => count += s.ContactsCount);
                return count;
            }
        }
        // ===== Пользовательские поля =====

        // Добавить поле с пустым значением. Поле уже есть — ArgumentException.
        public void AddField(string fieldName)
        {
            _usrFields.Add(fieldName, "");
        }

        

        // Значение поля. Поля нет — KeyNotFoundException.
        public string GetField(string fieldName)
        {
            return _usrFields[fieldName];
        }
        // Равно ли значение пользовательского поля заданному.
        // Если такого поля у фирмы нет — false (фирма просто не подходит под условие).
        public bool IsFieldEqual(string fieldName, string value)
        {
            string current;
            return _usrFields.TryGetValue(fieldName, out current) && current == value;
        }
        // Изменить значение поля. Поля нет — KeyNotFoundException.
        // (Индексатор Dictionary при записи молча создал бы новое поле, поэтому проверяем явно.)
        public void SetField(string fieldName, string value)
        {
            if (!_usrFields.ContainsKey(fieldName))
                throw new KeyNotFoundException($"Пользовательского поля «{fieldName}» нет.");
            _usrFields[fieldName] = value;
        }

        // Переименовать поле с сохранением значения.
        // Старого поля нет — KeyNotFoundException; новое имя занято — ArgumentException.
        public void RenameField(string oldName, string newName)
        {
            string value = _usrFields[oldName];
            _usrFields.Add(newName, value);
            _usrFields.Remove(oldName);   // старое удаляется только после успешного добавления
        }
    }
}