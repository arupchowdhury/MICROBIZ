using TG.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.ComponentModel;

namespace BGW.MODEL.Settings.Generalsettings
{
    public class PeriodindecatorMODEL : BaseClass
    {


        private Int64? _Periodindecatorid;
        [Browsable(true)]
        [DisplayName("Indicator Id")]
        public Int64? Periodindecatorid
        {
            get { return _Periodindecatorid; }
            set { _Periodindecatorid = value; }
        }
        private string _Periodindecatorcode;
        [Browsable(true)]
        [DisplayName("Indicator Code")]
        public string Periodindecatorcode
        {
            get { return _Periodindecatorcode; }
            set { _Periodindecatorcode = value; }
        }
        private bool _Active;
        public bool Active
        {
            get { return _Active; }
            set { _Active = value; }
        }



        public override object[] SetParameter()
        {
            object[] arr = { };
            if (this.SetAdded)
            {
                arr = new object[] { _Periodindecatorid, _Periodindecatorcode, _Active };
                this.SpName = "[Administration].[spSavePERIODINDECTOR]";
            }
            else if (this.SetUpdated)
            {
                arr = new object[] { _Periodindecatorid, _Periodindecatorcode, _Active };
                this.SpName = "[Administration].[spUpdatePERIODINDECTOR]";
            }
            else if (this.SetDeleted)
            {
                arr = new object[] { _Periodindecatorid };
                this.SpName = "[Administration].[spUpdatePERIODINDECTOR]";
            }
            return arr;
        }




        public override object MapParameter(IDataReader reader)
        {
            return new PeriodindecatorMODEL
            {
                _Periodindecatorid = reader.GetInt64("Periodindecatorid"),
                _Periodindecatorcode = reader.GetToString("Periodindecatorcode"),
                _Active = reader.GetBoolean("Active"),
            };
        }

        public override object[] SetParm()
        {
            throw new NotImplementedException();
        }
    }
}
