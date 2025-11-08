using TG.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace TG.MODEL.Administration.Inventorysettings
{
    public class ItemgroupaccounttagMODEL:BaseClass
    {


        private Int64 _Accounttagid;
        public Int64 Accounttagid
        {
            get { return _Accounttagid; }
            set { _Accounttagid = value; }
        }
        private Int64 _Itemgroupid;
        public Int64 Itemgroupid
        {
            get { return _Itemgroupid; }
            set { _Itemgroupid = value; }
        }
        private string _Accountcode;
        public string Accountcode
        {
            get { return _Accountcode; }
            set { _Accountcode = value; }
        }
        private string _Accountname;
        public string Accountname
        {
            get { return _Accountname; }
            set { _Accountname = value; }
        }



        public override object[] SetParameter()
        {
            object[] arr = { };
            if (this.SetAdded)
            {
                arr = new object[] { _Accounttagid, _Itemgroupid, _Accountcode, _Accountname };
                this.SpName = "[Administration].[spSaveITEMGROUPACCOUNTTAG]";
            }
            else if (this.SetUpdated)
            {
                arr = new object[] { _Accounttagid, _Itemgroupid, _Accountcode, _Accountname };
                this.SpName = "[Administration].[spUpdateITEMGROUPACCOUNTTAG]";
            }
            else if (this.SetDeleted)
            {
                arr = new object[] { _Accounttagid };
                this.SpName = "[Administration].[spUpdateITEMGROUPACCOUNTTAG]";
            }
            return arr;
        }



        public override object MapParameter(IDataReader reader)
        {
            return new ItemgroupaccounttagMODEL
            {
                _Accounttagid = reader.GetInt64("Accounttagid"),
                _Itemgroupid = reader.GetInt64("Itemgroupid"),
                _Accountcode = reader.GetToString("Accountcode"),
                _Accountname = reader.GetToString("Accountname"),
            };
        }

        public override object[] SetParm()
        {
            throw new NotImplementedException();
        }
    }
}
