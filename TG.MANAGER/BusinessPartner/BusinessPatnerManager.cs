using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TG.DAL;
using TG.MODEL.Administration.BusinessPartner;
using TG.MODEL.BusinessPartner;

namespace TG.MANAGER.BusinessPartner
{
    public class BusinessPatnerManager : IBusinessPatnerManager
    {
        #region Bobject declaration
        private readonly IDBManager _idbManager;
        private readonly BusinessPartnerModel _bplModel;
        private readonly CustomerTypeModel _customerTypeModel;
        #endregion
        #region Constructor
        public BusinessPatnerManager()
            :this(new DBManager())
        {

        }
        public BusinessPatnerManager(IDBManager idbManager)
        {
            this._idbManager = idbManager;
            this._bplModel = new BusinessPartnerModel();
            this._customerTypeModel = new CustomerTypeModel();
        }
        #endregion
        public List<BusinessPartnerModel> BusinessPartnerList(long? itemType)
        {
            try
            {
                return _idbManager.Getdefaultcollection(_bplModel, string.Format("spGetBPList {0}", itemType));
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public object cboCustomerType()
        {
            try
            {
                return _idbManager.PopulatecomboBox(string.Format("SELECT * FROM Administration.CUSTOMERTYPE"), "TypeId", "TypeName", "--select customer type--");
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public BusinessPartnerModel GetBPData(long Sid)
        {
            try
            {
                return _idbManager.Singlecollection(_bplModel, string.Format(" {0}", Sid));
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public CustomerTypeModel GetCodePrefix(string typeId)
        {
            try
            {
                Dictionary<String, object> parm = new Dictionary<string, object> { { "TypeId", Convert.ToInt64(typeId) } };
                return _idbManager.Singlecollection(_customerTypeModel, "[Administration].[spGetCodePrefixByTypeId]", parm);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public void SaveBusinessPartner(List<BusinessPartnerModel> bplist)
        {
            try
            {
                foreach(BusinessPartnerModel _item in bplist)
                {
                    if (_item.Sid == null)
                    {
                        _item.Sid = _idbManager.PrimaryKey("BPMaster");
                        if(_item.CustomerType==1)
                            _item.CustomerId = _item.Prefix + _idbManager.PrimaryKey("CustomerCode");
                        else if(_item.CustomerType==2)
                            _item.CustomerId = _item.Prefix + _idbManager.PrimaryKey("VendorCode");
                    }
                       
                }
                _idbManager.SavecollectionV_2(bplist);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}
