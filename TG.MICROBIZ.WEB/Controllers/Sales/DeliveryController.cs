using BGW.PF.WEB.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using TG.MANAGER.Global;
using TG.MANAGER.Sales;

namespace TG.MICROBIZ.WEB.Controllers.Sales
{
    public class DeliveryController : Controller
    {
        #region Object declaration
        private readonly IDeliveryManager _idelManager;
        private readonly IDefaultFun _idfltfun;
        #endregion
        #region Constructor
        public DeliveryController() :
            this(new DeliveryManager(), new DefaultFun())
        {

        }
        public DeliveryController(IDeliveryManager idelManager, IDefaultFun idfltfun)
        {
            this._idelManager = idelManager;
            this._idfltfun = idfltfun;
        }
        #endregion
        public ActionResult SalesDelivery()
        {
            ViewBag.bpType = _idfltfun.cboBPType();
            ViewBag.Docseries = _idfltfun.cboGetdocdetailslist("Delivery", Convert.ToDateTime("01/01/01"));
            ViewBag.DocStatus = _idfltfun.cboDocStatus();
            return View();
        }

        public JsonResult GetSalesMasterList(string custId)
        {
            try
            {
                return Json(_idelManager.GetSalesMasterlist(custId), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public JsonResult GetSalesDDetails(object[] docNum,string custId, Int32 status)
        {
            try
            {
                if (status == 1)
                {
                    string _docNum = GetchallanId(docNum[0].ToString());
                    return Json(_idelManager.GetSalesDetailsImp(_docNum, custId),JsonRequestBehavior.AllowGet);
                }
                   
                else
                    return Json(_idelManager.GetDelDetailslst(Convert.ToInt64(docNum[0].ToString()), custId),JsonRequestBehavior.AllowGet);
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
                return Json(_idfltfun.cboGetdocdetailslist(docname, Convert.ToDateTime(date)),JsonRequestBehavior.AllowGet);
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
                return Json(_idfltfun.cboNumSeriesBySeriesId(seriesid), JsonRequestBehavior.AllowGet);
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
                return Json(_idfltfun.Getdocnextnum(seriesname),JsonRequestBehavior.AllowGet);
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
                return Json(Commonfun.checknull(_idfltfun.GetperiodcodebyDocDate(docdate)),JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public JsonResult GetDocType()
        {
            try
            {
                return Json(_idfltfun.cboDocStatus(), JsonRequestBehavior.AllowGet);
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
                return Json(_idfltfun.GetbpList(bptypeid), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public JsonResult GetItemlist()
        {
            try
            {
                var _itmlist = _idfltfun.GetItemList().Where(e => e.Salesitem == true);
                return Json(_itmlist, JsonRequestBehavior.AllowGet);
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
                return Json(_idfltfun.cboBPType(), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        #endregion

        private string GetchallanId(string parm)
        {
            try
            {
                return Regex.Replace(parm, "[]@\\.\"'';[\\\\[]", string.Empty);
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}