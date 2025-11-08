using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.Odbc;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TG.DAL
{
    class Dbconnectionmanager : IDBconnection
    {
        Connectionpropertiesinfo _connectionproperties = new Connectionpropertiesinfo();
        DbProviderFactory dbFactory;
        //
        public void Openconnection()
        {
            try
            {
                dbFactory = DbProviderFactories.GetFactory(_connectionproperties.Getconnectionnamenew());
                _connectionproperties.Dbconnection = dbFactory.CreateConnection();
                _connectionproperties.Dbconnection.ConnectionString = _connectionproperties.Getconnectionstring();
                _connectionproperties.Dbconnection.Open();
                //if (_connectionproperties.Getconnectionname() == "SQL")
                //{
                //    _connectionproperties.Dbconnection = new SqlConnection(_connectionproperties.Getconnectionstring());
                //}
                //else if(_connectionproperties.Getconnectionname()== "ORACAL")
                //    _connectionproperties.Dbconnection = new OdbcConnection(_connectionproperties.Getconnectionstring());

                //if (_connectionproperties.Dbconnection.State == ConnectionState.Closed)
                //    _connectionproperties.Dbconnection.Open();
            }
            catch (Exception)
            {
                throw;
            }
        }

        //
        public void Closeconnection()
        {
            try
            {
                if (_connectionproperties.Dbconnection.State == ConnectionState.Open)
                    _connectionproperties.Dbconnection.Close();
            }
            catch (Exception)
            {

                throw;
            }
        }

        //
        public void Begintransection()
        {
            try
            {
                Openconnection();
                _connectionproperties.Transaction = _connectionproperties.Dbconnection.BeginTransaction(IsolationLevel.ReadCommitted);
            }
            catch (Exception)
            {

                throw;
            }
        }

        //
        public void Committransection()
        {
            try
            {
                _connectionproperties.Transaction.Commit();
                Closeconnection();
            }
            catch (Exception)
            {

                throw;
            }
        }

        //
        public void Transactionrollback()
        {
            try
            {
                _connectionproperties.Transaction.Rollback();
                Closeconnection();
            }
            catch (Exception)
            {

                throw;
            }
        }

        //
        public void Executenonquery(string sql)
        {
            IDbCommand command = _connectionproperties.Dbconnection.CreateCommand();
            command.Connection = _connectionproperties.Dbconnection;
            command.Transaction = _connectionproperties.Transaction;
            try
            {
                command.CommandText = sql;
                command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        //
        public System.Data.IDataReader Executereader(string sql, System.Data.IDataReader reader)
        {
            try
            {
                IDbCommand command = _connectionproperties.Dbconnection.CreateCommand();
                command.CommandText = sql;
                reader = command.ExecuteReader();
                return reader;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        //
        public object Filldataset(string sql, ref System.Data.DataSet ds)
        {
            try
            {
                //Connectionpropertiesinfo _connectionproperties = new Connectionpropertiesinfo();
                Begintransection();

                if (_connectionproperties.Getconnectionname() == "SQL")
                {
                    _connectionproperties.Dataadapter = new SqlDataAdapter(sql, _connectionproperties.Getconnectionstring());
                }

                if (_connectionproperties.Getconnectionname() == "ORACAL")
                {
                    _connectionproperties.Dataadapter = new OdbcDataAdapter(sql, _connectionproperties.Getconnectionstring());
                }
                //dbFactory = DbProviderFactories.GetFactory(_connectionproperties.Getconnectionnamenew());
                //_connectionproperties.Dbataadapter = dbFactory.CreateDataAdapter();
                //_connectionproperties.Dbcommand = dbFactory.CreateConnection().CreateCommand();                
                //_connectionproperties.Dbcommand.CommandType = CommandType.Text;
                //_connectionproperties.Dbcommand.CommandText = sql;
                //_connectionproperties.Dbataadapter.SelectCommand = _connectionproperties.Dbcommand;


                // _connectionproperties.Dbataadapter.Fill(ds);
                _connectionproperties.Dataadapter.Fill(ds);
                Committransection();
                return ds;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        //
        public Int64 Executescaler64(object output, string spname, object prm)
        {
            try
            {
                IDbCommand idbcommand = _connectionproperties.Dbconnection.CreateCommand();

                idbcommand.CommandType = CommandType.StoredProcedure;
                idbcommand.CommandText = spname;

                var parameter = Returnparm(idbcommand, "@TableName", prm);
                var parameterout = Returnparmout(idbcommand, output, "", DbType.Int64, 50);

                idbcommand.Parameters.Add(parameter);
                idbcommand.Parameters.Add(parameterout);

                _connectionproperties.Reader = idbcommand.ExecuteReader();

                Int64 outputValue = Convert.ToInt64(parameterout.Value);

                return outputValue;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public Int32 ReportPrimaryKey(object output, string spname, object prm)
        {
            return ExecuteScalerInt32(output, spname, prm);
        }

        private Int32 ExecuteScalerInt32(object output, string spname, object prm)
        {
            try
            {
                IDbCommand idbcommand = _connectionproperties.Dbconnection.CreateCommand();

                idbcommand.CommandType = CommandType.StoredProcedure;
                idbcommand.CommandText = spname;

                var parameter = Returnparm(idbcommand, "@TableName", prm);
                var parameterout = Returnparmout(idbcommand, output, "", DbType.Int64, 50);

                idbcommand.Parameters.Add(parameter);
                idbcommand.Parameters.Add(parameterout);

                _connectionproperties.Reader = idbcommand.ExecuteReader();

                Int32 outputValue = Convert.ToInt32(parameterout.Value);

                //IDataReader reader;
                //ConnectionStringSettingsCollection connections = ConfigurationManager.ConnectionStrings;
                //Openconnection();
                //SqlCommand command = connection.CreateCommand();
                //command.CommandType = CommandType.StoredProcedure;
                //command.CommandText = spname;
                //command.Parameters.AddWithValue("@TableName", prm.ToString());
                //command.Parameters.Add("@" + output + "", SqlDbType.BigInt);
                //command.Parameters["@" + output + ""].Direction = ParameterDirection.Output;

                //reader = command.ExecuteReader();
                //Int32 outputValue = Convert.ToInt32(command.Parameters["@" + output + ""].Value);
                ////CloseConnection();
                //return outputValue;




                return outputValue;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            //finally
            //{
            //    if (connection.State == ConnectionState.Open)
            //        CloseConnection();
            //}
        }




        public Int64 Eexecutesclar64_Return(object prmname, object prmval, string spname)
        {
            try
            {
                IDbCommand idbcommand = _connectionproperties.Dbconnection.CreateCommand();
                idbcommand.CommandText = spname;
                idbcommand.CommandType = System.Data.CommandType.StoredProcedure;

                IDbDataParameter objectprm = idbcommand.CreateParameter();

                objectprm.ParameterName = "@" + prmname;
                objectprm.Value = prmval;

                IDbDataParameter returnprm = idbcommand.CreateParameter();
                returnprm.Direction = ParameterDirection.ReturnValue;

                idbcommand.Parameters.Add(objectprm);
                idbcommand.Parameters.Add(returnprm);

                idbcommand.ExecuteNonQuery();

                return Convert.ToInt64(returnprm.Value);


            }
            catch (Exception)
            {

                throw;
            }
        }

        // Private method
        System.Data.IDataParameter Returnparm(IDbCommand idbcommand, string prmname, object parmval)
        {
            try
            {
                var parameter = idbcommand.CreateParameter();
                parameter.ParameterName = prmname;
                parameter.Value = parmval;
                return parameter;
            }
            catch (Exception)
            {

                throw;
            }
        }

        //
        System.Data.IDataParameter Returnparmout(IDbCommand idbcommand, object prmname, object parmval, DbType dbtype, Int32 size)
        {
            try
            {
                var parameter = idbcommand.CreateParameter();
                parameter.ParameterName = "@" + prmname + "";
                parameter.DbType = dbtype;
                parameter.Direction = ParameterDirection.Output;
                parameter.Size = 50;
                return parameter;
            }
            catch (Exception)
            {

                throw;
            }
        }

        public void Executenonquery(string spname, Dictionary<string, object> dic)
        {
            try
            {
                IDbCommand command = _connectionproperties.Dbconnection.CreateCommand();
                command.Connection = _connectionproperties.Dbconnection;
                command.Transaction = _connectionproperties.Transaction;
                command.CommandText = spname;
                command.CommandType = CommandType.StoredProcedure;

                string[] keys = new string[dic.Keys.Count];
                dic.Keys.CopyTo(keys, 0);

                for (int i = 0; i < keys.Count(); i++)
                {
                    IDbDataParameter parameter = command.CreateParameter();
                    parameter.ParameterName = "@" + keys[i];
                    parameter.Value = dic[keys[i]] ?? DBNull.Value;
                    command.Parameters.Add(parameter);

                }
                command.ExecuteNonQuery();

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        /*=========================20180728 2:00 AM================= */
        public long Executesclar64_Return(string spName,Dictionary<String,object>dicParm)
        {
            try
            {
                IDbCommand idbcommand = _connectionproperties.Dbconnection.CreateCommand();
                idbcommand.CommandText = spName;
                idbcommand.CommandType = System.Data.CommandType.StoredProcedure; 


                string[] keys = new string[dicParm.Keys.Count];
                dicParm.Keys.CopyTo(keys, 0);

                for (int i = 0; i < keys.Count(); i++)
                {
                    IDbDataParameter parameter = idbcommand.CreateParameter();
                    parameter.ParameterName = "@" + keys[i];
                    parameter.Value = dicParm[keys[i]] ?? DBNull.Value;
                    idbcommand.Parameters.Add(parameter);

                }


                IDbDataParameter returnprm = idbcommand.CreateParameter();
                returnprm.Direction = ParameterDirection.ReturnValue;

                
                idbcommand.Parameters.Add(returnprm);

                idbcommand.ExecuteNonQuery();

                return Convert.ToInt64(returnprm.Value);


            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public IDataReader Executereader(string spname, IDataReader reader, Dictionary<string, object> dic)
        {
            try
            {
                IDbCommand command = _connectionproperties.Dbconnection.CreateCommand();
                command.Connection = _connectionproperties.Dbconnection;
                command.Transaction = _connectionproperties.Transaction;
                command.CommandText = spname;
                command.CommandType = CommandType.StoredProcedure;

                string[] keys = new string[dic.Keys.Count];
                dic.Keys.CopyTo(keys, 0);

                for (int i = 0; i < keys.Count(); i++)
                {
                    IDbDataParameter parameter = command.CreateParameter();
                    parameter.ParameterName = "@" + keys[i];
                    parameter.Value = dic[keys[i]] ?? DBNull.Value;
                    command.Parameters.Add(parameter);

                }
                reader = command.ExecuteReader();
                return reader;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        /*==========================End==============================*/
    }
}
