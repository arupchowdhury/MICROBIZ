using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TG.MANAGER.Report;
using TG.MICROBIZ.WEB.Authentication;
using TG.MODEL.Report;

namespace TG.MICROBIZ.WEB.Controllers.Report
{
    public class ReportController : Controller
    {
        #region object initialization
        ReportManager _reportManager = new ReportManager();
        #endregion  

        #region Report Creation
        [CustomActionFilter]
        public ActionResult CreateReport()
        {
            ViewBag.Module = _reportManager.VCboReportModule();
            ViewBag.ParentID = _reportManager.VCboReportMenu(0);
            return View();
        }

        public JsonResult SaveReport(ReportMenuModel rptModel, List<ReportChildModel> rptChildList)
        {
            try
            {
                if (rptChildList == null)
                    return Json("error");
                if (rptModel.ReportID == null)
                    rptModel.Added();
                else
                    rptModel.Updated();

                foreach (ReportChildModel rptChild in rptChildList)
                {
                    if (rptChild.ParmID == null)
                        rptChild.Added();
                    else
                        rptChild.Updated();
                }

                List<ReportMenuModel> rptMenuList = new List<ReportMenuModel>();
                rptMenuList.Add(rptModel);
                if (ModelState.IsValid)
                {
                    _reportManager.SaveReport(rptMenuList, rptChildList);
                    return Json("success");
                }
                else
                    return Json("error");
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
            }
        }
        #endregion

