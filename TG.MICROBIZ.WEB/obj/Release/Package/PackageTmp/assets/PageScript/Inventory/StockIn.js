var JQWHJournalDetails;
//var JQpager;
var obj = new Suraya();
var msg = new UIStyle();

$(function () {
    obj.DatePickerBD();

    $('#DocDate').val(obj.CurrentdateBD());
    //-----------------------------------------------
    cboPopulatedocseries($('#DocDate').val(), 'Stock In');
    Loadnextnum($('#Serise').val());
    GetperiodCode($('#DocDate').val());
    //----------------------------------------------------
    $('#DocDate').change(function () {
        var DocDate = $('#DocDate').val();
        cboPopulatedocseries($('#DocDate').val(), 'Stock In');
        GetperiodCode(DocDate);
        Loadnextnum($('#Serise').val());
    });


    JQWHJournalDetails = $('#JQWHJournalDetails');
    JQGetwhJournalDetails(JQWHJournalDetails);


    /*------------------Form Submitt----------------*/
    $('form').submit(function (e) {
        e.preventDefault();
        var formdata = new FormData(this);
        var invtransDetaisllist = JQWHJournalDetails.getRowData();
        obj.addListWithForm(formdata, invtransDetaisllist, 'invtransDetaisllist');
        obj.Save({
            url: rootPath + '/WHJournal/StockInP',
            form: formdata
        });        
    });


});
//_TransId, _DocNum, _BaseDoc, _ItemId, _ItemCode, _ItemName, _Quantity, _DocType, _WHId, _WHname, _Remark, _AddedBy, _AddedDate, _UpdatedBy, _UpdatedDate
function JQGetwhJournalDetails(JQWHJournalDetails) {
    JQWHJournalDetails.jqGrid({
        url: rootPath + '/WHJournal/GetInvTransDetailsByDocNum',
        postData: { DocNum: '0' },
        datatype: "json",
        mtype: 'GET',
        colNames: ['TransId', 'DocNum', 'BaseDoc', 'ItemId', 'ItemCode', 'ItemName', 'Quantity', 'DocType', 'WHId', 'WHname', 'Remark', 'Itemgroupid','PeriodCode', 'Edit|Delete'],
        colModel: [
            { name: 'TransId', index: 'TransId', key: true, hidden: true, width: 75 },
            { name: 'DocNum', index: 'DocNum', width: 80, hidden: true },
            { name: 'BaseDoc', index: 'BaseDoc', hidden: true, width: 150 },
            { name: 'ItemId', index: 'ItemId', width: 150, hidden: true },
            { name: 'ItemCode', index: 'ItemCode', width: 200, hidden: false },
            { name: 'ItemName', index: 'ItemName', width: 200 },
            { name: 'Quantity', index: 'Quantity', width: 200, editable: true },
            { name: 'DocType', index: 'DocType', width: 200, hidden: true },
            { name: 'WHId', index: 'WHId', width: 200, hidden: true},
            { name: 'WHname', index: 'WHname', width: 200 },
            { name: 'Remark', index: 'Remark', width: 200 },
            { name: 'Itemgroupid', index: 'Itemgroupid', width: 200, hidden: true },
            { name: 'PeriodCode', index: 'PeriodCode', width: 80, hidden: false },
            //{ name: 'Default', index: 'Default', key: false, width: 60, hidden: false, editable: true, edittype: "checkbox", editoptions: { value: "true:false" }, align: 'center' },
            {
                name: 'LinkButton',
                formatter: function (cellvalue, options, rowObject) {
                    return "<a href='#' style='align:center'><span class='glyphicon glyphicon-ok'  style='color:green'></a>|<a href='#' class='glyphicon glyphicon-remove' style='color:red'></a>";
                }, sortable: false, align: 'left', width: 80, align: "center"
            },
        ],
        sortname: 'TransId',
        viewrecords: true,
        sortorder: "asc",
        caption: "Item List",
        rowNum: 100,
        height: '' + $(window).height() / 3 + '',
        loadonce: false,
        pager: "#WHJournalDetailspager",
        footerrow: true,
        beforeSelectRow: function (rowid, e) {
            var selectedRow = JQWHJournalDetails.jqGrid('getRowData', rowid);
            var $self = $(this),
                $td = $(e.target).closest("td"),
                rowid = $td.closest("tr.jqgrow").attr("id"),
                iCol = $.jgrid.getCellIndex($td[0]),
                cm = $self.jqGrid("getGridParam", "colModel");
            if (cm[iCol].name === "LinkButton" && e.target.tagName.toUpperCase() === "A") {
                JQWHJournalDetails.jqGrid('restoreRow', rowid)
                return false; // don't select the row on click
            }
            if (cm[iCol].name === "LinkButton" && e.target.tagName.toUpperCase() === "SPAN") {
                JQWHJournalDetails.jqGrid('saveRow', rowid)
                return false;
            }
        },
        ondblClickRow: function (rowId, iRow, iCol, e) {
            var selectedRow = JQWHJournalDetails.jqGrid('getRowData', rowId);
            SearchItem(rowId);
        },
        loadComplete: function (data) {
            var newWidth = JQWHJournalDetails.closest(".ui-jqgrid").parent().width();
            JQWHJournalDetails.jqGrid("setGridWidth", newWidth, true);
            //alert(newWidth)

            //var newWidth = JQDocdetails.closest(".ui-jqgrid").parent().width();
            //JQDocdetails.jqGrid("setGridWidth", newWidth, true);
        }
    });

    var footer = new JQGridFooter();
    footer.JGFooter({
        GridName: 'JQWHJournalDetails',
        Gridfooter: 'WHJournalDetailspager',
        edit: true,
        add: true,
        del: true,
        refresh: false,
        view: false,
        search: false
    });
}


