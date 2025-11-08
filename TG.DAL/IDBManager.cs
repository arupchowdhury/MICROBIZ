using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace TG.DAL
{
    public interface IDBManager
    {
        void Savecollection(params object[] prm);
        void Savecollection(string sql);
        void SavecollectionV_2(params object[] prm);
        List<T> Getdefaultcollection<T>(T classobject, string sqlquery);        
        List<T> Getdefaultcollection<T>(T classobject, string classmethod, string sqlquery);
        T Singlecollection<T>(T classobject, string sqlquery);
        T Singlecollection<T>(T classobject, string classmethod, string sqlquery);
        Int64 PrimaryKey(object TableName);
        List<SelectListItem> PopulatecomboBox(string sql, object value, object text, object initialtext);
        object Getdataset(string sql, ref DataSet ds);
        Int64 Viewdocnum(object doctype);
        List<SelectListItem> PopulatecomboBoxnoinitialtext(string sql, object value, object text);
        Int64 GenerateIntegerCode(String spName,Dictionary<String, object> dicParm);

        /*==========================Date added 10th August 2018===================*/
        List<T> Getdefaultcollection<T>(T classobject, string spname,Dictionary<String,object> dic);
        List<T> Getdefaultcollection<T>(T classobject, string classmethod, string spname, Dictionary<String, object> dic);
        T Singlecollection<T>(T classobject, string spname, Dictionary<String, object> dic);
        T Singlecollection<T>(T classobject, string classmethod, string spname, Dictionary<String, object> dic);
        /*===============================================*/
        /*========================Date added 11th sept 2018============*/
        Int32 KeyForReport(string TableName);
        DataTable GetReportData(String sqlString, IDbDataParameter[] objParam);
    }
}
