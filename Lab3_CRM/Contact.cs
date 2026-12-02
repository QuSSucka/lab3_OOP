using System;

namespace Lab3_CRM
{
    public class Contact
    {
        private readonly DateTime _beginDt;
        private readonly DateTime _endDt;
        private readonly string _descr;
        private readonly string _dataInfo;
        private readonly ContType _tpy;



        public DateTime BeginDt { get { return _beginDt; } }
        public DateTime EndDt { get { return _endDt; } }
        public string Descr { get { return _descr; } }
        public string DataInfo { get { return _dataInfo; } }
        public ContType Tpy { get { return _tpy; } }

        public Contact(DateTime beginDt, DateTime endDt, string descr, string dataInfo, ContType tpy)
        {
            if (tpy == null) throw new ArgumentNullException(nameof(tpy));

            _beginDt = beginDt;
            _endDt = endDt;
            _descr = descr;
            _dataInfo = dataInfo;
            _tpy = tpy;
        }

        // Клонирование
        public Contact Clone()
        {
            return new Contact(_beginDt, _endDt, _descr, _dataInfo, _tpy);
        }

        // Переопределение равенства
        public static bool operator ==(Contact c1, Contact c2)
        {
            if (ReferenceEquals(c1, c2)) return true;
            if (c1 is null || c2 is null) return false;

            return c1._beginDt == c2._beginDt &&
                   c1._endDt == c2._endDt &&
                   c1._descr == c2._descr &&
                   c1._dataInfo == c2._dataInfo &&
                   c1._tpy == c2._tpy;
        }

        public static bool operator !=(Contact c1, Contact c2)
        {
            return !(c1 == c2);
        }

        public override bool Equals(object obj) => obj is Contact c && this == c;

        // Ручная реализация хэш-кода
        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + _beginDt.GetHashCode();
                hash = hash * 23 + _endDt.GetHashCode();
                hash = hash * 23 + (_descr != null ? _descr.GetHashCode() : 0);
                hash = hash * 23 + (_dataInfo != null ? _dataInfo.GetHashCode() : 0);
                hash = hash * 23 + (_tpy != null ? _tpy.GetHashCode() : 0);
                return hash;
            }
        }
    }
}