using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TG.MODEL.Accounts;
using TG.MODEL.Administration.Generalsettings;
using TG.MODEL.BusinessPartner;

namespace TG.MANAGER.Accounts
{
    public interface IPaymentManager
    {
        void SaveAccountPayment(List<PaymentModel> paymentlist);        
        List<PaymentModel> GetPayment(Int64 type, string bpCode, DateTime docDate);
        object AccountBalance(string bpCode);
        List<BusinessPartnerModel> GetbpList(Int64 bpType);
        PaymentModel GetPayment(Int32 val);

        object cboBPType();

        object cboGetdocdetailslist(string docname, DateTime docdate);
        DocdetailsMODEL Getdocnextnum(Int64 seriesname);
        object cboNumSeriesBySeriesId(Int64 seriesId);
        PeriodMODEL GetperiodcodebyDocDate(DateTime docdate);
    }
}
