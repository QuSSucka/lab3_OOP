using Microsoft.VisualStudio.TestTools.UnitTesting;
using Lab3_CRM;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab3_CRM_Tests
{

    // Обязательные тесты по заданию лабораторной работы №3.
    // Тесты пронумерованы: в обозревателе тестов они идут по порядку 01 → 11.
    // Каждый тест независим (создаёт свои фирмы), поэтому его можно запустить и отдельно.
    // Фабрика одна на всю программу (Singleton) — FirmFactory.Instance.
    [TestClass]
    public class FirmTests
    {

        // Тип Основного подразделения создаётся здесь, снаружи фабрики, и задаётся один раз
        // на весь тестовый класс (фабрика одна на всю программу).
        [ClassInitialize]
        public static void ClassInit(TestContext context)
        {
            FirmFactory.Instance.SetMainType(new SbFirmType("Основное", true));
        }

        [TestMethod]
        public void Test01_CreateFirm_WithMainSubFirm_And_5Fields()
        {
            // Arrange: берём единственный экземпляр фабрики
            var factory = FirmFactory.Instance;

            // Act: создаём фирму и заполняем адресную информацию
            var firm = factory.Create("Рога и Копыта", "Москва", DateTime.Now);
            firm.Country = "Россия";
            firm.Region = "Московская область";
            firm.Street = "ул. Ленина, 1";
            firm.PostInx = "101000";
            firm.Email = "info@roga.ru";
            firm.Web = "www.roga.ru";

            // Assert 1: базовые и адресные свойства
            Assert.AreEqual("Рога и Копыта", firm.Name);
            Assert.AreEqual("Москва", firm.Town);
            Assert.AreEqual("Россия", firm.Country);
            Assert.AreEqual("101000", firm.PostInx);
            Assert.AreEqual("www.roga.ru", firm.Web);

            // Assert 2: создано ровно одно подразделение, и оно Основное
            Assert.AreEqual(1, firm.SbFirmsCount);
            var mainSubFirm = firm.GetMain();
            Assert.IsNotNull(mainSubFirm, "Основное подразделение не было создано");
            Assert.IsTrue(mainSubFirm.IsMain());


            // Assert 3: берём список имён прямо из фабрики и проверяем, что у фирмы эти поля есть и пусты
            foreach (var fieldName in factory.FldNames)
            {
                Assert.AreEqual("", firm.GetField(fieldName), $"Новое поле {fieldName} должно быть пустым");
            }
            Assert.AreEqual(5, factory.FldNames.Count);
        }

        // Переименование полей: установка, переименование, проверка.
        // После переименования старого имени в словаре нет, поэтому обращение к нему
        // выбрасывает KeyNotFoundException — тест проверяет, что эта ошибка возникает.
        [TestMethod]
        public void Test02_RenameAll5Fields_InThreeCycles()
        {
            // Arrange: создаём фирму, запоминаем старые имена полей,
            // готовим новые имена и тестовые значения
            var factory = FirmFactory.Instance;
            var firm = factory.Create("ООО Тест", "Москва", DateTime.Now);

            string[] oldNames = factory.FldNames.ToArray();
            string[] newNames = { "Сайт", "ИНН", "Телефон", "Директор", "Примечание" };
            string[] testValues = { "www.site.ru", "1234567890", "+79991234567", "Иванов", "VIP" };

            // Цикл 1 — установка: записываем значения во все 5 полей под старыми именами
            for (int i = 0; i < oldNames.Length; i++)
            {
                firm.SetField(oldNames[i], testValues[i]);
            }

            // Цикл 2 — переименование: меняем имена всех 5 полей
            for (int i = 0; i < oldNames.Length; i++)
            {
                firm.RenameField(oldNames[i], newNames[i]);
            }

            // Цикл 3 — проверка: значения сохранились под новыми именами,
            // а обращение к старому имени выбрасывает KeyNotFoundException (такого ключа в словаре больше нет)
            for (int i = 0; i < oldNames.Length; i++)
            {
                Assert.AreEqual(testValues[i], firm.GetField(newNames[i]),
                    $"Значение не сохранилось при переименовании поля {oldNames[i]} в {newNames[i]}");
                Assert.ThrowsException<KeyNotFoundException>(() => firm.GetField(oldNames[i]));
            }
        }

        [TestMethod]
        public void Test03_AddNonMainSubFirm()
        {
            // Arrange: фирма из фабрики и неосновное подразделение «Отдел продаж»
            var firm = FirmFactory.Instance.Create("ООО Тест", "Москва", DateTime.Now);
            var salesType = new SbFirmType("Отдел продаж");
            var sales = new SubFirm("Отдел продаж", salesType);

            // Act: добавляем неосновное подразделение
            firm.AddSubFirm(sales);

            // Assert 1: подразделений стало два
            Assert.AreEqual(2, firm.SbFirmsCount);

            // Assert 2: по имени получаем тот самый отдел продаж (оригинал, а не копию)
            Assert.AreSame(sales, firm.GetSbFirm("Отдел продаж"));

            // Assert 3: по типу получаем тот самый отдел продаж (оригинал, а не копию)
            Assert.AreSame(sales, firm.GetSbFirmByType(salesType));
        }

        [TestMethod]
        public void Test04_AddContact_ToMainSubFirm()
        {
            // Arrange: готовим фирму и тестовый контакт
            var firm = FirmFactory.Instance.Create("ООО Тест", "Казань", DateTime.Now);

            var contType = new ContType("Звонок");
            var contact = new Contact(DateTime.Now, DateTime.Now.AddHours(1), "Позвонили", "Обсудили", contType);

            // Act: добавляем контакт фирме и получаем его обратно по контакту-образцу
            firm.AddContact(contact);
            var stored = firm.GetContact(contact);

            // Assert: объекты разные (фирма хранит свою копию), а суть одна
            Assert.AreNotSame(contact, stored);
            Assert.AreEqual(contact, stored);

            
        }

        // Клонирование и переопределённые операции == и != (сравнение по значениям полей)
        [TestMethod]
        public void Test05_CloneContact_And_EqualityOperators()
        {
            // Arrange: оригинальный контакт и контакт с другим описанием
            var contType = new ContType("Email");
            var date = new DateTime(2026, 11, 5);
            var contact = new Contact(date, date, "Текст", "Инфо", contType);
            var other = new Contact(date, date, "Другой текст", "Инфо", contType);

            // Act: клонируем оригинал
            var clone = contact.Clone();

            // Assert 1: клон равен по значению, но это другой объект в памяти
            Assert.AreNotSame(contact, clone);
            Assert.IsTrue(contact == clone);
            Assert.IsFalse(contact != clone);
            Assert.AreEqual(contact, clone);

            // Assert 2: контакты с разными полями не равны
            Assert.IsFalse(contact == other);
            Assert.IsTrue(contact != other);
        }

        [TestMethod]
        public void Test06_FilterByTown_And_MassUpdate()
        {
            // Arrange: 3 фирмы (две в Москве, одна в Питере) в менеджере
            var factory = FirmFactory.Instance;
            var firm1 = factory.Create("Альфа", "Москва", DateTime.Now);
            var firm2 = factory.Create("Бета", "Питер", DateTime.Now);
            var firm3 = factory.Create("Гамма", "Москва", DateTime.Now);

            var manager = new FirmManager();
            manager.AddFirm(firm1);
            manager.AddFirm(firm2);
            manager.AddFirm(firm3);

            // Act: фильтруем по Москве и массово меняем пользовательское поле «Field1»
            var moscowFirms = manager.FilterByTown("Москва");
            manager.SetFieldForFirms(moscowFirms, "Field1", "VIP");

            // Assert: в выборке 2 фирмы; у московских поле изменилось, у питерской осталось пустым
            Assert.AreEqual(2, moscowFirms.Count);
            Assert.AreEqual("VIP", firm1.GetField("Field1"));
            Assert.AreEqual("VIP", firm3.GetField("Field1"));
            Assert.AreEqual("", firm2.GetField("Field1"));
        }

        // Выборка по значению одного и нескольких пользовательских полей
        [TestMethod]
        public void Test07_FilterByOneAndSeveralFields()
        {
            // Arrange: три фирмы с разными значениями Field1 и Field2
            var factory = FirmFactory.Instance;
            var firm1 = factory.Create("Альфа", "Москва", DateTime.Now);
            var firm2 = factory.Create("Бета", "Москва", DateTime.Now);
            var firm3 = factory.Create("Гамма", "Москва", DateTime.Now);

            firm1["Field1"] = "VIP";
            firm1["Field2"] = "Опт";
            firm2["Field1"] = "VIP";
            firm2["Field2"] = "Розница";
            firm3["Field1"] = "Обычный";
            firm3["Field2"] = "Опт";

            var manager = new FirmManager();
            manager.AddFirm(firm1);
            manager.AddFirm(firm2);
            manager.AddFirm(firm3);

            // Act 1: выборка по одному полю
            var vip = manager.FilterByField("Field1", "VIP");

            // Assert 1: найдены Альфа и Бета
            Assert.AreEqual(2, vip.Count);
            Assert.IsTrue(vip.Contains(firm1));
            Assert.IsTrue(vip.Contains(firm2));

            // Act 2: выборка по двум полям сразу
            var vipOpt = manager.FilterByFields(new Dictionary<string, string>
            {
                { "Field1", "VIP" },
                { "Field2", "Опт" }
            });

            // Assert 2: оба условия выполняются только у Альфы
            Assert.AreEqual(1, vipOpt.Count);
            Assert.AreSame(firm1, vipOpt[0]);
        }

        // Выборка по наличию контакта типа: контакт может быть как в Основном,
        // так и в неосновном подразделении
        [TestMethod]
        public void Test08_FilterByContactType_InAnySubFirm()
        {
            // Arrange: три фирмы
            var branchType = new SbFirmType("Филиал");
            var factory = FirmFactory.Instance;
            var manager = new FirmManager();

            var firmA = factory.Create("Альфа", "Москва", DateTime.Now);
            var firmB = factory.Create("Бета", "Москва", DateTime.Now);
            var firmC = factory.Create("Гамма", "Москва", DateTime.Now);
            manager.AddFirm(firmA);
            manager.AddFirm(firmB);
            manager.AddFirm(firmC);

            var meetType = new ContType("Встреча");
            var callType = new ContType("Звонок");

            // Альфа: встреча в неосновном подразделении (филиале)
            firmA.AddSubFirm(new SubFirm("Филиал", branchType));
            firmA.AddContToSbFirm(new Contact(DateTime.Now, DateTime.Now, "Встреча", "Презентация", meetType), branchType);
            // Бета: встреча в Основном подразделении
            firmB.AddContact(new Contact(DateTime.Now, DateTime.Now, "Встреча", "Переговоры", meetType));
            // Гамма: только звонок
            firmC.AddContact(new Contact(DateTime.Now, DateTime.Now, "Звонок", "Напоминание", callType));

            // Act: ищем фирмы с контактом типа «Встреча»
            var found = manager.FilterByContactType(meetType);

            // Assert: найдены Альфа и Бета, Гамма не попала
            Assert.AreEqual(2, found.Count);
            Assert.IsTrue(found.Contains(firmA));
            Assert.IsTrue(found.Contains(firmB));
            Assert.IsFalse(found.Contains(firmC));
        }

        // Выборка по отсутствию контакта заданного типа
        [TestMethod]
        public void Test09_FilterWithoutContactType()
        {
            // Arrange: у первой фирмы есть звонок, у второй — только письмо, у третьей контактов нет
            var factory = FirmFactory.Instance;
            var firm1 = factory.Create("Альфа", "Москва", DateTime.Now);
            var firm2 = factory.Create("Бета", "Москва", DateTime.Now);
            var firm3 = factory.Create("Гамма", "Москва", DateTime.Now);

            var callType = new ContType("Звонок");
            var mailType = new ContType("Email");
            firm1.AddContact(new Contact(DateTime.Now, DateTime.Now, "Звонок", "Знакомство", callType));
            firm2.AddContact(new Contact(DateTime.Now, DateTime.Now, "Письмо", "Прайс", mailType));

            var manager = new FirmManager();
            manager.AddFirm(firm1);
            manager.AddFirm(firm2);
            manager.AddFirm(firm3);

            // Act: ищем фирмы, у которых НЕТ звонков
            var withoutCalls = manager.FilterWithoutContactType(callType);

            // Assert: найдены Бета и Гамма, Альфа не попала
            Assert.AreEqual(2, withoutCalls.Count);
            Assert.IsFalse(withoutCalls.Contains(firm1));
            Assert.IsTrue(withoutCalls.Contains(firm2));
            Assert.IsTrue(withoutCalls.Contains(firm3));
        }

        // Выборка по наличию контакта в заданный период
        [TestMethod]
        public void Test10_FilterByContactPeriod()
        {
            // Arrange: контакт первой фирмы в ноябре, второй — в декабре
            var factory = FirmFactory.Instance;
            var firm1 = factory.Create("Альфа", "Москва", DateTime.Now);
            var firm2 = factory.Create("Бета", "Москва", DateTime.Now);

            var callType = new ContType("Звонок");
            firm1.AddContact(new Contact(new DateTime(2026, 11, 10), new DateTime(2026, 11, 10), "Звонок", "Ноябрь", callType));
            firm2.AddContact(new Contact(new DateTime(2026, 12, 10), new DateTime(2026, 12, 10), "Звонок", "Декабрь", callType));

            var manager = new FirmManager();
            manager.AddFirm(firm1);
            manager.AddFirm(firm2);

            // Act: ищем фирмы с контактами в ноябре 2026
            var november = manager.FilterByContactPeriod(new DateTime(2026, 11, 1), new DateTime(2026, 11, 30));

            // Assert: найдена только Альфа
            Assert.AreEqual(1, november.Count);
            Assert.AreSame(firm1, november[0]);
        }

        // Добавление нового контакта всем фирмам, попавшим в выборку
        [TestMethod]
        public void Test11_AddContactToFirms_FromSelection()
        {
            // Arrange: две московские фирмы и одна питерская
            var factory = FirmFactory.Instance;
            var firm1 = factory.Create("Альфа", "Москва", DateTime.Now);
            var firm2 = factory.Create("Бета", "Питер", DateTime.Now);
            var firm3 = factory.Create("Гамма", "Москва", DateTime.Now);

            var manager = new FirmManager();
            manager.AddFirm(firm1);
            manager.AddFirm(firm2);
            manager.AddFirm(firm3);

            var template = new Contact(new DateTime(2026, 12, 1), new DateTime(2026, 12, 1),
                "Рассылка", "Приглашение на выставку", new ContType("Email"));

            // Act: выборка по Москве и добавление контакта-образца всем фирмам выборки
            var moscowFirms = manager.FilterByTown("Москва");
            manager.AddContactToFirms(moscowFirms, template);

            // Assert 1: контакт есть у московских фирм и нет у питерской
            Assert.IsTrue(firm1.ExistContact(template));
            Assert.IsTrue(firm3.ExistContact(template));
            Assert.IsFalse(firm2.ExistContact(template));

            // Assert 2: каждая фирма хранит свою копию, а не сам образец
            Assert.AreNotSame(template, firm1.GetContact(template));
            Assert.AreNotSame(firm1.GetContact(template), firm3.GetContact(template));
        }
        // Сразу после создания у любых двух фирм Основные подразделения одного и того же типа
        // (тип один на всю программу — его хранит фабрика).
        [TestMethod]
        public void Test12_MainSubFirms_OfTwoFirms_HaveSameType()
        {
            // Arrange: фабрика создаёт две разные фирмы
            var factory = FirmFactory.Instance;
            var firm1 = factory.Create("Альфа", "Москва", DateTime.Now);
            var firm2 = factory.Create("Бета", "Питер", DateTime.Now);

            // Act: берём Основное подразделение каждой фирмы
            var main1 = firm1.GetMain();
            var main2 = firm2.GetMain();

            Assert.AreSame(factory.MainType, main1.Tpy);
            Assert.IsTrue(main1.IsMain());

            Assert.AreSame(factory.MainType, main2.Tpy);
            Assert.IsTrue(main2.IsMain());

            Assert.IsTrue(main1.IsYourType(factory.MainType));
            Assert.IsTrue(main2.IsYourType(factory.MainType));
        }

        // Добавление null вместо контакта не принимается: ArgumentNullException,
        // а количество контактов у фирмы после неудачной попытки не меняется.
        [TestMethod]
        public void Test13_AddNullContact_ThrowsArgumentNullException()
        {
            // Arrange: фирма, у которой уже есть один контакт
            var firm = FirmFactory.Instance.Create("ООО Тест", "Казань", DateTime.Now);
            var contType = new ContType("Звонок");
            firm.AddContact(new Contact(DateTime.Now, DateTime.Now.AddHours(1), "Позвонили", "Обсудили", contType));

            int countBefore = firm.ContactsCount;

            // Act + Assert 1: попытка добавить null выбрасывает исключение
            Assert.ThrowsException<ArgumentNullException>(() => firm.AddContact(null));

            // Assert 2: количество контактов не изменилось
            Assert.AreEqual(countBefore, firm.ContactsCount);
        }
        // Контакт без типа создать нельзя: ArgumentNullException
        [TestMethod]
        public void Test14_CreateContact_WithNullType_ThrowsArgumentNullException()
        {
            Assert.ThrowsException<ArgumentNullException>(
                () => new Contact(DateTime.Now, DateTime.Now, "Описание", "Данные", null));
        }
        // Запрос контактов по типу возвращает список ВСЕХ контактов этого типа — из всех подразделений
        [TestMethod]
        public void Test15_GetContactsByType_ReturnsAllContactsOfThatType()
        {
            // Arrange: фирма с Основным подразделением и филиалом, два типа контактов
            var firm = FirmFactory.Instance.Create("ООО Тест", "Казань", DateTime.Now);
            var branchType = new SbFirmType("Филиал");
            firm.AddSubFirm(new SubFirm("Филиал", branchType));

            var callType = new ContType("Звонок");
            var mailType = new ContType("Email");

            var call1 = new Contact(new DateTime(2026, 12, 1), new DateTime(2026, 12, 1), "Звонок 1", "Знакомство", callType);
            var call2 = new Contact(new DateTime(2026, 12, 2), new DateTime(2026, 12, 2), "Звонок 2", "Уточнение", callType);
            var call3 = new Contact(new DateTime(2026, 12, 3), new DateTime(2026, 12, 3), "Звонок 3", "Договор", callType);
            var mail = new Contact(new DateTime(2026, 12, 4), new DateTime(2026, 12, 4), "Письмо", "Прайс", mailType);

            firm.AddContact(call1);                      // в Основное подразделение
            firm.AddContact(call2);                      // в Основное подразделение
            firm.AddContToSbFirm(call3, branchType);     // в филиал
            firm.AddContact(mail);                       // другой тип, в Основное

            // Act: запрашиваем у фирмы все контакты типа «Звонок»
            var calls = firm.GetContactsByType(callType);

            // Assert 1: вернулись все три звонка (из Основного подразделения и из филиала)
            Assert.AreEqual(3, calls.Count);
            Assert.IsTrue(calls.Contains(call1));
            Assert.IsTrue(calls.Contains(call2));
            Assert.IsTrue(calls.Contains(call3));

            // Assert 2: контакт другого типа в список не попал
            Assert.IsFalse(calls.Contains(mail));

            // Assert 3: фирма отдаёт свои копии, а не сами образцы (как в Test04)
            Assert.AreNotSame(call1, calls.First(c => c == call1));

            // Assert 4: по типу, контактов которого нет, возвращается пустой список
            Assert.AreEqual(0, firm.GetContactsByType(new ContType("Встреча")).Count);
        }
    }
}
