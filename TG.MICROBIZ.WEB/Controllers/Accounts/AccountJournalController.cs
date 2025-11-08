using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TG.MANAGER.Accounts.Financial;
using TG.MICROBIZ.WEB.Authentication;
using TG.MODEL.Accounts.Financial;
using TG.MODEL.Report;

namespace TG.MICROBIZ.WEB.Controllers.Accounts
{
    public class AccountJournalController : Controller
    {
        #region Object Declaration
        private readonly IJournalEntryManager ijournalEntryManager;
        #endregion
        #region Constructors
        public AccountJournalController():this(new JournalEntryManager())
        {

        }
        public AccountJournalController(IJournalEntryManager journalEntryManager)
        {
            this.ijournalEntryManager = journalEntryManager;
        }
        #endregion
        #region Journal Entry
        [CustomActionFilter]
        public ActionResult JournalEntry()
        {
            return View();
        }
        [HttpPost]
        public JsonResult JournalEntry(JournalMasterModel journalMasterModel, List<JournalDetailsModel> journalDetailsList)
        {
            try
            {
                if (journalDetailsList == null)
                    return Json("Journal details never been empty.");

                if (journalMasterModel.TransactionId == null)
                    journalMasterModel.Added();
                else
                    journalMasterModel.Updated();


                journalMasterModel.AddedBy = Convert.ToInt64(Session["SystemId"]);
                journalMasterModel.AddedDate = DateTime.Now;

                journalMasterModel.UpdatedBy = Convert.ToInt64(Session["SystemId"]);
                journalMasterModel.UpdatedDate = DateTime.Now;

                journalMasterModel.CanceledBy = Convert.ToInt64(Session["SystemId"]);
                journalMasterModel.CanceledDate = DateTime.Now;

                journalMasterModel.DocTypeId = 1;

                foreach (JournalDetailsModel jitem in journalDetailsList)
                {
                    if (jitem.DocRowId == null)
                    {
                        jitem.Added();
                    }
                    else
                    {
                        jitem.Updated();
                    }
                    jitem.AddedBy = journalMasterModel.AddedBy;
                    jitem.AddedDate = journalMasterModel.AddedDate;

                    jitem.UpdatedBy = journalMasterModel.UpdatedBy;
                    jitem.UpdatedDate = journalMasterModel.UpdatedDate;

                    jitem.CanceledBy = journalMasterModel.CanceledBy;
                    jitem.CanceledDate = journalMasterModel.CanceledDate;

                    jitem.PostingDate = journalMasterModel.PostingDate;
                    jitem.DocTypeId = journalMasterModel.DocTypeId;
                    jitem.PeriodCodeid = journalMasterModel.PeriodCodeid;
                    jitem.DocTypeId = journalMasterModel.DocTypeId;


                }
                List<JournalMasterModel> journalMastersList = new List<JournalMasterModel> { journalMasterModel };
                if (journalMasterModel.TransactionId == journalMasterModel.DocOriginId)
                {
                    ijournalEntryManager.SaveJournalEntry(journalMastersList, journalDetailsList);
                    return Json("success");
                }
                else
                {
                    return Json("You cann't cancel this document");
                }
                
                //if (ModelState.IsValid)
                //{
                //    ijournalEntryManager.SaveJournalEntry(journalMastersList, journalDetailsList);
                //    return Json("success");
                //}
                //else
                //{
                //    return Json("Model State is not valid");
                //}

            }
            catch (Exception ex)
            {

                return Json(ex.Message);
            }
        }

        [HttpPost]
        public JsonResult CancelJournalEntry(JournalMasterModel journalMasterModel, List<JournalDetailsModel> journalDetailsList)
        {
            try
            {
                if (journalMasterModel.TransactionId == null)
                    return Json("Document that you are trying to cancel is not an old document.");
                if (journalMasterModel.DocTypeId == 3)
                    return Json("This document alredy been canceled. Please don't try to cancel this.");

                journalMasterModel.AddedBy = Convert.ToInt64(Session["SystemId"]);
                journalMasterModel.AddedDate = DateTime.Now;

                journalMasterModel.UpdatedBy = Convert.ToInt64(Session["SystemId"]);
                journalMasterModel.UpdatedDate = DateTime.Now;

                journalMasterModel.CanceledBy = Convert.ToInt64(Session["SystemId"]);
                journalMasterModel.CanceledDate = DateTime.Now;

                foreach (JournalDetailsModel jditem in journalDetailsList)
                {
                    if (jditem.AccountCode == null)
                        journalDetailsList.Remove(jditem);
                }
                journalMasterModel.Added();
                journalMasterModel.DocTypeId = 3;
                if(journalMasterModel.JournalRemark=="" || journalMasterModel.JournalRemark == null)
                    journalMasterModel.JournalRemark = "cancel: " + journalMasterModel.TransactionId;
                journalMasterModel.CanceledDocId = journalMasterModel.TransactionId;

                foreach(JournalDetailsModel jditem in journalDetailsList)
                {
                    jditem.AddedBy = journalMasterModel.AddedBy;
                    jditem.AddedDate = journalMasterModel.AddedDate;
                    jditem.UpdatedBy = journalMasterModel.UpdatedBy;
                    jditem.UpdatedDate = journalMasterModel.UpdatedDate;

                    jditem.CanceledDocId = journalMasterModel.CanceledDocId;
                    jditem.CanceledBy = journalMasterModel.CanceledBy;
                    jditem.CanceledDate = journalMasterModel.CanceledDate;

                    jditem.CancelRowId = jditem.DocRowId;

                    jditem.DebitAmt = (jditem.DebitAmt == 0) ? 0 : -jditem.DebitAmt;
                    jditem.CreditAmt = (jditem.CreditAmt == 0) ? 0 : -jditem.CreditAmt;
                    jditem.DocTypeId = journalMasterModel.DocTypeId;

                    jditem.Added();
                }
                ijournalEntryManager.CancelJournalEntry(new List<JournalMasterModel> { journalMasterModel }, journalDetailsList);
                return Json("success");
                //if (ModelState.IsValid)
                //{
                //    ijournalEntryManager.CancelJournalEntry(new List<JournalMasterModel> { journalMasterModel }, journalDetailsList);
                //    return Json("success");
                //}
                //else
                //{
                //    return Json("Model State is not valid");
                //}

            }
            catch (Exception ex)
            {

                return Json(ex.Message);
            }
        }
        #endregion

        #region Report
        [HttpPost]
        public JsonResult PreviewVoucher(string ParmName1,string Parmval1)
        {
            try
            {

                List<ReportChildModel> rptlist = new List<ReportChildModel> {
                    new ReportChildModel{ParmName=ParmName1,ParmVal=Parmval1},                    
                };

                Session["ParameterList"] = rptlist;
                Session["pdf"] = true;
                return Json("success");
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        #endregion
    }
}