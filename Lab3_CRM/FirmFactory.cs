using System;
using System.Collections.Generic;

namespace Lab3_CRM
{
    // Фабрика фирм. Реализована по шаблону Singleton: в программе один экземпляр,
    // доступный через FirmFactory.Instance.
    // Фабрика знает названия пользовательских полей и создаёт фирмы правильной
    // структуры: 5 пустых пользовательских полей и одно Основное подразделение.
    public class FirmFactory
    {
        // ===== Singleton =====

        private static FirmFactory _instance;
        private static readonly object _lock = new object();

        // Единственный экземпляр фабрики (создаётся при первом обращении)
        public static FirmFactory Instance
        {
            get
            {
                lock (_lock)
                {
                    if (_instance == null)
                        _instance = new FirmFactory();
                    return _instance;
                }
            }
        }

        // ===== Данные фабрики =====

        // Названия пользовательских полей
        private readonly List<string> _flds;

        // Тип Основного подразделения
        private readonly SbFirmType _mainType;

        // Название Основного подразделения, которое получает каждая новая фирма
        public string NameMain { get { return "Основное подразделение"; } }

        // Тип Основного подразделения (по нему проверяют, что подразделение Основное)
        public SbFirmType MainType { get { return _mainType; } }

        // Названия пользовательских полей можно только читать — изменить их снаружи нельзя.
        public IReadOnlyList<string> FldNames { get { return _flds.AsReadOnly(); } }

        // Конструктор закрыт от внешнего кода: обычный код получает фабрику только
        // через Instance. protected оставлен, чтобы наследник мог подменить
        // способ хранения данных фирмы (см. CreateUsrFieldCol).
        protected FirmFactory()
        {
            _mainType = new SbFirmType("Основное", true);
            _flds = new List<string> { "Field1", "Field2", "Field3", "Field4", "Field5" };
        }

        // Создание фирмы правильной структуры
        public Firm Create(string name, string town, DateTime dateIn)
        {
            // Фирма с базовыми данными и пустыми контейнерами
            Firm firm = new Firm(name, town, dateIn, CreateUsrFieldCol(), CreateSbFirmCol());

            // 5 пользовательских полей с пустыми значениями
            foreach (var field in _flds)
            {
                firm.AddField(field);
            }

            // Основное подразделение
            firm.AddSubFirm(new SubFirm(NameMain, _mainType));

            return firm;
        }

        // ЕДИНСТВЕННОЕ место, где выбирается способ хранения данных фирмы.
        // Чтобы хранить поля не в Dictionary, а, например, в Hashtable,
        // достаточно вернуть здесь другую реализацию интерфейса (или переопределить метод
        // в классе-наследнике фабрики). Классы Firm и SubFirm при этом не меняются.
        protected virtual IUsrFieldCol CreateUsrFieldCol()
        {
            return new DictUsrFieldCol();
        }

        protected virtual ISbFirmCol CreateSbFirmCol()
        {
            return new ListSbFirmCol();
        }
    }
}
