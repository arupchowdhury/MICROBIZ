using TG.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace TG.MODEL.Administration.BusinessPartner
{
    public class BusinessPartnerTypeModel:BaseClass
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



        public override object[] SetParameter()
        {
            object[] arr = { };
            if (this.SetAdded)
            {
                arr = new object[] { _TypeId, _TypeName };
                this.SpName = "[Administration].[spSaveCUSTOMERTYPE]";
            }
            else if (this.SetUpdated)
            {
                arr = new object[] { _TypeId, _TypeName };
                this.SpName = "[Administration].[spUpdateCUSTOMERTYPE]";
            }
            else if (this.SetDeleted)
            {
                arr = new object[] { _TypeId };
                this.SpName = "[Administration].[spUpdateCUSTOMERTYPE]";
            }
            return arr;
        }



        public override object MapParameter(IDataReader reader)
        {
            return new BusinessPartnerTypeModel
            {
                _TypeId = reader.GetInt64("TypeId"),
                _TypeName = reader.GetToString("TypeName"),
            };
        }

        public override object[] SetParm()
        {
            throw new NotImplementedException();
        }
    }
}
