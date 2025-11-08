using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TG.MODEL.Administration.Generalsettings;
using TG.MODEL.Inventory;

namespace TG.MANAGER.Inventory
{
    public interface IWHJournalManager
    {
        void SaveStockIn(List<WHJournalMasterModel> whjMaster, List<WHJournalDetailsModel> whjDetails);
        List<WHJournalMasterModel> GetStockInList(Int64 docType);
        List<WHJournalMasterModel> GetStockInListByPostingDate(DateTime docDate);
        


        void SaveStockOut(List<WHJournalMasterModel> whjMaster, List<WHJournalDetailsModel> whjDetails);
        List<WHJournalMasterModel> GetStockOutList(Int64 docType);
        List<WHJournalMasterModel> GetStockOutListByPostingDate(DateTime docDate);



        object cboGetdocdetailslist(string docname, DateTime docdate);
        DocdetailsMODEL Getdocnextnum(Int64 seriesname);
        object cboNumSeriesBySeriesId(Int64 seriesId);
        PeriodMODEL GetperiodcodebyDocDate(DateTime docdate);

        List<ItemmasterMODEL> GetItemList();
        List<WHJournalDetailsModel> GetWHJournalDetailsList(Int64 docNum);

    }
}
