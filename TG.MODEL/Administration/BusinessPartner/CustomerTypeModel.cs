using TG.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace TG.MODEL.Administration.BusinessPartner
{
    public class CustomerTypeModel:BaseClass
    {


        private Int64 _TypeId;
        public Int64 TypeId
        {
            get { return _TypeId; }
            set { _TypeId = value; }
        }
        private string _TypeName;
        public string TypeName
        {
            get { return _TypeName; }
            set { _TypeName = value; }
        }
        private string _Prefix;
        public string Prefix
        {
            get { return _Prefix; }
            set { _Prefix = value; }
        }



        public override object[] SetParameter()
        {
            object[] arr = { };
            if (this.SetAdded)
            {
                arr = new object[] { _TypeId, _TypeName, _Prefix };
                this.SpName = "[Administration].[spSaveCUSTOMERTYPE]";
            }
            else if (this.SetUpdated)
            {
                arr = new object[] { _TypeId, _TypeName, _Prefix };
                this.SpName = "[Administration].[spUpdateCUSTOMERTYPE]";
            }
            else if (this.SetDeleted)
            {
                arr = new object[] { _TypeId };
                this.SpName = "[Administration].[spUpdateCUSTOMERTYPE]";
            }
            return arr;
        }



        public override object[] SetParm()
        {
            object[] arr = { };
            if (this.SetAdded)
            {
                arr = new object[] { new Dictionary<String, object> { { "TypeId", _TypeId }, { "TypeName", _TypeName }, { "Prefix", _Prefix } } };
                this.SpName = "[Administration].[spSaveCUSTOMERTYPE]";
            }
            else if (this.SetUpdated)
            {
                arr = new object[] { new Dictionary<String, object> { { "TypeId", _TypeId }, { "TypeName", _TypeName }, { "Prefix", _Prefix } } };
                this.SpName = "[Administration].[spUpdateCUSTOMERTYPE]";
            }
            else if (this.SetDeleted)
            {
                arr = new object[] { new Dictionary<String, object> { { "TypeId", _TypeId } } };
                this.SpName = "[Administration].[spDeleteCUSTOMERTYPE]";
            }
            return arr;
        }



        public override object MapParameter(IDataReader reader)
        {
            return new CustomerTypeModel
            {
                _TypeId = reader.GetInt64("TypeId"),
                _TypeName = reader.GetToString("TypeName"),
                _Prefix = reader.GetToString("Prefix"),
            };
        }
    }
}
