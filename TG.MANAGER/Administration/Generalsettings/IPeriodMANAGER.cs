using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TG.MODEL.Administration.Generalsettings;

namespace TG.MANAGER.Administration.Generalsettings
{
    public interface IPeriodMANAGER
    {
        void Savepostingperiod(List<PeriodMODEL> periodlist);
        List<PeriodMODEL> Getperiodlist();
        PeriodMODEL Getperiodbyperiodcode(string periodcode);

        int Getsubperiodnumber(Int32 subperiod);
        object VCbosubperiod();
        object VCboperiodstatus();
        object VCboperiodindecator();
    }
}
