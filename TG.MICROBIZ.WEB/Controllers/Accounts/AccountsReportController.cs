using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TG.MICROBIZ.WEB.Authentication;
using TG.MODEL.Report;

namespace TG.MICROBIZ.WEB.Controllers.Accounts
{
    public class AccountsReportController : Controller
    {
        // GET: AccountsReport
        [CustomActionFilter]
        public ActionResult ZXTrialBalanceXV()
        {
            return View();
        }
        [CustomActionFilter]
        public ActionResult ZXAccountLedgerXV()
        {
            return View();
        }
        #region Report
        [HttpPost]
        public JsonResult TrialBalance(string ParmName1, string ParmName2,string Parmval1, string Parmval2)
        {
            try
            {

                List<ReportChildModel> rptlist = new List<ReportChildModel> {
                    new ReportChildModel{ParmName=ParmName1,ParmVal=Parmval1},
                    new ReportChildModel{ParmName=ParmName2,ParmVal=Parmval2},                    
                };

                Session["ParameterList"] = rptlist;
                Session["pdf"] = true;
                return Json("success");
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        [HttpPost]
        public JsonResult AccountLedger(string ParmName1, string ParmName2, string Parmval1, string Parmval2)
        {
            try
            {

                List<ReportChildModel> rptlist = new List<ReportChildModel> {
                    new ReportChildModel{ParmName=ParmName1,ParmVal=Parmval1},
                    new ReportChildModel{ParmName=ParmName2,ParmVal=Parmval2},
                };

                Session["ParameterList"] = rptlist;
                Session["pdf"] = true;
                return Json("success");
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        #endregion
    }
}