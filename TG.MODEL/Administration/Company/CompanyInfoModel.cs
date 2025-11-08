using TG.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.ComponentModel;

namespace TG.MODEL.Administration.Company
{
    public class CompanyInfoModel:BaseClass
    {
        private Int64? _CompanyId;
        [Browsable(true)]
        [DisplayName("Company Code")]
        public Int64? CompanyId
        {
            get { return _CompanyId; }
            set { _CompanyId = value; }
        }
        private string _CompanyName;
        [Browsable(true)]
        [DisplayName("Name")]
        public string CompanyName
        {
            get { return _CompanyName; }
            set { _CompanyName = value; }
        }
        private string _ComAddress;
        [Browsable(true)]
        [DisplayName("Address")]
        public string ComAddress
        {
            get { return _ComAddress; }
            set { _ComAddress = value; }
        }
        private string _ContactInfo;
        [Browsable(true)]
        [DisplayName("Contact")]
        public string ContactInfo
        {
            get { return _ContactInfo; }
            set { _ContactInfo = value; }
        }
        private string _Email;
        public string Email
        {
            get { return _Email; }
            set { _Email = value; }
        }
        private string _VatReg;
        [Browsable(true)]
        [DisplayName("Vat Registration No")]
        public string VatReg
        {
            get { return _VatReg; }
            set { _VatReg = value; }
        }
        private string _WebAddress;
        [Browsable(true)]
        [DisplayName("Web Address")]
        public string WebAddress
        {
            get { return _WebAddress; }
            set { _WebAddress = value; }
        }



        public override object[] SetParameter()
        {
            object[] arr = { };
            if (this.SetAdded)
            {
                arr = new object[] { _CompanyId, _CompanyName, _ComAddress, _ContactInfo, _Email, _VatReg, _WebAddress };
                this.SpName = "[Administration].[spSaveCompanyInfo]";
            }
            else if (this.SetUpdated)
            {
                arr = new object[] { _CompanyId, _CompanyName, _ComAddress, _ContactInfo, _Email, _VatReg, _WebAddress };
                this.SpName = "[Administration].[spUpdateCompanyInfo]";
            }
            else if (this.SetDeleted)
            {
                arr = new object[] { _CompanyId };
                this.SpName = "[Administration].[spUpdateCompanyInfo]";
            }
            return arr;
        }



        public override object[] SetParm()
        {
            object[] arr = { };
            if (this.SetAdded)
            {
                arr = new object[] { new Dictionary<String, object> { { "CompanyId", _CompanyId }, { "CompanyName", _CompanyName }, { "ComAddress", _ComAddress },
                    { "ContactInfo", _ContactInfo }, { "Email", _Email }, { "VatReg", _VatReg }, { "WebAddress", _WebAddress } } };
                this.SpName = "[Administration].[spSaveCompanyInfo]";
            }
            else if (this.SetUpdated)
            {
                arr = new object[] { new Dictionary<String, object> { { "CompanyId", _CompanyId }, { "CompanyName", _CompanyName },
                    { "ComAddress", _ComAddress }, { "ContactInfo", _ContactInfo }, { "Email", _Email }, { "VatReg", _VatReg }, { "WebAddress", _WebAddress } } };
                this.SpName = "[Administration].[spUpdateCompanyInfo]";
            }
            else if (this.SetDeleted)
            {
                arr = new object[] { new Dictionary<String, object> { { "CompanyId", _CompanyId } } };
                this.SpName = "[Administration].[spDeleteCompanyInfo]";
            }
            return arr;
        }



        public override object MapParameter(IDataReader reader)
        {
            return new CompanyInfoModel
            {
                _CompanyId = reader.GetInt64("CompanyId"),
                _CompanyName = reader.GetToString("CompanyName"),
                _ComAddress = reader.GetToString("ComAddress"),
                _ContactInfo = reader.GetToString("ContactInfo"),
                _Email = reader.GetToString("Email"),
                _VatReg = reader.GetToString("VatReg"),
                _WebAddress = reader.GetToString("WebAddress"),
            };
        }
    }
}
