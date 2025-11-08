var JQWH;
//var JQpager;
var obj = new Suraya();
var msg = new UIStyle();

$(function () {  
    JQWH = $('#JQWH');
    JQpager ='pager'
    JQGetwh(JQWH);
    

    //****************************
    $('#Itemtypeid').change(function () {
        cboItemGroup($('#Itemtypeid').val())
    });
    $('#search').click(function () {        
            Search()          
    });

    /*------------------Form Submitt----------------*/
    $('form').submit(function (e) {
        e.preventDefault();
        if (res != '') {
            $(this).val('');
            msgSmall({
                message: 'Item Code ' + res.Itemcode + ' is already exist',
                RetunFun: function () {
                    return false;
                }
            });
        }
        else {
            var formdata = new FormData(this);
            var itmWh = JQWH.getRowData();
            obj.addListWithForm(formdata, itmWh, 'itmWh');
            obj.Save({
                url: rootPath + '/Itemmaster/ItemmasterdataPost',
                form: formdata
            });
        }        
    });

    $('#Itemcode').blur(function () {
        var res = obj.Getdata({
            url: rootPath + '/Itemmaster/GetItemMaster',
            values: { 'itmCode': $('#Itemcode').val() }
        })
        if (res != '') {
            $(this).val('');
            msgSmall({
                message: 'Item Code ' + res.Itemcode + ' is already exist',
                RetunFun: function () {
                    return false;
                }
            });
        }
    });
});

function cboItemGroup(ItemTypeid) {
    obj.loaddropV({
        url: rootPath + '/Itemmaster/cboItemG',
        values: { 'itmTypeid': ItemTypeid },
        select: $('#Itemgroupid')
    });
}

function JQGetwh(JQWH) {
    JQWH.jqGrid({
        url: rootPath +'/Itemmaster/GetWHByItem',
        postData: { itmCode: '0' },
        datatype: "json",
        mtype: 'GET',
        colNames: ['SystemId', 'Itemid', 'Itemname', 'Whouseid','Whousecode', 'Whname', 'Default', 'Edit|Delete'],
        colModel: [
            { name: 'SystemId', index: 'SystemId', key: true, hidden: true, width: 75 },
            { name: 'Itemid', index: 'Itemid', width: 80, hidden: true },
            { name: 'Itemname', index: 'Itemname', hidden: true, width: 150 },
            { name: 'Whouseid', index: 'Whouseid', width: 150, hidden: true },
            { name: 'Whousecode', index: 'Whousecode', width: 200, hidden: false },
            { name: 'Whname', index: 'Whname', width: 200 },
            { name: 'Default', index: 'Default', key: false, width: 60, hidden: false, editable: true, edittype: "checkbox", editoptions: { value: "true:false" }, align: 'center' },            
            {
                name: 'LinkButton',
                formatter: function (cellvalue, options, rowObject) {
                    return "<a href='#' style='align:center'><span class='glyphicon glyphicon-ok'  style='color:green'></a>|<a href='#' class='glyphicon glyphicon-remove' style='color:red'></a>";
                }, sortable: false, align: 'left', width: 80, align: "center"
            },
        ],
        sortname: 'SystemId',
        viewrecords: true,
        sortorder: "asc",
        caption: "WH",
        rowNum: 100,
        height: 80,
        loadonce: false,
        pager: "#pager",
        footerrow: true,
        beforeSelectRow: function (rowid, e) {
            var selectedRow = JQWH.jqGrid('getRowData', rowid);
            var $self = $(this),
                $td = $(e.target).closest("td"),
                rowid = $td.closest("tr.jqgrow").attr("id"),
                iCol = $.jgrid.getCellIndex($td[0]),
                cm = $self.jqGrid("getGridParam", "colModel");
            if (cm[iCol].name === "LinkButton" && e.target.tagName.toUpperCase() === "A") {
                JQWH.jqGrid('restoreRow', rowid)
                return false; // don't select the row on click
            }
            if (cm[iCol].name === "LinkButton" && e.target.tagName.toUpperCase() === "SPAN") {
                JQWH.jqGrid('saveRow', rowid)
                return false;
            }
        },
        ondblClickRow: function (rowId, iRow, iCol, e) {
            var selectedRow = JQWH.jqGrid('getRowData', rowId);
            SearchItem(rowId);
        },
        loadComplete: function (data) {
            var newWidth = JQWH.closest(".ui-jqgrid").parent().width();
            JQWH.jqGrid("setGridWidth", newWidth, true);
            //alert(newWidth)

            //var newWidth = JQDocdetails.closest(".ui-jqgrid").parent().width();
            //JQDocdetails.jqGrid("setGridWidth", newWidth, true);
        }
    });

    var footer = new JQGridFooter();
    footer.JGFooter({
        GridName: 'JQWH',
        Gridfooter: 'pager',
        edit: true,
        add: true,
        del: false,
        refresh: false,
        view: false,
        search: false
    });
}
//_Itemid, _Itemtypeid, _Itemgroupid, _Itemcode, _Itemname, _Forignname,
//_Itemdescription, _Unitprice, _Inventoryitem, _Salesitem, _Purchaseitem, _Currency, _PUnitofmeasur,
//    _PUnitweight, _PPacksize, _PWidth, _PLengths, _PHeight, _PVolume, _SUnitofmeasur, _SUnitweight,
//    _SPacksize, _SWidth, _SLengths, _SHeight, _SVolume, _IUnitofmeasure, _IUnitweight, _Manageitemby

