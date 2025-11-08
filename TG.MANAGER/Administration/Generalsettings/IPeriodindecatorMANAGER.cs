using BGW.MODEL.Settings.Generalsettings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TG.MANAGER.Administration.Generalsettings
{
    public interface IPeriodindecatorMANAGER
    {
        void Saveperiodindecator(List<PeriodindecatorMODEL> periodindecatorlist);
        List<PeriodindecatorMODEL> Getperiodindecatorlist();
        PeriodindecatorMODEL Getperiodindecatorbycode(string indecatorcode);
    }
}
