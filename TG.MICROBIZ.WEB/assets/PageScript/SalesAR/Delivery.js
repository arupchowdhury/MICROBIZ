//_StransId, _DocNum, _ItmCode, _Uom, _UnitPrice, _Quantity, _TotalPrice, _VatPrcnt, _VatAmt, _DisPrcnt, _DisAmt, _PrcAfterDisc, _AddedBy, _AddedDate, _UpdatedBy, _UpdateDate, _DocDate, _DueDate
var obj = new Suraya();
var msg = new UIStyle();
var JQSlsDDetails;

$(function () {   

    //obj.DisableControl();

    obj.DatePickerBD();
    $('#VatPrcnt').val(0);
    $('#DiscVal').val(0);
    $('#DocDate').val(obj.CurrentdateBD());
    $('#DueDate').val(obj.CurrentdateBD());
    //-----------------------------------------------
    cboPopulatedocseries($('#DocDate').val(), 'Delivery');
    Loadnextnum($('#SeriseNum').val());
    GetperiodCode($('#DocDate').val());
    //----------------------------------------------------
    $('#DocDate').change(function () {
        var DocDate = $('#DocDate').val();
        cboPopulatedocseries($('#DocDate').val(), 'Delivery');
        GetperiodCode(DocDate);
        Loadnextnum($('#SeriseNum').val());
    });




    JQSlsDDetails = $('#JQSlsDDetails');
    JQGETSalesDDetails(JQSlsDDetails);

    //-------------------------------
    $('#SearchBPCode').click(function () {
        SearchBP($('#CustomerType').val());
    });

    $('#search').click(function () {
        var bpCode;
        var docDate;
        bpCode = $('#CustId').val();
        docDate = $('#DocDate').val();

        Search(bpCode, docDate)
    });

    $('#DiscVal').blur(function () {
        var discval = parseFloat(0);
        if ($('#DiscVal').val() != '') {
            discval = parseFloat($('#DiscVal').val());
        }
        else {
            discval = parseFloat(0);
        }
        var totalprice = parseFloat($('#TotalPrice').val());
        var discprcnt = parseFloat((discval * 100) / totalprice);
        var vattot = parseFloat($('#TotalVat').val());
        var priceaftrdisc = totalprice + vattot - discval;
        $('#DiscPrcnt').val(discprcnt.toFixed(4));
        $('#PriceAfterDisc').val(priceaftrdisc.toFixed(4));

    });


    /*------------------Form Submitt----------------*/
    $('form').submit(function (e) {
        e.preventDefault();
        alert($('#Sid').val())
        var formdata = new FormData(this);
        var slsdlist = JQSlsDDetails.getRowData();
        obj.addListWithForm(formdata, slsdlist, 'slsdlist');
        alert("A");
        SaveConfirm({
            message: 'Are you sure want to save?',
            Savecallback: function () {
                obj.Save({
                    url: rootPath + '/Delivery/SalesDelivery',
                    form: formdata
                });
                fNew();
            }
        });
    });


    $('#impSales').click(function () {
        ImportSalesMaster($('#CustId').val());
    });
});


