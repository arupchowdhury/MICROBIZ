using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TG.DAL;
using TG.MODEL.Administration.Inventorysettings;
using TG.MODEL.Inventory;

namespace TG.MANAGER.Inventory
{
    public class ItemmasterManager : IItemmasterManager
    {
        #region Object Declaration
        private readonly IDBManager _idbManager;
        private readonly ItemmasterMODEL _itmMaster;
        private readonly WhMODEL _whModel;
        private readonly ItemgroupMODEL _itmG;
        private readonly ItemtypeMODEL _itmType;
        private readonly ItemWiseWHModel _itmWiseWH;
        #endregion

        #region Constructor
        public ItemmasterManager()
            :this(new DBManager())
        {

        }
        public ItemmasterManager(IDBManager idbManager)
        {
            this._idbManager = idbManager;
            this._itmMaster = new ItemmasterMODEL();
            this._whModel = new WhMODEL();
            this._itmG = new ItemgroupMODEL();
            this._itmType = new ItemtypeMODEL();
            this._itmWiseWH = new ItemWiseWHModel();
        }
        #endregion

        #region Combobox
        public object cboItemGroup(long itemTypeId)
        {
            try
            {
                return _idbManager.PopulatecomboBox(string.Format("SELECT * FROM Administration.ITEMGROUP WHERE Itemtypeid={0}",itemTypeId), "Itemgroupid", "Itemgroupname", "--select item group--");
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        
        public object cboItemType()
        {
            try
            {
                return _idbManager.PopulatecomboBox(string.Format("SELECT * FROM [Administration].[ITEMTYPE]"), "Itemtypeid", "Itemtypename", "--select item type--");
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        #endregion

        #region Get Date
        public ItemmasterMODEL GetItemMaster(string itemCode)
        {
            try
            {
                return _idbManager.Singlecollection(_itmMaster, string.Format("spGetItemMasterByCode '{0}'", itemCode));
            }
            catch (Exception ex)
            {

                throw ex;
            }            
        }

        public List<ItemmasterMODEL> GetItemMasterList()
        {
            try
            {
                return _idbManager.Getdefaultcollection(_itmMaster, string.Format("SELECT * FROM Inventory.ITEMMASTERDATA"));
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public List<ItemWiseWHModel> GetWHList(string itemCode)
        {
            try
            {
                return _idbManager.Getdefaultcollection(_itmWiseWH, string.Format("spGetItmWiseWH '{0}'",itemCode));
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public List<WhMODEL> GetWHListAll()
        {
            try
            {
                return _idbManager.Getdefaultcollection(_whModel, string.Format("SELECT * FROM Administration.WHOUSE"));
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        #endregion

        #region Save

        public void SaveItemMaster(List<ItemmasterMODEL> itmlist, List<ItemWiseWHModel> whList)
        {
            try
            {
                foreach(ItemmasterMODEL itemM in itmlist)
                {
                    if (itemM.Itemid == null)
                    {
                        itemM.Itemid = _idbManager.PrimaryKey("ItemMaster");
                    }

                    foreach(ItemWiseWHModel itemW in whList)
                    {
                        if (itemW.Systemid == null)
                        {
                            itemW.Systemid = _idbManager.PrimaryKey("ItmWHouse");
                            itemW.Itemid = itemM.Itemid;
                            itemW.Itemcode = itemM.Itemcode;
                        }
                        else
                        {
                            itemW.Itemid = itemM.Itemid;
                            itemW.Itemcode = itemM.Itemcode;
                        }
                    }
                }

                _idbManager.Savecollection(itmlist, whList);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        #endregion
    }
}
