using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;

namespace TG.MICROBIZ.WEB.CustomDataHandler
{
    public class ANCMP
    {
        public String AssemblyName { get; set; }
        public String NameSpaceName { get; set; }
        public String ClassName { get; set; }
        public String MethodName { get; set; }
        public Object[] Parm { get; set; }



        public T Deserialize<T>(string context)
        {
            string jsonData = context;

            //cast to specified objectType
            var obj = (T)new JavaScriptSerializer().Deserialize<T>(jsonData);
            return obj;
        }
    }
}