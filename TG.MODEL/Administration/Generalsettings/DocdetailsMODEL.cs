using TG.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace TG.MODEL.Administration.Generalsettings
{
    public class DocdetailsMODEL:BaseClass
    {


        private Int64? _Sid;
        public Int64? Sid
        {
            get { return _Sid; }
            set { _Sid = value; }
        }
        private Int64? _DocNum;
        public Int64? DocNum
        {
            get { return _DocNum; }
            set { _DocNum = value; }
        }
        private string _SeriesName;
        public string SeriesName
        {
            get { return _SeriesName; }
            set { _SeriesName = value; }
        }
        private Int64 _FirstNum;
        public Int64 FirstNum
        {
            get { return _FirstNum; }
            set { _FirstNum = value; }
        }
        private Int64 _NextNum;
        public Int64 NextNum
        {
            get { return _NextNum; }
            set { _NextNum = value; }
        }
        private Int64 _LastNum;
        public Int64 LastNum
        {
            get { return _LastNum; }
            set { _LastNum = value; }
        }
        private string _PeriodIndecator;
        public string PeriodIndecator
        {
            get { return _PeriodIndecator; }
            set { _PeriodIndecator = value; }
        }
        private bool _Lock;
        public bool Lock
        {
            get { return _Lock; }
            set { _Lock = value; }
        }
        private bool _Default;
        public bool Default
        {
            get { return _Default; }
            set { _Default = value; }
        }
        private DateTime _StartDate;
        public DateTime StartDate
        {
            get { return _StartDate; }
            set { _StartDate = value; }
        }
        private DateTime _EndDate;
        public DateTime EndDate
        {
            get { return _EndDate; }
            set { _EndDate = value; }
        }
        private Int64 _AddedBy;
        public Int64 AddedBy
        {
            get { return _AddedBy; }
            set { _AddedBy = value; }
        }
        private DateTime _AddedDate;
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
                arr = new object[] { _Sid, _DocNum, _SeriesName, _FirstNum, _NextNum, _LastNum, _PeriodIndecator, _Lock, _Default, _StartDate.DBFormatDate(), _EndDate.DBFormatDate(), _AddedBy, _AddedDate.DBFormatDate(), _UpdatedBy, _UpdatedDate.DBFormatDate() };
                this.SpName = "[Administration].[spSaveDOCDETAILS]";
            }
            else if (this.SetUpdated)
            {
                arr = new object[] { _Sid, _DocNum, _SeriesName, _FirstNum, _NextNum, _LastNum, _PeriodIndecator, _Lock, _Default, _StartDate.DBFormatDate(), _EndDate.DBFormatDate(), _AddedBy, _AddedDate.DBFormatDate(), _UpdatedBy, _UpdatedDate.DBFormatDate() };
                this.SpName = "[Administration].[spUpdateDOCDETAILS]";
            }
            else if (this.SetDeleted)
            {
                arr = new object[] { _Sid };
                this.SpName = "[Administration].[spUpdateDOCDETAILS]";
            }
            return arr;
        }



        public override object MapParameter(IDataReader reader)
        {
            return new DocdetailsMODEL
            {
                _Sid = reader.GetInt64("Sid"),
                _DocNum = reader.GetInt64("DocNum"),
                _SeriesName = reader.GetToString("SeriesName"),
                _FirstNum = reader.GetInt64("FirstNum"),
                _NextNum = reader.GetInt64("NextNum"),
                _LastNum = reader.GetInt64("LastNum"),
                _PeriodIndecator = reader.GetToString("PeriodIndecator"),
                _Lock = reader.GetBoolean("Lock"),
                _Default = reader.GetBoolean("Default"),
                _StartDate = reader.GetDateTime("StartDate"),
                _EndDate = reader.GetDateTime("EndDate"),
                _AddedBy = reader.GetInt64("AddedBy"),
                _AddedDate = reader.GetDateTime("AddedDate"),
                _UpdatedBy = reader.GetInt64("UpdatedBy"),
                _UpdatedDate = reader.GetDateTime("UpdatedDate"),
            };
        }
        public object MapParameter_1(IDataReader reader)
        {
            return new DocdetailsMODEL
            {
                _Sid = reader.GetInt64("Sid"),
            };
        }

        public override object[] SetParm()
        {
            throw new NotImplementedException();
        }
    }
}
