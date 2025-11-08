using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TG.MODEL.Administration.Generalsettings;

namespace TG.MANAGER.Common
{
    public interface ICommonMethodManager
    {
        String HtmlTable();
        String HtmlTableBP();
        PeriodMODEL FindPeriodObj(String postingDate);
        
    }
}
