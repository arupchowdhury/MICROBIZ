using TG.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace TG.MODEL.Administration.Generalsettings
{
    public class DocmasterMODEL:BaseClass
    {


        private Int64 _DocNum;
        public Int64 DocNum
        {
            get { return _DocNum; }
            set { _DocNum = value; }
        }
        private string _DocName;
        public string DocName
        {
            get { return _DocName; }
            set { _DocName = value; }
        }
        private string _DocDetails;
        public string DocDetails
        {
            get { return _DocDetails; }
            set { _DocDetails = value; }
        }



        public override object[] SetParameter()
        {
            object[] arr = { };
            if (this.SetAdded)
            {
                arr = new object[] { _DocNum, _DocName, _DocDetails };
                this.SpName = "[Administration].[spSaveDOCMASTER]";
            }
            else if (this.SetUpdated)
            {
                arr = new object[] { _DocNum, _DocName, _DocDetails };
                this.SpName = "[Administration].[spUpdateDOCMASTER]";
            }
            else if (this.SetDeleted)
            {
                arr = new object[] { _DocNum };
                this.SpName = "[Administration].[spUpdateDOCMASTER]";
            }
            return arr;
        }



        public override object MapParameter(IDataReader reader)
        {
            return new DocmasterMODEL
            {
                _DocNum = reader.GetInt64("DocNum"),
                _DocName = reader.GetToString("DocName"),
                _DocDetails = reader.GetToString("DocDetails"),
            };
        }

        public override object[] SetParm()
        {
            throw new NotImplementedException();
        }
    }
}
