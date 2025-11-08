using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TG.DAL;
using TG.MODEL.Administration.Generalsettings;

namespace TG.MANAGER.Common
{
    public class CommonMethodManager : ICommonMethodManager
    {
        #region object Declaration
        private readonly IDBManager _idBManager;
        private readonly IHtmlFinderTable _ihtmlFinderTable;
        private readonly PeriodMODEL _periodMODEL;
        #endregion
        #region Constructor
        public CommonMethodManager():this(new DBManager(),new HtmlFinderTable())
        {

        }
        public CommonMethodManager(IDBManager dBManager,IHtmlFinderTable htmlFinderTable)
        {
            this._idBManager = dBManager;
            this._ihtmlFinderTable = htmlFinderTable;
            this._periodMODEL = new PeriodMODEL();
        }

        public PeriodMODEL FindPeriodObj(String postingDate)
        {
            try
            {
                DateTime date = Convert.ToDateTime(postingDate);
                return _idBManager.Singlecollection(_periodMODEL, String.Format("[Administration].[spFindPeriodByPostingDate] '{0}'",date.ToString(Static._dateformatedefault)));
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        
        #endregion
        public string HtmlTable()
        {
            try
            {
                return _ihtmlFinderTable.HtmlTable(String.Format("SELECT AccountName,AccountCode,1 AccType FROM Financial.CHARTOFACCOUNTS WHERE ActiveAcc=1"));
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public string HtmlTableBP()
        {
            try
            {
                return _ihtmlFinderTable.HtmlTable(String.Format("SELECT CustomerName AccountName ,CustomerId AccountCode,2 AccType FROM BusinessPartner.BusinessPartnerMasterData"));
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}
