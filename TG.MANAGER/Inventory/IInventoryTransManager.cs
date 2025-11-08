using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TG.MODEL.Administration.Generalsettings;
using TG.MODEL.Inventory;

namespace TG.MANAGER.Inventory
{
    public interface IInventoryTransManager
    {
        void SaveStockIn(List<InventoryTransMasterModel> invmasterlist, List<InventoryTransDetailsModel> invdetailslist);
        List<InventoryTransMasterModel> GetStockInList(Int64 docType);
        List<InventoryTransMasterModel> GetStockInListByPostingDate(DateTime docDate);



        void SaveStockOut(List<InventoryTransMasterModel> invmasterlist, List<InventoryTransDetailsModel> invdetailslist);
        List<InventoryTransMasterModel> GetStockOutList(Int64 docType);
        List<InventoryTransMasterModel> GetStockOutListByPostingDate(DateTime docDate);



        object cboGetdocdetailslist(string docname, DateTime docdate);
        DocdetailsMODEL Getdocnextnum(Int64 seriesname);
        object cboNumSeriesBySeriesId(Int64 seriesId);
        PeriodMODEL GetperiodcodebyDocDate(DateTime docdate);

        List<ItemmasterMODEL> GetItemList();
        List<InventoryTransDetailsModel> GetInvTransDetailsList(Int64 docNum);
        List<InventoryTransMasterModel> GetInventoryTransMasterList(DateTime docDate, Int64 docNum, Int32 docType);
    }
}
