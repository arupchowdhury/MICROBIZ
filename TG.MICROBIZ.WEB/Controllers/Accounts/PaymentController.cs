using BGW.PF.WEB.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TG.MANAGER.Accounts;
using TG.MANAGER.Global;
using TG.MODEL.Accounts;

namespace TG.MICROBIZ.WEB.Controllers.Accounts
{
    public class PaymentController : Controller
    {
        #region Object declaration
        private readonly IPaymentManager _ipayment;
        private readonly IDefaultFun _idefaultfun;
        #endregion
        #region Constructor
        public PaymentController()
            :this(new PaymentManager(), new DefaultFun())
        {

        }
        public PaymentController(IPaymentManager ipayment,IDefaultFun idefaultfun)
        {
            this._ipayment = ipayment;
            this._idefaultfun = idefaultfun;
        }
        #endregion
        public ActionResult AccountPayable()
        {
            ViewBag.Docseries = _idefaultfun.cboGetdocdetailslist("Account Payable", Convert.ToDateTime("01/01/01"));
            ViewBag.bpType = _ipayment.cboBPType();
            ViewBag.PaymentMethod = _idefaultfun.cboPaymentMethod();
            return View();
        }

        [HttpPost]
        public JsonResult AccountPayable(PaymentModel paymentmodel)
        {
            try
            {
                paymentmodel.Added();
                paymentmodel.PaymentType = 6;
                paymentmodel.PaymentTypeName = "Outgoing Payment";
                paymentmodel.JournalRemark = paymentmodel.PaymentTypeName + "-" + paymentmodel.BPCode;
                paymentmodel.AddedBy = 1;
                paymentmodel.AddedDate = DateTime.Now;
                paymentmodel.UpdatedBy = 1;
                paymentmodel.UpdatedDate = DateTime.Now;

                List<PaymentModel> paymentlist = new List<PaymentModel>();
                paymentlist.Add(paymentmodel);
                _ipayment.SaveAccountPayment(paymentlist);
                return Json("success");
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public ActionResult AccountReceivable()
        {
            ViewBag.Docseries = _idefaultfun.cboGetdocdetailslist("Account Receivable", Convert.ToDateTime("01/01/01"));
            ViewBag.bpType = _ipayment.cboBPType();
            ViewBag.PaymentMethod = _idefaultfun.cboPaymentMethod();
            return View();
        }

        [HttpPost]
        public JsonResult AccountReceivable(PaymentModel paymentmodel)
        {
            try
            {
                paymentmodel.Added();
                paymentmodel.PaymentType = 5;
                paymentmodel.PaymentTypeName = "Incomming Payment";
                paymentmodel.JournalRemark = paymentmodel.PaymentTypeName + "-" + paymentmodel.BPCode;
                paymentmodel.AddedBy = 1;
                paymentmodel.AddedDate = DateTime.Now;
                paymentmodel.UpdatedBy = 1;
                paymentmodel.UpdatedDate = DateTime.Now;

                List<PaymentModel> paymentlist = new List<PaymentModel>();
                paymentlist.Add(paymentmodel);
                _ipayment.SaveAccountPayment(paymentlist);
                return Json("success");
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public JsonResult cboBPType()
        {
            try
            {
                return Json(_idefaultfun.cboBPType(), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public JsonResult cboPaymentMethod()
        {
            try
            {
                return Json(_idefaultfun.cboPaymentMethod(), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public JsonResult GetBPList(Int64 bptypeid)
        {
            try
            {
                return Json(_idefaultfun.GetbpList(bptypeid), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        #region Common
        public JsonResult cboDocseriesbydateanddoc(string docname, DateTime date)
        {
            try
            {
                return Json(_idefaultfun.cboGetdocdetailslist(docname, Convert.ToDateTime(date)));
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public JsonResult cboGetSeriesNumbySeriesId(Int64 seriesid)
        {
            try
            {
                return Json(_idefaultfun.cboNumSeriesBySeriesId(seriesid), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public JsonResult Getdocdetails(Int64 seriesname)
        {
            try
            {
                return Json(_idefaultfun.Getdocnextnum(seriesname));
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public JsonResult Getperiodcode(DateTime docdate)
        {
            try
            {
                return Json(Commonfun.checknull(_idefaultfun.GetperiodcodebyDocDate(docdate)));
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        #endregion
    }
}