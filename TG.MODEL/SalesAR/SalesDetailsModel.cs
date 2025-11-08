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
    public class SalesDetailsModel:BaseClass
    {


        private Int64? _StransId;
        public Int64? StransId
        {
            get { return _StransId; }
            set { _StransId = value; }
        }
        private Int64 _DocNum;
        public Int64 DocNum
        {
            get { return _DocNum; }
            set { _DocNum = value; }
        }
        private string _ItmCode;
        public string ItmCode
        {
            get { return _ItmCode; }
            set { _ItmCode = value; }
        }
        private string _Uom;
        public string Uom
        {
            get { return _Uom; }
            set { _Uom = value; }
        }
        private Decimal _UnitPrice;
        public Decimal UnitPrice
        {
            get { return _UnitPrice; }
            set { _UnitPrice = value; }
        }
        private Decimal _Quantity;
        public Decimal Quantity
        {
            get { return _Quantity; }
            set { _Quantity = value; }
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
        private Decimal _VatAmt;
        public Decimal VatAmt
        {
            get { return _VatAmt; }
            set { _VatAmt = value; }
        }
        private Decimal _DisPrcnt;
        public Decimal DisPrcnt
        {
            get { return _DisPrcnt; }
            set { _DisPrcnt = value; }
        }
        private Decimal _DisAmt;
        public Decimal DisAmt
        {
            get { return _DisAmt; }
            set { _DisAmt = value; }
        }
        private Decimal _PrcAfterDisc;
        public Decimal PrcAfterDisc
        {
            get { return _PrcAfterDisc; }
            set { _PrcAfterDisc = value; }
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
        private DateTime _UpdateDate;
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = Static._DateformatebdProp)]
        public DateTime UpdateDate
        {
            get { return _UpdateDate; }
            set { _UpdateDate = value; }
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

        private Int64 _Whouseid;
        public Int64 Whouseid
        {
            get { return _Whouseid; }
            set { _Whouseid = value; }
        }

        private string _PeriodCode;
        public string PeriodCode
        {
            get { return _PeriodCode; }
            set { _PeriodCode = value; }
        }

        private Int64 _BaseRef;
        public Int64 BaseRef
        {
            get { return _BaseRef; }
            set { _BaseRef = value; }
        }
        private Int64 _BaseRef1;
        public Int64 BaseRef1
        {
            get { return _BaseRef1; }
            set { _BaseRef1 = value; }
        }

        private Int64 _DtransId;
        public Int64 DtransId
        {
            get { return _DtransId; }
            set { _DtransId = value; }
        }
        
        public override object[] SetParameter()
        {
            object[] arr = { };
            if (this.SetAdded)
            {
                arr = new object[] { _StransId, _DocNum, _ItmCode, _Uom, _UnitPrice, _Quantity, _TotalPrice, _VatPrcnt, _VatAmt, _DisPrcnt, _DisAmt, _PrcAfterDisc, _AddedBy, _AddedDate.DBFormatDate(), _UpdatedBy, _UpdateDate.DBFormatDate(), _DocDate.DBFormatDate(), _DueDate.DBFormatDate(), _Whouseid, _PeriodCode };
                this.SpName = "[Sales].[spSaveSalesOrderD]";
            }
            else if (this.SetUpdated)
            {
                arr = new object[] { _StransId, _DocNum, _ItmCode, _Uom, _UnitPrice, _Quantity, _TotalPrice, _VatPrcnt, _VatAmt, _DisPrcnt, _DisAmt, _PrcAfterDisc, _AddedBy, _AddedDate.DBFormatDate(), _UpdatedBy, _UpdateDate.DBFormatDate(), _DocDate.DBFormatDate(), _DueDate.DBFormatDate(), _Whouseid, _PeriodCode };
                this.SpName = "[Sales].[spUpdateSalesOrderD]";
            }
            else if (this.SetDeleted)
            {
                arr = new object[] { _StransId };
                this.SpName = "[Sales].[spDeleteSalesOrderD]";
            }
            return arr;
        }



        public override object MapParameter(IDataReader reader)
        {
            return new SalesDetailsModel
            {
                _StransId = reader.GetInt64("StransId"),
                _DocNum = reader.GetInt64("DocNum"),                
                _ItmCode = reader.GetToString("ItmCode"),
                _Uom = reader.GetToString("Uom"),
                _UnitPrice = reader.GetDecimal("UnitPrice"),
                _Quantity = reader.GetDecimal("Quantity"),
                _TotalPrice = reader.GetDecimal("TotalPrice"),
                _VatPrcnt = reader.GetDecimal("VatPrcnt"),
                _VatAmt = reader.GetDecimal("VatAmt"),
                _DisPrcnt = reader.GetDecimal("DisPrcnt"),
                _DisAmt = reader.GetDecimal("DisAmt"),
                _PrcAfterDisc = reader.GetDecimal("PrcAfterDisc"),
                _AddedBy = reader.GetInt64("AddedBy"),
                _AddedDate = reader.GetDateTime("AddedDate"),
                _UpdatedBy = reader.GetInt64("UpdatedBy"),
                _UpdateDate = reader.GetDateTime("UpdateDate"),
                _DocDate = reader.GetDateTime("DocDate"),
                _DueDate = reader.GetDateTime("DueDate"),
                _Whouseid = reader.GetInt64("Whouseid"),
                _PeriodCode = reader.GetToString("PeriodCode")
            };
        }

        public object MapParameter_1(IDataReader reader)
        {
            return new SalesDetailsModel
            {
                _BaseRef1 = reader.GetInt64("BaseRef1"),
                _BaseRef = reader.GetInt64("BaseRef"),
                _DocNum = reader.GetInt64("DocNum"),
                _DtransId = reader.GetInt64("DtransId"),
                _ItmCode = reader.GetToString("ItmCode"),
                _Uom = reader.GetToString("Uom"),
                _UnitPrice = reader.GetDecimal("UnitPrice"),
                _Quantity = reader.GetDecimal("Quantity"),
                _TotalPrice = reader.GetDecimal("TotalPrice"),
                _VatPrcnt = reader.GetDecimal("VatPrcnt"),
                _VatAmt = reader.GetDecimal("VatAmt"),
                _DisPrcnt = reader.GetDecimal("DisPrcnt"),
                _DisAmt = reader.GetDecimal("DisAmt"),
                _PrcAfterDisc = reader.GetDecimal("PrcAfterDisc"),
                _AddedBy = reader.GetInt64("AddedBy"),
                _AddedDate = reader.GetDateTime("AddedDate"),
                _UpdatedBy = reader.GetInt64("UpdatedBy"),
                _UpdateDate = reader.GetDateTime("UpdateDate"),
                _DocDate = reader.GetDateTime("DocDate"),
                _DueDate = reader.GetDateTime("DueDate"),
                _Whouseid = reader.GetInt64("Whouseid"),
                _PeriodCode = reader.GetToString("PeriodCode")
            };
        }

        public override object[] SetParm()
        {
            throw new NotImplementedException();
        }
    }
}
