var JQVariableMaster;
var obj = new Suraya();
var msg = new UIStyle();

$(function () {
    obj.Disable('search');
    obj.Disable('delete');

    GridName = 'JQVariableMaster';
    Gridfooter = 'VariableMasterpager';

    ViewControl(true, true, true, false, false, false)
    JQVariableMaster = $('#JQVariableMaster');
    JQVariableMasterList(JQVariableMaster);


    //****************Submit*********************
    $('form').submit(function () {
        var formdata = new FormData(this);
        var vmlist = $('#JQVariableMaster').getRowData();
        //formdata.append('UserID', $('#UserID').val());
        obj.addListWithForm(formdata, vmlist, 'vmlist');
        obj.Save({
            url: rootPath + '/Variable/VariableMasterC',
            form: formdata
        });
        setTimeout(function () {
            JQVariableMaster.trigger("reloadGrid");
        }, 1000);
        
    });
});


function JQVariableMasterList(JQVariableMaster) {

    JQVariableMaster.jqGrid({
        url: rootPath + '/Variable/GetVariableMasterList',
        //postData: { swpid: '0' },
        datatype: "json",
        mtype: 'GET',
        colNames: ['VMasterID', 'MasterName', 'IsActive', 'Commit|Cancel'],
        colModel: [
           { name: 'VMasterID', index: 'VMasterID', key: false, width: 100, hidden: true },
           { name: 'VMasterName', index: 'VMasterName', key: false, width: 400, hidden: false, editable: true },
           { name: 'IsActive', index: 'IsActive', key: false, width: 500, hidden: false, editable: true, edittype: "checkbox", editoptions: { value: "true:false" }, align: 'center' },
           {
               name: 'LinkButton',
               formatter: function (cellvalue, options, rowObject) {
                   return "<a href='#' style='align:center'><span class='glyphicon glyphicon-ok'  style='color:green'></a>|<a href='#' class='glyphicon glyphicon-remove' style='color:red'></a>";
               }, sortable: false, align: 'left', width: 100, align: "center"
           },
        ],
        sortname: 'VMasterID',
        viewrecords: true,
        sortorder: "asc",
        caption: "Variable Master",
        rowNum: 1000,
        height: "100",
        loadonce: false,
        pager: "#VariableMasterpager",
        footerrow: true,
        userDataOnFooter: true,
        beforeSelectRow: function (rowid, e) {
            var selectedRow = JQVariableMaster.jqGrid('getRowData', rowid);
            var $self = $(this),
                $td = $(e.target).closest("td"),
                rowid = $td.closest("tr.jqgrow").attr("id"),
                iCol = $.jgrid.getCellIndex($td[0]),
                cm = $self.jqGrid("getGridParam", "colModel");

            if (cm[iCol].name === "LinkButton" && e.target.tagName.toUpperCase() === "A") {
                JQVariableMaster.jqGrid('restoreRow', rowid)
                return false; // don't select the row on click
            }

            if (cm[iCol].name === "LinkButton" && e.target.tagName.toUpperCase() === "SPAN") {
                JQVariableMaster.jqGrid('saveRow', rowid)
            }
        }

    });
}