//[
//'Itemid', 'Itemtypeid', 'Itemgroupid', 'Itemcode', 'Itemname', 'Forignname',
//'Itemdescription', 'Unitprice', 'Inventoryitem', 'Salesitem', 'Purchaseitem', 'Currency', 'PUnitofmeasur',
//'PUnitweight', 'PPacksize', 'PWidth', 'PLengths', 'PHeight', 'PVolume', 'SUnitofmeasur', 'SUnitweight',
//'SPacksize', 'SWidth', 'SLengths', 'SHeight', 'SVolume', 'IUnitofmeasure', 'IUnitweight', 'Manageitemby'
//]
function Search() {
    //var ss = rootPath + '/DailyProduction/GetProductionMasterList';
    var res = obj.loadtableFinderNew({
        url: rootPath + '/Itemmaster/GetItemList',
        values: '',//{ 'proddate': $('#ProductionDate').val() },
        ColumnHead: [
            'Itemid', 'Itemtypeid', 'Itemgroupid', 'Itemcode', 'Itemname', 'Forignname',
            'Itemdescription', 'Unitprice', 'Inventoryitem', 'Salesitem', 'Purchaseitem', 'Currency', 'PUnitofmeasur',
            'PUnitweight', 'PPacksize', 'PWidth', 'PLengths', 'PHeight', 'PVolume', 'SUnitofmeasur', 'SUnitweight',
            'SPacksize', 'SWidth', 'SLengths', 'SHeight', 'SVolume', 'IUnitofmeasure', 'IUnitweight', 'Manageitemby'
        ],
        ColumnVal: [
            { id: 'Itemid', hidden: true },
            { id: 'Itemtypeid', hidden: true},
            { id: 'Itemgroupid', hidden: true },
            { id: 'Itemcode', hidden: false },
            { id: 'Itemname', hidden: false },
            { id: 'Forignname', hidden: false },
            { id: 'Itemdescription', hidden: false },
            { id: 'Unitprice', hidden: false },
            { id: 'Inventoryitem', hidden: true },
            { id: 'Salesitem', hidden: true },
            { id: 'Purchaseitem', hidden: true },
            { id: 'Currency', hidden: true },
            { id: 'PUnitofmeasur', hidden: true },
            { id: 'PUnitweight', hidden: true },
            { id: 'PPacksize', hidden: true },
            { id: 'PWidth', hidden: true },
            { id: 'PLengths', hidden: true },
            { id: 'PHeight', hidden: true },
            { id: 'PVolume', hidden: true },
            { id: 'SUnitofmeasur', hidden: true },
            { id: 'SUnitweight', hidden: true },
            { id: 'SPacksize', hidden: true },
            { id: 'SWidth', hidden: true },
            { id: 'SLengths', hidden: true },
            { id: 'SHeight', hidden: true },
            { id: 'SVolume', hidden: true },
            { id: 'IUnitofmeasure', hidden: true },
            { id: 'IUnitweight', hidden: true },
            { id: 'Manageitemby', hidden: true },

        ],
        CallBackFunction: function (selectedValue) {

            $('#Itemid').val(selectedValue.Itemid);
            $('#Itemtypeid').val(selectedValue.Itemtypeid);
            cboItemGroup(selectedValue.Itemtypeid);
            $('#Itemgroupid').val(selectedValue.Itemgroupid);
            $('#Itemcode').val(selectedValue.Itemcode);
            $('#Itemname').val(selectedValue.Itemname);
            $('#Forignname').val(selectedValue.Forignname);
            $('#Itemdescription').val(selectedValue.Itemdescription);
            $('#Unitprice').val(selectedValue.Unitprice);
            $('#Inventoryitem').val(selectedValue.Inventoryitem);
            $('#Salesitem').val(selectedValue.Salesitem);
            $('#Purchaseitem').val(selectedValue.Purchaseitem);
            $('#Currency').val(selectedValue.Currency);
            $('#PUnitofmeasur').val(selectedValue.PUnitofmeasur);
            $('#PUnitweight').val(selectedValue.PUnitweight);

            $('#SUnitofmeasur').val(selectedValue.SUnitofmeasur);
            $('#SUnitweight').val(selectedValue.SUnitweight);

            $('#PPacksize').val(selectedValue.PPacksize);
            $('#SLengths').val(selectedValue.SLengths);
            $('#SHeight').val(selectedValue.SHeight);
            $('#SVolume').val(selectedValue.SVolume);
            $('#IUnitofmeasure').val(selectedValue.IUnitofmeasure);
            $('#IUnitweight').val(selectedValue.IUnitweight);
            $('#Manageitemby').val(selectedValue.Manageitemby);


            if (selectedValue.Inventoryitem == 'true' || selectedValue.Inventoryitem == 'Yes')
                $('#Inventoryitem').prop("checked", true);
            else
                $('#Inventoryitem').prop("checked", false);

            if (selectedValue.Salesitem == 'true' || selectedValue.Salesitem == 'Yes')
                $('#Salesitem').prop("checked", true);
            else
                $('#Salesitem').prop("checked", false);

            if (selectedValue.Purchaseitem == 'true' || selectedValue.Purchaseitem == 'Yes')
                $('#Purchaseitem').prop("checked", true);
            else
                $('#Purchaseitem').prop("checked", false);


            setTimeout(function () {
                JQWH.setGridParam({ postData: { itmCode: selectedValue.Itemid } });
                JQWH.trigger('reloadGrid', [{ itmCode: selectedValue.Itemid }]);
            }, 1000)
            

            //$('#JQDocdetails').setGridParam({ postData: { DocNum: selectedRow.DocNum } });
            //$('#JQDocdetails').trigger('reloadGrid', [{ DocNum: selectedRow.DocNum }]);
        }
    });
    return false;
}


