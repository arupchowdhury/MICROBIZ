$(function () {
    obj.DatePickerBD();
    $('#preview').click(function () {
        Print();
    });
});
function Print() {

    var Parmval1 = $('#PostingForm').val();
    var ParmName1 = 'FromDate';

    var Parmval2 = $('#PostingTo').val();
    var ParmName2 = 'ToDate';

    obj.PostrptParmCustom({
        url: rootPath + '/AccountsReport/AccountLedger',
        values: { ParmName1: ParmName1, ParmName2: ParmName2, Parmval1: Parmval1, Parmval2: Parmval2 },
        rptUrl: 'AccountTransaction.rdl'
    });


}