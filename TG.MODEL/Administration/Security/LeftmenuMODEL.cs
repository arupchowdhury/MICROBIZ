using TG.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace TG.MODEL.Administration.Security
{
    public class LeftmenuMODEL:BaseClass
    {


        private Int32 _Menuid;
        public Int32 Menuid
        {
            get { return _Menuid; }
            set { _Menuid = value; }
        }
        private Int32 _Moduleid;
        public Int32 Moduleid
        {
            get { return _Moduleid; }
            set { _Moduleid = value; }
        }
        private Int32 _Parentid;
        public Int32 Parentid
        {
            get { return _Parentid; }
            set { _Parentid = value; }
        }
        private string _Menuname;
        public string Menuname
        {
            get { return _Menuname; }
            set { _Menuname = value; }
        }
        private string _Menudisplayname;
        public string Menudisplayname
        {
            get { return _Menudisplayname; }
            set { _Menudisplayname = value; }
        }
        private string _Actionname;
        public string Actionname
        {
            get { return _Actionname; }
            set { _Actionname = value; }
        }
        private string _Controllername;
        public string Controllername
        {
            get { return _Controllername; }
            set { _Controllername = value; }
        }
        private bool _Isactive;
        public bool Isactive
        {
            get { return _Isactive; }
            set { _Isactive = value; }
        }
        private string _Icon;
        public string Icon
        {
            get { return _Icon; }
            set { _Icon = value; }
        }



        public override object[] SetParameter()
        {
            object[] arr = { };
            if (this.SetAdded)
            {
                arr = new object[] { _Menuid, _Moduleid, _Parentid, _Menuname, _Menudisplayname, _Actionname, _Controllername, _Isactive, _Icon };
                this.SpName = "[Securities].[spSaveLEFTMENU]";
            }
            else if (this.SetUpdated)
            {
                arr = new object[] { _Menuid, _Moduleid, _Parentid, _Menuname, _Menudisplayname, _Actionname, _Controllername, _Isactive, _Icon };
                this.SpName = "[Securities].[spUpdateLEFTMENU]";
            }
            else if (this.SetDeleted)
            {
                arr = new object[] { _Menuid };
                this.SpName = "[Securities].[spUpdateLEFTMENU]";
            }
            return arr;
        }



        public override object MapParameter(IDataReader reader)
        {
            return new LeftmenuMODEL
            {
                _Menuid = reader.GetInt32("Menuid"),
                _Moduleid = reader.GetInt32("Moduleid"),
                _Parentid = reader.GetInt32("Parentid"),
                _Menuname = reader.GetToString("Menuname"),
                _Menudisplayname = reader.GetToString("Menudisplayname"),
                _Actionname = reader.GetToString("Actionname"),
                _Controllername = reader.GetToString("Controllername"),
                _Isactive = reader.GetBoolean("Isactive"),
                _Icon = reader.GetToString("Icon"),
            };
        }

        public override object[] SetParm()
        {
            throw new NotImplementedException();
        }
    }
}
