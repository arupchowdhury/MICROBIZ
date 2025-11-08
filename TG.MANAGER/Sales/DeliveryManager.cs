using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TG.DAL;
using TG.MODEL.SalesAR;

namespace TG.MANAGER.Sales
{
    public class DeliveryManager : IDeliveryManager
    {
        #region Object declaration
        private readonly IDBManager _idbManager;
        private readonly DeliveryMasterModel _delMaster;
        private readonly DeliveryDetailsModel _delDetails;
        private readonly SalesMasterModel _slsMaster;
        private readonly SalesDetailsModel _slsDetails;
        #endregion
        public DeliveryManager():this(new DBManager())
        {

        }
        public DeliveryManager(IDBManager idbManager)
        {
            this._idbManager = idbManager;
            _delMaster = new DeliveryMasterModel();
            _delDetails = new DeliveryDetailsModel();
            _slsMaster = new SalesMasterModel();
            _slsDetails = new SalesDetailsModel();
        }
        #region constructor
        #endregion
        public List<DeliveryDetailsModel> GetDelDetailslst(long docNum, string custId="")
        {
            try
            {
                return _idbManager.Getdefaultcollection(_delDetails, string.Format("Sales.spGetDeliveryDetails {0},'{1}'", docNum, custId));
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public List<DeliveryMasterModel> GetDelMasterlst(string custId)
        {
            try
            {
                return _idbManager.Getdefaultcollection(_delMaster, string.Format(" '{0}'", custId));
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public List<DeliveryDetailsModel> GetSalesDetails(long sdocNum, string cusId)
        {
            try
            {
                return _idbManager.Getdefaultcollection(_delDetails, string.Format("Sales.spGetSalesDetails {0},'{1}'", sdocNum, cusId));
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public List<SalesDetailsModel> GetSalesDetailsImp(string sdocNum, string cusId)
        {
            try
            {
                return _idbManager.Getdefaultcollection(_slsDetails, "MapParameter_1", string.Format("Sales.spGetSalesDetailsImp '{0}','{1}'", sdocNum, cusId));
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public List<SalesMasterModel> GetSalesMasterlist(string custId)
        {
            try
            {
                return _idbManager.Getdefaultcollection(_slsMaster,string.Format("Sales.spGetOpenSalesMaster '{0}'", custId));
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public void SaveDelivery(List<DeliveryMasterModel> delmasterlst, List<DeliveryDetailsModel> deldetailslst)
        {
            try
            {
                foreach(DeliveryMasterModel _delmst in delmasterlst)
                {
                    _delmst.DDocNum = _idbManager.Viewdocnum(_delmst.SeriseNum);
                    foreach(DeliveryDetailsModel _deldtls in deldetailslst)
                    {
                        _deldtls.DtransId = _idbManager.PrimaryKey("DelDetails");
                        _deldtls.DocNum = _delmst.DDocNum;
                    }
                    _idbManager.Savecollection(delmasterlst, deldetailslst);
                    UpdateSalesOrder(deldetailslst);
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public void UpdateSalesOrder(List<DeliveryDetailsModel> deldetailslst)
        {
            try
            {
                foreach(DeliveryDetailsModel _item in deldetailslst)
                {
                    if (_item.BaseRef != null)
                        _item.Updated();
                }
                _idbManager.Savecollection(deldetailslst);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}
