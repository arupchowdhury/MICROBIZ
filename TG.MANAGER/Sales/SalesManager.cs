using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TG.DAL;
using TG.MODEL.SalesAR;

namespace TG.MANAGER.Sales
{
    public class SalesManager : ISalesManager
    {
        #region object declaration
        private readonly IDBManager _idbManager;
        private readonly SalesMasterModel _salesMmodel;
        private readonly SalesDetailsModel _salesDmodel;
        #endregion
        #region Constructor
        public SalesManager()
            :this(new DBManager())
        {

        }
        public SalesManager(IDBManager idbManager)
        {
            this._idbManager = idbManager;
            this._salesMmodel = new SalesMasterModel();
            this._salesDmodel = new SalesDetailsModel();
        }
        #endregion
        public List<SalesMasterModel> GetSalesList(string bpCode, DateTime docDate)
        {
            try
            {
                return _idbManager.Getdefaultcollection(_salesMmodel, string.Format("Sales.spGetSalesMasterList '{0}','{1}'", bpCode, docDate.ToString(Static._dateformatedefault)));
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public List<SalesDetailsModel> SalesDetails(long docNum)
        {
            try
            {
                return _idbManager.Getdefaultcollection(_salesDmodel, string.Format("Sales.spGetSalesOrderDList {0}", docNum));
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public void SaveSalesOrder(List<SalesMasterModel> salesMlist, List<SalesDetailsModel> salesDlist)
        {
            try
            {
                foreach(SalesMasterModel _smitem in salesMlist)
                {
                    if (_smitem.Sid == null) {
                        _smitem.SDocNum = _idbManager.Viewdocnum(_smitem.SeriseNum);
                        _smitem.Sid = _idbManager.PrimaryKey("SalesMaster");
                    }
                    foreach(SalesDetailsModel _sdlist in salesDlist)
                    {
                        if (_sdlist.StransId == null)
                        {
                            _sdlist.StransId = _idbManager.PrimaryKey("SalesDetails");
                        }                        
                        _sdlist.DocNum = _smitem.SDocNum;                       
                    }
                }
                _idbManager.Savecollection(salesMlist, salesDlist);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}
