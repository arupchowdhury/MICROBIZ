using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TG.MODEL.Administration.Company;

namespace TG.MANAGER.Administration.CompanySettings
{
    public interface ICompanySettingsManager
    {
        void SaveCompanyInfo(List<CompanyInfoModel> companyInfoList);
        CompanyInfoModel GetCompany();
    }
}
