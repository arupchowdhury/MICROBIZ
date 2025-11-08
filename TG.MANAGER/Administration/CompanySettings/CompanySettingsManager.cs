using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TG.DAL;
using TG.MODEL.Administration.Company;

namespace TG.MANAGER.Administration.CompanySettings
{
    public class CompanySettingsManager : ICompanySettingsManager
    {
        #region Object declaration
        private readonly IDBManager _idBManager;
        private readonly CompanyInfoModel _companyInfoModel;
        #endregion
        #region Constructor
        public CompanySettingsManager():this(new DBManager(),new CompanyInfoModel())
        {

        }
        public CompanySettingsManager(
            IDBManager dBManager,
            CompanyInfoModel companyInfoModel
            )
        {
            this._idBManager = dBManager;
            this._companyInfoModel = companyInfoModel;
        }
        #endregion
        public CompanyInfoModel GetCompany()
        {
            try
            {
                return _idBManager.Singlecollection(_companyInfoModel, String.Format("SELECT TOP 1 * FROM Administration.CompanyInfo"));
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public void SaveCompanyInfo(List<CompanyInfoModel> companyInfoList)
        {
            try
            {
                foreach(CompanyInfoModel item in companyInfoList)
                {
                    if (item.CompanyId == null)
                        item.CompanyId = _idBManager.PrimaryKey("Company");
                }
                _idBManager.SavecollectionV_2(companyInfoList);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}
