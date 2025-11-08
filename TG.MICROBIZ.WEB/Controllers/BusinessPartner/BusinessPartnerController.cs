using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TG.MANAGER.BusinessPartner;
using TG.MICROBIZ.WEB.Authentication;
using TG.MODEL.BusinessPartner;

namespace TG.MICROBIZ.WEB.Controllers.BusinessPartner
{
    public class BusinessPartnerController : Controller
    {
        #region Object declaration
        private readonly IBusinessPatnerManager _ibplManager;
        #endregion
        #region Constructor
        public BusinessPartnerController()
            :this(new BusinessPatnerManager())
        {
            
        }
        public BusinessPartnerController(IBusinessPatnerManager ibplManager)
        {
            this._ibplManager = ibplManager;
        }
        #endregion

        //public BusinessPartnerController()
        // GET: BusinessPartner
        [CustomActionFilter]
        public ActionResult BusinessPartnerMaster()
        {
            ViewBag.BplType = _ibplManager.cboCustomerType();
            return View();
        }
        [HttpPost]
        public JsonResult BusinessPartnerMaster(BusinessPartnerModel bpmodel)
        {
            try
            {
                if (bpmodel.Sid == null)
                    bpmodel.Added();
                else
                    bpmodel.Updated();

                bpmodel.AddedBy = Convert.ToInt64(Session["SystemId"]);
                bpmodel.AddedDate = DateTime.Now;
                bpmodel.UpdatedBy = Convert.ToInt64(Session["SystemId"]);
                bpmodel.UpdatedDate = DateTime.Now;

                List<BusinessPartnerModel> bplist = new List<BusinessPartnerModel>();
                bplist.Add(bpmodel);
                if (ModelState.IsValid)
                {
                    _ibplManager.SaveBusinessPartner(bplist);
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

        public JsonResult Getbplist(Int64 typeId)
        {
            try
            {
                return Json(_ibplManager.BusinessPartnerList(typeId));
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public JsonResult cboCustType()
        {
            try
            {
                return Json(_ibplManager.cboCustomerType(), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}