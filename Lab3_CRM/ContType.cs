using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3_CRM
{
    public class ContType
    {
        private readonly string _name;
        private readonly string _note;

        public string Name { get { return _name; } }
        public string Note { get { return _note; } }

        public ContType(string name, string note = "")
        {
            _name = name;
            _note = note;
        }
    }
}
