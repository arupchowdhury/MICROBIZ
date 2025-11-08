using TG.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace TG.MODEL.Administration.Generalsettings
{
    [Serializable]
    public class PeriodMODEL:BaseClass
    {


        //private Int64? _Sid;
        //public Int64? Sid
        //{
        //    get { return _Sid; }
        //    set { _Sid = value; }
        //}
        //private string _PeriodCode;
        //public string PeriodCode
        //{
        //    get { return _PeriodCode; }
        //    set { _PeriodCode = value; }
        //}
        //private string _PeriodName;
        //public string PeriodName
        //{
        //    get { return _PeriodName; }
        //    set { _PeriodName = value; }
        //}
        //private Int32 _SubPeriod;
        //public Int32 SubPeriod
        //{
        //    get { return _SubPeriod; }
        //    set { _SubPeriod = value; }
        //}
        //private Int32 _PeriodNum;
        //public Int32 PeriodNum
        //{
        //    get { return _PeriodNum; }
        //    set { _PeriodNum = value; }
        //}
        //private string _PeriodIndecator;
        //public string PeriodIndecator
        //{
        //    get { return _PeriodIndecator; }
        //    set { _PeriodIndecator = value; }
        //}
        //private Int32 _PeriodStatus;
        //public Int32 PeriodStatus
        //{
        //    get { return _PeriodStatus; }
        //    set { _PeriodStatus = value; }
        //}
        //private DateTime _PostingFrom;
        //[Browsable(true)]
        //[DataType(DataType.Date)]
        //[DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = Static._DateformatebdProp)]
        //public DateTime PostingFrom
        //{
        //    get { return _PostingFrom; }
        //    set { _PostingFrom = value; }
        //}
        //private DateTime _PostingTo;
        //[Browsable(true)]
        //[DataType(DataType.Date)]
        //[DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = Static._DateformatebdProp)]
        //public DateTime PostingTo
        //{
        //    get { return _PostingTo; }
        //    set { _PostingTo = value; }
        //}
        //private DateTime _DueFrom;
        //[Browsable(true)]
        //[DataType(DataType.Date)]
        //[DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = Static._DateformatebdProp)]
        //public DateTime DueFrom
        //{
        //    get { return _DueFrom; }
        //    set { _DueFrom = value; }
        //}
        //private DateTime _DueTo;
        //[Browsable(true)]
        //[DataType(DataType.Date)]
        //[DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = Static._DateformatebdProp)]
        //public DateTime DueTo
        //{
        //    get { return _DueTo; }
        //    set { _DueTo = value; }
        //}
        //private DateTime _TaxFrom;
        //[Browsable(true)]
        //[DataType(DataType.Date)]
        //[DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = Static._DateformatebdProp)]
        //public DateTime TaxFrom
        //{
        //    get { return _TaxFrom; }
        //    set { _TaxFrom = value; }
        //}
        //private DateTime _TaxTo;
        //[Browsable(true)]
        //[DataType(DataType.Date)]
        //[DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = Static._DateformatebdProp)]
        //public DateTime TaxTo
        //{
        //    get { return _TaxTo; }
        //    set { _TaxTo = value; }
        //}
        //private DateTime _StartOfFiscalYear;
        //[Browsable(true)]
        //[DataType(DataType.Date)]
        //[DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = Static._DateformatebdProp)]
        //public DateTime StartOfFiscalYear
        //{
        //    get { return _StartOfFiscalYear; }
        //    set { _StartOfFiscalYear = value; }
        //}
        //private string _FiscalYear;
        //public string FiscalYear
        //{
        //    get { return _FiscalYear; }
        //    set { _FiscalYear = value; }
        //}
        //private Int64 _AddedBy;
        //public Int64 AddedBy
        //{
        //    get { return _AddedBy; }
        //    set { _AddedBy = value; }
        //}
        //private DateTime _AddedDate;
        //[Browsable(true)]
        //[DataType(DataType.Date)]
        //[DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = Static._DateformatebdProp)]
        //public DateTime AddedDate
        //{
        //    get { return _AddedDate; }
        //    set { _AddedDate = value; }
        //}
        //private Int64 _UpdatedBy;
        //public Int64 UpdatedBy
        //{
        //    get { return _UpdatedBy; }
        //    set { _UpdatedBy = value; }
        //}
        //private DateTime _UpdatedDate;
        //[Browsable(true)]
        //[DataType(DataType.Date)]
        //[DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = Static._DateformatebdProp)]
        //public DateTime UpdatedDate
        //{
        //    get { return _UpdatedDate; }
        //    set { _UpdatedDate = value; }
        //}

        private Int64? _Sid;
        public Int64? Sid
        {
            get { return _Sid; }
            set { _Sid = value; }
        }
        private string _PeriodCode;
        [Browsable(true)]
        [DisplayName("Period Code")]
        public string PeriodCode
        {
            get { return _PeriodCode; }
            set { _PeriodCode = value; }
        }
        private string _PeriodName;
        [Browsable(true)]
        [DisplayName("Period Name")]
        public string PeriodName
        {
            get { return _PeriodName; }
            set { _PeriodName = value; }
        }
        private Int32? _SubPeriod;
        [Browsable(true)]
        [DisplayName("Sub-Period")]
        public Int32? SubPeriod
        {
            get { return _SubPeriod; }
            set { _SubPeriod = value; }
        }
        private Int32? _PeriodNum;
        [Browsable(true)]
        [DisplayName("Period Number")]
        public Int32? PeriodNum
        {
            get { return _PeriodNum; }
            set { _PeriodNum = value; }
        }
        private string _PeriodIndecator;
        public string PeriodIndecator
        {
            get { return _PeriodIndecator; }
            set { _PeriodIndecator = value; }
        }
        private Int32? _PeriodStatus;
        [Browsable(true)]
        [DisplayName("Period Status")]
        public Int32? PeriodStatus
        {
            get { return _PeriodStatus; }
            set { _PeriodStatus = value; }
        }
        private DateTime _PostingFrom;
        [Browsable(true)]
        [DisplayName("Posting From")]
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = Static._DateformatebdProp)]
        
        //[DisplayFormat(DataFormatString = Static._DateformatebdProp)]
        public DateTime PostingFrom
        {
            get { return _PostingFrom; }
            set { _PostingFrom = value; }
        }
        private DateTime _PostingTo;
        [Browsable(true)]
        [DisplayName("To")]
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = Static._DateformatebdProp)]
        //[DisplayFormat(DataFormatString = Static._DateformatebdProp)]
        public DateTime PostingTo
        {
            get { return _PostingTo; }
            set { _PostingTo = value; }
        }
        private DateTime _DueFrom;
        [Browsable(true)]
        [DisplayName("Due From")]
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = Static._DateformatebdProp)]
        public DateTime DueFrom
        {
            get { return _DueFrom; }
            set { _DueFrom = value; }
        }
        private DateTime _DueTo;
        [Browsable(true)]
        [DisplayName("To")]
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = Static._DateformatebdProp)]
        public DateTime DueTo
        {
            get { return _DueTo; }
            set { _DueTo = value; }
        }
        private DateTime _TaxFrom;
        [Browsable(true)]
        [DisplayName("Tax From")]
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = Static._DateformatebdProp)]
        public DateTime TaxFrom
        {
            get { return _TaxFrom; }
            set { _TaxFrom = value; }
        }
        private DateTime _TaxTo;
        [Browsable(true)]
        [DisplayName("To")]
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = Static._DateformatebdProp)]
        public DateTime TaxTo
        {
            get { return _TaxTo; }
            set { _TaxTo = value; }
        }
        private DateTime _StartOfFiscalYear;
        [Browsable(true)]
        [DisplayName("Statrt Of Fiscal Year")]
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = Static._DateformatebdProp)]
        public DateTime StartOfFiscalYear
        {
            get { return _StartOfFiscalYear; }
            set { _StartOfFiscalYear = value; }
        }
        private string _FiscalYear;
        [Browsable(true)]
        [DisplayName("Fiscal Year")]
        public string FiscalYear
        {
            get { return _FiscalYear; }
            set { _FiscalYear = value; }
        }
        private Int64 _AddedBy;
        public Int64 AddedBy
        {
            get { return _AddedBy; }
            set { _AddedBy = value; }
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
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = Static._DateformatebdProp)]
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



        public override object[] SetParameter()
        {
            object[] arr = { };
            if (this.SetAdded)
            {
                arr = new object[] { _Sid, _PeriodCode, _PeriodName, _SubPeriod, _PeriodNum, _PeriodIndecator, _PeriodStatus, _PostingFrom.DBFormatDate(), _PostingTo.DBFormatDate(), _DueFrom.DBFormatDate(), _DueTo.DBFormatDate(), _TaxFrom.DBFormatDate(), _TaxTo.DBFormatDate(), _StartOfFiscalYear.DBFormatDate(), _FiscalYear, _AddedBy, _AddedDate.DBFormatDate(), _UpdatedBy, _UpdatedDate.DBFormatDate() };
                this.SpName = "[Administration].[spSavePOSTINGPERIOD]";
            }
            else if (this.SetUpdated)
            {
                arr = new object[] { _Sid, _PeriodCode, _PeriodName, _SubPeriod, _PeriodNum, _PeriodIndecator, _PeriodStatus, _PostingFrom.DBFormatDate(), _PostingTo.DBFormatDate(), _DueFrom.DBFormatDate(), _DueTo.DBFormatDate(), _TaxFrom.DBFormatDate(), _TaxTo.DBFormatDate(), _StartOfFiscalYear.DBFormatDate(), _FiscalYear, _AddedBy, _AddedDate.DBFormatDate(), _UpdatedBy, _UpdatedDate.DBFormatDate() };
                this.SpName = "[Administration].[spUpdatePOSTINGPERIOD]";
            }
            else if (this.SetDeleted)
            {
                arr = new object[] { _Sid };
                this.SpName = "[Administration].[spUpdatePOSTINGPERIOD]";
            }
            return arr;
        }



        public override object MapParameter(IDataReader reader)
        {
            return new PeriodMODEL
            {
                _Sid = reader.GetInt64("Sid"),
                _PeriodCode = reader.GetToString("PeriodCode"),
                _PeriodName = reader.GetToString("PeriodName"),
                _SubPeriod = reader.GetInt32("SubPeriod"),
                _PeriodNum = reader.GetInt32("PeriodNum"),
                _PeriodIndecator = reader.GetToString("PeriodIndecator"),
                _PeriodStatus = reader.GetInt32("PeriodStatus"),
                _PostingFrom = reader.GetDateTime("PostingFrom"),
                _PostingTo = reader.GetDateTime("PostingTo"),
                _DueFrom = reader.GetDateTime("DueFrom"),
                _DueTo = reader.GetDateTime("DueTo"),
                _TaxFrom = reader.GetDateTime("TaxFrom"),
                _TaxTo = reader.GetDateTime("TaxTo"),
                _StartOfFiscalYear = reader.GetDateTime("StartOfFiscalYear"),
                _FiscalYear = reader.GetToString("FiscalYear"),
                _AddedBy = reader.GetInt64("AddedBy"),
                _AddedDate = reader.GetDateTime("AddedDate"),
                _UpdatedBy = reader.GetInt64("UpdatedBy"),
                _UpdatedDate = reader.GetDateTime("UpdatedDate"),
            };
        }

        public override object[] SetParm()
        {
            throw new NotImplementedException();
        }
    }
}
