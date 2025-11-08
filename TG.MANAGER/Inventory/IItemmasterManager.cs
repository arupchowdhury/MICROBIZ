using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TG.MODEL.Administration.Inventorysettings;
using TG.MODEL.Inventory;

namespace TG.MANAGER.Inventory
{
    public interface IItemmasterManager
    {
        void SaveItemMaster(List<ItemmasterMODEL> itmlist, List<ItemWiseWHModel> whList);
        List<ItemmasterMODEL> GetItemMasterList();
        ItemmasterMODEL GetItemMaster(String itemCode);
        List<ItemWiseWHModel> GetWHList(String itemCode);
        List<WhMODEL> GetWHListAll();
        object cboItemType();
        object cboItemGroup(Int64 itemTypeId);
        
    }
}
