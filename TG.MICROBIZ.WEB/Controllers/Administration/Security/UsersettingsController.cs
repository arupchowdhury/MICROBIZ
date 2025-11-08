using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TG.MANAGER.Administration.Security;
using TG.MICROBIZ.WEB.Authentication;
using TG.MODEL.Administration.Security;

namespace TG.MICROBIZ.WEB.Controllers.Administration.Security
{
    public class UsersettingsController : Controller
    {
        IUserinformationMANAGER _iuserinformationmanager;
        public UsersettingsController()
        {
            _iuserinformationmanager = new UserinformationMANAGER();
        }
        // GET: Usersettings
        [CustomActionFilter]
        public ActionResult Userinformation()
        {
            return View();
        }
        [HttpPost]
        public JsonResult Userinformation(UserinformationMODEL userinformationMODEL)
        {
            try
            {
                if (userinformationMODEL.SystemId == null)
                {
                    userinformationMODEL.Added();
                    userinformationMODEL.Admin = false;
                }
                    
                else
                    userinformationMODEL.Updated();

                _iuserinformationmanager.Saveuserinformation(new List<UserinformationMODEL> { userinformationMODEL });
                return Json("success");
            }
            catch (Exception ex)
            {

                return Json(ex.Message);
            }
        }

        public JsonResult JQUserlist()
        {
            try
            {
                return Json(_iuserinformationmanager.Getuserlist(),JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {

                throw;
            }
        }


        #region Permission
        [CustomActionFilter]
        public ActionResult Permission()
        {
            return View();
        }

        [HttpPost]
        public JsonResult MenuPermission(List<MenuPermissionModel> menuList, Int64 systemId)
        {
            try
            {
                foreach (MenuPermissionModel mitem in menuList)
                {
                    if (mitem.PermissionID == 0)
                    {
                        mitem.Added();
                        mitem.UserID = systemId;
                    }
                    else
                    {
                        mitem.Updated();
                    }
                }
                if (ModelState.IsValid)
                {
                    _iuserinformationmanager.SaveUserWiseMenu(menuList);
                    return Json("success");
                }
                else
                {
                    return Json("Model state is not valid.");
                }

            }
            catch (Exception ex)
            {
                return Json(ex.Message);                
            }
        }
        public JsonResult GetMenuList(String id)
        {
            try
            {
                return Json(_iuserinformationmanager.GetMenuPermissionList(id), JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        #endregion
    }
}