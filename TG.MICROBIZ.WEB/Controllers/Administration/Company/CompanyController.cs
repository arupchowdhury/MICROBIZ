using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TG.MANAGER.Administration.CompanySettings;
using TG.MODEL.Administration.Company;

namespace TG.MICROBIZ.WEB.Controllers.Administration.Company
{
    public class CompanyController : Controller
    {

        #region Object declaration
        private readonly ICompanySettingsManager _icompanySettingsManager;
        #endregion
        #region Constructor
        public CompanyController():this(new CompanySettingsManager())
        {

        }
        public CompanyController(ICompanySettingsManager companySettingsManager)
        {
            this._icompanySettingsManager = companySettingsManager;
        }
        #endregion
        public ActionResult CompanyInfo()
        {
            return View();
        }
        [HttpPost]
        public JsonResult XYCompanyInfoCV(CompanyInfoModel companyInfoModel)
        {
            try
            {
                if (companyInfoModel.CompanyId == null)
                    companyInfoModel.Added();
                else
                    companyInfoModel.Updated();

                List<CompanyInfoModel> companyList = new List<CompanyInfoModel> { companyInfoModel};
                _icompanySettingsManager.SaveCompanyInfo(companyList);
                return Json("success");
            }
            catch (Exception ex)
            {

                return Json(ex.Message);
            }
        }
    }
}