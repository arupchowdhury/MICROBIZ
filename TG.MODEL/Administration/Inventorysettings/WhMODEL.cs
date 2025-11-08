using TG.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace TG.MODEL.Administration.Inventorysettings
{
    public class WhMODEL:BaseClass
    {


        private Int64? _Whouseid;
        public Int64? Whouseid
        {
            get { return _Whouseid; }
            set { _Whouseid = value; }
        }
        private string _Whouecode;
        public string Whouecode
        {
            get { return _Whouecode; }
            set { _Whouecode = value; }
        }
        private string _Whname;
        public string Whname
        {
            get { return _Whname; }
            set { _Whname = value; }
        }
        private string _Address;
        public string Address
        {
            get { return _Address; }
            set { _Address = value; }
        }



        public override object[] SetParameter()
        {
            object[] arr = { };
            if (this.SetAdded)
            {
                arr = new object[] { _Whouseid, _Whouecode, _Whname, _Address };
                this.SpName = "[Administration].[spSaveWHOUSE]";
            }
            else if (this.SetUpdated)
            {
                arr = new object[] { _Whouseid, _Whouecode, _Whname, _Address };
                this.SpName = "[Administration].[spUpdateWHOUSE]";
            }
            else if (this.SetDeleted)
            {
                arr = new object[] { _Whouseid };
                this.SpName = "[Administration].[spUpdateWHOUSE]";
            }
            return arr;
        }



        public override object MapParameter(IDataReader reader)
        {
            return new WhMODEL
            {
                _Whouseid = reader.GetInt64("Whouseid"),
                _Whouecode = reader.GetToString("Whouecode"),
                _Whname = reader.GetToString("Whname"),
                _Address = reader.GetToString("Address"),
            };
        }

        public override object[] SetParm()
        {
            throw new NotImplementedException();
        }
    }
}
