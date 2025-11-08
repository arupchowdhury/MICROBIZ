var JQDocmaster;
var JQDocdetails;

var obj = new Suraya();
var MsgBox = new UIStyle();
//var Jqfoot = new JQGridFooter();

$(function () {
    
    JQDocmaster = $('#JQDocmaster');
    Getdocmasterlist(JQDocmaster)
    //setTimeout(Getdocmasterlist(JQDocmaster), 1000);
    
    JQDocdetails = $('#JQDocdetails');
    Getdocdetailslist(JQDocdetails);

    //-----------------------------------------------

    $(window).resize(function () {
        var newWidth = JQDocmaster.closest(".ui-jqgrid").parent().width();        
        JQDocmaster.jqGrid('setGridWidth', newWidth, true);

        var newWidth1 = JQDocdetails.closest(".ui-jqgrid").parent().width();
        JQDocdetails.jqGrid('setGridWidth', newWidth1, true);
    });


    /*------------------Form Submitt----------------*/
    $('form').submit(function (e) {
        e.preventDefault();
        var formdata = new FormData(this);
        var docdetailslist = JQDocdetails.getRowData();
        obj.addListWithForm(formdata, docdetailslist, 'docdetailslist');
        obj.Save({
            url: rootPath +'/Documentsettings/DocumentnumberC',
            form: formdata
        });
        //JQDocdetails.trigger("reloadGrid");

        //$.ajax({
        //    url: rootPath + '/Documentsettings/DocumentnumberC',
        //    type: 'POST',
        //    data: formdata,
        //    contentType: false,
        //    cache: false,             // To unable request pages to be cached
        //    processData: false,
        //    async: false,
        //    dataType: 'json',
        //    success: function () {
        //        alert('success')
        //    }
        //})
    });
   
});

function Getdocmasterlist(JQDocmaster) {
    JQDocmaster.jqGrid({
        url: rootPath + '/Documentsettings/Getdocmasterlist',
        datatype: "json",
        mtype: 'GET',
        colNames: ['Docnum', 'Docname', 'Docdetails', '||'],
        colModel: [
            { name: 'DocNum', index: 'DocNum', key: false, width: 60, hidden: false },
            { name: 'DocName', index: 'DocName', key: false, width: 200, hidden: false },
            { name: 'DocDetails', index: 'DocDetails', key: false, width: 150, hidden: true },
            {
                name: 'LinkButton',
                formatter: function (cellvalue, options, rowObject) {
                    return "<a href='#' style='align:center'><span class='glyphicon glyphicon-pencil'  style='color:green'></a>";
                }, sortable: false, align: 'left', width: 50, align: "center"
            }
        ],
        sortname: 'DocNum',
        viewrecords: true,
        sortorder: "asc",
        caption: "Document name",
        rowNum: 1000,
        height: '300',
        loadonce: false,
        pager: "#Docmpager",
        //footerrow: true,
        //userDataOnFooter: true,

        beforeSelectRow: function (rowid, e) {
            var selectedRow = JQDocmaster.jqGrid('getRowData', rowid);
            var $self = $(this),
                $td = $(e.target).closest("td"),
                rowid = $td.closest("tr.jqgrow").attr("id"),
                iCol = $.jgrid.getCellIndex($td[0]),
                cm = $self.jqGrid("getGridParam", "colModel");

            if (cm[iCol].name === "LinkButton" && e.target.tagName.toUpperCase() === "SPAN") {
                var selectedRow = JQDocmaster.jqGrid('getRowData', rowid);                
                $('#DocNum').val(selectedRow.DocNum);
                //JQDocdetails.jqGrid("clearGridData", true);

                $('#JQDocdetails').jqGrid('setCaption', selectedRow.DocName);
                $('#JQDocdetails').setGridParam({ postData: { DocNum: selectedRow.DocNum } });
                $('#JQDocdetails').trigger('reloadGrid', [{ DocNum: selectedRow.DocNum }]);

                //$("#JQMenuPermissionList").setGridParam({ postData: { id: userid } });
                //$("#JQMenuPermissionList").trigger('reloadGrid', [{ id: userid }]);
                return false;
            }
        },
        
    });
    var footer1 = new JQGridFooter();
    footer1.JGFooter({
        GridName: 'JQDocmaster',
        Gridfooter: 'Docmpager',
        edit: false,
        add: false,
        del: false,
        refresh: false,
        view: false,
        search: false
    });
}

