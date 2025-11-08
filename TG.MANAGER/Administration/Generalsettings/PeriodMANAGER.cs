using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TG.DAL;
using TG.MODEL.Administration.Generalsettings;

namespace TG.MANAGER.Administration.Generalsettings
{
    public class PeriodMANAGER : IPeriodMANAGER
    {
        private readonly IDBManager _idbmanager;
        private readonly PeriodMODEL _periodmodel;
        private readonly SubperiodMODEL _subperiodmodel;

        public PeriodMANAGER():this(new DBManager())
        {

        }

        public PeriodMANAGER(IDBManager idbmanager)
        {
            this._idbmanager = idbmanager;
            _periodmodel = new PeriodMODEL();
            _subperiodmodel = new SubperiodMODEL();
        }
        public PeriodMODEL Getperiodbyperiodcode(string periodcode)
        {
            try
            {
                return _idbmanager.Singlecollection(_periodmodel, string.Format("'{0}'", periodcode));
            }
            catch (Exception)
            {

                throw;
            }
        }

        public List<PeriodMODEL> Getperiodlist()
        {
            try
            {
                return _idbmanager.Getdefaultcollection(_periodmodel, string.Format("SELECT * FROM [Administration].[POSTINGPERIOD]"));
            }
            catch (Exception)
            {

                throw;
            }
        }

        public int Getsubperiodnumber(int subperiod)
        {
            try
            {
                var _subperiod = _idbmanager.Singlecollection(_subperiodmodel, string.Format("[Financial].[spGetsubperiodbySubperiodid] {0}", subperiod));
                return _subperiod.Subperiodnumber;
            }
            catch (Exception)
            {

                throw;
            }
        }

        public void Savepostingperiod(List<PeriodMODEL> periodlist)
        {
            try
            {
                foreach (PeriodMODEL periodmodel in periodlist)
                {
                    if (periodmodel.Sid == null)
                        periodmodel.Sid = _idbmanager.PrimaryKey("Postingperiod");
                }
                _idbmanager.Savecollection(periodlist);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public object VCboperiodindecator()
        {
            try
            {
                return _idbmanager.PopulatecomboBox("SELECT * FROM [Administration].[PERIODINDECTOR] WHERE Active=1", "Periodindecatorid", "Periodindecatorcode", "--Select Period Indicator--");
            }
            catch (Exception)
            {

                throw;
            }
        }

        public object VCboperiodstatus()
        {
            try
            {
                return _idbmanager.PopulatecomboBox("SELECT * FROM [Financial].[PERIODSTATUS]", "Periodstatusid", "Periodstatusname", "--Select Period Status--");
            }
            catch (Exception)
            {

                throw;
            }
        }

        public object VCbosubperiod()
        {
            try
            {
                return _idbmanager.PopulatecomboBox("SELECT * FROM [Financial].[SUBPERIOD]", "Subperiodid", "Subperiodname", "--Select Subperiod--");
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
