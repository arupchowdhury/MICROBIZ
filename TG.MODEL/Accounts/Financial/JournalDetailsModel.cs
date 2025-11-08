using TG.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace TG.MODEL.Accounts.Financial
{
    [Serializable]
    public class JournalDetailsModel:BaseClass
    {
        private Int64? _DocRowId;
        public Int64? DocRowId
        {
            get { return _DocRowId; }
            set { _DocRowId = value; }
        }
        private Int64? _TransId;
        public Int64? TransId
        {
            get { return _TransId; }
            set { _TransId = value; }
        }
        private string _AccountCode;
        [Required]
        public string AccountCode
        {
            get { return _AccountCode; }
            set { _AccountCode = value; }
        }
        private Decimal _DebitAmt;
        [Required]
        public Decimal DebitAmt
        {
            get { return _DebitAmt; }
            set { _DebitAmt = value; }
        }
        private Decimal _CreditAmt;
        [Required]
        public Decimal CreditAmt
        {
            get { return _CreditAmt; }
            set { _CreditAmt = value; }
        }
        private DateTime _PostingDate;
      
        [Required]
        [DisplayName("Posting Date")]
        [DataType(DataType.DateTime)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = Static._DateTimeformatebdProp)]
        public DateTime PostingDate
        {
            get { return _PostingDate; }
            set { _PostingDate = value; }
        }
        private Int64 _PeriodCodeid;
        [Required]
        public Int64 PeriodCodeid
        {
            get { return _PeriodCodeid; }
            set { _PeriodCodeid = value; }
        }
        private string _ManualChequeNo;
        public string ManualChequeNo
        {
            get { return _ManualChequeNo; }
            set { _ManualChequeNo = value; }
        }
        private string _RowRemark;
        public string RowRemark
        {
            get { return _RowRemark; }
            set { _RowRemark = value; }
        }

        private Int32 _DocTypeId;
        [Required]
        public Int32 DocTypeId
        {
            get { return _DocTypeId; }
            set { _DocTypeId = value; }
        }
        private Int64 _AddedBy;
        public Int64 AddedBy
        {
            get { return _AddedBy; }
            set { _AddedBy = value; }
        }
        private DateTime _AddedDate;
              
        [DataType(DataType.DateTime)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = Static._DateTimeformatebdProp)]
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
        [DataType(DataType.DateTime)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = Static._DateTimeformatebdProp)]
        public DateTime UpdatedDate
        {
            get { return _UpdatedDate; }
            set { _UpdatedDate = value; }
        }
        private Int64? _CanceledDocId;
        public Int64? CanceledDocId
        {
            get { return _CanceledDocId; }
            set { _CanceledDocId = value; }
        }
        private Int64? _CanceledBy;
        public Int64? CanceledBy
        {
            get { return _CanceledBy; }
            set { _CanceledBy = value; }
        }
        private DateTime _CanceledDate;
        [DataType(DataType.DateTime)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = Static._DateTimeformatebdProp)]
        public DateTime CanceledDate
        {
            get { return _CanceledDate; }
            set { _CanceledDate = value; }
        }

        private Int64? _CancelRowId;
        public Int64? CancelRowId
        {
            get { return _CancelRowId; }
            set { _CancelRowId = value; }
        }
        private String _AccountName;
        public string AccountName
        {
            get { return _AccountName; }
            set { _AccountName = value; }
        }
        private Int32 _AccType;
        public Int32 AccType
        {
            get { return _AccType; }
            set { _AccType = value; }
        }
        public override object[] SetParameter()
        {
            object[] arr = { };
            if (this.SetAdded)
            {
                arr = new object[] { _DocRowId, _TransId, _AccountCode, _DebitAmt, _CreditAmt, _PostingDate, _PeriodCodeid, _ManualChequeNo, _RowRemark, _AddedBy, _AddedDate, _UpdatedBy, _UpdatedDate, _CanceledDocId, _CanceledBy, _CanceledDate };
                this.SpName = "[Financial].[spSaveJournalDetails]";
            }
            else if (this.SetUpdated)
            {
                arr = new object[] { _DocRowId, _TransId, _AccountCode, _DebitAmt, _CreditAmt, _PostingDate, _PeriodCodeid, _ManualChequeNo, _RowRemark, _AddedBy, _AddedDate, _UpdatedBy, _UpdatedDate, _CanceledDocId, _CanceledBy, _CanceledDate };
                this.SpName = "[Financial].[spUpdateJournalDetails]";
            }
            else if (this.SetDeleted)
            {
                arr = new object[] { _DocRowId };
                this.SpName = "[Financial].[spUpdateJournalDetails]";
            }
            return arr;
        }



        public override object[] SetParm()
        {
            object[] arr = { };
            if (this.SetAdded)
            {
                arr = new object[] { new Dictionary<String, object> { { "DocRowId", _DocRowId }, { "TransId", _TransId }, { "AccountCode", _AccountCode },
                    { "DebitAmt", _DebitAmt }, { "CreditAmt", _CreditAmt }, { "PostingDate", _PostingDate.DBFormatDateTime() }, { "PeriodCodeid", _PeriodCodeid },
                    { "ManualChequeNo", _ManualChequeNo }, { "RowRemark", _RowRemark },{ "DocTypeId", _DocTypeId }, { "AddedBy", _AddedBy }, { "AddedDate", _AddedDate.DBFormatDateTime() },
                    { "UpdatedBy", _UpdatedBy }, { "UpdatedDate", _UpdatedDate.DBFormatDateTime() }, { "CanceledDocId", _CanceledDocId }, { "CanceledBy", _CanceledBy },
                    { "CanceledDate", _CanceledDate.DBFormatDateTime() },{"CancelRowId",_CancelRowId},{"AccType",_AccType}}};
           
                this.SpName = "[Financial].[spSaveJournalDetails]";
            }
            else if (this.SetUpdated)
            {
                arr = new object[] { new Dictionary<String, object> { { "DocRowId", _DocRowId }, { "TransId", _TransId }, { "AccountCode", _AccountCode },
                    { "DebitAmt", _DebitAmt }, { "CreditAmt", _CreditAmt }, { "PostingDate", _PostingDate.DBFormatDateTime() }, { "PeriodCodeid", _PeriodCodeid },
                    { "ManualChequeNo", _ManualChequeNo }, { "RowRemark", _RowRemark },{ "DocTypeId", _DocTypeId }, { "AddedBy", _AddedBy }, { "AddedDate", _AddedDate.DBFormatDateTime() },
                    { "UpdatedBy", _UpdatedBy }, { "UpdatedDate", _UpdatedDate.DBFormatDateTime() }, { "CanceledDocId", _CanceledDocId }, { "CanceledBy", _CanceledBy },
                    { "CanceledDate", _CanceledDate.DBFormatDateTime() },{"CancelRowId",_CancelRowId},{"AccType",_AccType} } };
                this.SpName = "[Financial].[spUpdateJournalDetails]";
            }
            else if (this.SetDeleted)
            {
                arr = new object[] { new Dictionary<String, object> { { "DocRowId", _DocRowId } } };
                this.SpName = "[Financial].[spDeleteJournalDetails]";
            }
            return arr;
        }

        public override object MapParameter(IDataReader reader)
        {
            return new JournalDetailsModel
            {
                _DocRowId = reader.GetInt64("DocRowId"),
                _TransId = reader.GetInt64("TransId"),
                _AccountCode = reader.GetToString("AccountCode"),
                _DebitAmt = reader.GetDecimal("DebitAmt"),
                _CreditAmt = reader.GetDecimal("CreditAmt"),
                _PostingDate = reader.GetDateTime("PostingDate"),
                _PeriodCodeid = reader.GetInt64("PeriodCodeid"),
                _ManualChequeNo = reader.GetToString("ManualChequeNo"),
                _RowRemark = reader.GetToString("RowRemark"),
                _DocTypeId =  reader.GetInt32("DocTypeId"),
                _AddedBy = reader.GetInt64("AddedBy"),
                _AddedDate = reader.GetDateTime("AddedDate"),
                _UpdatedBy = reader.GetInt64("UpdatedBy"),
                _UpdatedDate = reader.GetDateTime("UpdatedDate"),
                _CanceledDocId = reader.GetInt64("CanceledDocId"),
                _CanceledBy = reader.GetInt64("CanceledBy"),
                _CanceledDate = reader.GetDateTime("CanceledDate"),
                _CancelRowId = reader.GetInt64("CancelRowId"),
                _AccountName=reader.GetToString("AccountName"),
                _AccType=reader.GetInt32("AccType")
            };
        }
    }
}
