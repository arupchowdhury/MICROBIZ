using TG.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace TG.MODEL.BusinessPartner
{
    public class BusinessPartnerModel:BaseClass
    {


        private Int64? _Sid;
        public Int64? Sid
        {
            get { return _Sid; }
            set { _Sid = value; }
        }
        private string _CustomerId;
        [Browsable(true)]
        [DisplayName("Customer Code")]
        public string CustomerId
        {
            get { return _CustomerId; }
            set { _CustomerId = value; }
        }
        private Int64 _CustomerType;
        [Browsable(true)]
        [DisplayName("Cust-Type")]
        public Int64 CustomerType
        {
            get { return _CustomerType; }
            set { _CustomerType = value; }
        }
        private string _CustomerName;
        [Browsable(true)]
        [DisplayName("Name")]
        public string CustomerName
        {
            get { return _CustomerName; }
            set { _CustomerName = value; }
        }
        private string _Address;
        [Browsable(true)]
        [DisplayName("Bill Address")]
        public string Address
        {
            get
            {
                if (_Address == null)
                    return String.Empty;
                else
                    return _Address;
            }
            set { _Address = value; }
        }
        private string _BusinessUnit;
        [Browsable(true)]
        [DisplayName("Business Unit")]
        public string BusinessUnit
        {
            get
            {
                if (_BusinessUnit == null)
                    return String.Empty;
                else
                    return _BusinessUnit;
            }
            set { _BusinessUnit = value; }
        }
        private string _ContactPerson;
        [Browsable(true)]
        [DisplayName("Contact Person")]
        public string ContactPerson
        {
            get
            {
                if (_ContactPerson == null)
                    return String.Empty;
                else
                    return _ContactPerson;
            }
            set { _ContactPerson = value; }
        }
        private string _Contact1;
        [Browsable(true)]
        [DisplayName("Contact-1")]
        public string Contact1
        {
            get
            {
                if (_Contact1 == null)
                    return String.Empty;
                else
                    return _Contact1;
            }
            set { _Contact1 = value; }
        }
        private string _Contact2;
        [Browsable(true)]
        [DisplayName("Contact-2")]
        public string Contact2
        {
            get
            {
                if (_Contact2 == null)
                    return String.Empty;
                else
                    return _Contact2;
            }
            set { _Contact2 = value; }
        }
        private string _Mobile;
        public string Mobile
        {
            get {
                if (_Mobile == null)
                    return String.Empty;
                else
                    return _Mobile;
            }
            set { _Mobile = value; }
        }
        private string _Email;
        //[EmptyString(NullVal = "")]
        public string Email
        {
            get {
                if (_Email == null)
                    return String.Empty;
                else
                    return _Email;
            }
            set { _Email = value; }
        }
        private string _WebAddress;
        [Browsable(true)]
        [DisplayName("Web Address")]        
        public string WebAddress
        {
            get {
                if(_WebAddress==null)
                    return String.Empty;
                else
                    return _WebAddress;
            }
            set { _WebAddress = value; }
        }
        private string _VatReg;
        [Browsable(true)]
        [DisplayName("Vat Registration No")]
        public string VatReg
        {
            get
            {
                if (_VatReg == null)
                    return String.Empty;
                else
                    return _VatReg;
            }
            set { _VatReg = value; }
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

        private String _Prefix;
        public String Prefix
        {
            get { return _Prefix; }
            set { _Prefix = value; }
        }

        public override object[] SetParameter()
        {
            object[] arr = { };
            if (this.SetAdded)
            {
                arr = new object[] { _Sid, _CustomerId, _CustomerType, _CustomerName, _Address, _BusinessUnit, _ContactPerson, _Contact1, _Contact2, _Mobile, _Email, _WebAddress, _VatReg, _AddedBy, _AddedDate.DBFormatDateTime(), _UpdatedBy, _UpdatedDate.DBFormatDateTime(),_Prefix };
                this.SpName = "[BusinessPartner].[spSaveBusinessPartnerMasterData]";
            }
            else if (this.SetUpdated)
            {
                arr = new object[] { _Sid, _CustomerId, _CustomerType, _CustomerName, _Address, _BusinessUnit, _ContactPerson, _Contact1, _Contact2, _Mobile, _Email, _WebAddress, _VatReg, _AddedBy, _AddedDate.DBFormatDateTime(), _UpdatedBy, _UpdatedDate.DBFormatDateTime(), _Prefix };
                this.SpName = "[BusinessPartner].[spUpdateBusinessPartnerMasterData]";
            }
            else if (this.SetDeleted)
            {
                arr = new object[] { _Sid };
                this.SpName = "[BusinessPartner].[spUpdateBusinessPartnerMasterData]";
            }
            return arr;
        }


        public override object[] SetParm()
        {
            object[] arr = { };
            if (this.SetAdded)
            {
                arr = new object[] { new Dictionary<String, object> { { "Sid", _Sid }, { "CustomerId", _CustomerId }, { "CustomerType", _CustomerType },
                    { "CustomerName", _CustomerName }, { "Address", _Address }, { "BusinessUnit", _BusinessUnit }, { "ContactPerson", _ContactPerson },
                    { "Contact1", _Contact1 }, { "Contact2", _Contact2 }, { "Mobile", _Mobile }, { "Email", _Email }, { "WebAddress", _WebAddress },
                    { "VatReg", _VatReg }, { "AddedBy", _AddedBy }, { "AddedDate", _AddedDate.DBFormatDateTime() }, { "UpdatedBy", _UpdatedBy },
                    { "UpdatedDate", _UpdatedDate.DBFormatDateTime() }, { "Prefix", _Prefix } } };
                this.SpName = "[BusinessPartner].[spSaveBusinessPartnerMasterData]";
            }
            else if (this.SetUpdated)
            {
                arr = new object[] { new Dictionary<String, object> { { "Sid", _Sid }, { "CustomerId", _CustomerId }, { "CustomerType", _CustomerType },
                    { "CustomerName", _CustomerName }, { "Address", _Address }, { "BusinessUnit", _BusinessUnit }, { "ContactPerson", _ContactPerson },
                    { "Contact1", _Contact1 }, { "Contact2", _Contact2 }, { "Mobile", _Mobile }, { "Email", _Email }, { "WebAddress", _WebAddress },
                    { "VatReg", _VatReg }, { "AddedBy", _AddedBy }, { "AddedDate", _AddedDate.DBFormatDateTime() }, { "UpdatedBy", _UpdatedBy },
                    { "UpdatedDate", _UpdatedDate.DBFormatDateTime() }, { "Prefix", _Prefix } } };
                this.SpName = "[BusinessPartner].[spUpdateBusinessPartnerMasterData]";
            }
            else if (this.SetDeleted)
            {
                arr = new object[] { new Dictionary<String, object> { { "Sid", _Sid } } };
                this.SpName = "[BusinessPartner].[spDeleteBusinessPartnerMasterData]";
            }
            return arr;
        }


        public override object MapParameter(IDataReader reader)
        {
            return new BusinessPartnerModel
            {
                _Sid = reader.GetInt64("Sid"),
                _CustomerId = reader.GetToString("CustomerId"),
                _CustomerType = reader.GetInt64("CustomerType"),
                _CustomerName = reader.GetToString("CustomerName"),
                _Address = reader.GetToString("Address"),
                _BusinessUnit = reader.GetToString("BusinessUnit"),
                _ContactPerson = reader.GetToString("ContactPerson"),
                _Contact1 = reader.GetToString("Contact1"),
                _Contact2 = reader.GetToString("Contact2"),
                _Mobile = reader.GetToString("Mobile"),
                _Email = reader.GetToString("Email"),
                _WebAddress = reader.GetToString("WebAddress"),
                _VatReg = reader.GetToString("VatReg"),
                _AddedBy = reader.GetInt64("AddedBy"),
                _AddedDate = reader.GetDateTime("AddedDate"),
                _UpdatedBy = reader.GetInt64("UpdatedBy"),
                _UpdatedDate = reader.GetDateTime("UpdatedDate"),
                _Prefix=reader.GetToString("Prefix")
            };
        }        
    }
}
