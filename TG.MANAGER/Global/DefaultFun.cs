using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TG.DAL;
using TG.MODEL.Administration.Generalsettings;
using TG.MODEL.BusinessPartner;
using TG.MODEL.Inventory;

namespace TG.MANAGER.Global
{
    public class DefaultFun : IDefaultFun
    {
        #region Object declaration
        private readonly IDBManager _idbManager;
        private readonly BusinessPartnerModel _bpmodel;
        private readonly DocdetailsMODEL _docdetailsmodel;
        private readonly PeriodMODEL _periodmodel;
        private readonly ItemmasterMODEL _itmMaster;
        #endregion

        #region Constructor
        public DefaultFun()
            :this(new DBManager())
        {

        }
        public DefaultFun(IDBManager idbManager)
        {
            this._idbManager = idbManager;
            this._docdetailsmodel = new DocdetailsMODEL();
            this._periodmodel = new PeriodMODEL();
            this._bpmodel = new BusinessPartnerModel();
            this._itmMaster = new ItemmasterMODEL();
        }
        #endregion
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

        public object cboDocStatus()
        {
            try
            {
                return _idbManager.PopulatecomboBoxnoinitialtext(string.Format("SELECT * FROM Administration.DocStatus"),"StatusId","StatusName");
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

        public object cboPaymentMethod()
        {
            try
            {
                return _idbManager.PopulatecomboBoxnoinitialtext(string.Format("SELECT * FROM Administration.PaymentMethod"), "MethodId", "MethodName");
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
                return _idbManager.Getdefaultcollection(_bpmodel, string.Format("spGetBPListByTypeId {0}", bpType));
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
    }
}
