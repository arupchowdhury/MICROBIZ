using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TG.MANAGER.Inventory;
using TG.MODEL.Inventory;

namespace TG.MICROBIZ.WEB.Controllers.Inventory
{
    public class ItemmasterController : Controller
    {
        #region Object declaration
        private readonly IItemmasterManager _iitemMasterManager;
        #endregion
        #region Constructor
        public ItemmasterController()
            :this(new ItemmasterManager())
        {

        }
        public ItemmasterController(IItemmasterManager iitemMasterManager)
        {
            this._iitemMasterManager = iitemMasterManager;
        }
        #endregion
        public ActionResult Itemmasterdata()
        {
            ViewBag.ItemType = _iitemMasterManager.cboItemType();
            ViewBag.ItmG = _iitemMasterManager.cboItemGroup(0);
            return View();
        }
        [HttpPost]
        public JsonResult ItemmasterdataPost(ItemmasterMODEL itemModel, List<ItemWiseWHModel> itmWh)
        {
            try
            {
                if (_iitemMasterManager.GetItemMaster(itemModel.Itemcode) != null)
                    return Json("error");
                if (itemModel.Itemid == null)
                    itemModel.Added();
                else
                    itemModel.Updated();

                foreach(ItemWiseWHModel _itmwh in itmWh)
                {
                    if (_itmwh.Systemid == null)
                        _itmwh.Added();
                    else
                        _itmwh.Updated();
                }

                List<ItemmasterMODEL> _itemlist = new List<ItemmasterMODEL>();
                _itemlist.Add(itemModel);
                //if (ModelState.IsValid)
                //{
                //    _iitemMasterManager.SaveItemMaster(_itemlist, itmWh);
                //    return Json("success");
                //}
                //else
                //    return Json("error");

                _iitemMasterManager.SaveItemMaster(_itemlist, itmWh);
                return Json("success");
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public JsonResult cboItemG(Int64 itmTypeid)
        {
            try
            {
                return Json(_iitemMasterManager.cboItemGroup(itmTypeid));
            }
            catch (Exception ex) 
            {

                throw ex;
            }
        }
        public JsonResult GetItemList()
        {
            try
            {
                return Json(_iitemMasterManager.GetItemMasterList(), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public JsonResult GetWHByItem(string itmCode)
        {
            try
            {
                return Json(_iitemMasterManager.GetWHList(itmCode),JsonRequestBehavior.AllowGet);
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
                return Json(_iitemMasterManager.GetWHListAll(), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public JsonResult GetItemMaster(string itmCode)
        {
            try
            {
                return Json(_iitemMasterManager.GetItemMaster(itmCode), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public JsonResult GetItemType()
        {
            try
            {
                return Json(_iitemMasterManager.cboItemType(),JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        
    }
}