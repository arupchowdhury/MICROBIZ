using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TG.MANAGER.Administration.Generalsettings;
using TG.MICROBIZ.WEB.Authentication;
using TG.MODEL.Administration.Generalsettings;

namespace TG.MICROBIZ.WEB.Controllers.Administration.Generalsettings
{
    public class PeriodsettingsController : Controller
    {
        private readonly IPeriodMANAGER _iperiodmanager;
        public PeriodsettingsController():this(new PeriodMANAGER())
        {

        }
        public PeriodsettingsController(IPeriodMANAGER iperiodmanager)
        {
            this._iperiodmanager = iperiodmanager;
        }
        // GET: Periodsettings
        [CustomActionFilter]
        public ActionResult Postingperiod()
        {
            ViewBag.Subperiod = _iperiodmanager.VCbosubperiod();
            ViewBag.Periodstatus = _iperiodmanager.VCboperiodstatus();
            ViewBag.Periodindicator = _iperiodmanager.VCboperiodindecator();
            return View();
        }

        [HttpPost]
        public JsonResult Postingperiod(PeriodMODEL periodmodel)
        {
            try
            {
                if (periodmodel.Sid == null)
                {
                    periodmodel.Added();
                }

                else
                {
                    periodmodel.Updated();
                }

                //periodmodel.AddedBy = Convert.ToInt64(Session["UserID"]);
                periodmodel.AddedBy = Convert.ToInt64(Session["SystemId"]);
                periodmodel.AddedDate = DateTime.Now;

                //periodmodel.UpdatedBy = Convert.ToInt64(Session["UserID"]);
                periodmodel.UpdatedBy = Convert.ToInt64(Session["SystemId"]);
                periodmodel.UpdatedDate = DateTime.Now;

                List<PeriodMODEL> _periodlist = new List<PeriodMODEL>();
                _periodlist.Add(periodmodel);
                if (ModelState.IsValid)
                {
                    _iperiodmanager.Savepostingperiod(_periodlist);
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

        public int Getperiodnumber(Int32 subperiod)
        {
            try
            {
                return _iperiodmanager.Getsubperiodnumber(subperiod);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public JsonResult Getperiodlist()
        {
            try
            {
                return Json(_iperiodmanager.Getperiodlist());
            }
            catch (Exception)
            {

                throw;
            }
        }

        public JsonResult Getperiodbyperiodcode(string periodcode)
        {
            try
            {
                return Json(_iperiodmanager.Getperiodbyperiodcode(periodcode), JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}