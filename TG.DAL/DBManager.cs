using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace TG.DAL
{
    public class DBManager:IDBManager
    {
        private readonly IDBconnection _idbcon;
        public DBManager():this(new Dbconnectionmanager())
        {
            //_idbcon = new Dbconnectionmanager();
        }

        public DBManager(IDBconnection idbcon)
        {
            _idbcon = idbcon;
        }

        #region Save method
        public void Savecollection(params object[] prm)
        {
            try
            {
                _idbcon.Begintransection();
                foreach (var p in prm)
                {
                    var objlist = ((IEnumerable)p).Cast<object>().ToList();
                    Querystring(objlist);
                }
                _idbcon.Committransection();
            }
            catch (Exception ex)
            {
                _idbcon.Transactionrollback();
                throw new Exception(ex.Message);
            }
        }        
        public void Savecollection(string sql)
        {
            try
            {
                _idbcon.Begintransection();
                _idbcon.Executenonquery(sql);
                _idbcon.Committransection();
            }
            catch (Exception)
            {
                _idbcon.Transactionrollback();
                throw;
            }
        }
        public void SavecollectionV_2(params object[] prm)
        {
            try
            {
                _idbcon.Begintransection();
                foreach (var p in prm)
                {
                    var objlist = ((IEnumerable)p).Cast<object>().ToList();
                    DicQueryString(objlist);
                }
                _idbcon.Committransection();
            }
            catch (Exception ex)
            {
                _idbcon.Transactionrollback();
                throw new Exception(ex.Message);
            }
        }
        #endregion

        #region Get list or object method
        public List<T> Getdefaultcollection<T>(T classobject, string sqlquery)
        {
            try
            {
                return Getdefaultcollection(classobject, "MapParameter", sqlquery);     
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        public List<T> Getdefaultcollection<T>(T classobject, string classmethod, string sqlquery)
        {
            try
            {
                _idbcon.Openconnection();
                IDataReader reader = null;
                reader = _idbcon.Executereader(sqlquery, reader);
                var Parameters = new object[] { reader };
                List<object> list = new List<object>();
                while (reader.Read())
                {
                    MethodInfo methodInfo = classobject.GetType().GetMethod(classmethod);
                    var obj = methodInfo.Invoke(classobject, Parameters);
                    list.Add(obj);
                }
                _idbcon.Closeconnection();
                return list.Cast<T>().ToList();
            }
            catch (Exception ex)
            {
                _idbcon.Closeconnection();
                throw new Exception(ex.Message);

            }     
        }
        public T Singlecollection<T>(T classobject, string sqlquery)
        {
            try
            {
                return Singlecollection(classobject, "MapParameter", sqlquery);
            }
            catch (Exception ex)
            {
                
                throw ex;
            }
        }
        public T Singlecollection<T>(T classobject, string classmethod, string sqlquery)
        {
            try
            {
                _idbcon.Openconnection();
                IDataReader reader = null;
                reader = _idbcon.Executereader(sqlquery, reader);
                var Parameters = new object[] { reader };
                object obj = null;
                if (reader != null)
                {
                    while (reader.Read())
                    {
                        MethodInfo methodInfo = classobject.GetType().GetMethod(classmethod);
                        obj = methodInfo.Invoke(classobject, Parameters);
                    }
                }
                _idbcon.Closeconnection();
                return (T)obj;
            }
            catch (Exception ex)
            {
                _idbcon.Closeconnection();
                throw new Exception(ex.Message);

            }
        }
        public List<T> Getdefaultcollection<T>(T classobject, string spname, Dictionary<string, object> dic)
        {
            return Getdefaultcollection(classobject, "MapParameter", spname, dic);
        }
        public List<T> Getdefaultcollection<T>(T classobject, string classmethod, string spname, Dictionary<string, object> dic)
        {
            try
            {
                _idbcon.Openconnection();
                IDataReader reader = null;
                reader = _idbcon.Executereader(spname, reader, dic);
                var Parameters = new object[] { reader };
                List<object> list = new List<object>();
                while (reader.Read())
                {
                    MethodInfo methodInfo = classobject.GetType().GetMethod(classmethod);
                    var obj = methodInfo.Invoke(classobject, Parameters);
                    list.Add(obj);
                }
                _idbcon.Closeconnection();
                return list.Cast<T>().ToList();
            }
            catch (Exception ex)
            {
                _idbcon.Closeconnection();
                throw new Exception(ex.Message);

            }
        }
        public T Singlecollection<T>(T classobject, string spname, Dictionary<string, object> dic)
        {
            return Singlecollection(classobject, "MapParameter", spname, dic);
        }
        public T Singlecollection<T>(T classobject, string classmethod, string spname, Dictionary<string, object> dic)
        {
            try
            {
                _idbcon.Openconnection();
                IDataReader reader = null;
                reader = _idbcon.Executereader(spname, reader, dic);
                var Parameters = new object[] { reader };
                object obj = null;
                if (reader != null)
                {
                    while (reader.Read())
                    {
                        MethodInfo methodInfo = classobject.GetType().GetMethod(classmethod);
                        obj = methodInfo.Invoke(classobject, Parameters);
                    }
                }
                _idbcon.Closeconnection();
                return (T)obj;
            }
            catch (Exception ex)
            {
                _idbcon.Closeconnection();
                throw new Exception(ex.Message);

            }
        }
        #endregion

        #region Code generation
        public long PrimaryKey(object TableName)
        {
            try
            {
                _idbcon.Openconnection();
               var _scalerval = _idbcon.Executescaler64("SystemID", "[dbo].[spGenerateSystemID]", TableName);
               _idbcon.Closeconnection();
               return _scalerval;
            }
            catch (Exception)
            {
                _idbcon.Closeconnection();
                throw;
            }
        }
        public long Viewdocnum(object doctype)
        {
            try
            {
                _idbcon.Openconnection();
                var docnum = _idbcon.Eexecutesclar64_Return("Sid", doctype, "spGeneratedocseries");
                _idbcon.Closeconnection();
                return docnum;
            }
            catch (Exception)
            {
                _idbcon.Closeconnection();
                throw;
            }
        }
        public long GenerateIntegerCode(string spName, Dictionary<String, object> dicParm)
        {
            try
            {
                _idbcon.Openconnection();
                var int64code = _idbcon.Executesclar64_Return(spName, dicParm);
                _idbcon.Closeconnection();
                return int64code;
            }
            catch (Exception ex)
            {
                _idbcon.Closeconnection();
                throw ex;
            }
        }
        #endregion

        #region Data Set
        public object Getdataset(string sql, ref System.Data.DataSet ds)
        {
            try
            {
                return _idbcon.Filldataset(sql, ref ds);
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        #endregion

        #region Populate combo box
        public List<System.Web.Mvc.SelectListItem> PopulatecomboBox(string sql, object value, object text, object initialtext)
        {
            try
            {
                _idbcon.Openconnection();
                IDataReader reader = null;
                reader = _idbcon.Executereader(sql, reader);
                var selectListItem = new List<SelectListItem> { new SelectListItem { Value = "0", Text = initialtext.ToString() } };
                while (reader.Read())
                {
                    selectListItem.Add(new SelectListItem()
                    {
                        Value = reader["" + value + ""].ToString(),
                        Text = reader["" + text + ""].ToString(),

                    });
                }
                _idbcon.Closeconnection();
                return selectListItem;
            }
            catch (Exception ex)
            {
                _idbcon.Closeconnection();
                throw new Exception(ex.Message);
            }
        }
        public List<SelectListItem> PopulatecomboBoxnoinitialtext(string sql, object value, object text)
        {
            try
            {
                _idbcon.Openconnection();
                IDataReader reader = null;
                reader = _idbcon.Executereader(sql, reader);
                var selectListItem = new List<SelectListItem>();
                while (reader.Read())
                {
                    selectListItem.Add(new SelectListItem()
                    {
                        Value = reader["" + value + ""].ToString(),
                        Text = reader["" + text + ""].ToString(),

                    });
                }
                _idbcon.Closeconnection();
                return selectListItem;
            }
            catch (Exception ex)
            {
                _idbcon.Closeconnection();
                throw new Exception(ex.Message);
            }
        }

        #endregion


        //Methon that are not implemented from interface//
        #region Independent Method First
        private void Querystring<T>(List<T> obj)
        {

            try
            {
                Type testType = typeof(BaseClass);
                testType.GetType();
                foreach (var i in obj)
                {
                    string query = "";
                    string sqlquery = "";
                    object prma = Parmarry(i);
                    var saname = testType.GetField("SpName").GetValue(i);
                    object[] prmarry = prma as object[];
                    foreach (object j in prmarry)
                    {

                        if (j != null)
                        {
                            if (
                                j.GetType() == typeof(Int32) ||
                                j.GetType() == typeof(Int64) ||
                                j.GetType() == typeof(Int16) ||
                                j.GetType() == typeof(bool) ||
                                j.GetType() == typeof(Nullable) ||
                                j.GetType() == typeof(decimal)
                                )
                            {
                                query += j + ",";
                            }
                            else
                            {
                                query += "'" + j + "',";
                            }
                        }
                        else
                        {
                            query += "null,";

                        }

                    }
                    query = query.TrimEnd(',');

                    sqlquery = saname + "  " + query;

                    _idbcon.Executenonquery(sqlquery);

                }
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }       
        private object Parmarry(object obj)
        {
            try
            {
                Type testType = typeof(BaseClass);
                MethodInfo methodInfo = testType.GetMethod("SetParameter");
                object[] Parameters = new object[] { };
                var prmarray = methodInfo.Invoke(obj, Parameters);
                return prmarray;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion

        #region Independent method
        private void DicQueryString<T>(List<T> obj)
        {

            try
            {
                Type testType = typeof(BaseClass);
                testType.GetType();
                foreach (var i in obj)
                {
                    object prma = ParmDic(i);
                    var saname = testType.GetField("SpName").GetValue(i);
                    Dictionary<String, object> prmarry = ((object[])prma)[0] as Dictionary<String, object>;
                    _idbcon.Executenonquery(saname.ToString(), prmarry);

                }
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }
        private object ParmDic(object obj)
        {
            try
            {
                Type testType = typeof(BaseClass);
                MethodInfo methodInfo = testType.GetMethod("SetParm");
                object[] Parameters = new object[] { };
                var prmarray = methodInfo.Invoke(obj, Parameters);
                return prmarray;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public IDataReader ExecuteReader(String sqlString, IDbDataParameter[] objParam)
        {
            try
            {
                string query = "";
                string sqlquery = "";
                if (objParam != null)
                {
                    for (int i = 0; i < objParam.Count(); i++)
                    {
                        query += "@" + objParam[i].ParameterName + "='" + objParam[i].Value + "',";
                    }
                    query = query.TrimEnd(',');
                    sqlquery = sqlString + " " + query;
                }
                else
                {
                    sqlquery = sqlString;
                }

                //_con.BeginTransection();
                IDataReader reader = null;
                reader = _idbcon.Executereader(sqlquery, reader);
                //_con.CommitTransection();

                return reader;
            }
            catch (Exception)
            {
                _idbcon.Closeconnection();
                throw;
            }
        }

        public int KeyForReport(string TableName)
        {
            try
            {
                _idbcon.Openconnection();
                var _scalerval = _idbcon.ReportPrimaryKey("Key", "spGenerateKeyForReport", TableName);
                _idbcon.Closeconnection();
                return _scalerval;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        #endregion
        #region pull data for report viewer
        public DataTable GetReportData(String sqlString, IDbDataParameter[] objParam)
        {
            var reportDataSet = new DataTable();
            //DBManager _conManager = new DBManager();
            _idbcon.Openconnection();
            using (var reader = ExecuteReader(sqlString, objParam))
            {
                while (!reader.IsClosed)
                {
                    reportDataSet = DataReaderToDataTable(reader);
                }
            }
            _idbcon.Closeconnection();
            return reportDataSet;
        }

        public static DataTable DataReaderToDataTable(IDataReader reader)
        {
            //var ds = new DataSet();
            DataTable table;
            do
            {
                int fieldCount = reader.FieldCount;
                table = new DataTable();
                for (int i = 0; i < fieldCount; i++)
                {
                    table.Columns.Add(reader.GetName(i), reader.GetFieldType(i));
                }
                table.BeginLoadData();
                var values = new Object[fieldCount];
                while (reader.Read())
                {
                    reader.GetValues(values);
                    table.LoadDataRow(values, true);
                }
                table.EndLoadData();

                //ds.Tables.Add(table);

            } while (reader.NextResult());
            reader.Close();
            return table;
        }


        #endregion





    }
}
