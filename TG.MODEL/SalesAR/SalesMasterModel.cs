using TG.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.ComponentModel.DataAnnotations;

namespace TG.MODEL.SalesAR
{
    public class SalesMasterModel:BaseClass
    {

        private Int64? _Sid;
        public Int64? Sid
        {
            get { return _Sid; }
            set { _Sid = value; }
        }

        private Int64 _SDocNum;
        public Int64 SDocNum
        {
            get { return _SDocNum; }
            set { _SDocNum = value; }
        }
        private Int64 _SeriseNum;
        public Int64 SeriseNum
        {
            get { return _SeriseNum; }
            set { _SeriseNum = value; }
        }
        private string _CustId;
        public string CustId
        {
            get { return _CustId; }
            set { _CustId = value; }
        }
        private string _CustNm;
        public string CustNm
        {
            get { return _CustNm; }
            set { _CustNm = value; }
        }

        private Int64 _CustomerType;
        public Int64 CustomerType
        {
            get { return _CustomerType; }
            set { _CustomerType = value; }
        }
        private DateTime _DocDate;
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = Static._DateformatebdProp)]
        public DateTime DocDate
        {
            get { return _DocDate; }
            set { _DocDate = value; }
        }
        private DateTime _DueDate;
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = Static._DateformatebdProp)]
        public DateTime DueDate
        {
            get { return _DueDate; }
            set { _DueDate = value; }
        }
        private Decimal _TotalPrice;
        public Decimal TotalPrice
        {
            get { return _TotalPrice; }
            set { _TotalPrice = value; }
        }
        private Decimal _VatPrcnt;
        public Decimal VatPrcnt
        {
            get { return _VatPrcnt; }
            set { _VatPrcnt = value; }
        }
        private Decimal _TotalVat;
        public Decimal TotalVat
        {
            get { return _TotalVat; }
            set { _TotalVat = value; }
        }
        private Decimal _DiscPrcnt;
        public Decimal DiscPrcnt
        {
            get { return _DiscPrcnt; }
            set { _DiscPrcnt = value; }
        }
        private Decimal _DiscVal;
        public Decimal DiscVal
        {
            get { return _DiscVal; }
            set { _DiscVal = value; }
        }
        private Decimal _PriceAfterDisc;
        public Decimal PriceAfterDisc
        {
            get { return _PriceAfterDisc; }
            set { _PriceAfterDisc = value; }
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
        private string _PeriodCode;
        public string PeriodCode
        {
            get { return _PeriodCode; }
            set { _PeriodCode = value; }
        }
        private string _Ref2;
        public string Ref2
        {
            get { return _Ref2; }
            set { _Ref2 = value; }
        }
        private string _Ref3;
        public string Ref3
        {
            get { return _Ref3; }
            set { _Ref3 = value; }
        }
        private string _Ref4;
        public string Ref4
        {
            get { return _Ref4; }
            set { _Ref4 = value; }
        }
        private string _Ref5;
        public string Ref5
        {
            get { return _Ref5; }
            set { _Ref5 = value; }
        }

        private Int64 _DocStatus;
        public Int64 DocStatus
        {
            get { return _DocStatus; }
            set { _DocStatus = value; }
        }


        public override object[] SetParameter()
        {
            object[] arr = { };
            if (this.SetAdded)
            {
                arr = new object[] { _Sid,_SDocNum, _SeriseNum, _CustId, _CustNm, _DocDate.DBFormatDate(), _DueDate.DBFormatDate(), _TotalPrice, _VatPrcnt, _TotalVat, _DiscPrcnt, _DiscVal, _PriceAfterDisc, _AddedBy, _AddedDate.DBFormatDate(), _UpdatedBy, _UpdatedDate.DBFormatDate(), _PeriodCode, _Ref2, _Ref3, _Ref4, _Ref5,_DocStatus };
                this.SpName = "[Sales].[spSaveSalesOrderM]";
            }
            else if (this.SetUpdated)
            {
                arr = new object[] { _Sid,_SDocNum, _SeriseNum, _CustId, _CustNm, _DocDate.DBFormatDate(), _DueDate.DBFormatDate(), _TotalPrice, _VatPrcnt, _TotalVat, _DiscPrcnt, _DiscVal, _PriceAfterDisc, _AddedBy, _AddedDate.DBFormatDate(), _UpdatedBy, _UpdatedDate.DBFormatDate(), _PeriodCode, _Ref2, _Ref3, _Ref4, _Ref5, _DocStatus };
                this.SpName = "[Sales].[spUpdateSalesOrderM]";
            }
            else if (this.SetDeleted)
            {
                arr = new object[] { _Sid,_SDocNum };
                this.SpName = "[Sales].[spUpdateSalesOrderM]";
            }
            return arr;
        }



        public override object MapParameter(IDataReader reader)
        {
            return new SalesMasterModel
            {
                _Sid = reader.GetInt64("Sid"),
                _SDocNum = reader.GetInt64("SDocNum"),
                _SeriseNum = reader.GetInt64("SeriseNum"),
                _CustId = reader.GetToString("CustId"),
                _CustNm = reader.GetToString("CustNm"),
                _DocDate = reader.GetDateTime("DocDate"),
                _DueDate = reader.GetDateTime("DueDate"),
                _TotalPrice = reader.GetDecimal("TotalPrice"),
                _VatPrcnt = reader.GetDecimal("VatPrcnt"),
                _TotalVat = reader.GetDecimal("TotalVat"),
                _DiscPrcnt = reader.GetDecimal("DiscPrcnt"),
                _DiscVal = reader.GetDecimal("DiscVal"),
                _PriceAfterDisc = reader.GetDecimal("PriceAfterDisc"),
                _AddedBy = reader.GetInt64("AddedBy"),
                _AddedDate = reader.GetDateTime("AddedDate"),
                _UpdatedBy = reader.GetInt64("UpdatedBy"),
                _UpdatedDate = reader.GetDateTime("UpdatedDate"),
                _PeriodCode = reader.GetToString("PeriodCode"),
                _Ref2 = reader.GetToString("Ref2"),
                _Ref3 = reader.GetToString("Ref3"),
                _Ref4 = reader.GetToString("Ref4"),
                _Ref5 = reader.GetToString("Ref5"),
                _DocStatus = reader.GetInt64("DocStatus")
            };
        }

        public override object[] SetParm()
        {
            throw new NotImplementedException();
        }
    }
}
