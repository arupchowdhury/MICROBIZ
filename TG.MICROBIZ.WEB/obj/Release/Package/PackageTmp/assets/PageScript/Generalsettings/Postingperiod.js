var obj = new Suraya();
var alerts = new UIStyle();


//-**********************-- on load--**********************
$(function () {   
    obj.DatePickerBD();

    $('#PeriodCode').change(function () {

    });

   
    //$('#StartOfFiscalYear').datepicker({
    //    autoclose: true,
    //    //todayHighlight: false,
    //    multidate: false,
    //    clearBtn: true,
    //    keyboardNavigation: true,
       
    //    weekStart: 0,
    //    format: "dd/mm/yyyy" 
    //})
  
    //***************--Save--**********************---------
    $('form').submit(function (e) {
        e.preventDefault();
        //if ($('#Close:checked').val() == 'true') {
        //    msgSmall({
        //        message: 'This has been closed. You cannot update any close delivary',
        //        RetunFun: function () {
        //            return false;
        //        }
        //    });
        //}

        //else {
        //    var formdata = new FormData(this);
        //    var details = $('#JQDelivaryDetails').getRowData();
        //    obj.addListWithForm(formdata, details, 'details');
        //    obj.Save({
        //        url: rootPath + '/Sales/SalesDelivary',
        //        form: formdata
        //    });
        //}
        var formdata = new FormData(this);        
        obj.Save({
            url: rootPath + '/Periodsettings/Postingperiod',
            form: formdata
        });

    })

    //****************--Click Search--****************************
    $('#search').click(function () {
        Search();
    });
    //*******************--Change Event--**************************
    $('#SubPeriod').change(function () {
        $('#PeriodNum').val(SubPeriodchange($('#SubPeriod').val()))

    });
    //$('#StartOfFiscalYear').change(function () {
    //    var fromdate = $('#StartOfFiscalYear').val();
    //    var todate = obj.Todateafteryear({
    //        fromdate: fromdate,
    //        year:1
    //    });      


    //    $('#PostingFrom').val(fromdate);
    //    $('#PostingTo').val(todate);

    //    $('#DueFrom').val(fromdate);
    //    $('#DueTo').val(todate);

    //    $('#TaxFrom').val(fromdate);
    //    $('#TaxTo').val(todate);

    //    var fiscalyear = obj.Getyearfromdate(fromdate);
    //    $('#FiscalYear').val(fiscalyear);
    //});
    $('#StartOfFiscalYear').change(function () {
        var fromdate = $('#StartOfFiscalYear').val();
        var todate = obj.Todateafteryear({
            fromdate: fromdate,
            year: 1
        });
        $('#PostingFrom').val(fromdate);
        $('#PostingTo').val(todate);

        $('#DueFrom').val(fromdate);
        $('#DueTo').val(todate);

        $('#TaxFrom').val(fromdate);
        $('#TaxTo').val(todate);

        var fiscalyear = obj.Getyearfromdate(fromdate);
        $('#FiscalYear').val(fiscalyear);
    });
   
});
//--****************************Clear Control--****************************-----
//--****************************Clear Control--****************************-----
function fNew() {
    obj.DatePickerBD();
    obj.RefreshControll();

}
//---*********************************** JQ Grid--*****************************************


function SubPeriodchange(subperiod) {
    var data = obj.Getdata({
        url: rootPath + '/Periodsettings/Getperiodnumber',
        values: { 'subperiod': subperiod }
    });
    return data;
}

function GetCustomer(custid) {
    var res = obj.Getdata({
        url: rootPath + '/Sales/GetCustomerByCustomerID',
        values: { 'custid': custid }
    });

    $('#CustomerName').val(res.CustomerName);
    $('#ShiftAddress').val(res.Address);
}

function Search() {

    var res = obj.loadtableFinderNew({
        url: rootPath + '/Periodsettings/Getperiodlist',
        values: '',
        ColumnHead: ['Sid', 'PeriodCode', 'PeriodName', 'SubPeriod', 'PeriodNum', 'PeriodIndecator', 'PeriodStatus', 'PostingFrom', 'PostingTo', 'DueFrom', 'DueTo', 'TaxFrom', 'TaxTo', 'StartOfFiscalYear', 'FiscalYear'],
        ColumnVal: [
            { id: 'Sid', hidden: true },
            { id: 'PeriodCode', hidden: false },
            { id: 'PeriodName', hidden: false },
            { id: 'SubPeriod', hidden: false },
            { id: 'PeriodNum', hidden: true },
            { id: 'PeriodIndecator', hidden: false},
            { id: 'PeriodStatus', hidden: false },
            { id: 'PostingFrom', hidden: false, type: 'date' },
            { id: 'PostingTo', hidden: false, type: 'date' },
            { id: 'DueFrom', hidden: true, type: 'date' },
            { id: 'DueTo', hidden: true, type: 'date' },
            { id: 'TaxFrom', hidden: true, type: 'date' },
            { id: 'TaxTo', hidden: true, type: 'date' },
            { id: 'StartOfFiscalYear', hidden: false, type: 'date' },
            { id: 'FiscalYear', hidden: false },

        ],
        CallBackFunction: function (selectedValueList) {
            $('#Sid').val(selectedValueList.Sid);
            $('#PeriodCode').val(selectedValueList.PeriodCode);
            $('#PeriodName').val(selectedValueList.PeriodName);
            $('#SubPeriod').val(selectedValueList.SubPeriod);
            $('#PeriodNum').val(selectedValueList.PeriodNum);
            $('#PeriodIndecator').val(selectedValueList.PeriodIndecator);
            $('#PeriodStatus').val(selectedValueList.PeriodStatus);
            $('#PostingFrom').val(selectedValueList.PostingFrom);
            $('#PostingTo').val(selectedValueList.PostingTo);
            $('#DueFrom').val(selectedValueList.DueFrom);
            $('#DueTo').val(selectedValueList.DueTo);
            $('#TaxFrom').val(selectedValueList.TaxFrom);
            $('#TaxTo').val(selectedValueList.TaxTo);
            $('#StartOfFiscalYear').val(selectedValueList.StartOfFiscalYear);
            $('#FiscalYear').val(selectedValueList.FiscalYear);
        }
    });
    return false;

}

