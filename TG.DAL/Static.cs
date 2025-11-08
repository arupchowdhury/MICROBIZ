using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TG.DAL
{
    public static class Static
    {

        public static string _Dateformatebd = "yyyy/MM/dd";
        public static string _Datetimeformatebd = "yyyy/MM/dd hh:mm:ss tt";//"dd/MM/yy hh:mm:ss tt";

        public static string _dateformatedefault = "MM/dd/yyyy";
        public static string _datetimeformatedefault = "MM/dd/yyyy hh:mm:ss tt";

        public const string _DateformatebdProp = "{0:dd/MM/yyyy}";
        public const string _DateTimeformatebdProp = "{0:dd/MM/yyyy hh:mm:ss tt}";


        public static object DBFormatDate(this DateTime date)
        {
            return date.ToString(_Dateformatebd);
        }

        public static object DBFormatDateTime(this DateTime date)
        {
            return date.ToString(_Datetimeformatebd);
        }

        public static DateTime DBFormatDate_1(this DateTime date)
        {
            var dd = date.ToString(_Dateformatebd);
            return Convert.ToDateTime(dd);
        }
    }
}
