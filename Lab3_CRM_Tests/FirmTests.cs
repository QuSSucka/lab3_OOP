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

        // Запрос контактов по типу возвращает контакт этого типа (копию, хранимую фирмой)
        [TestMethod]
        public void Test05_GetContactsByType_ReturnsContact()
        {
            // Arrange: фирма и один контакт-звонок
            var firm = FirmFactory.Instance.Create("ООО Тест", "Казань", DateTime.Now);
            var callType = new ContType("Звонок");
            var contact = new Contact(DateTime.Now, DateTime.Now.AddHours(1), "Позвонили", "Обсудили", callType);

            // Act: добавляем контакт и запрашиваем контакты фирмы по типу
            firm.AddContact(contact);
            var contacts = firm.GetContactsByType(callType);

            // Assert: вернулся один контакт, объекты разные (фирма хранит свою копию), а суть одна
            Assert.AreEqual(1, contacts.Count);
            Assert.AreNotSame(contact, contacts[0]);
            Assert.AreEqual(contact, contacts[0]);
        }

        // Контакт, добавленный в неосновное подразделение, фирма возвращает и по образцу, и по типу
        [TestMethod]
        public void Test06_GetContact_And_GetContactsByType_FromNonMainSubFirm()
        {
            // Arrange: фирма с неосновным подразделением «Отдел продаж» и контакт-образец
            var firm = FirmFactory.Instance.Create("ООО Тест", "Казань", DateTime.Now);
            var salesType = new SbFirmType("Отдел продаж");
            firm.AddSubFirm(new SubFirm("Отдел продаж", salesType));

            var callType = new ContType("Звонок");
            var contact = new Contact(DateTime.Now, DateTime.Now.AddHours(1), "Позвонили", "Обсудили", callType);

            // Act: добавляем контакт НЕ в Основное подразделение, а в «Отдел продаж»
            firm.AddContToSbFirm(contact, salesType);

            var storedByContact = firm.AllGetContact(contact);
            var contactsByType = firm.GetContactsByType(callType);

            // Assert 1: GetContact находит контакт в неосновном подразделении (копия, а суть одна)
            Assert.AreNotSame(contact, storedByContact);
            Assert.AreEqual(contact, storedByContact);

            // Assert 2: GetContactsByType тоже возвращает его
            Assert.AreEqual(1, contactsByType.Count);
            Assert.AreNotSame(contact, contactsByType[0]);
            Assert.AreEqual(contact, contactsByType[0]);

            // Assert 3: в Основном подразделении этого контакта нет
            Assert.IsFalse(firm.GetMain().ExistContact(contact));

        }

        // Один контакт добавлен и в Основное, и в неосновное подразделение: по типу возвращаются две копии
        [TestMethod]
        public void Test07_GetContactsByType_SameContactInMainAndNonMainSubFirm()
        {
            // Arrange: фирма с неосновным подразделением «Отдел продаж» и один контакт-образец
            var firm = FirmFactory.Instance.Create("ООО Тест", "Казань", DateTime.Now);
            var salesType = new SbFirmType("Отдел продаж");
            firm.AddSubFirm(new SubFirm("Отдел продаж", salesType));

            var callType = new ContType("Звонок");
            var contact = new Contact(new DateTime(2026, 12, 1), new DateTime(2026, 12, 1), "Звонок", "Знакомство", callType);

            // Act: один и тот же контакт добавляем в Основное и в неосновное подразделение
            firm.AddContact(contact);
            firm.AddContToSbFirm(contact, salesType);

            var contacts = firm.GetContactsByType(callType);

            // Assert 1: вернулось два контакта — по одному из каждого подразделения
            Assert.AreEqual(2, contacts.Count);

            // Assert 2: оба равны образцу по значению, но это копии, а не сам образец
            Assert.AreEqual(contact, contacts[0]);
            Assert.AreEqual(contact, contacts[1]);

        }
    }
}
