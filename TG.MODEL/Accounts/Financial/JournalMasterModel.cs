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
    public class JournalMasterModel:BaseClass
    {
        private Int64? _TransactionId;
        [Browsable(true)]
        [DisplayName("Trans Id")]
        public Int64? TransactionId
        {
            get { return _TransactionId; }
            set { _TransactionId = value; }
        }
        private Int64? _DocOriginId;
        [Browsable(true)]
        [DisplayName("Origin")]
        public Int64? DocOriginId
        {
            get { return _DocOriginId; }
            set { _DocOriginId = value; }
        }
        private Int32 _DocTypeId;
        [Required]
        public Int32 DocTypeId
        {
            get { return _DocTypeId; }
            set { _DocTypeId = value; }
        }
        private Int64 _PeriodCodeid;
        [Required]
        [DisplayName("Period")]
        public Int64 PeriodCodeid
        {
            get { return _PeriodCodeid; }
            set { _PeriodCodeid = value; }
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
        private string _JournalRemark;
        [DisplayName("Remark")]
        public string JournalRemark
        {
            get { return _JournalRemark; }
            set { _JournalRemark = value; }
        }
        private string _Ref1;
        [Browsable(true)]
        [DisplayName("Ref-1")]
        public string Ref1
        {
            get { return _Ref1; }
            set { _Ref1 = value; }
        }
        private string _Ref2;
        [Browsable(true)]
        [DisplayName("Ref-2")]
        public string Ref2
        {
            get { return _Ref2; }
            set { _Ref2 = value; }
        }
        private string _Ref3;
        [Browsable(true)]
        [DisplayName("Ref-3")]
        public string Ref3
        {
            get { return _Ref3; }
            set { _Ref3 = value; }
        }
        private string _JournalNarretion;
        [DisplayName("Narretion")]
        public string JournalNarretion
        {
            get { return _JournalNarretion; }
            set { _JournalNarretion = value; }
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
        [DisplayName("Cancel Refference")]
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



        public override object[] SetParameter()
        {
            object[] arr = { };
            if (this.SetAdded)
            {
                arr = new object[] { _TransactionId, _DocOriginId, _DocTypeId, _PeriodCodeid, _PostingDate, _JournalRemark, _Ref1, _Ref2, _Ref3, _JournalNarretion, _AddedBy, _AddedDate, _UpdatedBy, _UpdatedDate, _CanceledDocId, _CanceledBy, _CanceledDate };
                this.SpName = "[Financial].[spSaveJournalMaster]";
            }
            else if (this.SetUpdated)
            {
                arr = new object[] { _TransactionId, _DocOriginId, _DocTypeId, _PeriodCodeid, _PostingDate, _JournalRemark, _Ref1, _Ref2, _Ref3, _JournalNarretion, _AddedBy, _AddedDate, _UpdatedBy, _UpdatedDate, _CanceledDocId, _CanceledBy, _CanceledDate };
                this.SpName = "[Financial].[spUpdateJournalMaster]";
            }
            else if (this.SetDeleted)
            {
                arr = new object[] { _TransactionId };
                this.SpName = "[Financial].[spUpdateJournalMaster]";
            }
            return arr;
        }



        public override object[] SetParm()
        {
            object[] arr = { };
            if (this.SetAdded)
            {
                arr = new object[] { new Dictionary<String, object> { { "TransactionId", _TransactionId }, { "DocOriginId", _DocOriginId }, { "DocTypeId", _DocTypeId },
                    { "PeriodCodeid", _PeriodCodeid }, { "PostingDate", _PostingDate.DBFormatDateTime() }, { "JournalRemark", _JournalRemark }, { "Ref1", _Ref1 },
                    { "Ref2", _Ref2 }, { "Ref3", _Ref3 }, { "JournalNarretion", _JournalNarretion }, { "AddedBy", _AddedBy }, { "AddedDate", _AddedDate.DBFormatDateTime() },
                    { "UpdatedBy", _UpdatedBy }, { "UpdatedDate", _UpdatedDate.DBFormatDateTime() }, { "CanceledDocId", _CanceledDocId }, { "CanceledBy", _CanceledBy },
                    { "CanceledDate", _CanceledDate.DBFormatDateTime() } } };
                this.SpName = "[Financial].[spSaveJournalMaster]";
            }
            else if (this.SetUpdated)
            {
                arr = new object[] { new Dictionary<String, object> { { "TransactionId", _TransactionId }, { "DocOriginId", _DocOriginId }, { "DocTypeId", _DocTypeId },
                    { "PeriodCodeid", _PeriodCodeid }, { "PostingDate", _PostingDate.DBFormatDateTime() }, { "JournalRemark", _JournalRemark }, { "Ref1", _Ref1 },
                    { "Ref2", _Ref2 }, { "Ref3", _Ref3 }, { "JournalNarretion", _JournalNarretion }, { "AddedBy", _AddedBy }, { "AddedDate", _AddedDate.DBFormatDateTime() },
                    { "UpdatedBy", _UpdatedBy }, { "UpdatedDate", _UpdatedDate.DBFormatDateTime() }, { "CanceledDocId", _CanceledDocId }, { "CanceledBy", _CanceledBy },
                    { "CanceledDate", _CanceledDate.DBFormatDateTime() } } };
                this.SpName = "[Financial].[spUpdateJournalMaster]";
            }
            else if (this.SetDeleted)
            {
                arr = new object[] { new Dictionary<String, object> { { "TransactionId", _TransactionId } } };
                this.SpName = "[Financial].[spDeleteJournalMaster]";
            }
            return arr;
        }

        public override object MapParameter(IDataReader reader)
        {
            return new JournalMasterModel
            {
                _TransactionId = reader.GetInt64("TransactionId"),
                _DocOriginId = reader.GetInt64("DocOriginId"),
                _DocTypeId = reader.GetInt32("DocTypeId"),
                _PeriodCodeid = reader.GetInt64("PeriodCodeid"),
                _PostingDate = reader.GetDateTime("PostingDate"),
                _JournalRemark = reader.GetToString("JournalRemark"),
                _Ref1 = reader.GetToString("Ref1"),
                _Ref2 = reader.GetToString("Ref2"),
                _Ref3 = reader.GetToString("Ref3"),
                _JournalNarretion = reader.GetToString("JournalNarretion"),
                _AddedBy = reader.GetInt64("AddedBy"),
                _AddedDate = reader.GetDateTime("AddedDate"),
                _UpdatedBy = reader.GetInt64("UpdatedBy"),
                _UpdatedDate = reader.GetDateTime("UpdatedDate"),
                _CanceledDocId = reader.GetInt64("CanceledDocId"),
                _CanceledBy = reader.GetInt64("CanceledBy"),
                _CanceledDate = reader.GetDateTime("CanceledDate"),
            };
        }

        public object MapParameter_1(IDataReader reader)
        {
            return new JournalMasterModel
            {
                _TransactionId = reader.GetInt64("TransactionId"),
                _DocOriginId = reader.GetInt64("DocOriginId"),
                _DocTypeId = reader.GetInt32("DocTypeId"),
                _PeriodCodeid = reader.GetInt64("PeriodCodeid"),
                _PostingDate = reader.GetDateTime("PostingDate"),
                _JournalRemark = reader.GetToString("JournalRemark"),
                _Ref1 = reader.GetToString("Ref1"),
                _Ref2 = reader.GetToString("Ref2"),
                _Ref3 = reader.GetToString("Ref3"),
                _JournalNarretion = reader.GetToString("JournalNarretion"),
                //_AddedBy = reader.GetInt64("AddedBy"),
                //_AddedDate = reader.GetDateTime("AddedDate"),
                //_UpdatedBy = reader.GetInt64("UpdatedBy"),
                //_UpdatedDate = reader.GetDateTime("UpdatedDate"),
                _CanceledDocId = reader.GetInt64("CanceledDocId"),
                //_CanceledBy = reader.GetInt64("CanceledBy"),
                //_CanceledDate = reader.GetDateTime("CanceledDate"),
            };
        }
    }
}
