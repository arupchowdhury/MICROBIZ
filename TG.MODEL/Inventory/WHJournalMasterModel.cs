using TG.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.ComponentModel.DataAnnotations;

namespace TG.MODEL.Inventory
{
    public class WHJournalMasterModel:BaseClass
    {


        private Int64? _Sid;
        public Int64? Sid
        {
            get { return _Sid; }
            set { _Sid = value; }
        }
        private Int64 _Serise;
        public Int64 Serise
        {
            get { return _Serise; }
            set { _Serise = value; }
        }
        private Int64 _DocNum;
        public Int64 DocNum
        {
            get { return _DocNum; }
            set { _DocNum = value; }
        }
        private DateTime _DocDate;
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = Static._DateformatebdProp)]
        public DateTime DocDate
        {
            get { return _DocDate; }
            set { _DocDate = value; }
        }
        private string _Remark;
        public string Remark
        {
            get { return _Remark; }
            set { _Remark = value; }
        }
        private string _PeriodCode;
        public string PeriodCode
        {
            get { return _PeriodCode; }
            set { _PeriodCode = value; }
        }
        private Int64 _AddedBy;
        public Int64 AddedBy
        {
            get { return _AddedBy; }
            set { _AddedBy = value; }
        }
        private DateTime _AddedDate;
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = Static._DateformatebdProp)]
        public DateTime AddedDate
        {
            get { return _AddedDate; }
            set { _AddedDate = value; }
        }
        private Int64 _UpdatedBy;
        public Int64 UpdatedBy
        {
            get { return _UpdatedBy; }
            set { _UpdatedBy = value; }
        }
        private DateTime _UpdatedDate;
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = Static._DateformatebdProp)]
        public DateTime UpdatedDate
        {
            get { return _UpdatedDate; }
            set { _UpdatedDate = value; }
        }

        private Int64 _DocType;
        [Required]
        public Int64 DocType
        {
            get { return _DocType; }
            set { _DocType = value; }
        }

        private string _Jstatus;
        [Required]
        public string Jstatus
        {
            get { return _Jstatus; }
            set { _Jstatus = value; }
        }


        public override object[] SetParameter()
        {
            object[] arr = { };
            if (this.SetAdded)
            {
                arr = new object[] { _Sid, _Serise, _DocNum, _DocDate.DBFormatDate(), _Remark, _PeriodCode, _AddedBy, _AddedDate.DBFormatDate(), _UpdatedBy, _UpdatedDate.DBFormatDate(), _DocType,_Jstatus };
                this.SpName = "[Inventory].[spSaveWHJOURNALMASTER]";
            }
            else if (this.SetUpdated)
            {
                arr = new object[] { _Sid, _Serise, _DocNum, _DocDate.DBFormatDate(), _Remark, _PeriodCode, _AddedBy, _AddedDate.DBFormatDate(), _UpdatedBy, _UpdatedDate.DBFormatDate(), _DocType, _Jstatus };
                this.SpName = "[Inventory].[spUpdateWHJOURNALMASTER]";
            }
            else if (this.SetDeleted)
            {
                arr = new object[] { _Sid };
                this.SpName = "[Inventory].[spUpdateWHJOURNALMASTER]";
            }
            return arr;
        }



        public override object MapParameter(IDataReader reader)
        {
            return new WHJournalMasterModel
            {
                _Sid = reader.GetInt64("Sid"),
                _Serise = reader.GetInt64("Serise"),
                _DocNum = reader.GetInt64("DocNum"),
                _DocDate = reader.GetDateTime("DocDate"),
                _Remark = reader.GetToString("Remark"),
                _PeriodCode = reader.GetToString("PeriodCode"),
                _AddedBy = reader.GetInt64("AddedBy"),
                _AddedDate = reader.GetDateTime("AddedDate"),
                _UpdatedBy = reader.GetInt64("UpdatedBy"),
                _UpdatedDate = reader.GetDateTime("UpdatedDate"),
                _DocType = reader.GetInt64("DocType"),
                _Jstatus = reader.GetToString("Jstatus")
            };
        }

        public override object[] SetParm()
        {
            throw new NotImplementedException();
        }
    }
}
