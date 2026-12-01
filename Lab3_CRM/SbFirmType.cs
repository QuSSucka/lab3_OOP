using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3_CRM
{
    public class SbFirmType
    {
        private readonly string _name;
        private readonly bool _isMain; // Признак "Основного подразделения"

        public string Name { get { return _name; } }
        public bool IsMain { get { return _isMain; } }

        public SbFirmType(string name, bool isMain = false)
        {
            _name = name;
            _isMain = isMain;
        }
    }
}
