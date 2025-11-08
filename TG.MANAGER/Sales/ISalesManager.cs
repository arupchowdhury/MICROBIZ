using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TG.MODEL.SalesAR;

namespace TG.MANAGER.Sales
{
    public interface ISalesManager
    {
        void SaveSalesOrder(List<SalesMasterModel> salesMlist, List<SalesDetailsModel> salesDlist);
        List<SalesMasterModel> GetSalesList(string bpCode,DateTime docDate);
        List<SalesDetailsModel> SalesDetails(Int64 docNum);

    }
}
