using TG.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace TG.MODEL.Administration.Accounts
{
    public class DocStatusModel:BaseClass
    {


        private Int64 _StatusId;
        public Int64 StatusId
        {
            get { return _StatusId; }
            set { _StatusId = value; }
        }
        private string _StatusName;
        public string StatusName
        {
            get { return _StatusName; }
            set { _StatusName = value; }
        }



        public override object[] SetParameter()
        {
            object[] arr = { };
            if (this.SetAdded)
            {
                arr = new object[] { _StatusId, _StatusName };
                this.SpName = "[Administration].[spSaveDocStatus]";
            }
            else if (this.SetUpdated)
            {
                arr = new object[] { _StatusId, _StatusName };
                this.SpName = "[Administration].[spUpdateDocStatus]";
            }
            else if (this.SetDeleted)
            {
                arr = new object[] { _StatusId };
                this.SpName = "[Administration].[spUpdateDocStatus]";
            }
            return arr;
        }



        public override object MapParameter(IDataReader reader)
        {
            return new DocStatusModel
            {
                _StatusId = reader.GetInt64("StatusId"),
                _StatusName = reader.GetToString("StatusName"),
            };
        }

        public override object[] SetParm()
        {
            throw new NotImplementedException();
        }
    }
}
