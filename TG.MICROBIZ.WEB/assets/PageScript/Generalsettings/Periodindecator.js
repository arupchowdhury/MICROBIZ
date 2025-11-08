var JQPeriodindecator;
var obj = new Suraya();
var MsgBox = new UIStyle();

$(function () {
    JQPeriodindecator = $('#JQPeriodindecator');
    JQIndecatorlist(JQPeriodindecator);


    $(window).resize(function () {
        var newWidth = JQPeriodindecator.closest(".ui-jqgrid").parent().width();
        //alert(newWidth);
        //JQItemtype.jqGrid('setGridWidth', parseInt($(window).width())/2);
        JQPeriodindecator.jqGrid('setGridWidth', newWidth, true);
    });

    //***************--Save--**********************---------
    $('form').submit(function (e) {
        e.preventDefault();
        //alert($('#ItemGroupName').val())
        var formData = new FormData(this);
        obj.Save({
            url: rootPath + '/Periodindecatorsettings/Periodindecator',
            form: formData
        });
        JQPeriodindecator.trigger("reloadGrid");

    });

    //********************Leave event-**************
    $('#Periodindecatorcode').blur(function () {
        var res = obj.Getdata({
            url: rootPath + '/Periodindecatorsettings/Getperiodindecatorbycode',
            values: { 'indecatorcode': $('#Periodindecatorcode').val() }
        });
        if (res != "") {
            msgSmall({
                message: "Period indecator code already exist",
                RetunFun: function () {
                    $('#Periodindecatorcode').focusin();
                }
            });
            return;
        }
    });
});

function JQIndecatorlist(JQPeriodindecator) {
    JQPeriodindecator.jqGrid({
        url: rootPath + '/Periodindecatorsettings/Getperiodindecatorlist',
        datatype: "json",
        mtype: 'GET',
        colNames: ['Indicator Id', 'Indicator Code', 'Active', '||'],
        colModel: [
            { name: 'Periodindecatorid', index: 'Periodindecatorid', key: false, width: 100, hidden: true },
            { name: 'Periodindecatorcode', index: 'Periodindecatorcode', key: false, width: 300, hidden: false },
            { name: 'Active', index: 'Active', key: false, width: 200, hidden: false, formatter: 'checkbox', align: "center"},
            {
                name: 'LinkButton',
                formatter: function (cellvalue, options, rowObject) {
                    return "<a href='#' style='align:center'><span class='glyphicon glyphicon-pencil'  style='color:green'></a>";
                }, sortable: false, align: 'left', width: 50, align: "center"
            },
        ],
        sortname: 'Periodindecatorid',
        viewrecords: true,
        sortorder: "asc",
        caption: "Indicator List",
        rowNum: 1000,
        height: '200',
        loadonce: false,
        pager: "#Indecatorpager",
        //footerrow: true,
        //userDataOnFooter: true,
        beforeSelectRow: function (rowid, e) {
            var selectedRow = JQPeriodindecator.jqGrid('getRowData', rowid);
            var $self = $(this),
                $td = $(e.target).closest("td"),
                rowid = $td.closest("tr.jqgrow").attr("id"),
                iCol = $.jgrid.getCellIndex($td[0]),
                cm = $self.jqGrid("getGridParam", "colModel");

            if (cm[iCol].name === "LinkButton" && e.target.tagName.toUpperCase() === "SPAN") {
                var selectedRow = JQPeriodindecator.jqGrid('getRowData', rowid);
                Loadcontroll(selectedRow)
                return false;
            }
        }
    });
    var footer = new JQGridFooter();
    footer.JGFooter({
        GridName: 'JQPeriodindecator',
        Gridfooter: 'Indecatorpager',
        edit: false,
        add: false,
        del: false,
        refresh: false,
        view: false,
        search: true
    });
}

function Loadcontroll(selectedRow) {
    $('#Periodindecatorid').val(selectedRow.Periodindecatorid);
    $('#Periodindecatorcode').val(selectedRow.Periodindecatorcode);

    if (selectedRow.Active == 1 || selectedRow.Active == 'Yes')
        $('#Active').prop("checked", true);
    else
        $('#Active').prop("checked", false);

}

function fNew() {
    obj.RefreshControll();
}