function JQGETSalesDDetails(JQSlsDDetails) {
    JQSlsDDetails.jqGrid({
        url: rootPath + '/Delivery/GetSalesDDetails',
        postData: { docNum: '0',custId:'',status:'0' },
        datatype: "json",
        mtype: 'GET',
        //         _DtransId, _DocNum, _BaseRef, _BaseRef1, _ItmCode, _Uom, _UnitPrice, _Quantity, _TotalPrice, _VatPrcnt, _VatAmt, _DisPrcnt, _DisAmt, _PrcAfterDisc, _AddedBy, _AddedDate.DBFormatDate(), _UpdatedBy, _UpdateDate.DBFormatDate(), _DocDate.DBFormatDate(), _DueDate.DBFormatDate(), _PeriodCode, _DocDateRef.DBFormatDate(), _DueDateRef.DBFormatDate(), _TGQty, _TGStatus
        colNames: ['DtransId', 'DocNum','BaseRef','BaseRef1', 'ItmCode', 'Item Name', 'Uom', 'UnitPrice', 'Quantity', 'TotalPrice', 'VatPrcnt', 'VatAmt', 'DisPrcnt', 'DisAmt', 'PrcAfterDisc', 'Whouseid', 'Edit|Delete'],
        colModel: [
            { name: 'StransId', index: 'StransId', key: true, hidden: true, width: 75 },
            { name: 'DocNum', index: 'DocNum', width: 80, hidden: true },
            { name: 'BaseRef', index: 'BaseRef', width: 80, hidden: true },
            { name: 'BaseRef1', index: 'BaseRef1', width: 80, hidden: true },
            { name: 'ItmCode', index: 'ItmCode', hidden: false, width: 80 },
            { name: 'ItemNm', index: 'ItemNm', width: 120 },
            { name: 'Uom', index: 'Uom', width: 60, hidden: false },
            { name: 'UnitPrice', index: 'UnitPrice', width: 100, hidden: false },

            { name: 'Quantity', index: 'Quantity', width: 100, editable: true },
            { name: 'TotalPrice', index: 'TotalPrice', width: 150, hidden: false },
            { name: 'VatPrcnt', index: 'VatPrcnt', width: 150, hidden: false, editable: true },
            { name: 'VatAmt', index: 'VatAmt', width: 120, editable: true },
            { name: 'DisPrcnt', index: 'DisPrcnt', width: 80, hidden: false, editable: true, editoptions: { defaultValue: '0' } },
            { name: 'DisAmt', index: 'DisAmt', width: 80, hidden: false, editable: true, editoptions: { defaultValue: '0' } },
            { name: 'PrcAfterDisc', index: 'PrcAfterDisc', width: 80, hidden: false },
            { name: 'Whouseid', index: 'Whouseid', width: 80, hidden: true },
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
        height: '' + $(window).height() / 4.5 + '',
        loadonce: false,
        pager: "#SlsDDetailspager",
        footerrow: false,
        beforeSelectRow: function (rowid, e) {
            var selectedRow = JQSlsDDetails.jqGrid('getRowData', rowid);
            var $self = $(this),
                $td = $(e.target).closest("td"),
                rowid = $td.closest("tr.jqgrow").attr("id"),
                iCol = $.jgrid.getCellIndex($td[0]),
                cm = $self.jqGrid("getGridParam", "colModel");
            if (cm[iCol].name === "LinkButton" && e.target.tagName.toUpperCase() === "A") {
                JQSlsDDetails.jqGrid('restoreRow', rowid)
                return false; // don't select the row on click
            }
            if (cm[iCol].name === "LinkButton" && e.target.tagName.toUpperCase() === "SPAN") {
                JQSlsDDetails.jqGrid('saveRowcustom', rowid)


                /* Calculation Part*/
                
                var UnitPrice = 0;
                var Quantity = 0;
                var TotalPrice = 0;
                var VatPrcnt = 0;
                var VatAmt = 0;
                var DisPrcnt = 0;
                var DisAmt = 0;
                var PrcAfterDisc = 0;

                var SumTotalPrice = 0;
                var SumVatAmt = 0;
                var SumPrcAfterDisc = 0;


                UnitPrice = parseFloat(JQSlsDDetails.jqGrid("getCell", rowid, 'UnitPrice'));
                Quantity = parseFloat(JQSlsDDetails.jqGrid("getCell", rowid, 'Quantity'));
                TotalPrice = parseFloat(UnitPrice * Quantity);

                VatPrcnt = parseFloat(JQSlsDDetails.jqGrid("getCell", rowid, 'VatPrcnt'));
                VatAmt = parseFloat(TotalPrice * VatPrcnt / 100);

                DisPrcnt = parseFloat(JQSlsDDetails.jqGrid("getCell", rowid, 'DisPrcnt'));
                DisAmt = parseFloat(JQSlsDDetails.jqGrid("getCell", rowid, 'DisAmt'));



                if (DisPrcnt > 0 && DisAmt == 0)
                    DisAmt = parseFloat(TotalPrice * DisPrcnt / 100);
                else if (DisAmt > 0 && DisPrcnt == 0) {
                    DisPrcnt = parseFloat((DisAmt * 100) / TotalPrice);
                }
                PrcAfterDisc = parseFloat(TotalPrice + VatAmt - DisAmt);


                JQSlsDDetails.jqGrid("setCell", rowid, 'TotalPrice', TotalPrice.toFixed(4));
                JQSlsDDetails.jqGrid("setCell", rowid, 'VatPrcnt', VatPrcnt.toFixed(4));
                JQSlsDDetails.jqGrid("setCell", rowid, 'VatAmt', VatAmt.toFixed(4));
                JQSlsDDetails.jqGrid("setCell", rowid, 'DisPrcnt', DisPrcnt.toFixed(4));
                JQSlsDDetails.jqGrid("setCell", rowid, 'DisAmt', DisAmt.toFixed(4));
                JQSlsDDetails.jqGrid("setCell", rowid, 'PrcAfterDisc', PrcAfterDisc.toFixed(4));


                SumTotalPrice = parseFloat(JQSlsDDetails.jqGrid("getCol", 'TotalPrice', false, 'sum'));
                SumVatAmt = parseFloat(JQSlsDDetails.jqGrid("getCol", 'VatAmt', false, 'sum'));
                SumPrcAfterDisc = parseFloat(JQSlsDDetails.jqGrid("getCol", 'PrcAfterDisc', false, 'sum'));
                alert(SumTotalPrice)

                $('#TotalPrice').val(parseFloat(SumTotalPrice).toFixed(4));
                $('#TotalVat').val(parseFloat(SumVatAmt).toFixed(4));
                $('#PriceAfterDisc').val(parseFloat(SumPrcAfterDisc).toFixed(4));
                
                /*End Calculation*/

                return false;
            }
        },
        ondblClickRow: function (rowId, iRow, iCol, e) {
            var selectedRow = JQSlsDDetails.jqGrid('getRowData', rowId);
            SearchItem(rowId);
        },
        loadComplete: function (data) {
            var newWidth = JQSlsDDetails.closest(".ui-jqgrid").parent().width();
            JQSlsDDetails.jqGrid("setGridWidth", newWidth, true);
            alert(newWidth)

            //var newWidth = JQDocdetails.closest(".ui-jqgrid").parent().width();
            //JQDocdetails.jqGrid("setGridWidth", newWidth, true);
        }
    });

    var footer = new JQGridFooter();
    footer.JGFooter({
        GridName: 'JQSlsDDetails',
        Gridfooter: 'SlsDDetailspager',
        edit: true,
        add: true,
        del: true,
        refresh: false,
        view: false,
        search: false
    });
}


function cboPopulatedocseries(date, docname) {
    setTimeout(obj.loaddropV({
        url: rootPath + '/Delivery/cboDocseriesbydateanddoc',
        values: { 'docname': docname, 'date': date },
        select: $('#SeriseNum')
    }), 1000);
}


function GetDocType() {
    setTimeout(obj.loaddropV({
        url: rootPath + '/Delivery/GetDocType',
        values: '',
        select: $('#DocStatus')
    }), 1000);
}

function Loadnextnum(seriesname) {
    var result = obj.Getdata({
        url: rootPath + '/Delivery/Getdocdetails',
        values: { 'seriesname': seriesname }
    });
    $('#DDocNum').val(result.NextNum)
    //setTimeout(($('#DocNum').val(result.NextNum)), 1000, function () { });
}
function GetperiodCode(DocDate) {
    var result = obj.Getdata({
        url: rootPath + '/Delivery/Getperiodcode',
        values: { 'docdate': DocDate }
    });
    $('#PeriodCode').val(result.PeriodCode)
}

function fNew() {
    obj.EnableControl();
    obj.RefreshControll();
    JQSlsDDetails.jqGrid("clearGridData", true);
    cboBPType();
    GetDocType();
    obj.DatePickerBD();
    $('#DocDate').val(obj.CurrentdateBD());
    $('#DueDate').val(obj.CurrentdateBD());
    //-----------------------------------------------
    cboPopulatedocseries($('#DocDate').val(), 'Delivery');
    Loadnextnum($('#SeriseNum').val());
    GetperiodCode($('#DocDate').val());
}

function cboBPType() {
    obj.loaddropV({
        url: rootPath + '/Delivery/cboBPType',
        values: '',
        select: $('#CustomerType')
    })
}


function SearchBP(typeid) {
    var res = obj.loadtableFinderNew({
        url: rootPath + '/Delivery/GetBPList',
        values: { 'bptypeid': typeid },
        ColumnHead: ['Sid', 'CustomerId', 'CustomerType', 'CustomerName', 'Address', 'BusinessUnit', 'ContactPerson', 'Mobile'],
        ColumnVal: [
            { id: 'Sid', hidden: true },
            { id: 'CustomerId', hidden: false },
            { id: 'CustomerType', hidden: true },
            { id: 'CustomerName', hidden: false },
            { id: 'Address', hidden: false },
            { id: 'BusinessUnit', hidden: false },
            { id: 'ContactPerson', hidden: false },
            { id: 'Mobile', hidden: false },
        ],
        CallBackFunction: function (selectedValueList) {
            $('#CustId').val(selectedValueList.CustomerId);
            $('#CustNm').val(selectedValueList.CustomerName);

        }
    });
    return false;
}

function SearchItem(rowid) {
    // var ss = rootPath + '/DailyProduction/GetProductionMasterList';
    var res = obj.loadtableFinderNew({
        url: rootPath + '/Delivery/GetItemlist',
        values: '',
        ColumnHead: ['ItemId', 'Itemcode', 'Itemname', 'Unitprice', 'WHId', 'WHname', 'Itemgroupid', 'SUnitofmeasur'],
        ColumnVal: [
            { id: 'Itemid', hidden: true },
            { id: 'Itemcode', hidden: false },
            { id: 'Itemname', hidden: false },
            { id: 'Unitprice', hidden: false },
            { id: 'Whouseid', hidden: false },
            { id: 'Whname', hidden: false },
            { id: 'Itemgroupid', hidden: false },
            { id: 'SUnitofmeasur', hidden: false },
        ],
        CallBackFunction: function (selectedValueList) {
            var ll = selectedValueList;
            JQSlsDDetails.jqGrid("setCell", rowid, 'ItemId', selectedValueList.Itemid);
            JQSlsDDetails.jqGrid("setCell", rowid, 'ItmCode', selectedValueList.Itemcode);
            JQSlsDDetails.jqGrid("setCell", rowid, 'ItemNm', selectedValueList.Itemname);
            JQSlsDDetails.jqGrid("setCell", rowid, 'Whouseid', selectedValueList.Whouseid);
            JQSlsDDetails.jqGrid("setCell", rowid, 'UnitPrice', selectedValueList.Unitprice);
            JQSlsDDetails.jqGrid("setCell", rowid, 'Uom', selectedValueList.SUnitofmeasur);


            //JQSlsDDetails.jqGrid("setCell", rowid, 'DisPrcnt', 0);
            //JQSlsDDetails.jqGrid("setCell", rowid, 'DisAmt', 0);
            //JQSlsDDetails.jqGrid("setCell", rowid, 'Quantity', 1);
            //JQSlsDDetails.jqGrid("setCell", rowid, 'TotalPrice', selectedValueList.Unitprice);


            //JQWHJournalDetails.jqGrid("setCell", rowid, 'WHname', selectedValueList.Whname);
            //JQWHJournalDetails.jqGrid("setCell", rowid, 'Itemgroupid', selectedValueList.Itemgroupid); DisAmt

        }
    });
    return false;
}

//_SDocNum, _SeriseNum, _CustId, _CustNm, _DocDate, _DueDate, _TotalPrice, _VatPrcnt, _TotalVat, _DiscPrcnt, _DiscVal, _PriceAfterDisc, _AddedBy, _AddedDate, _UpdatedBy, _UpdatedDate, _PeriodCode, _Ref2, _Ref3, _Ref4, _Ref5,_DocStatus

function Search(bpCode, docDate) {

    var res = obj.loadtableFinderNew({
        url: rootPath + '/Delivery/GetSalesMasterlist',
        //values: { 'bpCode': bpCode, 'docDate': docDate },
        values: { 'custId': bpCode, 'docDate': docDate },
        ColumnHead: ['DDocNum', 'SeriseNum', 'CustId', 'CustNm', 'DocDate', 'DueDate', 'TotalPrice', 'VatPrcnt', 'TotalVat', 'DiscPrcnt', 'DiscVal', 'PriceAfterDisc', 'PeriodCode', 'Ref2', 'Ref3', 'Ref4', 'Ref5', 'DocStatus'],
        ColumnVal: [            
            { id: 'DDocNum', hidden: false },
            { id: 'SeriseNum', hidden: true },
            { id: 'CustId', hidden: false },
            { id: 'CustNm', hidden: false },
            { id: 'DocDate', hidden: false, type: 'date' },
            { id: 'DueDate', hidden: true, type: 'date' },
            { id: 'TotalPrice', hidden: false },
            { id: 'VatPrcnt', hidden: true },
            { id: 'TotalVat', hidden: false },
            { id: 'DiscPrcnt', hidden: false },
            { id: 'DiscVal', hidden: false },
            { id: 'PriceAfterDisc', hidden: false },
            { id: 'PeriodCode', hidden: true },
            { id: 'Ref2', hidden: true },
            { id: 'Ref3', hidden: true },
            { id: 'Ref4', hidden: true },
            { id: 'Ref5', hidden: true },
            { id: 'DocStatus', hidden: true },
        ],
        CallBackFunction: function (selectedValueList) {            
            $('#DDocNum').val(selectedValueList.SDocNum);
            $('#SeriseNum').val(selectedValueList.SeriseNum);
            $('#CustId').val(selectedValueList.CustId);
            $('#CustNm').val(selectedValueList.CustNm);
            $('#DocDate').val(selectedValueList.DocDate);
            $('#DueDate').val(selectedValueList.DueDate);
            $('#TotalPrice').val(selectedValueList.TotalPrice);
            $('#VatPrcnt').val(selectedValueList.VatPrcnt);
            $('#TotalVat').val(selectedValueList.TotalVat);
            $('#DiscPrcnt').val(selectedValueList.DiscPrcnt);
            $('#DiscVal').val(selectedValueList.DiscVal);
            $('#PriceAfterDisc').val(selectedValueList.PriceAfterDisc);
            $('#PeriodCode').val(selectedValueList.PeriodCode);
            $('#Ref2').val(selectedValueList.Ref2);
            $('#Ref3').val(selectedValueList.Ref3);
            $('#Ref4').val(selectedValueList.Ref4);
            $('#Ref5').val(selectedValueList.Ref5);
            $('#DocStatus').val(selectedValueList.DocStatus);

            setTimeout(function () {
                $('#JQSlsDDetails').setGridParam({ postData: { docnum: selectedValueList.DDocNum } });
                $('#JQSlsDDetails').trigger('reloadGrid', [{ docnum: selectedValueList.DDocNum }]);
            }, 1000);

        }
    });
    return false;
}


function ImportSalesMaster(custId) {
    var res = obj.loadtableFinderMultipleRSelection({
        url: rootPath + '/Delivery/GetSalesMasterList',
        values: { 'custId': custId},
        ColumnHead: ['SDocNum', 'SeriseNum', 'CustId', 'CustNm', 'DocDate', 'DueDate', 'TotalPrice', 'VatPrcnt', 'TotalVat', 'DiscPrcnt', 'DiscVal', 'PriceAfterDisc', 'PeriodCode', 'Ref2', 'Ref3', 'Ref4', 'Ref5', 'DocStatus'],
        ColumnVal: [
            { id: 'SDocNum', hidden: false },
            { id: 'SeriseNum', hidden: true },
            { id: 'CustId', hidden: false },
            { id: 'CustNm', hidden: false },
            { id: 'DocDate', hidden: false, type: 'date' },
            { id: 'DueDate', hidden: true, type: 'date' },
            { id: 'TotalPrice', hidden: false },
            { id: 'VatPrcnt', hidden: true },
            { id: 'TotalVat', hidden: false },
            { id: 'DiscPrcnt', hidden: false },
            { id: 'DiscVal', hidden: false },
            { id: 'PriceAfterDisc', hidden: false },
            { id: 'PeriodCode', hidden: true },
            { id: 'Ref2', hidden: true },
            { id: 'Ref3', hidden: true },
            { id: 'Ref4', hidden: true },
            { id: 'Ref5', hidden: true },
            { id: 'DocStatus', hidden: true },
        ],
        CallBackFunction: function (selectedValueList) {
            //$('#DDocNum').val(selectedValueList.SDocNum);
            //$('#SeriseNum').val(selectedValueList.SeriseNum);
            //$('#CustId').val(selectedValueList.CustId);
            //$('#CustNm').val(selectedValueList.CustNm);
            //$('#DocDate').val(selectedValueList.DocDate);
            //$('#DueDate').val(selectedValueList.DueDate);
            //$('#TotalPrice').val(selectedValueList.TotalPrice);
            //$('#VatPrcnt').val(selectedValueList.VatPrcnt);
            //$('#TotalVat').val(selectedValueList.TotalVat);
            //$('#DiscPrcnt').val(selectedValueList.DiscPrcnt);
            //$('#DiscVal').val(selectedValueList.DiscVal);
            //$('#PriceAfterDisc').val(selectedValueList.PriceAfterDisc);
            //$('#PeriodCode').val(selectedValueList.PeriodCode);
            //$('#Ref2').val(selectedValueList.Ref2);
            //$('#Ref3').val(selectedValueList.Ref3);
            //$('#Ref4').val(selectedValueList.Ref4);
            //$('#Ref5').val(selectedValueList.Ref5);
            //$('#DocStatus').val(selectedValueList.DocStatus);
            var SDocNum = JSON.stringify(selectedValueList);
            setTimeout(function () {

                $('#JQSlsDDetails').setGridParam({ postData: { docNum: SDocNum, custId: custId, status: 1 } });
                $('#JQSlsDDetails').trigger('reloadGrid', [{ docNum: SDocNum, custId: custId, status: 1 }]);
            }, 1000);

        }
    });
    return false;
}

function find() {
    obj.RefreshControll();
}