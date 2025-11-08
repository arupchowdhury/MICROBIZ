using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TG.MANAGER.Administration.Security;
using TG.MICROBIZ.WEB.Authentication;

namespace TG.MICROBIZ.WEB.Controllers.Administration.Security
{
    public class AdminpanelController : Controller
    {
        private readonly IAdminpanelMANAGER _iadminpanelmanager;
        public AdminpanelController()
        {
            _iadminpanelmanager = new AdminpanelMANAGER();
        }
        // GET: Adminpanel       
        public ActionResult Dashboard()
        {
            return View();
        }

        public JsonResult Populateleftmenu()
        {
            try
            {
                return Json(Leftmenu());
            }
            catch (Exception)
            {

                throw;
            }
        }

        private string Leftmenu()
        {
            var appSettings = "";
            //appSettings = ConfigurationManager.AppSettings.GetValues(ConfigurationManager.AppSettings.AllKeys[6])[0]+"/";
            string htmLM = "";
            string hrf = "";

            htmLM += "<ul class='nav nav-list' style='top: 0px;'>";
            htmLM += "<li class='active'>" +
                    "<a href='#'>" +
                        "<i class='menu-icon fa fa-tachometer'></i>" +
                        "<span class='menu-text'> Menu </span>" +
                    "</a>" +

                    "<b class='arrow'></b>" +
                "</li>";

            foreach(var module in _iadminpanelmanager.Populatemodule())
            {
                htmLM += "<li class=''>" +
                    "<a href='#' class='dropdown-toggle'>" +
                        "<i class='menu-icon fa " + module.Icon.ToString() + "'></i>" +
                        "<span class='menu-text'>";
                htmLM += module.Displayname.ToString();
                htmLM += "</span>" +
                        "<b class='arrow fa fa-angle-down'></b>" +
                    "</a>" +
                    "<b class='arrow'></b>";
                htmLM += "<ul class='submenu'>";

                foreach(var leftmenu in _iadminpanelmanager.Populateleftmenu(module.Moduleid))
                {
                    if (leftmenu.Menuid == leftmenu.Parentid)
                    {
                        if (leftmenu.Actionname != null)
                        {
                            hrf = "<a href='/" + appSettings + leftmenu.Controllername + "/" + leftmenu.Actionname + "'>";
                            htmLM += "<li class=''>" +
                            hrf +
                                "<i class='menu-icon fa fa-file-text-o red'></i>";
                            htmLM += leftmenu.Menudisplayname;
                            htmLM += "</span>" +//</span>
                            "<b class=''></b>" +  //arrow fa fa-angle-down
                        "</a>" +
                        "<b class=''></b>"; //arrow
                        }
                        else
                        {
                            hrf = "<a href='#' class='dropdown-toggle'>";

                            htmLM += "<li class=''>" +
                                hrf +
                                    "<i class='menu-icon fa fa-folder-open-o red'></i>";
                            htmLM += leftmenu.Menudisplayname;
                            htmLM += "</span>" +
                            "<b class='arrow fa fa-angle-down'></b>" +
                        "</a>" +
                        "<b class='arrow'></b>";
                            htmLM += "<ul class='submenu'>";

                            foreach (var leftmenusub in _iadminpanelmanager.Populateleftmenu(module.Moduleid).Where(e=>e.Parentid==leftmenu.Parentid))
                            {
                                if (leftmenusub.Menuid.ToString() != leftmenusub.Parentid.ToString())
                                {
                                    htmLM +=
                                    "<li class=''>" +
                                        "<a href='/" + appSettings + leftmenusub.Controllername + "/" + leftmenusub.Actionname + "'>" +
                                            "<i class='menu-icon fa fa-file-text-o red'></i>" +
                                            leftmenusub.Menudisplayname +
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
    }
}