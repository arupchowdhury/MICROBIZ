using TG.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace TG.MODEL.Administration.Accounts
{
    [Serializable]
    public class ChartOfAccountsModel:BaseClass
    {

        private Int64 _AccountCode;
        [Required]
        [Browsable(true)]
        [DisplayName("Acc Code")]
        public Int64 AccountCode
        {
            get { return _AccountCode; }
            set { _AccountCode = value; }
        }
        private string _AccountName;
        [Required]
        [Browsable(true)]
        [DisplayName("Acc Name")]
        public string AccountName
        {
            get { return _AccountName; }
            set { _AccountName = value; }
        }
        private string _Description;
        public string Description
        {
            get { return _Description; }
            set { _Description = value; }
        }
        private Int64 _ParentCode;
        [Required]
        [Browsable(true)]
        public Int64 ParentCode
        {
            get { return _ParentCode; }
            set { _ParentCode = value; }
        }
        private Int32 _Lavel;
        [Required]
        [Browsable(true)]
        public Int32 Lavel
        {
            get { return _Lavel; }
            set { _Lavel = value; }
        }
        private bool _TitelAcc;
        [Browsable(true)]
        [DisplayName("Titel Acc")]
        public bool TitelAcc
        {
            get { return _TitelAcc; }
            set { _TitelAcc = value; }
        }
        private bool _ActiveAcc;
        [Browsable(true)]
        [DisplayName("Active Acc")]
        public bool ActiveAcc
        {
            get { return _ActiveAcc; }
            set { _ActiveAcc = value; }
        }
        private Int64 _Addedby;
        public Int64 Addedby
        {
            get { return _Addedby; }
            set { _Addedby = value; }
        }
        private DateTime _AddedDate;
        [Browsable(true)]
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
        [Browsable(true)]
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = Static._DateformatebdProp)]
        public DateTime UpdatedDate
        {
            get { return _UpdatedDate; }
            set { _UpdatedDate = value; }
        }

        private Int64? _AccTypeCode;
        public Int64? AccTypeCode
        {
            get { return _AccTypeCode; }
            set { _AccTypeCode = value; }
        }



        public override object[] SetParameter()
        {
            object[] arr = { };
            if (this.SetAdded)
            {
                arr = new object[] { _AccountCode, _AccountName, _Description, _ParentCode, _Lavel, _TitelAcc, _ActiveAcc, _Addedby, _AddedDate.DBFormatDate(), _UpdatedBy, _UpdatedDate.DBFormatDate() };
                this.SpName = "[Financial].[spSaveCHARTOFACCOUNTS]";
            }
            else if (this.SetUpdated)
            {
                arr = new object[] { _AccountCode, _AccountName, _Description, _ParentCode, _Lavel, _TitelAcc, _ActiveAcc, _Addedby, _AddedDate.DBFormatDate(), _UpdatedBy, _UpdatedDate.DBFormatDate() };
                this.SpName = "[Financial].[spUpdateCHARTOFACCOUNTS]";
            }
            else if (this.SetDeleted)
            {
                arr = new object[] { _AccountCode };
                this.SpName = "[Financial].[spUpdateCHARTOFACCOUNTS]";
            }
            return arr;
        }



        public override object[] SetParm()
        {
            object[] arr = { };
            if (this.SetAdded)
            {
                arr = new object[] { new Dictionary<String, object> { { "AccountCode", _AccountCode }, { "AccountName", _AccountName }, { "Description", _Description },
                    { "ParentCode", _ParentCode }, { "Lavel", _Lavel }, { "TitelAcc", _TitelAcc }, { "ActiveAcc", _ActiveAcc }, { "Addedby", _Addedby },
                    { "AddedDate", _AddedDate.DBFormatDate() }, { "UpdatedBy", _UpdatedBy }, { "UpdatedDate", _UpdatedDate.DBFormatDate() },{ "AccTypeCode",_AccTypeCode} } };
                this.SpName = "[Financial].[spEditCHARTOFACCOUNTS]";
            }
            else if (this.SetUpdated)
            {
                arr = new object[] { new Dictionary<String, object> { { "AccountCode", _AccountCode }, { "AccountName", _AccountName }, { "Description", _Description },
                    { "ParentCode", _ParentCode }, { "Lavel", _Lavel }, { "TitelAcc", _TitelAcc }, { "ActiveAcc", _ActiveAcc }, { "Addedby", _Addedby },
                    { "AddedDate", _AddedDate.DBFormatDate() }, { "UpdatedBy", _UpdatedBy }, { "UpdatedDate", _UpdatedDate.DBFormatDate() } } };
                this.SpName = "[Financial].[spUpdateCHARTOFACCOUNTS]";
            }
            else if (this.SetDeleted)
            {
                arr = new object[] { new Dictionary<String, object> { { "AccountCode", _AccountCode } } };
                this.SpName = "[Financial].[spDeleteCHARTOFACCOUNTS]";
            }
            return arr;
        }



        public override object MapParameter(IDataReader reader)
        {
            return new ChartOfAccountsModel
            {
                _AccountCode = reader.GetInt64("AccountCode"),
                _AccountName = reader.GetToString("AccountName"),
                _Description = reader.GetToString("Description"),
                _ParentCode = reader.GetInt64("ParentCode"),
                _Lavel = reader.GetInt32("Lavel"),
                _TitelAcc = reader.GetBoolean("TitelAcc"),
                _ActiveAcc = reader.GetBoolean("ActiveAcc"),
                _Addedby = reader.GetInt64("Addedby"),
                _AddedDate = reader.GetDateTime("AddedDate"),
                _UpdatedBy = reader.GetInt64("UpdatedBy"),
                _UpdatedDate = reader.GetDateTime("UpdatedDate"),
                _AccTypeCode = reader.GetInt64("AccTypeCode")
            };
        }

        public object MapParameter_1(IDataReader reader)
        {
            return new ChartOfAccountsModel
            {
                _AccountCode = reader.GetInt64("AccountCode"),                
            };
        }

    }
}
