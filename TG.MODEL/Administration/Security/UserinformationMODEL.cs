using TG.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.ComponentModel;

namespace TG.MODEL.Administration.Security
{
    public class UserinformationMODEL : BaseClass
    {

        private Int64? _SystemId;
        [Browsable(true)]
        [DisplayName("Systen Id")]
        public Int64? SystemId
        {
            get { return _SystemId; }
            set { _SystemId = value; }
        }
        private string _Employecode;
        [Browsable(true)]
        [DisplayName("E Code")]
        public string Employecode
        {
            get { return _Employecode; }
            set { _Employecode = value; }
        }
        private string _Employename;
        [Browsable(true)]
        [DisplayName("Name")]
        public string Employename
        {
            get { return _Employename; }
            set { _Employename = value; }
        }
        private string _Department;
        [Browsable(true)]
        [DisplayName("Department")]
        public string Department
        {
            get { return _Department; }
            set { _Department = value; }
        }
        private string _Designation;
        public string Designation
        {
            get { return _Designation; }
            set { _Designation = value; }
        }
        private string _Email;
        public string Email
        {
            get { return _Email; }
            set { _Email = value; }
        }
        private string _Cell;
        public string Cell
        {
            get { return _Cell; }
            set { _Cell = value; }
        }
        private string _Username;
        [Browsable(true)]
        [DisplayName("User name")]
        public string Username
        {
            get { return _Username; }
            set { _Username = value; }
        }
        private string _Password;
        public string Password
        {
            get { return _Password; }
            set { _Password = value; }
        }
        private string _Confirmpassword;
        [Browsable(true)]
        [DisplayName("Confirm password")]
        public string Confirmpassword
        {
            get { return _Confirmpassword; }
            set { _Confirmpassword = value; }
        }
        private Int32? _Usertype;
        public Int32? Usertype
        {
            get { return _Usertype; }
            set { _Usertype = value; }
        }
        private bool? _Admin;
        public bool? Admin
        {
            get { return _Admin; }
            set { _Admin = value; }
        }
        private bool _User;
        public bool User
        {
            get { return _User; }
            set { _User = value; }
        }
        private bool _IsActive;
        public bool IsActive
        {
            get { return _IsActive; }
            set { _IsActive = value; }
        }


        public override object[] SetParameter()
        {
            object[] arr = { };
            if (this.SetAdded)
            {
                arr = new object[] { _SystemId, _Employecode, _Employename, _Department, _Designation, _Email, _Cell, _Username, _Password, _Confirmpassword, _Usertype, _Admin, _User };
                this.SpName = "[Securities].[spSaveUSERINFORMATION]";
            }
            else if (this.SetUpdated)
            {
                arr = new object[] { _SystemId, _Employecode, _Employename, _Department, _Designation, _Email, _Cell, _Username, _Password, _Confirmpassword, _Usertype, _Admin, _User };
                this.SpName = "[Securities].[spUpdateUSERINFORMATION]";
            }
            else if (this.SetDeleted)
            {
                arr = new object[] { _SystemId };
                this.SpName = "[Securities].[spUpdateUSERINFORMATION]";
            }
            return arr;
        }



        public override object MapParameter(IDataReader reader)
        {
            return new UserinformationMODEL
            {
                _SystemId = reader.GetInt64("SystemId"),
                _Employecode = reader.GetToString("Employecode"),
                _Employename = reader.GetToString("Employename"),
                _Department = reader.GetToString("Department"),
                _Designation = reader.GetToString("Designation"),
                _Email = reader.GetToString("Email"),
                _Cell = reader.GetToString("Cell"),
                _Username = reader.GetToString("Username"),
                _Password = reader.GetToString("Password"),
                _Confirmpassword = reader.GetToString("Confirmpassword"),
                _Usertype = reader.GetInt32("Usertype"),
                _Admin = reader.GetBoolean("Admin"),
                _User = reader.GetBoolean("User"),
                _IsActive= reader.GetBoolean("IsActive"),
            };
        }

        public override object[] SetParm()
        {
            object[] arr = { };
            if (this.SetAdded)
            {
                arr = new object[] { new Dictionary<String, object> { { "SystemId", _SystemId }, { "Employecode", _Employecode }, { "Employename", _Employename },
                    { "Department", _Department }, { "Designation", _Designation }, { "Email", _Email }, { "Cell", _Cell }, { "Username", _Username },
                    { "Password", _Password }, { "Confirmpassword", _Confirmpassword }, { "Usertype", _Usertype }, { "Admin", _Admin }, { "User", _User },
                    { "IsActive", _IsActive } } };
                this.SpName = "[Securities].[spSaveUSERINFORMATION]";
            }
            else if (this.SetUpdated)
            {
                arr = new object[] { new Dictionary<String, object> { { "SystemId", _SystemId }, { "Employecode", _Employecode }, { "Employename", _Employename },
                    { "Department", _Department }, { "Designation", _Designation }, { "Email", _Email }, { "Cell", _Cell }, { "Username", _Username },
                    { "Password", _Password }, { "Confirmpassword", _Confirmpassword }, { "Usertype", _Usertype }, { "Admin", _Admin }, { "User", _User },
                    { "IsActive", _IsActive }} };
                this.SpName = "[Securities].[spUpdateUSERINFORMATION]";
            }
            else if (this.SetDeleted)
            {
                arr = new object[] { new Dictionary<String, object> { { "SystemId", _SystemId } } };
                this.SpName = "[Securities].[spDeleteUSERINFORMATION]";
            }
            return arr;

        }
    }
}
