using TG.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace TG.MODEL.Administration.Accounts
{
    public class PaymentMethodModel:BaseClass
    {


        private Int64 _MethodId;
        public Int64 MethodId
        {
            get { return _MethodId; }
            set { _MethodId = value; }
        }
        private string _MethodName;
        public string MethodName
        {
            get { return _MethodName; }
            set { _MethodName = value; }
        }



        public override object[] SetParameter()
        {
            object[] arr = { };
            if (this.SetAdded)
            {
                arr = new object[] { _MethodId, _MethodName };
                this.SpName = "[Administration].[spSavePaymentMethod]";
            }
            else if (this.SetUpdated)
            {
                arr = new object[] { _MethodId, _MethodName };
                this.SpName = "[Administration].[spUpdatePaymentMethod]";
            }
            else if (this.SetDeleted)
            {
                arr = new object[] { _MethodId };
                this.SpName = "[Administration].[spUpdatePaymentMethod]";
            }
            return arr;
        }



        public override object MapParameter(IDataReader reader)
        {
            return new PaymentMethodModel
            {
                _MethodId = reader.GetInt64("MethodId"),
                _MethodName = reader.GetToString("MethodName"),
            };
        }

        public override object[] SetParm()
        {
            throw new NotImplementedException();
        }
    }
}
