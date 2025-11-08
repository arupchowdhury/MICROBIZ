using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TG.DAL
{
    public interface IDBconnection
    {
        void Openconnection();
        void Closeconnection();
        void Begintransection();
        void Committransection();
        void Transactionrollback();
        void Executenonquery(string sql);
        IDataReader Executereader(string sql, IDataReader reader);
        object Filldataset(string sql, ref DataSet ds);
        Int64 Executescaler64(object output, string spname, object prm);
        Int64 Eexecutesclar64_Return(object prmname, object prmval, string spname);
        Int64 Executesclar64_Return(String spName, Dictionary<String, object> dicParm);
        Int32 ReportPrimaryKey(object output, string spname, object prm);
        void Executenonquery(string spname, Dictionary<String, object> dic);
        IDataReader Executereader(string spname, IDataReader reader,Dictionary<String, object> dic);

    }
}
