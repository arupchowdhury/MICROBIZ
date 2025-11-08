using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TG.MODEL.Administration.Security;

namespace TG.MANAGER.Administration.Security
{
    public interface IUserinformationMANAGER
    {
        UserinformationMODEL Getlogininformation(string username, string password);
        List<UserinformationMODEL> Getuserlist();
        void Saveuserinformation(List<UserinformationMODEL> userList);        
       
        UserinformationMODEL GetUserByUserName(String userName);
        UserinformationMODEL GetUserByEmpCode(String empCode);


        List<MenuPermissionModel> GetMenuPermissionList(String id);
        void SaveUserWiseMenu(List<MenuPermissionModel> menulist);
        MenuPermissionModel GetValidUser(string UserName, string Controller, string Action);
        
    }
}