//SELECT ItemId,Itemcode,Itemname,0 WHId,'' WHname FROM Inventory.ITEMMASTERDATA
function SearchItem(rowid) {
    // var ss = rootPath + '/DailyProduction/GetProductionMasterList';
    var res = obj.loadtableFinderNew({
        url: rootPath + '/WHJournal/InvetoryList',
        values: '',
        ColumnHead: ['ItemId', 'Itemcode', 'Itemname', 'WHId', 'WHname', 'Itemgroupid'],
        ColumnVal: [
            { id: 'Itemid', hidden: true },
            { id: 'Itemcode', hidden: false },
            { id: 'Itemname', hidden: false },
            { id: 'Whouseid', hidden: false },
            { id: 'Whname', hidden: false },           
            { id: 'Itemgroupid', hidden: false },
        ],
        CallBackFunction: function (selectedValueList) {
            var ll = selectedValueList;
            JQWHJournalDetails.jqGrid("setCell", rowid, 'ItemId', selectedValueList.Itemid);
            JQWHJournalDetails.jqGrid("setCell", rowid, 'ItemCode', selectedValueList.Itemcode);
            JQWHJournalDetails.jqGrid("setCell", rowid, 'ItemName', selectedValueList.Itemname);
            JQWHJournalDetails.jqGrid("setCell", rowid, 'WHId', selectedValueList.Whouseid);
            JQWHJournalDetails.jqGrid("setCell", rowid, 'WHname', selectedValueList.Whname);
            JQWHJournalDetails.jqGrid("setCell", rowid, 'Itemgroupid', selectedValueList.Itemgroupid);
            
        }
    });
    return false;
}



function cboPopulatedocseries(date, docname) {
    setTimeout(obj.loaddropV({
        url: rootPath + '/WHJournal/cboDocseriesbydateanddoc',
        values: { 'docname': docname, 'date': date },
        select: $('#Serise')
    }), 1000);
}

function Loadnextnum(seriesname) {
    var result = obj.Getdata({
        url: rootPath + '/WHJournal/Getdocdetails',
        values: { 'seriesname': seriesname }
    });
    $('#DocNum').val(result.NextNum)
    //setTimeout(($('#DocNum').val(result.NextNum)), 1000, function () { });
}
function GetperiodCode(DocDate) {
    var result = obj.Getdata({
        url: rootPath + '/WHJournal/Getperiodcode',
        values: { 'docdate': DocDate }
    });
    $('#PeriodCode').val(result.PeriodCode)
}


//function Search() {

//    var res = obj.loadtableFinderNew({
//        url: rootPath + '/Periodsettings/Getperiodlist',
//        values: '',
//        ColumnHead: ['Sid', 'PeriodCode', 'PeriodName', 'SubPeriod', 'PeriodNum', 'PeriodIndecator', 'PeriodStatus', 'PostingFrom', 'PostingTo', 'DueFrom', 'DueTo', 'TaxFrom', 'TaxTo', 'StartOfFiscalYear', 'FiscalYear'],
//        ColumnVal: [
//            { id: 'Sid', hidden: true },
//            { id: 'PeriodCode', hidden: false },
//            { id: 'PeriodName', hidden: false },
//            { id: 'SubPeriod', hidden: false },
//            { id: 'PeriodNum', hidden: true },
//            { id: 'PeriodIndecator', hidden: false },
//            { id: 'PeriodStatus', hidden: false },
//            { id: 'PostingFrom', hidden: false, type: 'date' },
//            { id: 'PostingTo', hidden: false, type: 'date' },
//            { id: 'DueFrom', hidden: true, type: 'date' },
//            { id: 'DueTo', hidden: true, type: 'date' },
//            { id: 'TaxFrom', hidden: true, type: 'date' },
//            { id: 'TaxTo', hidden: true, type: 'date' },
//            { id: 'StartOfFiscalYear', hidden: false, type: 'date' },
//            { id: 'FiscalYear', hidden: false },

//        ],
//        CallBackFunction: function (selectedValueList) {
//            $('#Sid').val(selectedValueList.Sid);
//            $('#PeriodCode').val(selectedValueList.PeriodCode);
//            $('#PeriodName').val(selectedValueList.PeriodName);
//            $('#SubPeriod').val(selectedValueList.SubPeriod);
//            $('#PeriodNum').val(selectedValueList.PeriodNum);
//            $('#PeriodIndecator').val(selectedValueList.PeriodIndecator);
//            $('#PeriodStatus').val(selectedValueList.PeriodStatus);
//            $('#PostingFrom').val(selectedValueList.PostingFrom);
//            $('#PostingTo').val(selectedValueList.PostingTo);
//            $('#DueFrom').val(selectedValueList.DueFrom);
//            $('#DueTo').val(selectedValueList.DueTo);
//            $('#TaxFrom').val(selectedValueList.TaxFrom);
//            $('#TaxTo').val(selectedValueList.TaxTo);
//            $('#StartOfFiscalYear').val(selectedValueList.StartOfFiscalYear);
//            $('#FiscalYear').val(selectedValueList.FiscalYear);
//        }
//    });
//    return false;

//}

function fNew() {
    obj.RefreshControll();
    JQWHJournalDetails.jqGrid("clearGridData", true);
    obj.DatePickerBD();
    $('#DocDate').val(obj.CurrentdateBD());
    //-----------------------------------------------
    cboPopulatedocseries($('#DocDate').val(), 'Stock In');
    Loadnextnum($('#Serise').val());
    GetperiodCode($('#DocDate').val());
}