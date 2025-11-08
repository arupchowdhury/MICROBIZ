var JQMenuListGrid;
var JQUserInformation;
var obj = new Suraya();
var msg = new UIStyle();

var mydata = [];
var mydataMenu = [];
$(function () {
    //****************JQGrid*************

    obj.Disable('search');
    obj.Disable('delete');
    
    JQUserInformation = $('#JQUserInformation');
    JQGetAllUser(JQUserInformation);
    fnUserList();
    /*====================================*/
    JQMenuListGrid = $('#JQMenuPermissionList');
    JQMenuList(JQMenuListGrid);

    //****************Submit*********************
    $('form').submit(function (e) {
        e.preventDefault();
        obj.SaveData({
            url: rootPath + '/Usersettings/MenuPermission',
            form: document.getElementById('myForm'),
            afterSaveEvent: function () {                
                JQMenuListGrid.jqGrid("clearGridData", true);
                fnMenulist($('#SystemId').val())
            },
            beforeSaveEvent: function (formdata) {
                var menulist = $('#JQMenuPermissionList').getRowData();
                formdata.append('systemId', $('#SystemId').val());
                obj.addListWithForm(formdata, menulist, 'menuList');
            },
            afterErrorEvent: function (message) {
                bootbox.alert({
                    message: message,
                    size: 'small'
                });
            }

        });
    });
    //***************Leave Event********************   
    $('#UserID').change(function () {
        var userid = $('#UserID').val();
        $("#JQMenuPermissionList").setGridParam({ postData: { id: userid } });
        $("#JQMenuPermissionList").trigger('reloadGrid', [{ id: userid }]);
    })

    

});


//****************************************************************

function getAllSelectOptions() {
    var states = {
        '1': 'No Authorization','3': 'Full Authorization'
    };
    return states;
}





//---*********************************** JQ Grid--*****************************************
function JQGetAllUser(JQUserInformation) {
    JQUserInformation.jqGrid({
        //url: rootPath + '/UserSettings/GetAllUserList',
        //datatype: "json",
        //mtype: 'GET',
        datatype: 'local',
        data: mydata,
        colNames: ['SystemId', 'Code', 'Full Name', 'E-mail', 'Contact', 'User Name', 'Password', 'Confirm Password', 'IsActive', 'IsAdmin', 'Department', 'Designation', 'Department-', 'Designation-', '||'],
        colModel: [
            { name: 'SystemId', index: 'ID', key: true, hidden: true, width: 75 },
            { name: 'Employecode', index: 'EmployeeCode', width: 80, align: "center", hidden: true },
            { name: 'Employename', index: 'EmployeeName', width: 200, align: "center", hidden: true },
            { name: 'Email', index: 'Email', width: 120, hidden: true },
            { name: 'Phone', index: 'Phone', width: 100, hidden: true },
            { name: 'Username', index: 'Username', width: 200, align: "left" },
            { name: 'Password', index: 'Password', width: 0, hidden: true },
            { name: 'Confirmpassword', index: 'ConfirmPassword', width: 0, hidden: true },
            { name: 'Isactive', index: 'IsActive', width: 60, formatter: 'checkbox', align: "center", hidden: true },
            { name: 'Isadmin', index: 'IsAdmin', width: 60, formatter: 'checkbox', align: "center", hidden: true },

            { name: 'Department', index: 'Department', width: 100, hidden: true },
            { name: 'Designation', index: 'Designation', width: 100, hidden: true },

            { name: 'DepartmentName', index: 'DepartmentName', width: 100, hidden: true },
            { name: 'DesignationName', index: 'DesignationName', width: 100, hidden: true },
            {
                name: 'LinkButton',
                formatter: function (cellvalue, options, rowObject) {
                    return "<a href='#' style='align:center'><span class='glyphicon glyphicon-pencil'  style='color:green'></a>";
                }, sortable: false, align: 'left', width: 30, align: "center"
            },
        ],
        sortname: 'UserID',
        viewrecords: true,
        sortorder: "asc",
        caption: "User List",
        rowNum: 500,
        height: '' + $(window).height() / 1.8 + '',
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
                JQMenuListGrid.jqGrid('setCaption', selectedRow.EmployeeName);
                //$('#EmployeeCode').val(selectedRow.EmployeeCode);
                //LoadControll(selectedRow)
                $('#SystemId').val(selectedRow.SystemId);
                fnMenulist(selectedRow.SystemId);
                //LoadMenu(selectedRow.SystemId);
                return false;
            }
        },
        loadComplete: function (data) {
            var newWidth = JQUserInformation.closest(".ui-jqgrid").parent().width();
            JQUserInformation.jqGrid("setGridWidth", newWidth, true);
        }
    });
}




