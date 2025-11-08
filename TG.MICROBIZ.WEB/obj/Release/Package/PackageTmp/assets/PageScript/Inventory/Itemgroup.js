var JQItemgroup;
var obj = new Suraya();
var msg = new UIStyle();

$(function () {
    JQItemgroup = $('#JQItemgroup');
    JQGetItemgroup(JQItemgroup);

    $(window).resize(function () {
        var newWidth = JQItemgroup.closest(".ui-jqgrid").parent().width();
        //alert(newWidth);
        //JQItemtype.jqGrid('setGridWidth', parseInt($(window).width())/2);
        JQItemgroup.jqGrid('setGridWidth', newWidth, true);
    });

    $('form').submit(function (e) {
        e.preventDefault();
        var formData = new FormData(this);
        obj.Save({
            url: rootPath + '/Inventorysettings/Itemgroup',
            form: formData
        });
        JQItemgroup.trigger("reloadGrid");
    });
});



function JQGetItemgroup(JQItemgroup) {
    JQItemgroup.jqGrid({
        url: '/Inventorysettings/GetItmG',
        datatype: "json",
        mtype: 'GET',
        colNames: ['Itemgroupid', 'Itemtypeid','Itemtypename', 'Itemgroupname','Edit|Delete'],
        colModel: [
            { name: 'Itemgroupid', index: 'Itemgroupid', key: true, hidden: true, width: 200 },
            { name: 'Itemtypeid', index: 'Itemtypeid', width: 200, hidden: true },
            { name: 'Itemtypename', index: 'Itemtypename', width: 200 },
            { name: 'Itemgroupname', index: 'Itemgroupname', width: 200 },            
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
        caption: "Item group list",
        rowNum: 500,
        height: 150,
        loadonce: false,
        pager: "#pager",
        beforeSelectRow: function (rowid, e) {
            var selectedRow = JQItemgroup.jqGrid('getRowData', rowid);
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
                var selectedRow = JQItemgroup.jqGrid('getRowData', rowid);
                //$('#EmployeeCode').val(selectedRow.EmployeeCode);
                LoadControll(selectedRow);
                return false;
            }
        },
        loadComplete: function (data) {
            var newWidth = JQItemgroup.closest(".ui-jqgrid").parent().width();
            JQItemgroup.jqGrid("setGridWidth", newWidth, true);
        }
    });
}

function LoadControll(data) {
    $('#Itemgroupid').val(data.Itemgroupid);   
    $('#Itemtypeid').val(data.Itemtypeid);
    $('#Itemgroupname').val(data.Itemgroupname);
    
}