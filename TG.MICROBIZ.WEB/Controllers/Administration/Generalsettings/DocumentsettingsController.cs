using BGW.PF.WEB.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TG.MANAGER.Administration.Generalsettings;
using TG.MODEL.Administration.Generalsettings;

namespace TG.MICROBIZ.WEB.Controllers.Administration.Generalsettings
{
    public class DocumentsettingsController : Controller
    {
        private readonly IDocseriesMANAGER _idocseriesmanager;
        public DocumentsettingsController()
            : this(new DocseriesMANAGER())
        {

        }
        public DocumentsettingsController(IDocseriesMANAGER idocseriesmanager)
        {
            this._idocseriesmanager = idocseriesmanager;
        }
        public ActionResult Documentnumber()
        {
            return View();
        }
        //public JsonResult EnergyUnitC(List<EnergyUnitModel> eulist)
        [HttpPost]
        public JsonResult DocumentnumberC(List<DocdetailsMODEL> docdetailslist)
        {
            try
            {
                foreach (DocdetailsMODEL docdetailsmodel in docdetailslist)
                {
                    if (docdetailsmodel.Sid == null)
                        docdetailsmodel.Added();
                    else
                        docdetailsmodel.Updated();

                    //docdetailsmodel.AddedBy = Convert.ToInt64(Session["UserID"]);
                    docdetailsmodel.AddedBy = 1;
                    docdetailsmodel.AddedDate = DateTime.Now;

                    //docdetailsmodel.UpdatedBy = Convert.ToInt64(Session["UserID"]);
                    docdetailsmodel.UpdatedBy = 1;
                    docdetailsmodel.UpdatedDate = DateTime.Now;

                }

                if (ModelState.IsValid)
                {
                    _idocseriesmanager.Savedocnumber(docdetailslist);
                    return Json("success");
                }
                else
                    return Json("error");
            }
            catch (Exception)
            {

                throw;
            }
        }

        public JsonResult Getdocmasterlist()
        {
            try
            {
                var docmasterlist = _idocseriesmanager.Getdocmasterlist();
                return Json(docmasterlist, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public JsonResult Getdocdetailsbydocmasterid(Int64 DocNum)
        {
            try
            {
                var rrr = _idocseriesmanager.Getdocdetailsbydocmaster(DocNum);
                return Json(_idocseriesmanager.Getdocdetailsbydocmaster(DocNum), JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public JsonResult VCboperiodindecator()
        {
            try
            {
                return Json(_idocseriesmanager.VCboperiodindecator());
            }
            catch (Exception)
            {

                throw;
            }
        }

        public JsonResult Getperiodbyperiodindecator(Int64 indecatorid)
        {
            try
            {
                return Json(Commonfun.checknull(_idocseriesmanager.Getperiodbyperiodindecatorid(indecatorid)));
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}