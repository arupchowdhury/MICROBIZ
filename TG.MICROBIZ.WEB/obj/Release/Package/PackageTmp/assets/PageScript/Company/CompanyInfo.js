var obj = new Suraya();

$(function () {
    FindCompany();

    $('form').submit(function (e) {
        e.preventDefault();
        obj.SaveData({
            url: rootPath + '/Company/XYCompanyInfoCV',
            form: document.getElementById('myForm'),
            beforeSaveEvent: function (formdata) {

            },
            afterSaveEvent: function () {
                FindCompany();
                bootbox.alert({
                    message: "Document have been saved successfully!",
                    size: 'small'
                });
            },
            afterErrorEvent: function (message) {
                bootbox.alert({
                    message: message,
                    size: 'small'
                });
            }
        });
    });
    
});

function FindCompany() {
    obj.PostHandler({
        AssemblyName: 'TG.MANAGER',
        NameSpaceName: 'TG.MANAGER.Administration.CompanySettings',
        ClassName: 'CompanySettingsManager',
        MethodName: 'GetCompany',
        Parm: [],
        GetResult: function (data) {
            if (data != null)               
                LoanControll(data);
        }
    });
}

function LoanControll(data) {
    $('#CompanyId').val(data.CompanyId); //CompanyName, ComAddress, ContactInfo, Email, VatReg, WebAddress
    $('#CompanyName').val(data.CompanyName);
    $('#ComAddress').val(data.ComAddress);
    $('#ContactInfo').val(data.ContactInfo);
    $('#Email').val(data.Email);
    $('#VatReg').val(data.CompaVatRegnyId);
    $('#WebAddress').val(data.WebAddress);
}