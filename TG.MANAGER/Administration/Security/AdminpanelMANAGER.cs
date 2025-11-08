using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TG.DAL;
using TG.MODEL.Administration.Security;

namespace TG.MANAGER.Administration.Security
{
    public class AdminpanelMANAGER : IAdminpanelMANAGER
    {
        private readonly IDBManager _conanager;
        private readonly ModuleMODEL _moulemodel;
        private readonly LeftmenuMODEL _leftmenumodel;
        public AdminpanelMANAGER()
        {
            _conanager = new DBManager();
            _moulemodel = new ModuleMODEL();
            _leftmenumodel = new LeftmenuMODEL();
        }
        public List<ModuleMODEL> Populatemodule()
        {
            try
            {
                //var list = _conanager.Getdefaultcollection(_moulemodel, string.Format("SELECT * FROM [Securities].[MODULE] WHERE Isactive=1"));
                return _conanager.Getdefaultcollection(_moulemodel, string.Format("SELECT * FROM [Securities].[MODULE] WHERE Isactive=1"));
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public List<LeftmenuMODEL> Populateleftmenu(Int32 moduleid)
        {
            try
            {
                return _conanager.Getdefaultcollection(_leftmenumodel, string.Format("SELECT * FROM [Securities].[LEFTMENU] WHERE Isactive=1 AND Moduleid={0} ", moduleid));
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        
    }
}
