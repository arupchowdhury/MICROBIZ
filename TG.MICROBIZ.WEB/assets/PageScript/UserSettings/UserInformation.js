
var JQUserInformation;
var obj = new Suraya();
var msg = new UIStyle();
//-**********************-- on load--**********************
$(function () {

    obj.Disable('search');
    obj.Disable('delete');

    JQUserInformation = $('#JQUserInformation');
    JQGetAllUser(JQUserInformation);
    
   
    //***************--Save--**********************---------
    $('form').submit(function (e) {
        e.preventDefault(); 
        obj.SaveData({
            url: rootPath + '/Usersettings/Userinformation',
            form: document.getElementById('myForm'),
            beforeSaveEvent: function (formdata) {
            },
            afterSaveEvent: function () {
                fNew();
                JQUserInformation.trigger("reloadGrid");
            },
            afterErrorEvent: function (message) {
                bootbox.alert({
                    message: message,
                    size: 'small'
                });
            }
        });
       
    })

    

    //****************--Validation Part--***************-----
    $('#EmployeCode').blur(function () {
        var employeCode = $('#EmployeCode').val();
        
        obj.PostHandler({
            AssemblyName: 'TG.MANAGER',
            NameSpaceName: 'TG.MANAGER.Administration.Security',
            ClassName: 'UserinformationMANAGER',
            MethodName: 'GetUserByEmpCode',
            Parm: [employeCode],
            GetResult: function (data) {
                if (data != null)
                    LoadControll(data);
            }
        });

    });

    $('#Confirmpassword').blur(function () {
        if ($('#Confirmpassword').val() != $('#Password').val()){
            bootbox.alert({
                message: message,
                size: 'small'
            });
            $("#Confirmpassword").focus();
            return;
        }
            
    });

    $('#Username').blur(function () {
        var userName = $('#Username').val();
        obj.PostHandler({
            AssemblyName: 'TG.MANAGER',
            NameSpaceName: 'TG.MANAGER.Administration.Security',
            ClassName: 'UserinformationMANAGER',
            MethodName: 'GetUserByUserName',
            Parm: [userName],
            GetResult: function (data) {
                if (data != null)
                    LoadControll(data);
            }
        });
    });
   
})

//****************--Load Data in control************------
function LoadControll(data) {
    $('#SystemId').val(data.SystemId);
    $('#Username').val(data.Username);
    $('#Employecode').val(data.Employecode);
    $('#Employename').val(data.Employename);
    $('#Email').val(data.Email);
    $('#Phone').val(data.Phone);    
    $('#Password').val(data.Password);
    $('#Confirmpassword').val(data.Confirmpassword);

    $('#Department').val(data.Department);
    $('#Designation').val(data.Designation);


    if (data.Admin == 1 || data.Admin=='Yes')
        $('#Admin').prop("checked", true);
    else
        $('#Admin').prop("checked", false);

    if (data.User == 1 || data.User=='Yes')
        $('#User').prop("checked", true);
    else
        $('#User').prop("checked", false);

    if (data.IsActive == 1 || data.IsActive == 'Yes')
        $('#IsActive').prop("checked", true);
    else
        $('#IsActive').prop("checked", false);


    if (data.Username == 'admin') {
        obj.Disable('Username');
    }
    else {
        obj.Enable('Username');
    }
        
}

//--****************************Clear Control--****************************-----
function fNew(){
    obj.RefreshControll();
    obj.Enable('Username');
}

function clear() {
    $('form').find('input:text, input:password, input:file, select, textarea').val('');
    $('form').find('input:radio, input:checkbox').prop('checked', false).prop('selected', false);
};


//--******************Retrive All user--*************
//function GetAllUser()
//{
//    var data = obj.Getdata({
//        url: '/UserSettings/GetAllUserList',
//        values: ''
//    });
//}

//---*********************************** JQ Grid--*****************************************
function JQGetAllUser(JQUserInformation)
{
    JQUserInformation.jqGrid({
        url: rootPath+'/Usersettings/JQUserlist',
        datatype: "json",
        mtype: 'GET',
        colNames: ['SystemId', 'Emp-Code', 'Name', 'E-mail', 'Cell', 'User', 'Password', 'Confirm Password', 'User', 'Admin',
            'Department', 'Designation', 'Usertype','IsActive', 'Edit|Delete'],
        colModel: [
            { name: 'SystemId', index: 'SystemId', key: true, hidden: true, width: 75 },
            { name: 'Employecode', index: 'Employecode', width: 80, hidden: true },
            { name: 'Employename', index: 'Employename', width: 150 },
            { name: 'Email', index: 'Email', width: 150, hidden: false },
            { name: 'Cell', index: 'Cell', width: 120, hidden: false },
            { name: 'Username', index: 'Username', width: 80 },
            { name: 'Password', index: 'Password', width: 0, hidden: true },
            { name: 'Confirmpassword', index: 'Confirmpassword', width: 0, hidden: true },
            { name: 'User', index: 'User', width: 60, formatter: 'checkbox', align: "center", hidden: false },
            { name: 'Admin', index: 'Admin', width: 60, formatter: 'checkbox', align: "center", hidden: false },

            { name: 'Department', index: 'Department', width: 100, hidden: true },
            { name: 'Designation', index: 'Designation', width: 100, hidden: true },
            { name: 'Usertype', index: 'Designation', width: 100, hidden: true},
            { name: 'IsActive', index: 'IsActive', width: 60, formatter: 'checkbox', align: "center", hidden: false },
            //{ name: 'DesignationName', index: 'DesignationName', width: 100, },
            {
                name: 'LinkButton',
                formatter: function (cellvalue, options, rowObject) {
                    return "<a href='#' style='align:center'><span class='glyphicon glyphicon-pencil'  style='color:green'></a>|<a href='#' class='glyphicon glyphicon-trash' style='color:red'></a>";
                }, sortable: false, align: 'left', width: 80, align: "center"
            },
        ],
        sortname: 'SystemId',
        viewrecords: true,
        sortorder: "asc",
        caption: "User List",
        rowNum: 500,        
        height: 300,
        loadonce: false,
        pager: "#pager",
        beforeSelectRow: function (rowid, e) {
            var selectedRow = JQUserInformation.jqGrid('getRowData', rowid);
            var $self = $(this),
                $td = $(e.target).closest("td"),
                rowid = $td.closest("tr.jqgrow").attr("id"),
                iCol = $.jgrid.getCellIndex($td[0]),
                cm = $self.jqGrid("getGridParam", "colModel");
            if (cm[iCol].name === "LinkButton" && e.target.tagName.toUpperCase() === "A") {
                //DeleteUser(selectedRow.UserID);
                return false; // don't select the row on click
            }
            if (cm[iCol].name === "LinkButton" && e.target.tagName.toUpperCase() === "SPAN") {
                var selectedRow = JQUserInformation.jqGrid('getRowData', rowid);
                $('#EmployeCode').val(selectedRow.EmployeCode);
                LoadControll(selectedRow)
                return false;
            }
        }
    });
}

