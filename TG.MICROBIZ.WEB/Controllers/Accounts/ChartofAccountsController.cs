using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TG.MANAGER.Accounts.Financial;
using TG.MICROBIZ.WEB.Authentication;
using TG.MICROBIZ.WEB.Common;
using TG.MODEL.Administration.Accounts;

namespace TG.MICROBIZ.WEB.Controllers.Accounts
{
    public class ChartOfAccountsController : Controller
    {
        #region Object declaration
        private readonly IChartOfAccountsManager _ichartOfAccountsManager;
        private readonly HtmlBuilder htmlBuilder;
        #endregion
        #region Constructor
        public ChartOfAccountsController():this(new ChartOfAccountsManager())
        {
            
        }
        public ChartOfAccountsController(IChartOfAccountsManager chartOfAccountsManager)
        {
            this._ichartOfAccountsManager = chartOfAccountsManager;
            this.htmlBuilder = new HtmlBuilder();
        }
        #endregion
        [CustomActionFilter]
        public ActionResult XYChartOfAccountsYX()
        {
            return View();
        }
        [HttpPost]
        public JsonResult XYChartOfAccountsYX(ChartOfAccountsModel chartOfAccountsModel)
        {
            try
            {
                chartOfAccountsModel.Added();
                chartOfAccountsModel.Addedby = Convert.ToInt64(Session["SystemId"]);
                chartOfAccountsModel.AddedDate = DateTime.Now;
                chartOfAccountsModel.UpdatedBy = Convert.ToInt64(Session["SystemId"]);
                chartOfAccountsModel.UpdatedDate = DateTime.Now;
                if (ModelState.IsValid)
                {
                    _ichartOfAccountsManager.SaveChartOfAccounts(new List<ChartOfAccountsModel> { chartOfAccountsModel });
                    return Json("success");
                }
                else
                {
                    return Json("error");
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        #region Get data
        public JsonResult FindRootAccountListHtml()
        {
            try
            {
                List<ChartOfAccountsModel> chartOfAccountsList = _ichartOfAccountsManager.FindRootAccountList();
                return Json(htmlBuilder.Rootaccounthtml(chartOfAccountsList), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public JsonResult FindChartOfAccountsListHtmlByRootAcc(Int64 rootAccCode)
        {
            try
            {
                List<ChartOfAccountsModel> chartOfAccountsList = _ichartOfAccountsManager.FindChartOfAccountsByRootCode(rootAccCode);
                return Json(htmlBuilder.ChartOfAccountsListhtml(chartOfAccountsList), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public JsonResult FindRootAccList()
        {
            try
            {
                return Json(_ichartOfAccountsManager.FindRootAccountList(), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public JsonResult FindChartOfAccountDetailsByAccCode(Int64 accCode)
        {
            try
            {
                return Json(_ichartOfAccountsManager.FindChartOfAccountsDetailsByAccountCode(accCode), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public JsonResult GenerateAccCode(Int64 accCode,Int32 lavel, String lavelName)
        {
            try
            {
                return Json(_ichartOfAccountsManager.GenerateChartOfAccCode(accCode, lavel, lavelName), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        #endregion
    }
}