using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TG.DAL;
using TG.MODEL.Administration.Security;

namespace TG.MANAGER.Administration.Security
{
    public class UserinformationMANAGER : IUserinformationMANAGER
    {
        #region Object declearation
        private readonly IDBManager _idbmanager;
        private readonly UserinformationMODEL _userinformationmodel;
        private readonly MenuPermissionModel _permission;
        #endregion
        public UserinformationMANAGER():this(new DBManager())
        {
            
        }

        public UserinformationMANAGER(IDBManager idbmanager)
        {
            this._idbmanager = idbmanager;
            _userinformationmodel = new UserinformationMODEL();
            _permission = new MenuPermissionModel();
        }
        public UserinformationMODEL Getlogininformation(string username, string password)
        {
            try
            {
                return _idbmanager.Singlecollection(_userinformationmodel, string.Format("SELECT * FROM [Securities].[USERINFORMATION] WHERE Username='{0}' AND Password='{1}'", username,password));
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public List<MenuPermissionModel> GetMenuPermissionList(String id)
        {
            try
            {
                string sql = String.Format("[Securities].[spGetMenulistByUserID] {0}", Convert.ToInt64(id));
                return _idbmanager.Getdefaultcollection(_permission, sql);
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }

        public UserinformationMODEL GetUserByEmpCode(string empCode)
        {
            try
            {
                return _idbmanager.Singlecollection(_userinformationmodel, string.Format("SELECT * FROM [Securities].[USERINFORMATION] WHERE EmployeCode='{0}'", empCode));
            }
            catch (Exception)
            {

                throw;
            }
        }

        public UserinformationMODEL GetUserByUserName(string userName)
        {
            try
            {
                return _idbmanager.Singlecollection(_userinformationmodel, string.Format("SELECT * FROM [Securities].[USERINFORMATION] WHERE Username='{0}'",userName));
            }
            catch (Exception)
            {

                throw;
            }
        }

        public List<UserinformationMODEL> Getuserlist()
        {
            try
            {
                return _idbmanager.Getdefaultcollection(_userinformationmodel, string.Format("SELECT * FROM [Securities].[USERINFORMATION]"));
            }
            catch (Exception)
            {

                throw;
            }
        }

        public MenuPermissionModel GetValidUser(string SystemId, string Controller, string Action)
        {
            try
            {
                string sql = String.Format("[Securities].[spValidateUser] '{0}','{1}','{2}'", SystemId, Controller, Action);
                return _idbmanager.Singlecollection(_permission, "MapParameter_1", sql);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public void Saveuserinformation(List<UserinformationMODEL> userList)
        {
            try
            {
                foreach (UserinformationMODEL item in userList)
                {
                    if (item.SystemId == null)
                        item.SystemId = _idbmanager.PrimaryKey("UserTable");
                }
                _idbmanager.SavecollectionV_2(userList);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public void SaveUserWiseMenu(List<MenuPermissionModel> menulist)
        {
            try
            {
                foreach (MenuPermissionModel item in menulist)
                {
                    if (item.PermissionID == 0)
                        item.PermissionID = _idbmanager.PrimaryKey("Permission");
                }
                _idbmanager.SavecollectionV_2(menulist);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}
