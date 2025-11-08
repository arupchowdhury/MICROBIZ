using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TG.MODEL.Administration.Generalsettings;

namespace TG.MANAGER.Administration.Generalsettings
{
    public interface IDocseriesMANAGER
    {
        void Savedocnumber(List<DocdetailsMODEL> docdetailslist);
        List<DocmasterMODEL> Getdocmasterlist();
        List<DocdetailsMODEL> Getdocdetailsbydocmaster(Int64 docmasterid);
        PeriodMODEL Getperiodbyperiodindecatorid(Int64 indecatorid);
        object VCboperiodindecator();
    }
}
