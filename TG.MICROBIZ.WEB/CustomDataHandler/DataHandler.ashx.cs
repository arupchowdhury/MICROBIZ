using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Script.Serialization;

namespace TG.MICROBIZ.WEB.CustomDataHandler
{
    /// <summary>
    /// Summary description for DataHandler
    /// </summary>
    public class DataHandler : IHttpHandler
    {
        ANCMP aNCM = new ANCMP();
        public void ProcessRequest(HttpContext context)
        {
            try
            {
                context.Response.ContentType = "text/plain";
                string strJson = new StreamReader(context.Request.InputStream).ReadToEnd();
                var datainfo = aNCM.Deserialize<ANCMP>(strJson);

                //Type type = Assembly.Load("Assembly").GetTypes().First(t => t.Name == "Class" && t.Namespace == "Namespace");//
                Type type = Assembly.Load(datainfo.AssemblyName).GetTypes().First(t => t.Name == datainfo.ClassName && t.Namespace == datainfo.NameSpaceName);//
                var getfulltype = Type.GetType(datainfo.NameSpaceName + "." + datainfo.ClassName + "," + datainfo.AssemblyName).Assembly;
                var inst = getfulltype.CreateInstance(type.FullName);

                Type[] parmType = new Type[datainfo.Parm.Count()];
                for(int i = 0; i < datainfo.Parm.Count(); i++)
                {
                    parmType[i] = datainfo.Parm[i].GetType();
                }

                MethodInfo methodInfo = type.GetMethod(datainfo.MethodName, parmType);

                object obj = methodInfo.Invoke(inst, datainfo.Parm);

                JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
                string resultData = javaScriptSerializer.Serialize(obj);

                context.Response.ContentType = "text/html";

                context.Response.Write(resultData);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public bool IsReusable
        {
            get
            {
                return false;
            }
        }
    }
}