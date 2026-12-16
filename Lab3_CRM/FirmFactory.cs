using System;
using System.Collections.Generic;

namespace Lab3_CRM
{
    public class FirmFactory
    {
        private static FirmFactory _instance;
        private static readonly object _lock = new object();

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

        // Тип Основного подразделения: создаётся вместе с фабрикой и больше не меняется
        private readonly SbFirmType _mainType;

        public string NameMain { get { return "Основное подразделение"; } }

        public SbFirmType MainType { get { return _mainType; } }

        public IReadOnlyList<string> FldNames { get { return _flds.AsReadOnly(); } }

        protected FirmFactory()
        {
            _flds = new List<string> { "Field1", "Field2", "Field3", "Field4", "Field5" };
            _mainType = new SbFirmType("Основное", true);
        }

        public Firm Create(string name, string town, DateTime dateIn)
        {
            Firm firm = new Firm(name, town, dateIn);

            foreach (var field in _flds)
            {
                firm.AddField(field);
            }

            firm.AddSubFirm(new SubFirm(NameMain, _mainType));

            return firm;
        }
    }
}