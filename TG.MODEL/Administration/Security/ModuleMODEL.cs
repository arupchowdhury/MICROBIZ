using TG.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace TG.MODEL.Administration.Security
{
    public class ModuleMODEL:BaseClass
    {


        private Int32 _Moduleid;
        public Int32 Moduleid
        {
            get { return _Moduleid; }
            set { _Moduleid = value; }
        }
        private string _Modulename;
        public string Modulename
        {
            get { return _Modulename; }
            set { _Modulename = value; }
        }
        private string _Displayname;
        public string Displayname
        {
            get { return _Displayname; }
            set { _Displayname = value; }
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
                arr = new object[] { _Moduleid, _Modulename, _Displayname, _Isactive, _Icon };
                this.SpName = "[Securities].[spSaveMODULE]";
            }
            else if (this.SetUpdated)
            {
                arr = new object[] { _Moduleid, _Modulename, _Displayname, _Isactive, _Icon };
                this.SpName = "[Securities].[spUpdateMODULE]";
            }
            else if (this.SetDeleted)
            {
                arr = new object[] { _Moduleid };
                this.SpName = "[Securities].[spUpdateMODULE]";
            }
            return arr;
        }



        public override object MapParameter(IDataReader reader)
        {
            return new ModuleMODEL
            {
                _Moduleid = reader.GetInt32("Moduleid"),
                _Modulename = reader.GetToString("Modulename"),
                _Displayname = reader.GetToString("Displayname"),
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
