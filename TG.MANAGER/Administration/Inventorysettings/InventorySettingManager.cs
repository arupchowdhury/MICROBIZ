using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TG.DAL;
using TG.MODEL.Administration.Inventorysettings;

namespace TG.MANAGER.Inventory
{
    public class InventorySettingManager : IInventorySettingManager
    {
        #region Object declaration
        private readonly IDBManager _idbManager;
        private readonly ItemtypeMODEL _itmTypemodel;
        private readonly ItemgroupMODEL _itmGmodel;
        private readonly WhMODEL _whModel;
        #endregion
        #region Constructor 
        public InventorySettingManager()
            :this(new DBManager())
        {

        }
        public InventorySettingManager(IDBManager idbManager)
        {
            this._idbManager = idbManager;
            this._itmTypemodel = new ItemtypeMODEL();
            this._itmGmodel = new ItemgroupMODEL();
            this._whModel = new WhMODEL();            
        }

        public object cboItemType()
        {
            try
            {
                return _idbManager.PopulatecomboBox(string.Format("SELECT * FROM [Administration].[ITEMTYPE]"), "Itemtypeid", "Itemtypename", "--select item type--");
            }
            catch (Exception)
            {

                throw;
            }
        }
        #endregion
        public List<ItemgroupMODEL> GetItemGlist()
        {
            try
            {
                return _idbManager.Getdefaultcollection(_itmGmodel, string.Format("[Administration].[spGetItmGroup]"));
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public ItemgroupMODEL GetItemGroupName(string itemGroupname)
        {
            try
            {
                return _idbManager.Singlecollection(_itmGmodel, string.Format(" '{0}'", itemGroupname));
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public ItemtypeMODEL GetItemTypeByName(string typeName)
        {
            try
            {
                return _idbManager.Singlecollection(_itmTypemodel, string.Format(" '{0}'", typeName));
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public List<ItemtypeMODEL> GetItemTypelist()
        {
            try
            {
                return _idbManager.Getdefaultcollection(_itmTypemodel, string.Format("SELECT * FROM [Administration].[ITEMTYPE]"));
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public WhMODEL GetWHByWHName(string whName)
        {
            try
            {
                return _idbManager.Singlecollection(_whModel, string.Format(" '{0}'", whName));
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public List<WhMODEL> GetWHList()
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

        public void SaveItemGroup(List<ItemgroupMODEL> itemGlist)
        {
            try
            {
                foreach (ItemgroupMODEL item in itemGlist)
                {
                    if (item.Itemgroupid == null)
                    {
                        item.Itemgroupid = _idbManager.PrimaryKey("ItemG");
                    }
                }
                _idbManager.Savecollection(itemGlist);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public void SaveItemType(List<ItemtypeMODEL> itemTypelist)
        {
            try
            {
                foreach(ItemtypeMODEL item in itemTypelist)
                {
                    if (item.Itemtypeid == null)
                    {
                        item.Itemtypeid = _idbManager.PrimaryKey("ItemType");
                    }
                }
                _idbManager.Savecollection(itemTypelist);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public void SaveWH(List<WhMODEL> whlist)
        {
            try
            {
                foreach (WhMODEL item in whlist)
                {
                    if (item.Whouseid == null)
                    {
                        item.Whouseid = _idbManager.PrimaryKey("WH");
                    }
                }
                _idbManager.Savecollection(whlist);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}
