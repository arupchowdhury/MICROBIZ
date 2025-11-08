using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BGW.PF.WEB.Common
{
    public class Commonfun
    {
        public static object checknull(object data)
        {
            try
            {
                if (data == null)
                    return string.Empty;
                else
                    return data;
            }
            catch (Exception)
            {
                
                throw;
            }
        }

        public static List<T> checknulllist<T>(List<T> datalist)
        {
            try
            {
                if (datalist.Count == 0)
                    return null;
                else
                    return datalist;
            }
            catch (Exception)
            {
                
                throw;
            }
        }
    }
}