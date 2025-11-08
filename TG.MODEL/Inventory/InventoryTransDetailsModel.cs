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
    public class InventoryTransDetailsModel:BaseClass
    {


        private Int64 _TransId;
        public Int64 TransId
        {
            get { return _TransId; }
            set { _TransId = value; }
        }
        private Int64 _DocNum;
        public Int64 DocNum
        {
            get { return _DocNum; }
            set { _DocNum = value; }
        }
        private Int64 _BaseDoc;
        public Int64 BaseDoc
        {
            get { return _BaseDoc; }
            set { _BaseDoc = value; }
        }
        private Int64 _ItemId;
        public Int64 ItemId
        {
            get { return _ItemId; }
            set { _ItemId = value; }
        }
        private string _ItemCode;
        public string ItemCode
        {
            get { return _ItemCode; }
            set { _ItemCode = value; }
        }
        private string _ItemName;
        public string ItemName
        {
            get { return _ItemName; }
            set { _ItemName = value; }
        }
        private Int64 _Itemgroupid;
        public Int64 Itemgroupid
        {
            get { return _Itemgroupid; }
            set { _Itemgroupid = value; }
        }
        private Decimal _Quantity;
        public Decimal Quantity
        {
            get { return _Quantity; }
            set { _Quantity = value; }
        }
        private Int64 _DocType;
        public Int64 DocType
        {
            get { return _DocType; }
            set { _DocType = value; }
        }
        private string _Jstatus;
        public string Jstatus
        {
            get { return _Jstatus; }
            set { _Jstatus = value; }
        }
        private Int64 _WHId;
        public Int64 WHId
        {
            get { return _WHId; }
            set { _WHId = value; }
        }
        private string _WHname;
        public string WHname
        {
            get { return _WHname; }
            set { _WHname = value; }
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


        public override object[] SetParameter()
        {
            object[] arr = { };
            if (this.SetAdded)
            {
                arr = new object[] { _TransId, _DocNum, _BaseDoc, _ItemId, _ItemCode, _ItemName, _Itemgroupid, _Quantity, _DocType, _Jstatus, _WHId, _WHname, _DocDate.DBFormatDate(), _Remark, _AddedBy, _AddedDate.DBFormatDate(), _UpdatedBy, _UpdatedDate.DBFormatDate(), _PeriodCode };
                this.SpName = "[Inventory].[spSaveInventoryTransDetails]";
            }
            else if (this.SetUpdated)
            {
                arr = new object[] { _TransId, _DocNum, _BaseDoc, _ItemId, _ItemCode, _ItemName, _Itemgroupid, _Quantity, _DocType, _Jstatus, _WHId, _WHname, _DocDate.DBFormatDate(), _Remark, _AddedBy, _AddedDate.DBFormatDate(), _UpdatedBy, _UpdatedDate.DBFormatDate(), _PeriodCode };
                this.SpName = "[Inventory].[spUpdateInventoryTransDetails]";
            }
            else if (this.SetDeleted)
            {
                arr = new object[] { _TransId };
                this.SpName = "[Inventory].[spDeleteInventoryTransDetails]";
            }
            return arr;
        }



        public override object MapParameter(IDataReader reader)
        {
            return new InventoryTransDetailsModel
            {
                _TransId = reader.GetInt64("TransId"),
                _DocNum = reader.GetInt64("DocNum"),
                _BaseDoc = reader.GetInt64("BaseDoc"),
                _ItemId = reader.GetInt64("ItemId"),
                _ItemCode = reader.GetToString("ItemCode"),
                _ItemName = reader.GetToString("ItemName"),
                _Itemgroupid = reader.GetInt64("Itemgroupid"),
                _Quantity = reader.GetDecimal("Quantity"),
                _DocType = reader.GetInt64("DocType"),
                _Jstatus = reader.GetToString("Jstatus"),
                _WHId = reader.GetInt64("WHId"),
                _WHname = reader.GetToString("WHname"),
                _DocDate = reader.GetDateTime("DocDate"),
                _Remark = reader.GetToString("Remark"),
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
