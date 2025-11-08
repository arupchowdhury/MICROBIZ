using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TG.DAL;
using TG.MODEL.Administration.Generalsettings;
using TG.MODEL.Inventory;

namespace TG.MANAGER.Inventory
{
    public class WHJournalManager : IWHJournalManager
    {
        #region Object declaration
        private readonly IDBManager _idbManager;
        private readonly DocdetailsMODEL _docdetailsmodel;
        private readonly WHJournalMasterModel _whjournalmaster;
        private readonly WHJournalDetailsModel _whjournaldetails;        
        private readonly PeriodMODEL _periodmodel;
        private readonly ItemmasterMODEL _itmMaster;
        #endregion
        public WHJournalManager()
            : this(new DBManager())
        {

        }
        public WHJournalManager(IDBManager idbManager)
        {
            this._idbManager = idbManager;
            this._docdetailsmodel = new DocdetailsMODEL();
            this._whjournalmaster = new WHJournalMasterModel();
            this._whjournaldetails = new WHJournalDetailsModel();            
            this._periodmodel = new PeriodMODEL();
            this._itmMaster = new ItemmasterMODEL();
        }

        #region Constructor
        #endregion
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
            catch (Exception)
            {

                throw;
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

        public List<ItemmasterMODEL> GetItemList()
        {
            try
            {
                return _idbManager.Getdefaultcollection(_itmMaster, "MapParameter_1", string.Format("spGetItemList"));
            }
            catch (Exception ex)
            {

                throw ex;
            }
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

        public List<WHJournalMasterModel> GetStockInList(Int64 docType)
        {
            try
            {
                return _idbManager.Getdefaultcollection(_whjournalmaster, string.Format("spGetWHJOurnalDetailsByDocNum {0}",docType));
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public List<WHJournalMasterModel> GetStockInListByPostingDate(DateTime docDate)
        {
            throw new NotImplementedException();
        }

        public List<WHJournalMasterModel> GetStockOutList(Int64 docType)
        {
            try
            {
                return _idbManager.Getdefaultcollection(_whjournalmaster, string.Format("spGetWHJOurnalDetailsByDocNum {0}", docType));
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public List<WHJournalMasterModel> GetStockOutListByPostingDate(DateTime docDate)
        {
            throw new NotImplementedException();
        }

        public List<WHJournalDetailsModel> GetWHJournalDetailsList(long docNum)
        {
            try
            {
                return _idbManager.Getdefaultcollection(_whjournaldetails, string.Format("spGetWHJOurnalDetailsByDocNum {0}", docNum));
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public void SaveStockIn(List<WHJournalMasterModel> whjMaster, List<WHJournalDetailsModel> whjDetails)
        {
            try
            {
                foreach(WHJournalMasterModel _itmMaster in whjMaster)
                {
                    if (_itmMaster.Sid == null)
                    {
                        _itmMaster.Sid = _idbManager.PrimaryKey("WHJournal");
                        _itmMaster.DocNum = _idbManager.Viewdocnum(_itmMaster.Serise);

                        foreach(WHJournalDetailsModel _itmdetails in whjDetails)
                        {
                            _itmdetails.TransId = _idbManager.PrimaryKey("WHJDetails");
                            _itmdetails.DocNum = _itmMaster.DocNum;
                        }
                    }
                }
                _idbManager.Savecollection(whjMaster, whjDetails);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public void SaveStockOut(List<WHJournalMasterModel> whjMaster, List<WHJournalDetailsModel> whjDetails)
        {
            throw new NotImplementedException();
        }
    }
}
