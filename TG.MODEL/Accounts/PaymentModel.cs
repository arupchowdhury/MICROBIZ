using TG.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.ComponentModel.DataAnnotations;

namespace TG.MODEL.Accounts
{
    public class PaymentModel:BaseClass
    {


        private Int64 _DocNum;
        public Int64 DocNum
        {
            get { return _DocNum; }
            set { _DocNum = value; }
        }

        private string _Series;
        public string Series
        {
            get { return _Series; }
            set { _Series = value; }
        }
        private Int64 _BPType;
        public Int64 BPType
        {
            get { return _BPType; }
            set { _BPType = value; }
        }
        private string _BPCode;
        public string BPCode
        {
            get { return _BPCode; }
            set { _BPCode = value; }
        }
        private string _BPName;
        public string BPName
        {
            get { return _BPName; }
            set { _BPName = value; }
        }
        private DateTime _DocDate;
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = Static._DateformatebdProp)]
        public DateTime DocDate
        {
            get { return _DocDate; }
            set { _DocDate = value; }
        }
        private Decimal _Amount;
        public Decimal Amount
        {
            get { return _Amount; }
            set { _Amount = value; }
        }
        private Int64 _PaymentMethod;
        public Int64 PaymentMethod
        {
            get { return _PaymentMethod; }
            set { _PaymentMethod = value; }
        }
        private string _CheckNo;
        public string CheckNo
        {
            get { return _CheckNo; }
            set { _CheckNo = value; }
        }
        private string _BankName;
        public string BankName
        {
            get { return _BankName; }
            set { _BankName = value; }
        }
        private string _BranchName;
        public string BranchName
        {
            get { return _BranchName; }
            set { _BranchName = value; }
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
        private bool _PaymentStatus;
        public bool PaymentStatus
        {
            get { return _PaymentStatus; }
            set { _PaymentStatus = value; }
        }
        private string _JournalRemark;
        public string JournalRemark
        {
            get { return _JournalRemark; }
            set { _JournalRemark = value; }
        }
        private Int32 _PaymentType;
        public Int32 PaymentType
        {
            get { return _PaymentType; }
            set { _PaymentType = value; }
        }
        private string _PaymentTypeName;
        public string PaymentTypeName
        {
            get { return _PaymentTypeName; }
            set { _PaymentTypeName = value; }
        }
        private string _PeriodCode;
        public string PeriodCode
        {
            get { return _PeriodCode; }
            set { _PeriodCode = value; }
        }



        public override object[] SetParameter()
        {
            object[] arr = { };
            if (this.SetAdded)
            {
                arr = new object[] { _DocNum,_Series, _BPType, _BPCode, _BPName, _DocDate.DBFormatDate(), _Amount, _PaymentMethod, _CheckNo, _BankName, _BranchName, _AddedBy, _AddedDate.DBFormatDate(), _UpdatedBy, _UpdatedDate.DBFormatDate(), _PaymentStatus, _JournalRemark, _PaymentType, _PaymentTypeName, _PeriodCode };
                this.SpName = "[Accounts].[spSavePayment]";
            }
            else if (this.SetUpdated)
            {
                arr = new object[] { _DocNum, _Series, _BPType, _BPCode, _BPName, _DocDate.DBFormatDate(), _Amount, _PaymentMethod, _CheckNo, _BankName, _BranchName, _AddedBy, _AddedDate.DBFormatDate(), _UpdatedBy, _UpdatedDate.DBFormatDate(), _PaymentStatus, _JournalRemark, _PaymentType, _PaymentTypeName, _PeriodCode };
                this.SpName = "[Accounts].[spUpdatePayment]";
            }
            else if (this.SetDeleted)
            {
                arr = new object[] { _DocNum };
                this.SpName = "[Accounts].[spDeletePayment]";
            }
            return arr;
        }



        public override object MapParameter(IDataReader reader)
        {
            return new PaymentModel
            {
                _DocNum = reader.GetInt64("DocNum"),
                _Series = reader.GetToString("Series"),
                _BPType = reader.GetInt64("BPType"),
                _BPCode = reader.GetToString("BPCode"),
                _BPName = reader.GetToString("BPName"),
                _DocDate = reader.GetDateTime("DocDate"),
                _Amount = reader.GetDecimal("Amount"),
                _PaymentMethod = reader.GetInt64("PaymentMethod"),
                _CheckNo = reader.GetToString("CheckNo"),
                _BankName = reader.GetToString("BankName"),
                _BranchName = reader.GetToString("BranchName"),
                _AddedBy = reader.GetInt64("AddedBy"),
                _AddedDate = reader.GetDateTime("AddedDate"),
                _UpdatedBy = reader.GetInt64("UpdatedBy"),
                _UpdatedDate = reader.GetDateTime("UpdatedDate"),
                _PaymentStatus = reader.GetBoolean("PaymentStatus"),
                _JournalRemark = reader.GetToString("JournalRemark"),
                _PaymentType = reader.GetInt32("PaymentType"),
                _PaymentTypeName = reader.GetToString("PaymentTypeName"),
                _PeriodCode = reader.GetToString("PeriodCode"),
            };
        }

        public override object[] SetParm()
        {
            throw new NotImplementedException();
        }
    }
}
