var JQVariableChield;
var obj = new Suraya();
var alert = new UIStyle();
//-**********************-- on load--**********************
$(function () {
    obj.Disable('search');
    obj.Disable('delete');

    JQVariableChield = $('#JQVariableChield');
    JQGetVariableChieldList(JQVariableChield);

    //***************--Save--**********************---------
    $('form').submit(function (e) {
        e.preventDefault();
        var formData = new FormData(this);
        obj.Save({
            url: rootPath + '/Variable/VariableChieldC',
            form: formData
        });
        //JQVariableChield.trigger("reloadGrid");

    });

    //**************--Cahnge Event--***************

    $('#VMasterID').change(function () {
        JQVariableChield.setGridParam({ postData: { VariableMasterID: $('#VMasterID').val()} });
        JQVariableChield.trigger('reloadGrid', [{ VariableMasterID: $('#VMasterID').val()}]);
    });
    $('#VChieldName').blur(function () {
        var masterId = $('#VMasterID').val();
        var chieldName = $('#VChieldName').val();
        var data = obj.Getdata({
            url: rootPath + '/Variable/GetVariableChieldByMasterIDANDChieldName',
            values: { 'VariableMasterID': masterId, 'VChieldName': chieldName }
        });
        if (data != '') {            
            obj.ValidationMessage('Name Already Exiest');
            $('#VChieldName').val('');
        }
    })
})

//****************--Load Data in control************------
function LoadControll(data) {
    $('#VChieldID').val(data.VChieldID);
    $('#VMasterID').val(data.VMasterID);
    $('#VChieldName').val(data.VChieldName);
    if (data.IsActive == 1 || data.IsActive == 'Yes')
        $('#IsActive').prop("checked", true);
    else
        $('#IsActive').prop("checked", false);
}

//--****************************Clear Control--****************************-----
function fNew() {
    obj.RefreshControll();
}

//---*********************************** JQ Grid--*****************************************
function JQGetVariableChieldList(JQVariableChield) {
    JQVariableChield.jqGrid({
        url: rootPath + '/Variable/GetVariableChieldList',
        postData:{VariableMasterID:'0'},
        datatype: "json",
        mtype: 'GET',
        colNames: ['VChieldID', 'VMasterID', 'VMasterName', 'VChieldName', 'IsActive', 'Edit|Delete'],
        colModel: [
            { name: 'VChieldID', index: 'VChieldID', key: true, width: 100, hidden: true },
            { name: 'VMasterID', index: 'VMasterID', width: 150, hidden: true },
            { name: 'VMasterName', index: 'VMasterName', width: 150, hidden: false },
            { name: 'VChieldName', index: 'VChieldName', width: 150 },
            { name: 'IsActive', index: 'IsActive', width: 150, formatter: 'checkbox', align: "center" },
            {
                name: 'LinkButton',
                formatter: function (cellvalue, options, rowObject) {
                    return "<a href='#' style='align:center'><span class='glyphicon glyphicon-pencil'  style='color:green'></a>|<a href='#' class='glyphicon glyphicon-trash' style='color:red'></a>";
                }, sortable: false, align: 'left', width: 100, align: "center"
            },
        ],
        sortname: 'VChieldID',
        viewrecords: true,
        sortorder: "asc",
        caption: "Variable Chield List",
        rowNum: 1000,
        height: 250,
        loadonce: false,
        pager: "#VariableChieldpager",
        beforeSelectRow: function (rowid, e) {
            var selectedRow = JQVariableChield.jqGrid('getRowData', rowid);
            var $self = $(this),
                $td = $(e.target).closest("td"),
                rowid = $td.closest("tr.jqgrow").attr("id"),
                iCol = $.jgrid.getCellIndex($td[0]),
                cm = $self.jqGrid("getGridParam", "colModel");
            if (cm[iCol].name === "LinkButton" && e.target.tagName.toUpperCase() === "A") {
                return false; // don't select the row on click
            }
            if (cm[iCol].name === "LinkButton" && e.target.tagName.toUpperCase() === "SPAN") {
                var selectedRow = JQVariableChield.jqGrid('getRowData', rowid);
                LoadControll(selectedRow)
                return false;
            }
        }
    });
}