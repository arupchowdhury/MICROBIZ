var JQItemtype;
var obj = new Suraya();
var msg = new UIStyle();

$(function () {
    JQItemtype = $('#JQItemtype');
    JQGetItemtype(JQItemtype);    

    $(window).resize(function () {
        var newWidth = JQItemtype.closest(".ui-jqgrid").parent().width();
        //alert(newWidth);
        //JQItemtype.jqGrid('setGridWidth', parseInt($(window).width())/2);
        JQItemtype.jqGrid('setGridWidth', newWidth,true);
    });

    $('form').submit(function (e) {
        e.preventDefault();
        var formData = new FormData(this);
        obj.Save({
            url: rootPath + '/Inventorysettings/Itemtype',
            form: formData
        });
        JQItemtype.trigger("reloadGrid");
    });
});



function JQGetItemtype(JQItemtype) {
    JQItemtype.jqGrid({
        url: '/Inventorysettings/GetItemTypeList',
        datatype: "json",
        mtype: 'GET',
        colNames: ['Itemtypeid', 'Itemtypename', 'Active', 'Edit|Delete'],
        colModel: [
            { name: 'Itemtypeid', index: 'Itemtypeid', key: true, hidden: false, width: 200 },
            { name: 'Itemtypename', index: 'Itemtypename', width: 200, hidden: false },
            { name: 'Active', index: 'Active', width: 60, formatter: 'checkbox', align: "center" },
            {
                name: 'LinkButton',
                formatter: function (cellvalue, options, rowObject) {
                    return "<a href='#' style='align:center'><span class='glyphicon glyphicon-pencil'  style='color:green'></a>|<a href='#' class='glyphicon glyphicon-trash' style='color:red'></a>";
                }, sortable: false, align: 'left', width: 80, align: "center"
            },
        ],
        sortname: 'UserID',
        viewrecords: true,
        sortorder: "asc",
        caption: "Item Type List",
        rowNum: 500,
        height: 150,
        loadonce: false,
        pager: "#pager",
        beforeSelectRow: function (rowid, e) {
            var selectedRow = JQItemtype.jqGrid('getRowData', rowid);
            var $self = $(this),
                $td = $(e.target).closest("td"),
                rowid = $td.closest("tr.jqgrow").attr("id"),
                iCol = $.jgrid.getCellIndex($td[0]),
                cm = $self.jqGrid("getGridParam", "colModel");
            if (cm[iCol].name === "LinkButton" && e.target.tagName.toUpperCase() === "A") {
                //DeleteUser(selectedRow.UserID);
                //return false; // don't select the row on click
            }
            if (cm[iCol].name === "LinkButton" && e.target.tagName.toUpperCase() === "SPAN") {
                //var selectedRow = JQItemgroup.jqGrid('getRowData', rowid);
                //$('#EmployeeCode').val(selectedRow.EmployeeCode);
                //LoadControll(selectedRow)
                //return false;
            }
        },
        loadComplete: function (data) {
            var newWidth = JQItemtype.closest(".ui-jqgrid").parent().width();
            JQItemtype.jqGrid("setGridWidth", newWidth, true);
        }
    });
}