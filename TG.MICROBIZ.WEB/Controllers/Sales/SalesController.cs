using BGW.PF.WEB.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TG.MANAGER.Global;
using TG.MANAGER.Sales;
using TG.MODEL.SalesAR;

namespace TG.MICROBIZ.WEB.Controllers.Sales
{
    public class SalesController : Controller
    {

        #region Object declaration
        private readonly ISalesManager _isalesmanager;
        private readonly IDefaultFun _idfltfun;
        #endregion
        #region Constructor
        public SalesController():
            this(new SalesManager(),new DefaultFun())
        {

        }
        public SalesController(ISalesManager isalesmanager,IDefaultFun idfltfun)
        {
            this._isalesmanager = isalesmanager;
            this._idfltfun = idfltfun;
        }
        #endregion
        public ActionResult SalesOrder()
        {
            ViewBag.bpType = _idfltfun.cboBPType();
            ViewBag.Docseries = _idfltfun.cboGetdocdetailslist("SalesOrder", Convert.ToDateTime("01/01/01"));
            ViewBag.DocStatus = _idfltfun.cboDocStatus();
            return View();
        }
        [HttpPost]
        public JsonResult SalesOrder(SalesMasterModel slsmaster, List<SalesDetailsModel> slsdlist)
        {
            try
            {
                if (slsmaster.CustId == null)
                    return Json("Please select customer");
                else if (slsmaster.SeriseNum == 0)
                    return Json("Please define number series");
                else if (slsmaster.SDocNum == 0)
                    return Json("Please define document number");
                else if (slsmaster.PeriodCode == null)
                    return Json("Period code cann't be null");
                if (slsdlist == null)
                    return Json("Order list cann't be null");


                slsmaster.Added();
                slsmaster.AddedBy = 1;
                slsmaster.AddedDate = DateTime.Now;
                slsmaster.UpdatedBy = 1;
                slsmaster.UpdatedDate = DateTime.Now;
                foreach(SalesDetailsModel _sitm in slsdlist)
                {
                    _sitm.Added();
                    _sitm.DocDate = slsmaster.DocDate;
                    _sitm.DueDate = slsmaster.DueDate;
                    _sitm.PeriodCode = slsmaster.PeriodCode;
                    //if (slsmaster.DiscPrcnt > 0)
                    //{
                    //    _sitm.DisPrcnt = slsmaster.DiscPrcnt;
                    //    _sitm.DisAmt = _sitm.TotalPrice * Convert.ToDecimal(slsmaster.DiscPrcnt / 100);
                    //}
                    _sitm.AddedBy = slsmaster.AddedBy;
                    _sitm.AddedDate = slsmaster.AddedDate;
                    _sitm.UpdatedBy = slsmaster.UpdatedBy;
                    _sitm.UpdateDate = slsmaster.UpdatedDate;
                }

                

                List<SalesMasterModel> slsMasterlist = new List<SalesMasterModel>();
                slsMasterlist.Add(slsmaster);
                _isalesmanager.SaveSalesOrder(slsMasterlist, slsdlist);
                return Json("success");
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        #region Get
        public JsonResult GetSalesOrdDlist(Int64 docnum)
        {
            try
            {
                return Json(_isalesmanager.SalesDetails(docnum), JsonRequestBehavior.AllowGet);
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
                return Json(_idfltfun.GetbpList(bptypeid),JsonRequestBehavior.AllowGet);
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

        public JsonResult GetSalesMasterlist(string bpCode, DateTime docDate)
        {
            try
            {
                return Json(_isalesmanager.GetSalesList(bpCode,docDate),JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        #endregion

        #region Common
        public JsonResult cboDocseriesbydateanddoc(string docname, DateTime date)
        {
            try
            {
                return Json(_idfltfun.cboGetdocdetailslist(docname, Convert.ToDateTime(date)));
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
                return Json(_idfltfun.Getdocnextnum(seriesname));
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
                return Json(Commonfun.checknull(_idfltfun.GetperiodcodebyDocDate(docdate)));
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
        #endregion
    }
}