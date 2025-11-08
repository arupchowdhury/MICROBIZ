using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TG.MANAGER.Inventory;
using TG.MODEL.Administration.Inventorysettings;

namespace TG.MICROBIZ.WEB.Controllers.Inventory
{
    public class InventorysettingsController : Controller
    {
        #region Object declaration
        private readonly IInventorySettingManager _iinvManager;
        #endregion
        #region Constructor
        public InventorysettingsController()
            :this(new InventorySettingManager())
        {

        }
        public InventorysettingsController(IInventorySettingManager invManager)
        {
            this._iinvManager = invManager;
        }
        #endregion
        // GET: Inventorysettings
        public ActionResult Itemgroup()
        {
            ViewBag.ItemType = _iinvManager.cboItemType();
            return View();
        }
        [HttpPost]
        public JsonResult Itemgroup(ItemgroupMODEL itmGModel)
        {
            try
            {
                if (itmGModel.Itemgroupid == null)
                    itmGModel.Added();
                else
                    itmGModel.Updated();

                List<ItemgroupMODEL> itemGlist = new List<ItemgroupMODEL>();
                itemGlist.Add(itmGModel);
                if (ModelState.IsValid)
                {
                    _iinvManager.SaveItemGroup(itemGlist);
                    return Json("success");
                }
                else
                    return Json("error");
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }


        public ActionResult Itemtype()
        {
            return View();
        }
        [HttpPost]
        public JsonResult Itemtype(ItemtypeMODEL itemTypemodel)
        {
            try
            {
                if (itemTypemodel.Itemtypeid == null)
                    itemTypemodel.Added();
                else
                    itemTypemodel.Updated();

                List<ItemtypeMODEL> itemTypelist = new List<ItemtypeMODEL>();
                itemTypelist.Add(itemTypemodel);
                if (ModelState.IsValid)
                {
                    _iinvManager.SaveItemType(itemTypelist);
                    return Json("success");
                }
                else
                    return Json("error");
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public ActionResult Whouse()
        {
            return View();
        }

        [HttpPost]
        public JsonResult Whouse(WhMODEL whmodel)
        {
            try
            {
                if (whmodel.Whouseid == null)
                    whmodel.Added();
                else
                    whmodel.Updated();

                List<WhMODEL> whList = new List<WhMODEL>();
                whList.Add(whmodel);
                if (ModelState.IsValid)
                {
                    _iinvManager.SaveWH(whList);
                    return Json("success");
                }
                else
                    return Json("error");
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public JsonResult GetItemTypeList()
        {
            try
            {
                return Json(_iinvManager.GetItemTypelist(), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public JsonResult GetItmG()
        {
            try
            {
                return Json(_iinvManager.GetItemGlist(),JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public JsonResult GetWHList()
        {
            try
            {
                return Json(_iinvManager.GetWHList(), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        
    }
}