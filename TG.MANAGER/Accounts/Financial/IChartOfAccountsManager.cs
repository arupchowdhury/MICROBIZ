using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TG.MODEL.Administration.Accounts;

namespace TG.MANAGER.Accounts.Financial
{
    public interface IChartOfAccountsManager
    {
        void SaveChartOfAccounts(List<ChartOfAccountsModel> chartOfAccountsList);
        List<ChartOfAccountsModel> FindRootAccountList();
        List<ChartOfAccountsModel> FindChartOfAccountsByRootCode(Int64 rootaccountcode);
        ChartOfAccountsModel FindChartOfAccountsDetailsByAccountCode(Int64 accountCode);
        Int64 GenerateChartOfAccCode(Int64 accCode,Int32 lavel, String lavelname);
    }
}