        #region Get Report Information
        public JsonResult GetParentByModueID(Int32 ModuleID)
        {
            try
            {
                return Json(_reportManager.VCboReportMenu(ModuleID), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public JsonResult GetReportMenuByReportID(Int32 ReportID)
        {
            try
            {
                return Json(_reportManager.ReportMenuByReportID(ReportID), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public JsonResult GetReportParamByReportID(Int32 ReportID)
        {
            try
            {
                return Json(_reportManager.ReportParamByReportID(ReportID), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion

        #region Report Menu
        public JsonResult GetReportMenu()
        {
            return Json(ReportMenu1());
        }

        public string ReportMenu1()
        {
            string htmLM = "";
            List<ReportModuleModel> reportModuleList = _reportManager.ReportModuleList();
            List<ReportMenuModel> reportMenuList = _reportManager.ReportMenuList();

            htmLM += "<ul>";

            foreach (ReportModuleModel model in reportModuleList)
            {
                htmLM += "<li class='isFolder'>";
                htmLM += model.DisplayName;
                htmLM += "<ul>";
                foreach (ReportMenuModel drMen in reportMenuList.FindAll(e => e.ModuleID == model.ModuleID).ToList())
                {
                    if (drMen.ReportID == drMen.ParentID)
                    {
                        if (drMen.ReportPath != null)
                        {

                            htmLM += "<li value=" + drMen.ReportID + ">";
                            htmLM += "<a href='#/" + drMen.ReportID + "' name='" + drMen.ReportID + "' class='linkk'>" +
                                                drMen.DisplayName +
                                        "</a>";
                            // htmLM += drMen.DisplayName;                           
                        }
                        else
                        {
                            htmLM += "<li data-uiicon='ui-icon-scissors'>";
                            //htmLM += drMen.DisplayName;  
                            htmLM += "<a href='#/" + drMen.ReportID + "' name='" + drMen.ReportID + "' class='linkk'>" +
                                                drMen.DisplayName +
                                        "</a>";
                            htmLM += "<ul>";

                            foreach (ReportMenuModel drSub in reportMenuList.FindAll(e => e.ParentID == drMen.ParentID).ToList())
                            {
                                if (drSub.ReportID != drSub.ParentID)
                                {
                                    htmLM +=
                                    "<li>" +
                                        "<a class='linkk' href='#/" + drSub.ReportID + "' name='" + drSub.ReportID + "' >" +
                                                drSub.DisplayName +
                                        "</a>" +
                                    "</li>";
                                }
                            }
                            htmLM += "</ul>";
                        }
                    }
                }
                htmLM += "</li>";
                htmLM += "</ul>";

            }
            htmLM += "</ul>";

            return htmLM;
        }
        public string ReportMenu()
        {
            string htmLM = "";
            string hrf = "";
            List<ReportModuleModel> reportModuleList = _reportManager.ReportModuleList();
            List<ReportMenuModel> reportMenuList = _reportManager.ReportMenuList();

            htmLM += "<ul class='nav nav-list' style='top: 0px;'>";
            htmLM += "<li class='active'>" +
                    "<a href='#'>" +
                        "<i class='menu-icon fa fa-print'></i>" +
                        "<span class='menu-text'> Report Menu </span>" +
                    "</a>" +

                    "<b class='arrow'></b>" +
                "</li>";
            foreach (ReportModuleModel model in reportModuleList)
            {
                htmLM += "<li class=''>" +
                    "<a href='#' class='dropdown-toggle'>" +
                        "<i class='menu-icon fa fa-angle-down'></i>" +
                        "<span class='menu-text'>";
                htmLM += model.DisplayName;
                htmLM += "</span>" +
                        "<b class='arrow fa fa-angle-down'></b>" +
                    "</a>" +
                    "<b class='arrow'></b>";
                htmLM += "<ul class='submenu'>";
                foreach (ReportMenuModel drMen in reportMenuList.FindAll(e => e.ModuleID == model.ModuleID).ToList())
                {
                    if (drMen.ReportID == drMen.ParentID)
                    {
                        if (drMen.ReportPath != null)
                        {
                            hrf = "<a href='#' class='dropdown-toggle'>";
                            htmLM += "<li class=''>" +
                            hrf +
                                "<i class='menu-icon fa fa-caret-right'></i>";
                            htmLM += drMen.DisplayName;
                            htmLM += "</span>" +
                            "<b class='arrow fa fa-angle-down'></b>" +
                        "</a>" +
                        "<b class='arrow'></b>";
                        }
                        else
                        {
                            hrf = "<a href='#' class='dropdown-toggle'>";

                            htmLM += "<li class=''>" +
                                hrf +
                                    "<i class='menu-icon fa fa-caret-right'></i>";
                            htmLM += drMen.DisplayName;
                            htmLM += "</span>" +
                            "<b class='arrow fa fa-angle-down'></b>" +
                        "</a>" +
                        "<b class='arrow'></b>";
                            htmLM += "<ul class='submenu'>";

                            foreach (ReportMenuModel drSub in reportMenuList.FindAll(e => e.ParentID == drMen.ParentID).ToList())
                            {
                                if (drSub.ReportID != drSub.ParentID)
                                {
                                    htmLM +=
                                    "<li class=''>" +
                                        "<a href='/" + drSub.ReportID + "'>" +
                                            "<i class='menu-icon fa fa-leaf green'></i>" +
                                            drSub.DisplayName +
                                        "</a>" +

                                        "<b class='arrow'></b>" +
                                    "</li>";
                                }
                            }
                            htmLM += "</ul>";
                        }
                    }
                }
                htmLM += "</li>";
                htmLM += "</ul>";

            }
            htmLM += "</ul>";

            return htmLM;
        }
        #endregion

        #region View Report
        [CustomActionFilter]
        public ActionResult ViewReport()
        {
            return View();
        }
        [HttpPost]
        public JsonResult ViewReport(List<ReportChildModel> rptchildlist)
        {
            try
            {
                Session["ParameterList"] = rptchildlist;
                Session["pdf"] = false;
                return Json("success");
            }
            catch (Exception)
            {

                throw;
            }

        }


        [HttpPost]
        public JsonResult ViewReportPdf(List<ReportChildModel> rptchildlist)
        {
            try
            {
                Session["ParameterList"] = rptchildlist;
                Session["pdf"] = true;
                return Json("success");
            }
            catch (Exception)
            {

                throw;
            }

        }
        #endregion
        public string GetTableHTML(string sql)
        {
            var str = _reportManager.HtmlTable(sql);
            return JsonConvert.SerializeObject(str);
        }
    }
}