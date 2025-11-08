var JQWhouse;
var obj = new Suraya();
var msg = new UIStyle();

$(function () {
    JQWhouse = $('#JQWhouse');
    JQGetWhouse(JQWhouse);

    $(window).resize(function () {
        var newWidth = JQWhouse.closest(".ui-jqgrid").parent().width();
       
        //JQItemtype.jqGrid('setGridWidth', parseInt($(window).width())/2);
        JQWhouse.jqGrid('setGridWidth', newWidth, true);
    });

    $('form').submit(function (e) {
        e.preventDefault();
        var formData = new FormData(this);
        obj.Save({
            url: rootPath + '/Inventorysettings/Whouse',
            form: formData
        });
        JQWhouse.trigger("reloadGrid");
    });
});



function JQGetWhouse(JQWhouse) {
    JQWhouse.jqGrid({
        url: '/Inventorysettings/GetWHList',
        datatype: "json",
        mtype: 'GET',
        colNames: ['Whouseid', 'Whouecode', 'Whname','Address', 'Edit|Delete'],
        colModel: [
            { name: 'Whouseid', index: 'Whouseid', key: true, hidden: false, width: 150 },
            { name: 'Whouecode', index: 'Whouecode', width: 150, hidden: false },
            { name: 'Whname', index: 'Whname', width: 150 },
            { name: 'Address', index: 'Address', width: 250 },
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
        height: '' + $(window).height() / 3 + '',
        loadonce: false,
        pager: "#pager",
        beforeSelectRow: function (rowid, e) {
            var selectedRow = JQWhouse.jqGrid('getRowData', rowid);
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
                var selectedRow = JQWhouse.jqGrid('getRowData', rowid);                
                LoadControll(selectedRow)
                return false;
            }
        },
        loadComplete: function (data) {
            var newWidth = JQWhouse.closest(".ui-jqgrid").parent().width();
            alert(newWidth)
            JQWhouse.jqGrid("setGridWidth", newWidth, true);
        }
    });
}

function LoadControll(data) {
    $('#Whouseid').val(data.Whouseid);
    $('#Whouecode').val(data.Whouecode);
    $('#Whname').val(data.Whname);
    $('#Address').val(data.Address);

}