function JQMenuList(JQMenuListGrid) {
    JQMenuListGrid.jqGrid({
        //url: rootPath + '/Usersettings/GetMenuList',
        //postData: { id: '0' },
        //datatype: "json",
        //mtype: 'GET',
        datatype: 'local',
        data: mydataMenu,
        //postData: { id: '0' },
        colNames: ['PermissionID', 'UserID', 'MenuID', 'MenuName', 'DisplayName', 'Authorization', 'Commit|Cancel'],
        colModel: [
            { name: 'PermissionID', index: 'PermissionID', width: 100, hidden: true },
            { name: 'UserID', index: 'UserID', width: 150, hidden: true },
            { name: 'MenuID', index: 'MenuID', width: 250, key: true, hidden: true },
            { name: 'MenuName', index: 'MenuName', width: 250, hidden: true },
            { name: 'DisplayName', index: 'DisplayName', width: 250 },
            {
                name: 'Authorization', index: 'Authorization', width: 350,
                sortable: true,
                align: 'center',
                editable: true,
                cellEdit: true,
                edittype: 'select',
                formatter: 'select',
                editoptions: { value: getAllSelectOptions() }
            },
            {
                name: 'LinkButton',
                formatter: function (cellvalue, options, rowObject) {
                    return "<a href='#' style='align:center'><span class='glyphicon glyphicon-ok'  style='color:green'></a>|<a href='#' class='glyphicon glyphicon-remove' style='color:red'></a>";
                }, sortable: false, align: 'left', width: 100, align: "center"
            },

        ],
        //sortname: 'PermissionID',
        viewrecords: true,
        sortorder: "asc",
        caption: "Menu List",
        rowNum: 500,
        rowList: [10, 20, 30, 50, 100, 200, 400, 500],
        altRows: true,
        multiboxonly: true,
        height: '' + $(window).height() / 1.95 + '',
        loadonce: false,
        pager: "#Menupager",
        beforeSelectRow: function (rowid, e) {
            var selectedRow = JQMenuListGrid.jqGrid('getRowData', rowid);
            var $self = $(this),
                $td = $(e.target).closest("td"),
                rowid = $td.closest("tr.jqgrow").attr("id"),
                iCol = $.jgrid.getCellIndex($td[0]),
                cm = $self.jqGrid("getGridParam", "colModel");
            if (cm[iCol].name === "LinkButton" && e.target.tagName.toUpperCase() === "A") {
                JQMenuListGrid.jqGrid('restoreRow', rowid)
                return false; // don't select the row on click
            }
            if (cm[iCol].name === "LinkButton" && e.target.tagName.toUpperCase() === "SPAN") {
                JQMenuListGrid.jqGrid('saveRowcustom', rowid)
                return false;
            }
        },
        loadComplete: function (data) {
            var newWidth = JQMenuListGrid.closest(".ui-jqgrid").parent().width();
            JQMenuListGrid.jqGrid("setGridWidth", newWidth, true);
        }
    });

    var footer = new JQGridFooter();
    footer.JGFooter({
        GridName: 'JQMenuPermissionList',
        Gridfooter: 'Menupager',
        edit: true,
        add: false,
        del: false,
        refresh: true,
        view: false,
        search: false
    });

    var index = 3;
    $(footer.SelectorName({ GridName: 'JQMenuPermissionList' })).click(function () {
        index = $(this).index();
        //alert(index);
    });

    $(document).on("keyup", "#myInput", function (e) {
        footer.JQFilter({
            myInput: 'myInput',
            GridName: 'JQMenuPermissionList',
            index: index
        });
    });
}

function LoadMenu(userid) {
    $("#JQMenuPermissionList").setGridParam({ postData: { id: userid } });
    $("#JQMenuPermissionList").trigger('reloadGrid', [{ id: userid }]);
}

function fNew() {
    obj.RefreshControll();
    $("#JQMenuPermissionList").jqGrid("clearGridData", true);
}

function fnUserList() {
    
    obj.PostHandler({
        AssemblyName: 'TG.MANAGER',
        NameSpaceName: 'TG.MANAGER.Administration.Security',
        ClassName: 'UserinformationMANAGER',
        MethodName: 'Getuserlist',
        Parm: [],
        GetResult: function (data) {
            //mydata = $.parseJSON(data.responseText); //?
            mydata = data;
            jQuery('#JQUserInformation')
                .jqGrid('setGridParam',
                {
                    datatype: 'local',
                    data: mydata
                })
                .trigger("reloadGrid");
        }
    });
}

function fnMenulist(userSysId) {
    obj.PostHandler({
        AssemblyName: 'TG.MANAGER',
        NameSpaceName: 'TG.MANAGER.Administration.Security',
        ClassName: 'UserinformationMANAGER',
        MethodName: 'GetMenuPermissionList',
        Parm: [userSysId],
        GetResult: function (data) {
            //mydata = $.parseJSON(data.responseText); //?
            mydataMenu = data;
            jQuery('#JQMenuPermissionList')
                .jqGrid('setGridParam',
                {
                    datatype: 'local',
                    data: mydataMenu
                })
                .trigger("reloadGrid");
        }
    });
}