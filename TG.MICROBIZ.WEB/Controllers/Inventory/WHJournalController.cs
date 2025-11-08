using BGW.PF.WEB.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TG.MANAGER.Inventory;
using TG.MODEL.Inventory;

namespace TG.MICROBIZ.WEB.Controllers.Inventory
{
    public class WHJournalController : Controller
    {

        #region Object declaration
        private readonly IWHJournalManager _iwhjournal;
        private readonly IInventoryTransManager _invtransManager;
        #endregion

        #region Constructor
        public WHJournalController()
            :this(new WHJournalManager(),new InventoryTransManager())
        {

        }
        public WHJournalController(IWHJournalManager iwhjournal, IInventoryTransManager invtransManager)
        {
            this._iwhjournal = iwhjournal;
            this._invtransManager = invtransManager;

        }
        #endregion

        public ActionResult StockIn()
        {
            //ViewBag.Docseries = _iwhjournal.cboGetdocdetailslist("Stock In", Convert.ToDateTime("01/01/01"));
            ViewBag.Docseries = _invtransManager.cboGetdocdetailslist("Stock In", Convert.ToDateTime("01/01/01"));
            return View();
        }

        [HttpPost]
        public JsonResult StockInP(InventoryTransMasterModel invtransMaster,List<InventoryTransDetailsModel> invtransDetaisllist)
        {
            try
            {

                invtransMaster.Added();
                invtransMaster.AddedBy = 1;
                invtransMaster.AddedDate = DateTime.Now;
                invtransMaster.UpdatedBy = 1;
                invtransMaster.UpdatedDate = DateTime.Now;
                invtransMaster.Jstatus = "StockIn";
                invtransMaster.DocType = 1;
                    foreach (InventoryTransDetailsModel _item in invtransDetaisllist)
                    {
                        _item.Added();
                        _item.DocDate = invtransMaster.DocDate;
                        _item.AddedBy = invtransMaster.AddedBy;
                        _item.AddedDate = invtransMaster.AddedDate;
                        _item.UpdatedBy = invtransMaster.UpdatedBy;
                        _item.UpdatedDate = invtransMaster.UpdatedDate;
                        _item.Jstatus = invtransMaster.Jstatus;
                        _item.DocType = invtransMaster.DocType;
                        _item.Remark = invtransMaster.Remark;
                        _item.PeriodCode = invtransMaster.PeriodCode;
                    }
                
                List<InventoryTransMasterModel> invtransMasterlist = new List<InventoryTransMasterModel> { invtransMaster };

                _invtransManager.SaveStockIn(invtransMasterlist, invtransDetaisllist);
                return Json("success");
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public ActionResult StockOut()
        {
            //ViewBag.Docseries = _iwhjournal.cboGetdocdetailslist("Stock Out", Convert.ToDateTime("01/01/01"));
            ViewBag.Docseries = _invtransManager.cboGetdocdetailslist("Stock Out", Convert.ToDateTime("01/01/01"));
            return View();
        }

        [HttpPost]
        public JsonResult StockOutP(InventoryTransMasterModel invtransMaster, List<InventoryTransDetailsModel> invtransDetaisllist)
        {
            try
            {

                invtransMaster.Added();
                invtransMaster.AddedBy = 1;
                invtransMaster.AddedDate = DateTime.Now;
                invtransMaster.UpdatedBy = 1;
                invtransMaster.UpdatedDate = DateTime.Now;
                invtransMaster.Jstatus = "StockOut";
                invtransMaster.DocType = 2;
                foreach (InventoryTransDetailsModel _item in invtransDetaisllist)
                {
                    _item.Added();
                    _item.DocDate = invtransMaster.DocDate;
                    _item.AddedBy = invtransMaster.AddedBy;
                    _item.AddedDate = invtransMaster.AddedDate;
                    _item.UpdatedBy = invtransMaster.UpdatedBy;
                    _item.UpdatedDate = invtransMaster.UpdatedDate;
                    _item.Jstatus = invtransMaster.Jstatus;
                    _item.DocType = invtransMaster.DocType;
                    _item.Remark = invtransMaster.Remark;
                    _item.PeriodCode = invtransMaster.PeriodCode;
                }

                List<InventoryTransMasterModel> invtransMasterlist = new List<InventoryTransMasterModel> { invtransMaster };

                _invtransManager.SaveStockIn(invtransMasterlist, invtransDetaisllist);
                return Json("success");
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public JsonResult InvetoryList()
        {
            try
            {
                return Json(_invtransManager.GetItemList(),JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public JsonResult GetInvTransDetailsByDocNum(Int64 docNum)
        {
            try
            {
                return Json(_invtransManager.GetInvTransDetailsList(docNum),JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }


        //*****************

        public JsonResult cboDocseriesbydateanddoc(string docname, DateTime date)
        {
            try
            {
                return Json(_invtransManager.cboGetdocdetailslist(docname, Convert.ToDateTime(date)));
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
                return Json(_invtransManager.cboNumSeriesBySeriesId(seriesid), JsonRequestBehavior.AllowGet);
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
                return Json(_invtransManager.Getdocnextnum(seriesname));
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
                return Json(Commonfun.checknull(_invtransManager.GetperiodcodebyDocDate(docdate)));
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public JsonResult GetInventoryTransMasterList(DateTime docDate,Int64 docNum,Int32 docType)
        {
            try
            {
                return Json(0);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

    }
}