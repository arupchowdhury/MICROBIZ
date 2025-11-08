using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TG.MODEL.Accounts;
using TG.MODEL.Administration.Generalsettings;
using TG.MODEL.BusinessPartner;
using TG.MODEL.Inventory;

namespace TG.MANAGER.Global
{
    public interface IDefaultFun
    {
        object cboGetdocdetailslist(string docname, DateTime docdate);
        DocdetailsMODEL Getdocnextnum(Int64 seriesname);
        object cboNumSeriesBySeriesId(Int64 seriesId);
        PeriodMODEL GetperiodcodebyDocDate(DateTime docdate);

        object cboBPType();
        List<BusinessPartnerModel> GetbpList(Int64 bpType);
        List<ItemmasterMODEL> GetItemList();
        object cboPaymentMethod();
        object cboDocStatus();

        
    }
}
