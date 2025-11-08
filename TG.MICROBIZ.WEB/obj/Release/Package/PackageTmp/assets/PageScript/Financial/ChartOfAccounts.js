var obj = new Suraya();

$(function () {
    /*==========Chart of accounts root Account=======*/
    Chartofaccounts();
    obj.Disable('same');
    /*=================End===========================*/
    /*==================Click on root Account========*/
    $(document).on('click', 'a.root', function () {
        var accountcode = $(this).attr('href').split('#')[1];
        $('#ParentCode').val(accountcode);
        Chartofaccountschild(accountcode);
        var data = Getaccountdetailsbyaccountcode(accountcode);
        LoadControl(data)
    });
    /*==================End==========================*/
    /*===================Click on chield acc and load control========*/
    $(document).on('click', 'a.child', function () {
        var accountcode = $(this).attr('href').split('#')[1];
        var data = Getaccountdetailsbyaccountcode(accountcode);
        LoadControl(data)
    });
    /*==================End=====================================*/
    /*====================Check box event=====================*/
    $('#TitelAcc').click(function () {
        $('#ActiveAcc').prop('checked', false);
    });

    $('#ActiveAcc').click(function () {
        $('#TitelAcc').prop('checked', false);
    });

    /*============================Save Chart of Accounts==========*/
    $('form').submit(function (e) {
        e.preventDefault();
        obj.SaveData({
            url: rootPath + '/ChartOfAccounts/XYChartOfAccountsYX',
            form: document.getElementById('myForm'),
            beforeSaveEvent: function (formdata) {

            },
            afterSaveEvent: function () {
                //alert($('#AccTypeCode').val());
                Chartofaccountschild($('#AccTypeCode').val())
                //setTimeout(function () { }, 1000);                
                fNew();
                bootbox.alert({
                    message: "Document have been saved successfully!",
                    size: 'small'
                });
            }
        });
    });


});

function Chartofaccounts() {
    $('#rootaccountlist').empty();
    var rootresult = obj.Getdata({
        url: rootPath + '/ChartOfAccounts/FindRootAccountListHtml',
        values: ''
    });
    $('#rootaccountlist').append(rootresult);
    Chartofaccountschild(GetRootaccountlist()[0].AccountCode)
    var data = Getaccountdetailsbyaccountcode(GetRootaccountlist()[0].AccountCode);
    LoadControl(data)
}

function Chartofaccountschild(accountcode) {

    var result = obj.Getdata({
        url: rootPath + '/ChartOfAccounts/FindChartOfAccountsListHtmlByRootAcc',
        values: { 'rootAccCode': accountcode }
    });

    $('#accountlist').empty();
    // $("#accountlist").html("");

    $('#accountlist').append(result)

}

function GetRootaccountlist() {
    var result = obj.Getdata({
        url: rootPath + '/ChartOfAccounts/FindRootAccList',
        values: ''
    });
    return result;
}
function Getaccountdetailsbyaccountcode(accountcode) {
    var result = obj.Getdata({
        url: rootPath + '/ChartOfAccounts/FindChartOfAccountDetailsByAccCode',
        values: { 'accCode': accountcode }
    });

    return result;
}

function LoadControl(data) {
    $('#ParentCode').val(data.ParentCode);
    $('#AccTypeCode').val(data.AccTypeCode);
    $('#AccountCode').val(data.AccountCode);
    $('#AccountName').val(data.AccountName);
    $('#Lavel').val(data.Lavel);
    $('#Description').val(data.Description);

    if (data.TitelAcc == 1 || data.TitelAcc == 'Yes')
        $('#TitelAcc').prop("checked", true);
    else
        $('#TitelAcc').prop("checked", false);


    if (data.ActiveAcc == 1 || data.ActiveAcc == 'Yes')
        $('#ActiveAcc').prop("checked", true);
    else
        $('#ActiveAcc').prop("checked", false);


    //-------------------------------------------------
    Disablecontrol(data);
}

/*========================Generate Account Code================= */
function fsame() {
    //$('#ParentCode').val(data.ParentCode);
    var acc = AccountCode($('#AccountCode').val(), $('#Lavel').val(), 'same')
    $('#AccountCode').val(acc);   
    $('#AccountName').val('');
    //$('#Lavel').val(data.Lavel);
    $('#Description').val('');


    $('#TitelAcc').prop("checked", false);
    $('#ActiveAcc').prop("checked", true);
    obj.Disable('same');
}

function flower() {
    //alert($("#TitelAcc").is(":checked"))
    $('#ParentCode').val($('#AccountCode').val());
    var acc = AccountCode($('#AccountCode').val(), $('#Lavel').val(), 'lower')
    $('#AccountCode').val(acc);
    $('#AccountName').val('');
    //if ($("input[id='TitelAcc']:checked").val() == 'True') {
    //    $('#Lavel').val(parseInt($('#Lavel').val()) + 1);
    //}
    if ($("#TitelAcc").is(":checked") == true) {
        $('#Lavel').val(parseInt($('#Lavel').val()) + 1);
    }
    $('#Description').val('');


    $('#TitelAcc').prop("checked", false);
    $('#ActiveAcc').prop("checked", true);
    obj.Disable('lower');
}

function AccountCode(accCode, lavel, lavelName) {
    var result = obj.Getdata({
        url: rootPath + '/ChartOfAccounts/GenerateAccCode',
        values: { 'accCode': accCode, 'lavel': lavel, 'lavelName': lavelName }
    });

    return result;
}
/*============================End======================*/
//------**********************------------------
function Disablecontrol(resultdata) {
    if (resultdata.Lavel == 1) {
        obj.Disable('same');
        obj.Enable('lower');
    }


    else if (resultdata.ActiveAcc == 1 || resultdata.ActiveAcc == 'Yes') {
        obj.Disable('lower');
        obj.Enable('same');
    }
    else {
        obj.Enable('same');
        obj.Enable('lower');
    }

}
function fNew() {
    obj.RefreshControll();
}
