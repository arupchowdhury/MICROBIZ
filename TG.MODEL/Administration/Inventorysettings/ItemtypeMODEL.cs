using TG.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace TG.MODEL.Administration.Inventorysettings
{
    public class ItemtypeMODEL:BaseClass
    {


        private Int64? _Itemtypeid;
        public Int64? Itemtypeid
        {
            get { return _Itemtypeid; }
            set { _Itemtypeid = value; }
        }
        private string _Itemtypename;
        public string Itemtypename
        {
            get { return _Itemtypename; }
            set { _Itemtypename = value; }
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
                arr = new object[] { _Itemtypeid, _Itemtypename, _Active };
                this.SpName = "[Administration].[spSaveITEMTYPE]";
            }
            else if (this.SetUpdated)
            {
                arr = new object[] { _Itemtypeid, _Itemtypename, _Active };
                this.SpName = "[Administration].[spUpdateITEMTYPE]";
            }
            else if (this.SetDeleted)
            {
                arr = new object[] { _Itemtypeid };
                this.SpName = "[Administration].[spUpdateITEMTYPE]";
            }
            return arr;
        }



        public override object MapParameter(IDataReader reader)
        {
            return new ItemtypeMODEL
            {
                _Itemtypeid = reader.GetInt64("Itemtypeid"),
                _Itemtypename = reader.GetToString("Itemtypename"),
                _Active = reader.GetBoolean("Active"),
            };
        }

        public override object[] SetParm()
        {
            throw new NotImplementedException();
        }
    }
}
