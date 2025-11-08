using TG.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace TG.MODEL.Administration.Generalsettings
{
    public class SubperiodMODEL:BaseClass
    {


        private Int32 _Subperiodid;
        public Int32 Subperiodid
        {
            get { return _Subperiodid; }
            set { _Subperiodid = value; }
        }
        private string _Subperiodname;
        public string Subperiodname
        {
            get { return _Subperiodname; }
            set { _Subperiodname = value; }
        }
        private Int32 _Subperiodnumber;
        public Int32 Subperiodnumber
        {
            get { return _Subperiodnumber; }
            set { _Subperiodnumber = value; }
        }



        public override object[] SetParameter()
        {
            object[] arr = { };
            if (this.SetAdded)
            {
                arr = new object[] { _Subperiodid, _Subperiodname, _Subperiodnumber };
                this.SpName = "[Financial].[spSaveSUBPERIOD]";
            }
            else if (this.SetUpdated)
            {
                arr = new object[] { _Subperiodid, _Subperiodname, _Subperiodnumber };
                this.SpName = "[Financial].[spUpdateSUBPERIOD]";
            }
            else if (this.SetDeleted)
            {
                arr = new object[] { _Subperiodid };
                this.SpName = "[Financial].[spUpdateSUBPERIOD]";
            }
            return arr;
        }



        public override object MapParameter(IDataReader reader)
        {
            return new SubperiodMODEL
            {
                _Subperiodid = reader.GetInt32("Subperiodid"),
                _Subperiodname = reader.GetToString("Subperiodname"),
                _Subperiodnumber = reader.GetInt32("Subperiodnumber"),
            };
        }

        public override object[] SetParm()
        {
            throw new NotImplementedException();
        }
    }
}
