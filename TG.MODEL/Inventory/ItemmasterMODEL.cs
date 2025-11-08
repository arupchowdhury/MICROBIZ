using TG.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace TG.MODEL.Inventory
{
    public class ItemmasterMODEL:BaseClass
    {

        private Int64? _Itemid;
        public Int64? Itemid
        {
            get { return _Itemid; }
            set { _Itemid = value; }
        }
        private Int64 _Itemtypeid;
        public Int64 Itemtypeid
        {
            get { return _Itemtypeid; }
            set { _Itemtypeid = value; }
        }
        private Int64 _Itemgroupid;
        public Int64 Itemgroupid
        {
            get { return _Itemgroupid; }
            set { _Itemgroupid = value; }
        }
        private string _Itemcode;
        public string Itemcode
        {
            get { return _Itemcode; }
            set { _Itemcode = value; }
        }
        private string _Itemname;
        public string Itemname
        {
            get { return _Itemname; }
            set { _Itemname = value; }
        }
        private string _Forignname;
        public string Forignname
        {
            get { return _Forignname; }
            set { _Forignname = value; }
        }
        private string _Itemdescription;
        public string Itemdescription
        {
            get { return _Itemdescription; }
            set { _Itemdescription = value; }
        }
        private Decimal? _Unitprice;
        public Decimal? Unitprice
        {
            get { return _Unitprice; }
            set { _Unitprice = value; }
        }
        private bool _Inventoryitem;
        public bool Inventoryitem
        {
            get { return _Inventoryitem; }
            set { _Inventoryitem = value; }
        }
        private bool _Salesitem;
        public bool Salesitem
        {
            get { return _Salesitem; }
            set { _Salesitem = value; }
        }
        private bool _Purchaseitem;
        public bool Purchaseitem
        {
            get { return _Purchaseitem; }
            set { _Purchaseitem = value; }
        }
        private Int64? _Currency;
        public Int64? Currency
        {
            get { return _Currency; }
            set { _Currency = value; }
        }
        private string _PUnitofmeasur;
        public string PUnitofmeasur
        {
            get { return _PUnitofmeasur; }
            set { _PUnitofmeasur = value; }
        }
        private Decimal? _PUnitweight;
        public Decimal? PUnitweight
        {
            get { return _PUnitweight; }
            set { _PUnitweight = value; }
        }
        private Int32? _PPacksize;
        public Int32? PPacksize
        {
            get { return _PPacksize; }
            set { _PPacksize = value; }
        }
        private Decimal? _PWidth;
        public Decimal? PWidth
        {
            get { return _PWidth; }
            set { _PWidth = value; }
        }
        private Decimal? _PLengths;
        public Decimal? PLengths
        {
            get { return _PLengths; }
            set { _PLengths = value; }
        }
        private Decimal? _PHeight;
        public Decimal? PHeight
        {
            get { return _PHeight; }
            set { _PHeight = value; }
        }
        private Decimal? _PVolume;
        public Decimal? PVolume
        {
            get { return _PVolume; }
            set { _PVolume = value; }
        }
        private string _SUnitofmeasur;
        public string SUnitofmeasur
        {
            get { return _SUnitofmeasur; }
            set { _SUnitofmeasur = value; }
        }
        private Decimal? _SUnitweight;
        public Decimal? SUnitweight
        {
            get { return _SUnitweight; }
            set { _SUnitweight = value; }
        }
        private Int32? _SPacksize;
        public Int32? SPacksize
        {
            get { return _SPacksize; }
            set { _SPacksize = value; }
        }
        private Decimal? _SWidth;
        public Decimal? SWidth
        {
            get { return _SWidth; }
            set { _SWidth = value; }
        }
        private Decimal? _SLengths;
        public Decimal? SLengths
        {
            get { return _SLengths; }
            set { _SLengths = value; }
        }
        private Decimal? _SHeight;
        public Decimal? SHeight
        {
            get { return _SHeight; }
            set { _SHeight = value; }
        }
        private Decimal? _SVolume;
        public Decimal? SVolume
        {
            get { return _SVolume; }
            set { _SVolume = value; }
        }
        private string _IUnitofmeasure;
        public string IUnitofmeasure
        {
            get { return _IUnitofmeasure; }
            set { _IUnitofmeasure = value; }
        }
        private Decimal? _IUnitweight;
        public Decimal? IUnitweight
        {
            get { return _IUnitweight; }
            set { _IUnitweight = value; }
        }
        private Int32? _Manageitemby;
        public Int32? Manageitemby
        {
            get { return _Manageitemby; }
            set { _Manageitemby = value; }
        }

        public Int64 _Whouseid;
        public Int64 Whouseid
        {
            get { return _Whouseid; }
            set { _Whouseid = value; }
        }

        private string _Whname;
        public string Whname
        {
            get { return _Whname; }
            set { _Whname = value; }
        }




        public override object[] SetParameter()
        {
            object[] arr = { };
            if (this.SetAdded)
            {
                arr = new object[] { _Itemid, _Itemtypeid, _Itemgroupid, _Itemcode, _Itemname, _Forignname,
                    _Itemdescription, _Unitprice, _Inventoryitem, _Salesitem, _Purchaseitem, _Currency, _PUnitofmeasur,
                    _PUnitweight, _PPacksize, _PWidth, _PLengths, _PHeight, _PVolume, _SUnitofmeasur, _SUnitweight,
                    _SPacksize, _SWidth, _SLengths, _SHeight, _SVolume, _IUnitofmeasure, _IUnitweight, _Manageitemby };
                this.SpName = "[Inventory].[spSaveITEMMASTERDATA]";
            }
            else if (this.SetUpdated)
            {
                arr = new object[] { _Itemid, _Itemtypeid, _Itemgroupid, _Itemcode, _Itemname, _Forignname,
                    _Itemdescription, _Unitprice, _Inventoryitem, _Salesitem, _Purchaseitem, _Currency, _PUnitofmeasur,
                    _PUnitweight, _PPacksize, _PWidth, _PLengths, _PHeight, _PVolume, _SUnitofmeasur, _SUnitweight,
                    _SPacksize, _SWidth, _SLengths, _SHeight, _SVolume, _IUnitofmeasure, _IUnitweight, _Manageitemby };
                this.SpName = "[Inventory].[spUpdateITEMMASTERDATA]";
            }
            else if (this.SetDeleted)
            {
                arr = new object[] { _Itemid };
                this.SpName = "[Inventory].[spUpdateITEMMASTERDATA]";
            }
            return arr;
        }



        public override object MapParameter(IDataReader reader)
        {
            return new ItemmasterMODEL
            {
                _Itemid = reader.GetInt64("Itemid"),
                _Itemtypeid = reader.GetInt64("Itemtypeid"),
                _Itemgroupid = reader.GetInt64("Itemgroupid"),
                _Itemcode = reader.GetToString("Itemcode"),
                _Itemname = reader.GetToString("Itemname"),
                _Forignname = reader.GetToString("Forignname"),
                _Itemdescription = reader.GetToString("Itemdescription"),
                _Unitprice = reader.GetDecimal("Unitprice"),
                _Inventoryitem = reader.GetBoolean("Inventoryitem"),
                _Salesitem = reader.GetBoolean("Salesitem"),
                _Purchaseitem = reader.GetBoolean("Purchaseitem"),
                _Currency = reader.GetInt64("Currency"),
                _PUnitofmeasur = reader.GetToString("PUnitofmeasur"),
                _PUnitweight = reader.GetDecimal("PUnitweight"),
                _PPacksize = reader.GetInt32("PPacksize"),
                _PWidth = reader.GetDecimal("PWidth"),
                _PLengths = reader.GetDecimal("PLengths"),
                _PHeight = reader.GetDecimal("PHeight"),
                _PVolume = reader.GetDecimal("PVolume"),
                _SUnitofmeasur = reader.GetToString("SUnitofmeasur"),
                _SUnitweight = reader.GetDecimal("SUnitweight"),
                _SPacksize = reader.GetInt32("SPacksize"),
                _SWidth = reader.GetDecimal("SWidth"),
                _SLengths = reader.GetDecimal("SLengths"),
                _SHeight = reader.GetDecimal("SHeight"),
                _SVolume = reader.GetDecimal("SVolume"),
                _IUnitofmeasure = reader.GetToString("IUnitofmeasure"),
                _IUnitweight = reader.GetDecimal("IUnitweight"),
                _Manageitemby = reader.GetInt32("Manageitemby"),
            };
        }


        public object MapParameter_1(IDataReader reader)
        {
            return new ItemmasterMODEL
            {
                _Itemid = reader.GetInt64("Itemid"),
                _Itemtypeid = reader.GetInt64("Itemtypeid"),
                _Itemgroupid = reader.GetInt64("Itemgroupid"),
                _Itemcode = reader.GetToString("Itemcode"),
                _Itemname = reader.GetToString("Itemname"),
                _Forignname = reader.GetToString("Forignname"),
                _Itemdescription = reader.GetToString("Itemdescription"),
                _Unitprice = reader.GetDecimal("Unitprice"),
                _Inventoryitem = reader.GetBoolean("Inventoryitem"),
                _Salesitem = reader.GetBoolean("Salesitem"),
                _Purchaseitem = reader.GetBoolean("Purchaseitem"),
                _Currency = reader.GetInt64("Currency"),
                _PUnitofmeasur = reader.GetToString("PUnitofmeasur"),
                _PUnitweight = reader.GetDecimal("PUnitweight"),
                _PPacksize = reader.GetInt32("PPacksize"),
                _PWidth = reader.GetDecimal("PWidth"),
                _PLengths = reader.GetDecimal("PLengths"),
                _PHeight = reader.GetDecimal("PHeight"),
                _PVolume = reader.GetDecimal("PVolume"),
                _SUnitofmeasur = reader.GetToString("SUnitofmeasur"),
                _SUnitweight = reader.GetDecimal("SUnitweight"),
                _SPacksize = reader.GetInt32("SPacksize"),
                _SWidth = reader.GetDecimal("SWidth"),
                _SLengths = reader.GetDecimal("SLengths"),
                _SHeight = reader.GetDecimal("SHeight"),
                _SVolume = reader.GetDecimal("SVolume"),
                _IUnitofmeasure = reader.GetToString("IUnitofmeasure"),
                _IUnitweight = reader.GetDecimal("IUnitweight"),
                _Manageitemby = reader.GetInt32("Manageitemby"),
                _Whouseid = reader.GetInt64("Whouseid"),
                _Whname = reader.GetToString("Whname")
            };
        }

        public override object[] SetParm()
        {
            throw new NotImplementedException();
        }
    }
}
