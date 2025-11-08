using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TG.MODEL.Administration.Security;

namespace TG.MANAGER.Administration.Security
{
    public interface IAdminpanelMANAGER
    {
        List<ModuleMODEL> Populatemodule();
        List<LeftmenuMODEL> Populateleftmenu(Int32 moduleid);        
    }
}
