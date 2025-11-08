using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TG.DAL;

namespace TG.MANAGER.Common
{
    public class HtmlFinderTable : IHtmlFinderTable
    {
        #region Object Declaration
        private readonly IDBManager _idBManager;
        #endregion
        #region Constructor
        public HtmlFinderTable():this(new DBManager())
        {

        }
        public HtmlFinderTable(IDBManager dBManager)
        {
            this._idBManager = dBManager;
        }
        #endregion
        public string HtmlTable(string sqlQuery)
        {
            try
            {
                DataSet ds = new DataSet();
                _idBManager.Getdataset(sqlQuery, ref ds);
                string table = "<table class='table' id='tableDataA' style='border: 1px #DDD solid;'>";
                string thead = "<thead>";
                string tbody = "<tboby>";

                string trH = "";
                string tdH = "";
                string tr = "";
                string td = "";

                trH += "<tr>";
                for (int i = 0; i < ds.Tables[0].Columns.Count; i++)
                {
                    tdH += "<th>" + ds.Tables[0].Columns[i].ColumnName + "</th>";
                }
                trH += tdH;
                trH += "</tr>";
                thead += trH;
                thead += "</thead>";

                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    tr += "<tr>";
                    td = "";
                    for (int j = 0; j < ds.Tables[0].Columns.Count; j++)
                    {
                        if(ds.Tables[0].Rows[i][j].GetType().Name=="Int64" || 
                            ds.Tables[0].Rows[i][j].GetType().Name=="Int32"|| 
                            ds.Tables[0].Rows[i][j].GetType().Name=="Decimal"|| 
                            ds.Tables[0].Rows[i][j].GetType().Name=="decimal"|| 
                            ds.Tables[0].Rows[i][j].GetType().Name=="bit")
                        {
                            td += "<td class='td' style='text-align:right;padding-right:5px'>";
                            td += ds.Tables[0].Rows[i][j].ToString();
                            td += "</td>";
                        }
                        else
                        {
                            td += "<td class='td' style='text-align:left;padding-left:5px'>";
                            td += ds.Tables[0].Rows[i][j].ToString();
                            td += "</td>";
                        }
                       

                    }
                    tr += td;
                    tr += "</tr>";

                }
                tbody += tr;
                tbody += "</tbody>";

                table += thead;
                table += tbody;
                table += "</table>";
                return table;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}
