using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TG.DAL;
using TG.MODEL.Administration.Generalsettings;
using TG.MODEL.Administration.Inventorysettings;
using TG.MODEL.Inventory;

namespace TG.MANAGER.Inventory
{
    public class InventoryTransManager : IInventoryTransManager
    {

        #region Object declaration
        private readonly IDBManager _idbManager;
        private readonly DocdetailsMODEL _docdetailsmodel;
        private readonly InventoryTransMasterModel _invtransMaster;
        private readonly InventoryTransDetailsModel _invtransDetails;
        private readonly PeriodMODEL _periodmodel;
        private readonly ItemmasterMODEL _itmMaster;
        #endregion
        public InventoryTransManager()
            : this(new DBManager())
        {

        }
        public InventoryTransManager(IDBManager idbManager)
        {
            this._idbManager = idbManager;
            this._docdetailsmodel = new DocdetailsMODEL();
            this._invtransMaster = new InventoryTransMasterModel();
            this._invtransDetails = new InventoryTransDetailsModel();
            this._periodmodel = new PeriodMODEL();
            this._itmMaster = new ItemmasterMODEL();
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

        public List<InventoryTransMasterModel> GetInventoryTransMasterList(DateTime docDate, long docNum, int docType)
        {
            try
            {
                return _idbManager.Getdefaultcollection(_invtransMaster, string.Format(" '{0}',{1},{2}",docDate,docNum,docType));
            }
            catch (Exception)
            {

                throw;
            }
        }

        public List<InventoryTransDetailsModel> GetInvTransDetailsList(long docNum)
        {
            try
            {
                return _idbManager.Getdefaultcollection(_invtransDetails, string.Format("spGetInvTransDetailsByDocNum {0}", docNum));
            }
            catch (Exception ex)
            {

                throw ex;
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

        public List<InventoryTransMasterModel> GetStockInList(long docType)
        {
            try
            {
                return _idbManager.Getdefaultcollection(_invtransMaster, string.Format("spGetInvTransMasterByDocType {0}", docType));
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public List<InventoryTransMasterModel> GetStockInListByPostingDate(DateTime docDate)
        {
            throw new NotImplementedException();
        }

        public List<InventoryTransMasterModel> GetStockOutList(long docType)
        {
            throw new NotImplementedException();
        }

        public List<InventoryTransMasterModel> GetStockOutListByPostingDate(DateTime docDate)
        {
            throw new NotImplementedException();
        }

        public void SaveStockIn(List<InventoryTransMasterModel> invmasterlist, List<InventoryTransDetailsModel> invdetailslist)
        {
            try
            {
                foreach (InventoryTransMasterModel _itmMaster in invmasterlist)
                {                    
                        _itmMaster.DocNum = _idbManager.Viewdocnum(_itmMaster.Serise);

                        foreach (InventoryTransDetailsModel _itmdetails in invdetailslist)
                        {
                            _itmdetails.TransId = _idbManager.PrimaryKey("InvTrans");
                            _itmdetails.DocNum = _itmMaster.DocNum;
                        }
                   
                }
                _idbManager.Savecollection(invmasterlist, invdetailslist);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public void SaveStockOut(List<InventoryTransMasterModel> invmasterlist, List<InventoryTransDetailsModel> invdetailslist)
        {
            throw new NotImplementedException();
        }

        //public List<WHJournalMasterModel> GetWHMasterModel
    }
}
