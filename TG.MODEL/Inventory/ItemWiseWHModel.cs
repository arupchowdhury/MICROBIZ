using TG.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace TG.MODEL.Inventory
{
    public class ItemWiseWHModel:BaseClass
    {


        private Int64? _Systemid;
        public Int64? Systemid
        {
            get { return _Systemid; }
            set { _Systemid = value; }
        }
        private Int64? _Itemid;
        public Int64? Itemid
        {
            get { return _Itemid; }
            set { _Itemid = value; }
        }
        private string _Itemcode;
        public string Itemcode
        {
            get { return _Itemcode; }
            set { _Itemcode = value; }
        }
        private Int64 _Whouseid;
        public Int64 Whouseid
        {
            get { return _Whouseid; }
            set { _Whouseid = value; }
        }
        private string _Whousecode;
        public string Whousecode
        {
            get { return _Whousecode; }
            set { _Whousecode = value; }
        }
        private string _Whname;
        public string Whname
        {
            get { return _Whname; }
            set { _Whname = value; }
        }
        private bool _Default;
        public bool Default
        {
            get { return _Default; }
            set { _Default = value; }
        }



        public override object[] SetParameter()
        {
            object[] arr = { };
            if (this.SetAdded)
            {
                arr = new object[] { _Systemid, _Itemid, _Itemcode, _Whouseid, _Whousecode, _Whname, _Default };
                this.SpName = "[Inventory].[spSaveITEMWISEWHOUSE]";
            }
            else if (this.SetUpdated)
            {
                arr = new object[] { _Systemid, _Itemid, _Itemcode, _Whouseid, _Whousecode, _Whname, _Default };
                this.SpName = "[Inventory].[spUpdateITEMWISEWHOUSE]";
            }
            else if (this.SetDeleted)
            {
                arr = new object[] { _Systemid };
                this.SpName = "[Inventory].[spUpdateITEMWISEWHOUSE]";
            }
            return arr;
        }



        public override object MapParameter(IDataReader reader)
        {
            return new ItemWiseWHModel
            {
                _Systemid = reader.GetInt64("Systemid"),
                _Itemid = reader.GetInt64("Itemid"),
                _Itemcode = reader.GetToString("Itemcode"),
                _Whouseid = reader.GetInt64("Whouseid"),
                _Whousecode = reader.GetToString("Whousecode"),
                _Whname = reader.GetToString("Whname"),
                _Default = reader.GetBoolean("Default"),
            };
        }

        public override object[] SetParm()
        {
            throw new NotImplementedException();
        }
    }
}
