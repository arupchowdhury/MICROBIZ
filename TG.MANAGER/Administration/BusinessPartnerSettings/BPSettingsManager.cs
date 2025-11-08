using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TG.DAL;
using TG.MODEL.Administration.BusinessPartner;

namespace TG.MANAGER.Administration.BusinessPartnerSettings
{
    
    public class BPSettingsManager : IBPSettingsManager
    {
        #region Bobject declaration
        private readonly IDBManager _idbManager;
        private readonly BusinessPartnerTypeModel _bptypeModel;
        #endregion
        #region Constructor
        public BPSettingsManager()
            :this(new DBManager())
        {

        }
        public BPSettingsManager(IDBManager idbManager)
        {
            this._idbManager = idbManager;
            this._bptypeModel = new BusinessPartnerTypeModel();
        }
        #endregion
        public object cboCustomerType()
        {
            try
            {
                return _idbManager.PopulatecomboBox(string.Format("SELECT * FROM Administration.CUSTOMERTYPE"), "Itemgroupid", "Itemgroupname", "--select customer type--");
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}