function Getdocdetailslist(JQDocdetails) {
    JQDocdetails.jqGrid({
        url: rootPath + '/Documentsettings/Getdocdetailsbydocmasterid',
        postData: { DocNum: '0' },
        datatype: "json",
        mtype: 'GET',
        colNames: ['Sid', 'DocNum', 'SeriesName', 'FirstNum', 'NextNum', 'LastNum', 'PeriodIndecator', 'Lock', 'Default', 'StartDate', 'EndDate','Commit|Cancel'],
        colModel: [
            { name: 'Sid', index: 'Sid', key: false, width: 100, hidden: true },
            { name: 'DocNum', index: 'DocNum', key: false, width: 100, hidden: true },
            { name: 'SeriesName', index: 'SeriesName', key: false, width: 100, hidden: false, editable: true },
            { name: 'FirstNum', index: 'FirstNum', key: false, width: 100, hidden: false, editable: true },
            { name: 'NextNum', index: 'NextNum', key: false, width: 100, hidden: false, editable: true },
            { name: 'LastNum', index: 'LastNum', key: false, width: 100, hidden: false, editable: true },
            {
                name: 'PeriodIndecator',
                index: 'PeriodIndecator',
                width: 100,
                sortable: true,
                align: 'center',
                editable: true,
                cellEdit: true,
                edittype: 'select',
                formatter: 'select',
                editoptions: {
                    value: obj.JQGridDropDown({
                        url: rootPath + '/Documentsettings/VCboperiodindecator',
                        values: ''
                    }),
                }
            },
            { name: 'Lock', index: 'Lock', key: false, width: 60, hidden: false, editable: true, edittype: "checkbox", editoptions: { value: "true:false" }, align: 'center' },
            {
                name: 'Default', index: 'Default', key: false, width: 60, hidden: false, editable: true, edittype: "checkbox",editoptions: { value: "true:false" }, align: 'center'
            },          

            {
                name: 'StartDate', index: 'StartDate', width: 80, hidden: false, formatter: 'date',
                formatoptions: {
                    newformat: 'm/d/Y'
                }, align: "center"
            },
            {
                name: 'EndDate', index: 'EndDate', width: 80, hidden: false, formatter: 'date',
                formatoptions: {
                    newformat: 'm/d/Y'
                }, align: "center"
            },
            {
                name: 'LinkButton',
                formatter: function (cellvalue, options, rowObject) {
                    return "<a href='#' style='align:center'><span class='glyphicon glyphicon-ok'  style='color:green'></a>|<a href='#' class='glyphicon glyphicon-remove' style='color:red'></a>";
                }, sortable: false, align: 'left', width: 100, align: "center"
            },
        ],
        sortname: 'Sid',
        viewrecords: true,
        sortorder: "asc",
        caption: "Document number",
        rowNum: 1000,
        height: '300',
        loadonce: false,
        pager: "#Docdpager",
        //footerrow: true,
        //userDataOnFooter: true,
        onSelectRow: function (id) {
            var selectedRow = JQDocdetails.jqGrid('getRowData', id);
            //$('#' + id + '_' + 'PeriodIndecator').bind('change', jqOnChangeinvoice);

            //$('#' + id + "_" + "FirstNum", "#JQDocdetails").change(function (event) {
            //    event.stopImmediatePropagation();
            //    //var checknext = JQDocdetails.jqGrid("getCell", id, 'NextNum')
            //    //if (checknext == '') {
            //        var nextno = ($('#' + id + '_' + 'FirstNum').val())
            //        JQDocdetails.jqGrid("setCell", id, 'NextNum', nextno);
            //   // }
                
               
               
            //});

            //$('#' + id + "_" + "Default", "#JQDocdetails").click(function (event) {
            //   // event.stopImmediatePropagation();
            //    var data = JQDocdetails.jqGrid("getCol", "Default");
            //    for (i = 0; i < data.length; i++) {
            //        if ($('#' + id + '_' + 'PeriodIndecator').prop('check', true)) {
            //            JQDocdetails.jqGrid("setCell", 'jqg' + (i + 1), 'Default', false);
            //            //$('#' + 'jqg' + (i + 1) + '_' + 'Default').prop("checked", false);
            //        }
            //        //else {
            //        //    $('#' + 'jqg' + (i + 1) + '_' + 'Default').prop("checked", false);
            //        //}
                    
            //    }
            //    JQDocdetails.jqGrid("setCell", id, 'Default', true);
            //    //$('#IsActive').prop("checked", true);
            //    $('#' + id + '_' + 'Default').prop("checked", true);
            //}
            //);


            $('#' + id + "_" + "PeriodIndecator", "#JQDocdetails").change(function (event) {
                event.stopImmediatePropagation();
                var indecatorid = ($('#' + id + '_' + 'PeriodIndecator').val())
                
                jqOnChangeinvoice(id, indecatorid);
                //rowid = $td.closest("tr.jqgrow").attr("id")
            });
        },
        beforeSelectRow: function (rowid, e) {
            var selectedRow = JQDocdetails.jqGrid('getRowData', rowid);
            var $self = $(this),
                $td = $(e.target).closest("td"),
                rowid = $td.closest("tr.jqgrow").attr("id"),
                iCol = $.jgrid.getCellIndex($td[0]),
                cm = $self.jqGrid("getGridParam", "colModel");

            if (cm[iCol].name === "LinkButton" && e.target.tagName.toUpperCase() === "SPAN") {
                JQDocdetails.jqGrid('saveRow', rowid)

                var indecatorid = JQDocdetails.jqGrid("getCell", rowid, 'PeriodIndecator');
                jqOnChangeinvoice(rowid, indecatorid);

                /*
                var data = JQDocdetails.jqGrid("getCol", "Default");

                for (i = 0; i < data.length; i++) {
                    if ($('#' + rowid + '_' + 'Default').prop('check', true)) {
                        //JQDocdetails.jqGrid("setCell", 'jqg' + (i + 1), 'Default', false);

                        JQDocdetails.jqGrid("setCell",i + 1, 'Default', false);


                        //$('#' + 'jqg' + (i + 1) + '_' + 'Default').prop("checked", false);
                    }
                    //else {
                    //    $('#' + 'jqg' + (i + 1) + '_' + 'Default').prop("checked", false);
                    //}

                }
                if ($('#' + rowid + '_' + 'Default').prop('check', true)) {
                    JQDocdetails.jqGrid("setCell", rowid, 'Default', true);
                }
                
                //$('#IsActive').prop("checked", true);
                // $('#' + rowid + '_' + 'Default').prop("checked", true);

                */
            };


            if (cm[iCol].name === "LinkButton" && e.target.tagName.toUpperCase() === "A") {
                JQDocdetails.jqGrid('restoreRow', rowid)
                return false; // don't select the row on click
            };
        },
    });
    var footer = new JQGridFooter();
    footer.JGFooter({
        GridName: 'JQDocdetails',
        Gridfooter: 'Docdpager',
        edit: true,
        add: true,
        del: true,
        refresh: true,
        view: false,
        search: false
    });
}

function jqOnChangeinvoice(rowid, periodindecatorid) {
    var result = obj.Getdata({
        url: rootPath + '/Documentsettings/Getperiodbyperiodindecator',
        values: { 'indecatorid': periodindecatorid }
    });

    if (result != '') {
        JQDocdetails.jqGrid("setCell", rowid, 'StartDate', MsgBox.FormatDateString(result.PostingFrom));
        JQDocdetails.jqGrid("setCell", rowid, 'EndDate', MsgBox.FormatDateString(result.PostingTo));
        JQDocdetails.jqGrid("setCell", rowid, 'DocNum', $('#DocNum').val());
    }
    

}