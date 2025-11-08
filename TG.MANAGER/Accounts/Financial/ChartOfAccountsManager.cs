using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TG.DAL;
using TG.MODEL.Administration.Accounts;

namespace TG.MANAGER.Accounts.Financial
{
    public class ChartOfAccountsManager : IChartOfAccountsManager
    {
        #region Object declaration
        private readonly IDBManager _idbManager;
        private readonly ChartOfAccountsModel _chartOfAccountsModel;
        #endregion
        #region Constructor
        public ChartOfAccountsManager():this(new DBManager())
        {

        }
        public ChartOfAccountsManager(IDBManager idbManager)
        {
            this._idbManager = idbManager;
            this._chartOfAccountsModel = new ChartOfAccountsModel();
        }
        #endregion
        public ChartOfAccountsModel FindChartOfAccountsDetailsByAccountCode(long accountCode)
        {
            try
            {
                return _idbManager.Singlecollection(_chartOfAccountsModel, String.Format("[Financial].[spGetchartofaccountdetailsbyaccountcode] {0}", accountCode));
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public List<ChartOfAccountsModel> FindChartOfAccountsByRootCode(long rootaccountcode)
        {
            try
            {
                return _idbManager.Getdefaultcollection(_chartOfAccountsModel, String.Format("[Financial].[spGetChartofaccountsbyroodCode] {0}",rootaccountcode));
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public List<ChartOfAccountsModel> FindRootAccountList()
        {
            try
            {
                return _idbManager.Getdefaultcollection(_chartOfAccountsModel, String.Format("[Financial].[spGetrootaccountlist]"));
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public void SaveChartOfAccounts(List<ChartOfAccountsModel> chartOfAccountsList)
        {
            try
            {
                _idbManager.SavecollectionV_2(chartOfAccountsList);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        #region Chart of accout code
        public long GenerateChartOfAccCode(long accCode, int lavel, string lavelname)
        {
            try
            {
                var dicParm = new Dictionary<String, object> { { "AccCode", accCode},{ "Lavel",lavel },{ "LavelName",lavelname } };
                return _idbManager.GenerateIntegerCode("[Financial].[spGenerateAccountCode]",dicParm);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        #endregion
    }
}
