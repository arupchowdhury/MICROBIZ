using TG.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace BGW.MODEL.Settings.Generalsettings
{
    public class PeriodstatusMODEL : BaseClass
    {


        private Int32 _Periodstatusid;
        public Int32 Periodstatusid
        {
            get { return _Periodstatusid; }
            set { _Periodstatusid = value; }
        }
        private string _Periodstatusname;
        public string Periodstatusname
        {
            get { return _Periodstatusname; }
            set { _Periodstatusname = value; }
        }



        public override object[] SetParameter()
        {
            object[] arr = { };
            if (this.SetAdded)
            {
                arr = new object[] { _Periodstatusid, _Periodstatusname };
                this.SpName = "[dbo].[spSavePeriodstatus]";
            }
            else if (this.SetUpdated)
            {
                arr = new object[] { _Periodstatusid, _Periodstatusname };
                this.SpName = "[dbo].[spUpdatePeriodstatus]";
            }
            else if (this.SetDeleted)
            {
                arr = new object[] { _Periodstatusid };
                this.SpName = "[dbo].[spUpdatePeriodstatus]";
            }
            return arr;
        }



        public override object MapParameter(IDataReader reader)
        {
            return new PeriodstatusMODEL
            {
                _Periodstatusid = reader.GetInt32("Periodstatusid"),
                _Periodstatusname = reader.GetToString("Periodstatusname"),
            };
        }

        public override object[] SetParm()
        {
            throw new NotImplementedException();
        }
    }
}
