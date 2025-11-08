using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TG.DAL;
using TG.MODEL.Accounts;
using TG.MODEL.Accounts.Financial;
using TG.MODEL.Administration.Generalsettings;
using TG.MODEL.BusinessPartner;

namespace TG.MANAGER.Accounts
{
    public class PaymentManager : IPaymentManager
    {
        #region Object declaration
        private readonly IDBManager _idbManager;
        private readonly BusinessPartnerModel _bpmodel;
        private readonly DocdetailsMODEL _docdetailsmodel;        
        private readonly PeriodMODEL _periodmodel;

        //private readonly 
        #endregion
        #region Constructor
        public PaymentManager()
            : this(new DBManager())
        {

        }
        public PaymentManager(IDBManager idbManager)
        {
            this._idbManager = idbManager;
            this._docdetailsmodel = new DocdetailsMODEL();           
            this._periodmodel = new PeriodMODEL();
            this._bpmodel = new BusinessPartnerModel();
        }
        #endregion
        public object AccountBalance(string bpCode)
        {
            throw new NotImplementedException();
        }

        public object cboBPType()
        {
            try
            {
                return _idbManager.PopulatecomboBoxnoinitialtext(string.Format("SELECT * FROM Administration.CUSTOMERTYPE"), "TypeId", "TypeName");
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public object cboGetdocdetailslist(string docname, DateTime docdate)
        {
            try
            {
                return _idbManager.PopulatecomboBoxnoinitialtext(string.Format("Getnumberseries '{0}','{1}'", docname, docdate.ToString(Static._dateformatedefault)), "Sid", "SeriesName");
            }
            catch (Exception)
            {

                throw;
            }
        }

        public object cboNumSeriesBySeriesId(long seriesId)
        {
            try
            {
                return _idbManager.PopulatecomboBoxnoinitialtext(string.Format("spGetNumSeriesBySeriesnum {0}", seriesId), "Sid", "SeriesName");
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public List<BusinessPartnerModel> GetbpList(long bpType)
        {
            try
            {
                return _idbManager.Getdefaultcollection(_bpmodel, string.Format("spGetBPListByTypeId {0}",bpType));
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public DocdetailsMODEL Getdocnextnum(long seriesname)
        {
            try
            {
                return _idbManager.Singlecollection(_docdetailsmodel, string.Format("spGetDocdetailsbySeriesname {0}", seriesname));
            }
            catch (Exception)
            {

                throw;
            }
        }

        public List<PaymentModel> GetPayment(long type, string bpCode, DateTime docDate)
        {
            throw new NotImplementedException();
        }

        public PaymentModel GetPayment(int val)
        {
            throw new NotImplementedException();
        }

        public PeriodMODEL GetperiodcodebyDocDate(DateTime docdate)
        {
            try
            {
                return _idbManager.Singlecollection(_periodmodel, string.Format("spGetPeriodcode '{0}'", docdate.ToString(Static._dateformatedefault)));
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public void SaveAccountPayment(List<PaymentModel> paymentlist)
        {
            try
            {
                List<JournalMasterModel> _jnmasterList = GenerateJNMaster(paymentlist);
                List<JournalDetailsModel> _jndetailsList = GenerateJNDetails(paymentlist, _jnmasterList);
                _idbManager.Savecollection(paymentlist, _jnmasterList, _jndetailsList);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
       
        //_Sid, _DocNum, _BaseDoc, _BaseDocType, _DocDate.DBFormatDate(), _JournalRemark, _Serise, _JournalMemo, _Ref1, _Ref2, _Ref3, _PeriodCode, _AddedBy, _AddedDate.DBFormatDate(), _UpdatedBy, _UpdatedDate.DBFormatDate()
        private List<JournalMasterModel> GenerateJNMaster(List<PaymentModel> paymentlist)
        {
            try
            {
                //var postDate = pfUploadOBMaster[0].PostingDate.DBFormatDate_1();
                //var seriesname = GetSeriesName(Convert.ToDateTime(pfUploadOBMaster[0].PostingDate), "PF Profit");
                var seriesname = GetSeriesName(Convert.ToDateTime(paymentlist[0].DocDate.DBFormatDate_1()), "Journal");
                List<JournalMasterModel> _jnMasterlist = new List<JournalMasterModel>();
                foreach (PaymentModel _item in paymentlist)
                {
                    JournalMasterModel _jnMastermodel = new JournalMasterModel();
                    /*_jnMastermodel.Sid = _idbManager.PrimaryKey("JNMaster");
                    _jnMastermodel.DocNum = _idbManager.Viewdocnum(seriesname.Sid);
                    _jnMastermodel.Serise = Convert.ToInt64(seriesname.Sid);
                    _jnMastermodel.BaseDoc = _item.DocNum;
                    _jnMastermodel.BaseDocType = _item.PaymentType;
                    _jnMastermodel.JournalRemark = _item.JournalRemark;
                    _jnMastermodel.DocDate = _item.DocDate;
                    _jnMastermodel.PeriodCode = _item.PeriodCode;*/
                    _jnMastermodel.AddedBy = _item.AddedBy;
                    _jnMastermodel.AddedDate = _item.AddedDate;
                    _jnMastermodel.UpdatedBy = _item.UpdatedBy;
                    _jnMastermodel.UpdatedDate = _item.UpdatedDate;

                    _jnMastermodel.Added();
                    _jnMasterlist.Add(_jnMastermodel);
                }
                return _jnMasterlist;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        // _TransId, _DocNum, _AccountCode, _AccountName, _Debit, _Credit, _JournalRemark, _DocDate.DBFormatDate(), _Note1, _Note2, _Note3, _PeriodCode, _AddedBy, _AddedDate.DBFormatDate(), _UpdatedBy, _UpdatedDate.DBFormatDate()
        private List<JournalDetailsModel> GenerateJNDetails(List<PaymentModel>paymentlist,List<JournalMasterModel> jnMasterlist)
        {
            try
            {
                List<JournalDetailsModel> _jndetailslist = new List<JournalDetailsModel>();
                foreach(JournalMasterModel _jnmster in jnMasterlist)
                {
                    foreach(PaymentModel _payment in paymentlist)
                    {
                        JournalDetailsModel _jndetails = new JournalDetailsModel();
                        _jndetails.TransId = _idbManager.PrimaryKey("JNDetails");
                       /* _jndetails.DocNum = _jnmster.DocNum;
                        _jndetails.DocDate = _jnmster.DocDate;
                        _jndetails.AccountCode = _payment.BPCode;
                        _jndetails.AccountName = _payment.BPName;                        
                        _jndetails.JournalRemark = _jnmster.JournalRemark;
                        _jndetails.PeriodCode = _jnmster.PeriodCode;*/
                        _jndetails.AddedBy = _jnmster.AddedBy;
                        _jndetails.AddedDate = _jnmster.AddedDate;
                        _jndetails.UpdatedBy = _jnmster.UpdatedBy;
                        _jndetails.UpdatedDate = _jnmster.UpdatedDate;


                        if (_payment.PaymentType == 6)
                        {
                            _jndetails.DebitAmt = _payment.Amount;
                            _jndetails.CreditAmt = 0;
                        }
                        else if (_payment.PaymentType == 5)
                        {
                            _jndetails.DebitAmt = 0;
                            _jndetails.CreditAmt = _payment.Amount;
                        }


                        _jndetails.Added();
                        _jndetailslist.Add(_jndetails);
                    }
                }
                return _jndetailslist;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        #region Serise name
        DocdetailsMODEL GetSeriesName(DateTime docdate, string docnum)
        {
            try
            {
                return _idbManager.Singlecollection(_docdetailsmodel, "MapParameter_1", string.Format("spGetSeriesNameByDocName '{0}','{1}'", docdate.ToString(Static._dateformatedefault), docnum));
            }
            catch (Exception)
            {

                throw;
            }
        }
        #endregion


    }
}
