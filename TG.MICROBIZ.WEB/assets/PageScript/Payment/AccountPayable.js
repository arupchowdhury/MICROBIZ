var obj = new Suraya();
var msg = new UIStyle();

$(function () {
    obj.DatePickerBD();
    $('#DocDate').val(obj.CurrentdateBD());

    //-----------------------------------------------
    cboPopulatedocseries($('#DocDate').val(), 'Account Payable');
    Loadnextnum($('#Series').val());
    GetperiodCode($('#DocDate').val());
    //----------------------------------------------------
    $('#DocDate').change(function () {
        var DocDate = $('#DocDate').val();
        cboPopulatedocseries($('#DocDate').val(), 'Account Payable');
        GetperiodCode(DocDate);
        Loadnextnum($('#Series').val());
    });


    /*------------------Form Submitt----------------*/
    $('form').submit(function (e) {
        e.preventDefault();
        var formdata = new FormData(this);        
        obj.Save({
            url: rootPath + '/Payment/AccountPayable',
            form: formdata
        });
    });

    $('#SearchBPCode').click(function () {      
        SearchBP($('#BPType').val());
    });
});




function cboPopulatedocseries(date, docname) {
    setTimeout(obj.loaddropV({
        url: rootPath + '/Payment/cboDocseriesbydateanddoc',
        values: { 'docname': docname, 'date': date },
        select: $('#Series')
    }), 1000);
}

function Loadnextnum(seriesname) {
    var result = obj.Getdata({
        url: rootPath + '/Payment/Getdocdetails',
        values: { 'seriesname': seriesname }
    });
    $('#DocNum').val(result.NextNum)
    //setTimeout(($('#DocNum').val(result.NextNum)), 1000, function () { });
}
function GetperiodCode(DocDate) {
    var result = obj.Getdata({
        url: rootPath + '/Payment/Getperiodcode',
        values: { 'docdate': DocDate }
    });
    $('#PeriodCode').val(result.PeriodCode)
}

function cboBPType() {
    obj.loaddropV({
        url: rootPath + '/Payment/cboBPType',
        values: '',
        select: $('#BPType')
    })
}

function cboPaymentMethod() {
    obj.loaddropV({
        url: rootPath + '/Payment/cboPaymentMethod',
        values: '',
        select: $('#PaymentMethod')
    })
}

function fNew() {
    obj.RefreshControll();
    
    obj.DatePickerBD();
    $('#DocDate').val(obj.CurrentdateBD());
    //-----------------------------------------------
    cboBPType();
    cboPaymentMethod();
    cboPopulatedocseries($('#DocDate').val(), 'Account Payable');
    Loadnextnum($('#Series').val());
    GetperiodCode($('#DocDate').val());
    //obj.desable('search');
}
//_Sid, _CustomerId, _CustomerType, _CustomerName, _Address, _BusinessUnit, _ContactPerson, _Contact1, _Contact2, _Mobile, _Email, _WebAddress, _VatReg, _AddedBy, _AddedDate, _UpdatedBy, _UpdatedDate
function SearchBP(typeid) {
   
    var res = obj.loadtableFinderNew({
        url: rootPath + '/Payment/GetBPList',
        values: { 'bptypeid': typeid },
        ColumnHead: ['Sid', 'CustomerId', 'CustomerType', 'CustomerName', 'Address', 'BusinessUnit', 'ContactPerson','Mobile'],
        ColumnVal: [
            { id: 'Sid', hidden: true },
            { id: 'CustomerId', hidden: false },
            { id: 'CustomerType', hidden: true },
            { id: 'CustomerName', hidden: false },
            { id: 'Address', hidden: false},
            { id: 'BusinessUnit', hidden: false },
            { id: 'ContactPerson', hidden: false },
            { id: 'Mobile', hidden: false },
        ],
        CallBackFunction: function (selectedValueList) {
            $('#BPCode').val(selectedValueList.CustomerId);
            $('#BPName').val(selectedValueList.CustomerName);
            
        }
    });
    return false;
}