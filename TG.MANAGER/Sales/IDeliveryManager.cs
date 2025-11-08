using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TG.MODEL.SalesAR;

namespace TG.MANAGER.Sales
{
    public interface IDeliveryManager
    {
        void SaveDelivery(List<DeliveryMasterModel> delmasterlst, List<DeliveryDetailsModel> deldetailslst);
        List<DeliveryMasterModel> GetDelMasterlst(string custId);
        List<DeliveryDetailsModel> GetDelDetailslst(Int64 docNum, string custId);
        void UpdateSalesOrder(List<DeliveryDetailsModel> deldetailslst);
        List<SalesMasterModel> GetSalesMasterlist(string custId);
        List<DeliveryDetailsModel> GetSalesDetails(Int64 sdocNum,string cusId);
        List<SalesDetailsModel> GetSalesDetailsImp(string sdocNum, string cusId);
    }
}
