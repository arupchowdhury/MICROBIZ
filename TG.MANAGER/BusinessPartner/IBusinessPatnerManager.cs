using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TG.MODEL.Administration.BusinessPartner;
using TG.MODEL.BusinessPartner;

namespace TG.MANAGER.BusinessPartner
{
    public interface IBusinessPatnerManager
    {
        void SaveBusinessPartner(List<BusinessPartnerModel> bplist);
        List<BusinessPartnerModel> BusinessPartnerList(Int64? itemType);
        BusinessPartnerModel GetBPData(Int64 Sid);
        object cboCustomerType();
        CustomerTypeModel GetCodePrefix(String typeId);
    }
}
