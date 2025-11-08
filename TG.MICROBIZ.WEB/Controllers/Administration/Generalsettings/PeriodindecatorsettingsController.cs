using BGW.MODEL.Settings.Generalsettings;
using BGW.PF.WEB.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TG.MANAGER.Administration.Generalsettings;

namespace TG.MICROBIZ.WEB.Controllers.Administration.Generalsettings
{
    public class PeriodindecatorsettingsController : Controller
    {
        #region Object Declaration
        private readonly IPeriodindecatorMANAGER _iindecatormanager;
        #endregion

        public PeriodindecatorsettingsController()
            : this(new PeriodindecatorMANAGER())
        {

        }

        public PeriodindecatorsettingsController(IPeriodindecatorMANAGER iindecatormanager)
        {
            this._iindecatormanager = iindecatormanager;
        }

        public ActionResult Periodindecator()
        {
            return View();
        }

        [HttpPost]
        public JsonResult Periodindecator(PeriodindecatorMODEL indecatormodel)
        {
            try
            {
                if (indecatormodel.Periodindecatorid == null)
                    indecatormodel.Added();
                else
                    indecatormodel.Updated();

                List<PeriodindecatorMODEL> _indecatorlist = new List<PeriodindecatorMODEL>();
                _indecatorlist.Add(indecatormodel);
                if (ModelState.IsValid)
                {
                    _iindecatormanager.Saveperiodindecator(_indecatorlist);
                    return Json("success");
                }
                else
                {
                    return Json("error");
                }

            }
            catch (Exception)
            {

                throw;
            }
        }

        public JsonResult Getperiodindecatorlist()
        {
            try
            {
                var reslist = Commonfun.checknulllist(_iindecatormanager.Getperiodindecatorlist());
                return Json(reslist, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public JsonResult Getperiodindecatorbycode(string indecatorcode)
        {
            try
            {
                var res = Commonfun.checknull(_iindecatormanager.Getperiodindecatorbycode(indecatorcode));
                return Json(res, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}