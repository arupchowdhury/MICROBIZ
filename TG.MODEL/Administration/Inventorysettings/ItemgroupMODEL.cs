using TG.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace TG.MODEL.Administration.Inventorysettings
{
    public class ItemgroupMODEL:BaseClass
    {


        private Int64? _Itemgroupid;
        public Int64? Itemgroupid
        {
            get { return _Itemgroupid; }
            set { _Itemgroupid = value; }
        }
        private Int64 _Itemtypeid;
        public Int64 Itemtypeid
        {
            get { return _Itemtypeid; }
            set { _Itemtypeid = value; }
        }
        private string _Itemgroupname;
        public string Itemgroupname
        {
            get { return _Itemgroupname; }
            set { _Itemgroupname = value; }
        }
        private bool _Active;
        public bool Active
        {
            get { return _Active; }
            set { _Active = value; }
        }

        private string _ItemTypename;
        public string ItemTypename
        {
            get { return _ItemTypename; }
            set { _ItemTypename = value; }
        }

        public override object[] SetParameter()
        {
            object[] arr = { };
            if (this.SetAdded)
            {
                arr = new object[] { _Itemgroupid, _Itemtypeid, _Itemgroupname, _Active };
                this.SpName = "[Administration].[spSaveITEMGROUP]";
            }
            else if (this.SetUpdated)
            {
                arr = new object[] { _Itemgroupid, _Itemtypeid, _Itemgroupname, _Active };
                this.SpName = "[Administration].[spUpdateITEMGROUP]";
            }
            else if (this.SetDeleted)
            {
                arr = new object[] { _Itemgroupid };
                this.SpName = "[Administration].[spUpdateITEMGROUP]";
            }
            return arr;
        }



        public override object MapParameter(IDataReader reader)
        {
            return new ItemgroupMODEL
            {
                _Itemgroupid = reader.GetInt64("Itemgroupid"),
                _Itemtypeid = reader.GetInt64("Itemtypeid"),
                _Itemgroupname = reader.GetToString("Itemgroupname"),
                _Active = reader.GetBoolean("Active"),
                _ItemTypename = reader.GetToString("Itemtypename"),
            };
        }

        public override object[] SetParm()
        {
            throw new NotImplementedException();
        }
    }
}
