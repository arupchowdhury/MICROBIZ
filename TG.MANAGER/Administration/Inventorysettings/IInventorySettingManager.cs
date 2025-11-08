using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TG.MODEL.Administration.Inventorysettings;

namespace TG.MANAGER.Inventory
{
    public interface IInventorySettingManager
    {
        void SaveItemType(List<ItemtypeMODEL> itemTypelist);
        List<ItemtypeMODEL> GetItemTypelist();
        ItemtypeMODEL GetItemTypeByName(string typeName);
        void SaveItemGroup(List<ItemgroupMODEL> itemGlist);
        List<ItemgroupMODEL> GetItemGlist();
        ItemgroupMODEL GetItemGroupName(string itemGroupname);
        object cboItemType();
        void SaveWH(List<WhMODEL> whlist);
        List<WhMODEL> GetWHList();
        WhMODEL GetWHByWHName(string whName);

    }
}