///**************************************
//Whouseid, _Whouecode, _Whname, _Address
function SearchItem(rowid) {
    var res = obj.loadtableFinderNew({
        url: rootPath + '/Itemmaster/GetWHList',
        values: '',
        ColumnHead: ['WH Id', 'WH Code','WH Name'],
        ColumnVal: [
            { id: 'Whouseid', hidden: true },
            { id: 'Whouecode', hidden: false },
            { id: 'Whname', hidden: false }
        ],
        CallBackFunction: function (selectedValueList) {

            JQWH.jqGrid("setCell", rowid, 'Whouseid', selectedValueList.Whouseid);
            JQWH.jqGrid("setCell", rowid, 'Whousecode', selectedValueList.Whouecode);
            JQWH.jqGrid("setCell", rowid, 'Whname', selectedValueList.Whname);
            //$('#' + rowid + "_" + "Debit", "#JQJournaldetails").val(0);
            //$('#' + rowid + "_" + "Credit", "#JQJournaldetails").val(0);
            //JQJournaldetails.jqGrid("setCell", rowid, 'Debit', 0);
            //JQJournaldetails.jqGrid("setCell", rowid, 'Credit', 0);

        }
    });
    return false;
}
function GetItemType() {
    var res = obj.loaddropV({
        url: rootPath + '/Itemmaster/GetItemType',
        values: '',
        select: $('#Itemtypeid')
    });
}
function fNew() {
    obj.RefreshControll();
    JQWH.jqGrid("clearGridData", true);
    GetItemType();
    cboItemGroup(0)
}