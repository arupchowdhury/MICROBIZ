var obj = new Suraya();
var msg = new UIStyle();

$(function () {    
    $('form').submit(function (e) {
        e.preventDefault();
            bootbox.confirm({
                title: "Message",
                message: "You cann't remove this record after saving. Do want to continue?",
                buttons: {
                    cancel: {
                        label: '<i class="fa fa-times"></i> Cancel'
                    },
                    confirm: {
                        label: '<i class="fa fa-check"></i> Confirm'
                    }
                },
                callback: function (result) {
                    if (result == true) {
                        obj.SaveData({
                            url: rootPath + '/BusinessPartner/BusinessPartnerMaster',
                            form: document.getElementById('myForm'),
                            beforeSaveEvent: function (formdata) {                                
                            },
                            afterSaveEvent: function () {
                                fNew();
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
                    }
                }
            });
    });



    $('#search').click(function () {
        SearchItem($('#CustomerType').val())
    });

    $('#CustomerType').change(function () {
        CodePrefix($('#CustomerType').val());
    })
});


function fNew() {
    obj.RefreshControll();
    $('#Sid').val('');
    cboItemGroup()
}


//_Sid, _CustomerId, _CustomerType, _CustomerName, _Address, _BusinessUnit, _ContactPerson, _Contact1, _Contact2, _Mobile, _Email, _WebAddress, _VatReg
function SearchItem(typeId) {
    var res = obj.loadtableFinderNew({
        url: rootPath + '/BusinessPartner/Getbplist',
        values: { 'typeId': typeId},
        ColumnHead: ['Sid', 'CustomerId', 'CustomerType', 'CustomerName', 'Address', 'BusinessUnit',
            'ContactPerson', 'Contact1', 'Contact2', 'Mobile', 'Email', 'WebAddress', 'VatReg','Prefix'],
        ColumnVal: [
            { id: 'Sid', hidden: true },
            { id: 'CustomerId', hidden: false },
            { id: 'CustomerType', hidden: true },
            { id: 'CustomerName', hidden: false },
            { id: 'Address', hidden: false },
            { id: 'BusinessUnit', hidden: false },
            { id: 'ContactPerson', hidden: false },
            { id: 'Contact1', hidden: true },
            { id: 'Contact2', hidden: true },
            { id: 'Mobile', hidden: false },
            { id: 'Email', hidden: false },
            { id: 'WebAddress', hidden: true },
            { id: 'VatReg', hidden: false },
            { id: 'Prefix', hidden: false }
        ],
        CallBackFunction: function (selectedValue) {

            $('#Sid').val(selectedValue.Sid);
            cboItemGroup()
            $('#CustomerId').val(selectedValue.CustomerId);
           
            $('#CustomerType').val(selectedValue.CustomerType);
            $('#Itemcode').val(selectedValue.Itemcode);
            $('#CustomerName').val(selectedValue.CustomerName);
            $('#Address').val(selectedValue.Address);
            $('#BusinessUnit').val(selectedValue.BusinessUnit);
            $('#ContactPerson').val(selectedValue.ContactPerson);
            $('#Contact1').val(selectedValue.Contact1);
            $('#Contact2').val(selectedValue.Contact2);
            $('#Mobile').val(selectedValue.Mobile);
            $('#Email').val(selectedValue.Email);
            $('#WebAddress').val(selectedValue.WebAddress);
            $('#VatReg').val(selectedValue.VatReg);
            $('#Prefix').val(selectedValue.Prefix);

        }
    });
    return false;
}

function cboItemGroup() {
    obj.loaddropV({
        url: rootPath + '/BusinessPartner/cboCustType',
        values: '',
        select: $('#CustomerType')
    });
}

function CodePrefix(typeId) {
    obj.PostHandler({
        AssemblyName: 'TG.MANAGER',
        NameSpaceName: 'TG.MANAGER.BusinessPartner',
        ClassName: 'BusinessPatnerManager',
        MethodName: 'GetCodePrefix',
        Parm: [typeId],
        GetResult: function (data) {
            if (data != null) {
                $('#Prefix').val(data.Prefix);
            }
        }
    });
}