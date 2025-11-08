using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BGW.MODEL.Settings.Generalsettings;
using TG.DAL;

namespace TG.MANAGER.Administration.Generalsettings
{
    public class PeriodindecatorMANAGER : IPeriodindecatorMANAGER
    {

        #region Object declaration
        private readonly IDBManager _idbmanager;
        private readonly PeriodindecatorMODEL _indecatormodel;
        #endregion
        public PeriodindecatorMANAGER()
            : this(new DBManager())
        {

        }
        public PeriodindecatorMANAGER(IDBManager idbmanager)
        {
            this._idbmanager = idbmanager;
            _indecatormodel = new PeriodindecatorMODEL();
        }
        
        public void Saveperiodindecator(List<PeriodindecatorMODEL> periodindecatorlist)
        {
            try
            {
                foreach (PeriodindecatorMODEL indecatormodel in periodindecatorlist)
                {
                    if (indecatormodel.Periodindecatorid == null)
                        indecatormodel.Periodindecatorid = _idbmanager.PrimaryKey("Periodindecator");
                }
                _idbmanager.Savecollection(periodindecatorlist);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public PeriodindecatorMODEL Getperiodindecatorbycode(string indecatorcode)
        {
            try
            {
                return _idbmanager.Singlecollection(_indecatormodel, string.Format("[Administration].[spGetperiodindecatorbycode] '{0}'", indecatorcode));
            }
            catch (Exception)
            {

                throw;
            }
        }

        public List<PeriodindecatorMODEL> Getperiodindecatorlist()
        {
            try
            {
                return _idbmanager.Getdefaultcollection(_indecatormodel, string.Format("[Administration].[spGetperiodindecator]"));
            }
            catch (Exception)
            {

                throw;
            }
        }

    }
}
