var JQJournaldetails;
var mydata = [];
var obj = new Suraya();
var lastSelection;
//TransactionId
$(function () {
    //fNew();AccType
    obj.ReadOnly('TransactionId');
    obj.ReadOnly('DocOriginId');
    obj.Disable('search');

    //$('.date-picker').datepicker({
    //    format: "dd/mm/yyyy",
    //    autoclose: true,
    //    todayHighlight: true,
    //    //Default: moment.locale(),
    //    //Accepts: string, moment.local('locale')   

    //}).on('changeDate', function (ev) {
       

    //});

    obj.DatePickerBD();
    $('#PostingDate').val(obj.CurrentdateBD());
    FindAccountingyearByDate($('#PostingDate').val());

    $('#PostingDate').change(function () {
       FindAccountingyearByDate($('#PostingDate').val());
    })

    /*=================JQ Grid=============*/
    JQJournaldetails = $('#JQJournaldetails');
    fnJournalDetails(JQJournaldetails);

    $(window).on("resize", function () {
        var newWidth = JQJournaldetails.closest(".ui-jqgrid").parent().width();
        JQJournaldetails.jqGrid("setGridWidth", newWidth, true);
    });

    /*================Submitt=======================*/

    $('form').submit(function (e) {
        e.preventDefault();
        var rowIds = JQJournaldetails.jqGrid('getDataIDs');
        //var selRowIds = JQPFEmployee.jqGrid("getGridParam", "selarrrow")
        var journalDetails = [];
        for (var i = 0, len = rowIds.length; i < len; i++) {
            JQJournaldetails.jqGrid('saveRowcustom', rowIds[i])
            if (JQJournaldetails.jqGrid("getCell", rowIds[i], 'AccountCode')!=='')
                journalDetails.push(JQJournaldetails.jqGrid("getRowData", rowIds[i]));
        }
        if (journalDetails.length === 0) {
            bootbox.alert({
                message: "Journal details never been empty.",
                size: 'small'
            });
        }
        else if (JQJournaldetails.jqGrid("getCol", 'DebitAmt', false, 'sum').toFixed(2) !== JQJournaldetails.jqGrid("getCol", 'CreditAmt', false, 'sum').toFixed(2)) {
            bootbox.alert({
                message: "Debit and Credit value must be same!",
                size: 'small'
            });
        }
        else {
            bootbox.confirm({
                title: "Message",
                message: "You cannot change record after saving. Do you want to continue?",
                buttons: {
                    cancel: {
                        label: '<i class="fa fa-times"></i> Cancel'
                    },
                    confirm: {
                        label: '<i class="fa fa-check"></i> Confirm'
                    }
                },
                callback: function (result) {
                    if (result === true) {
                        obj.SaveData({
                            url: rootPath +'/AccountJournal/JournalEntry',
                            form: document.getElementById('myForm'),
                            beforeSaveEvent: function (formdata) {                                
                                obj.addListWithForm(formdata, journalDetails, 'journalDetailsList');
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
        }        
    });


    /*======================Find and Search Journal master list=============*/
    $('#find').click(function () {
        obj.RefreshControll();

        obj.WriteMode('TransactionId');
        obj.WriteMode('DocOriginId');

        JQJournaldetails.jqGrid("clearGridData", true);
        //$("#JQJournaldetails").jqGrid('addRow', { position: 'last' });
        obj.Disable('save');
        obj.Enable('search');
    });
    $('#search').click(function () {
        FindJournalEntry($('#TransactionId').val(), $('#PostingDate').val(), $('#PeriodCodeid').val(), $('#Ref1').val(), $('#Ref2').val(), $('#Ref3').val());
    });

    /*======================Context menu==================*/

    $.contextMenu({
        selector: '.context-menu-one',
        trigger: 'right',
        callback: function (key, options) {
            var m = "clicked: " + key;
            if (key === 'quit') {
                return;
            }
            else if ($('#TransactionId').val() === '') {
                return;
            }
            else if ($('#DocTypeId').val() === '3') {
                return;
            }
            else {

                //e.preventDefault();
                var rowIds = JQJournaldetails.jqGrid('getDataIDs');
                //var selRowIds = JQPFEmployee.jqGrid("getGridParam", "selarrrow")
                var journalDetails = [];
                for (var i = 0, len = rowIds.length; i < len; i++) {
                    JQJournaldetails.jqGrid('saveRowcustom', rowIds[i])
                    if (JQJournaldetails.jqGrid("getCell", rowIds[i], 'AccountCode') !== '')
                        journalDetails.push(JQJournaldetails.jqGrid("getRowData", rowIds[i]));
                }

                if (JQJournaldetails.jqGrid("getCol", 'DebitAmt', false, 'sum').toFixed(2) !== JQJournaldetails.jqGrid("getCol", 'CreditAmt', false, 'sum').toFixed(2)) {
                    bootbox.alert({
                        message: "Debit and Credit value must be same!",
                        size: 'small'
                    });
                }
                else {
                    bootbox.confirm({
                        title: "Message",
                        message: "You cannot change this document after cancalation? Do you want to continue?",
                        buttons: {
                            cancel: {
                                label: '<i class="fa fa-times"></i> Cancel'
                            },
                            confirm: {
                                label: '<i class="fa fa-check"></i> Confirm'
                            }
                        },
                        callback: function (result) {
                            if (result === true) {
                                obj.SaveData({
                                    url: rootPath + '/AccountJournal/CancelJournalEntry',
                                    form: document.getElementById('myForm'),
                                    beforeSaveEvent: function (formdata) {
                                        //var journalDetails = JQJournaldetails.getRowData();
                                        obj.addListWithForm(formdata, journalDetails, 'journalDetailsList');
                                    },
                                    afterSaveEvent: function () {
                                        fNew();
                                        bootbox.alert({
                                            message: "Document have been canceled successfully!",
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
                }                
            }           
        },
        items: {
            //"edit": { name: "Edit", icon: "edit" },
            //"cut": { name: "Cut", icon: "cut" },
            //"copy": { name: "Copy", icon: "copy" },
            //"paste": { name: "Paste", icon: "paste" },
            //"delete": { name: "Delete", icon: "delete" },
            "cancel": {
                name: "Cancel", icon: "delete"
            },
            "sep1": "---------",
            "quit": { name: "Quit", icon: function ($element, key, item) { return 'context-menu-icon context-menu-icon-quit'; } }
        }
    });

    /*========================Preview voucher===============*/
    $('#printvouchar').click(function () {
        Print();
    });
})

/*==============JQ Grid Function============*/
function fnJournalDetails(JQJournaldetails) {
    JQJournaldetails.jqGrid({
        datatype: 'local',
        data: mydata,
        colNames: ['DocRowId', 'TransId', 'AccountCode','AccountName', 'DebitAmt', 'CreditAmt', 'PostingDate', 'PeriodCode', 'ManualChequeNo',
            'RowRemark', 'CanceledDocId', 'CancelRowId', 'CanceledDate','AccType','||'],
        colModel: [
            { name: 'DocRowId', index: 'DocRowId', key: false, width: 100, hidden: true },
            { name: 'TransId', index: 'TransId', key: false, width: 100, hidden: true },
            { name: 'AccountCode', index: 'AccountCode', key: false, width: 100, hidden: false, editable: true, editoptions: { readonly: "readonly" } },
            { name: 'AccountName', index: 'AccountName', key: false, width: 100, hidden: false, editable: false },
            { name: 'DebitAmt', index: 'DebitAmt', key: false, width: 100, hidden: false, editable: true, align:'right' },
            { name: 'CreditAmt', index: 'CreditAmt', key: false, width: 100, hidden: false, editable: true, align: 'right'},
            {
                name: 'PostingDate', index: 'PostingDate', width: 80, hidden: true, formatter: 'date',
                formatoptions: {
                    newformat: 'd/m/Y'
                }, align: "center" },
            { name: 'PeriodCodeid', index: 'PeriodCodeid', key: false, width: 100, hidden: true, editable: false },
            { name: 'ManualChequeNo', index: 'ManualChequeNo', key: false, width: 100, hidden: false, editable: true },
            { name: 'RowRemark', index: 'RowRemark', key: false, width: 100, hidden: false, editable: true },
            { name: 'CanceledDocId', index: 'CanceledDocId', key: false, width: 100, hidden: true, editable: false },
            { name: 'CancelRowId', index: 'CancelRowId', key: false, width: 100, hidden: true, editable: false },
            {
                name: 'CanceledDate', index: 'CanceledDate', key: false, width: 100, hidden: true, editable: false, formatter: 'date',
                formatoptions: {
                    newformat: 'd/m/Y'
                }
            },
            { name: 'AccType', index: 'AccType', key: false, width: 100, hidden: true, editable: false },
            {
                name: 'LinkButton',
                formatter: function (cellvalue, options, rowObject) {
                    return "<a href='#' style='align:center'><span class='glyphicon glyphicon-ok'  style='color:green'></a>|<a href='#' class='glyphicon glyphicon-remove' style='color:red'></a>";
                }, sortable: false, align: 'left', width: 60
            },
            
        ],
        sortname: 'DocRowId',
        viewrecords: true,
        sortorder: "asc",
        caption: "Journal Details",
        rowNum: 1000,
        height: '' + $(window).height() / 3 + '',
        loadonce: false,
        pager: "#Journaldpager",
        footerrow: true,
        //onSelectRow: function (rowid) {
        //    var lastSelection;
        //    if (rowid && rowid !== lastSelection) {
        //        var grid = $("#jqGrid");
        //        grid.jqGrid('restoreRow', lastSelection);
        //        grid.jqGrid('editRow', rowid, { keys: true });
        //        lastSelection = rowid;
        //    }
        //},
        beforeSelectRow: function (rowid, e) {

            var selectedRow = JQJournaldetails.jqGrid('getRowData', rowid);
            var $self = $(this),
                $td = $(e.target).closest("td"),
                rowid = $td.closest("tr.jqgrow").attr("id"),
                iCol = $.jgrid.getCellIndex($td[0]),

                cm = $self.jqGrid("getGridParam", "colModel");
            /*=======================Link button===========================*/
            if (cm[iCol].name === "LinkButton" && e.target.tagName.toUpperCase() === "SPAN") {                
                SumDebitCredit(rowid);
            };

            if (cm[iCol].name === "LinkButton" && e.target.tagName.toUpperCase() === "A") {
                JQJournaldetails.jqGrid('restoreRow', rowid)
                return false; // don't select the row on click
            };
            /*============================================================================*/


            $('#' + rowid + "_" + "CreditAmt", "#JQJournaldetails").click(function (event) {
                event.stopImmediatePropagation();
                var debitamt = $('#' + rowid + '_' + 'DebitAmt').val();
                if (debit() > 0) {
                    $('#' + rowid + '_' + 'DebitAmt').val(0);
                    $('#' + rowid + '_' + 'CreditAmt').val(debit());
                }

            });

            $('#' + rowid + "_" + "DebitAmt", "#JQJournaldetails").click(function (event) {
                event.stopImmediatePropagation();
                var creditamt = $('#' + rowid + '_' + 'CreditAmt').val();
                if (credit() > 0) {
                    $('#' + rowid + '_' + 'CreditAmt').val(0);
                    $('#' + rowid + '_' + 'DebitAmt').val(credit());
                }

            });
            /*
            $('#' + rowid + "_" + "Debit", "#JQJournaldetails").blur(function (event) {
                event.stopImmediatePropagation();
                var debid = ($('#' + rowid + '_' + 'Debit').val())
                if (debid > 0) {

                    $('#' + rowid + '_' + 'Credit').val(0)

                    document.getElementById(rowid + '_Credit').setAttribute("readonly", "true");
                    JQJournaldetails.jqGrid('saveRowcustom', rowid);

                    var colSumTotaldebit = JQJournaldetails.jqGrid("getCol", 'Debit', false, 'sum');
                    JQJournaldetails.jqGrid('footerData', 'set', { Debit: 'Sum: ' + colSumTotaldebit.toFixed(2) });

                    var colSumTotalcredit = JQJournaldetails.jqGrid("getCol", 'Credit', false, 'sum');
                    JQJournaldetails.jqGrid('footerData', 'set', { Credit: 'Sum: ' + colSumTotalcredit.toFixed(2) });
                }
            });
            $('#' + rowid + "_" + "Credit", "#JQJournaldetails").blur(function (event) {
                event.stopImmediatePropagation();
                var credit = ($('#' + rowid + '_' + 'Credit').val())
                if (credit > 0) {
                    $('#' + rowid + '_' + 'Debit').val(0)

                    document.getElementById(rowid + '_' + 'Debit').setAttribute("readonly", "true");
                    JQJournaldetails.jqGrid('saveRowcustom', rowid);


                    var colSumTotaldebit = JQJournaldetails.jqGrid("getCol", 'Debit', false, 'sum');
                    JQJournaldetails.jqGrid('footerData', 'set', { Debit: 'Sum: ' + colSumTotaldebit.toFixed(2) });

                    var colSumTotalcredit = JQJournaldetails.jqGrid("getCol", 'Credit', false, 'sum');
                    JQJournaldetails.jqGrid('footerData', 'set', { Credit: 'Sum: ' + colSumTotalcredit.toFixed(2) });
                }
            });
            */

            /*========================Debit credit Change  , "#JQJournaldetails"==================*/
            $('#' + rowid + "_" + "DebitAmt").blur(function (event) {
                event.stopImmediatePropagation();
                var debid = ($('#' + rowid + '_' + 'DebitAmt').val())
                if (debid > 0) {
                    //document.getElementById(rowid + '_' + 'CreditAmt').setAttribute("readonly", "true");
                    $('#' + rowid + '_' + 'CreditAmt').attr("readonly", "readonly");
                }
                else {
                    //document.getElementById(rowid + '_' + 'CreditAmt').setAttribute("readonly", "false");
                    $('#' + rowid + '_' + 'CreditAmt').removeAttr("readonly");
                }
            });
            $('#' + rowid + "_" + "CreditAmt").blur(function (event) {
                event.stopImmediatePropagation();
                var credit = ($('#' + rowid + '_' + 'CreditAmt').val())
                if (credit > 0) {
                    //document.getElementById(rowid + '_' + 'DebitAmt').setAttribute("readonly", "true");
                    $('#' + rowid + '_' + 'DebitAmt').attr("readonly", "readonly");
                }
                else {
                    document.getElementById(rowid + '_' + 'DebitAmt').setAttribute("readonly", "false");
                    $('#' + rowid + '_' + 'DebitAmt').removeAttr("readonly");
                }
            });
            /*=============================================================*/
            /*==========================Row remark event============*/
            $('#' + rowid + "_" + "RowRemark").blur(function (event) {
                event.stopImmediatePropagation();
                SumDebitCredit(rowid);
            });
            /*============================================================*/
            /*=======================Account change=========================*/
            //$("#target").dblclick
            $('#' + rowid + "_" + "AccountCode").dblclick(function (event) {
                event.stopImmediatePropagation();
                var customerId = $('#JQJournaldetails').jqGrid('getCell', rowid, 'DocRowId');
                var transId = $('#TransactionId').val();
                //alert($('#TransactionId').val())
                //alert($('#JQJournaldetails').jqGrid('getCell', rowid, 'DocRowId'))
                if (transId === '') {
                    if (customerId === '') {
                        if (event.ctrlKey) {
                            ChartOfAccList(rowid, 'HtmlTableBP');
                        }
                        else {
                            ChartOfAccList(rowid, 'HtmlTable');
                        }
                    }
                }
                
                //DocRowId
                
                    
                              
            });
            
            if (rowid && rowid !== lastSelection) {
                JQJournaldetails.jqGrid('saveRowcustom', lastSelection);
                if (lastSelection !== undefined)
                    SumDebitCredit(lastSelection);

                var grid = $("#jqGrid");
                grid.jqGrid('restoreRow', lastSelection);
                grid.jqGrid('editRow', rowid, { keys: true });
                lastSelection = rowid;
            }
            /*===========================================================*/
        },
        loadComplete: function (data) {
            GridSize();
            //$("#JQJournaldetails").jqGrid('addRow', { position: 'last' });            
        },
        ondblClickRow: function (rowid) {            
            $("#JQJournaldetails").jqGrid('editRow', rowid);
        }
    });   

    var footer = new JQGridFooter();
    footer.JGFooter({
        GridName: 'JQJournaldetails',
        Gridfooter: 'Journaldpager',
        edit: false,
        add: false,
        del: true,
        refresh: false,
        view: false,
        search: false
    });
}

function GridSize() {
    var newWidth = JQJournaldetails.closest(".ui-jqgrid").parent().width();
    JQJournaldetails.jqGrid("setGridWidth", newWidth, true);
}

//==========================Chart of account list================   
function ChartOfAccList(rowid,Method) {
    obj.TableFinderHTML({
        AssemblyName: 'TG.MANAGER',
        NameSpaceName: 'TG.MANAGER.Common',
        ClassName: 'CommonMethodManager',
        MethodName: Method,
        Parm: [],
        ColumnId: [
            { id: 'AccountName'},
            { id: 'AccountCode' },
            { id: 'AccType', hidden:true}
        ],
        CallBackCustomFun: function (selectedValue) {
            if (selectedValue.AccountCode !== undefined) {
                //JQJournaldetails.jqGrid("setCell", rowid, 'AccountCode', selectedValue.AccountCode);
                $('#' + rowid + "_" + "AccountCode", "#JQJournaldetails").val(selectedValue.AccountCode);
                JQJournaldetails.jqGrid("setCell", rowid, 'AccountName', selectedValue.AccountName);
                $('#' + rowid + "_" + "DebitAmt", "#JQJournaldetails").val(0);
                $('#' + rowid + "_" + "CreditAmt", "#JQJournaldetails").val(0);
                JQJournaldetails.jqGrid("setCell", rowid, 'AccType', selectedValue.AccType);
            }

            //var accCode = JQJournaldetails.jqGrid("getCell", rowid, 'AccountCode');
            var accCode = $('#' + rowid + "_" + "AccountCode", "#JQJournaldetails").val();
            var str = rowid;
            var res = str.split("jqg")[1];
            
            if (accCode > 0) {
                //document.getElementById(rowid + '_CreditAmt').setAttribute("readonly", "true");
                var id = $("#JQJournaldetails").find(">tbody>tr.jqgrow").filter(":last")[0].id;
                var lastAccCode = $('#' + id + '_' + 'AccountCode', "#JQJournaldetails").val(); //JQJournaldetails.jqGrid("getCell", id, 'AccountCode');
                var lastCommitAccCode = JQJournaldetails.jqGrid("getCell", id, 'AccountCode');
                //alert(lastAccCode + '----' + lastCommitAccCode);
                var rows = $("#JQJournaldetails").getGridParam("reccount");
                //if (lastAccCode == undefined && rows==1)
                //    $("#JQJournaldetails").jqGrid('addRow', { position: 'last' });
                if (lastAccCode !== '') {
                    if (lastAccCode !== undefined)
                        $("#JQJournaldetails").jqGrid('addRow', { position: 'last' });
                }
                    
                //JQJournaldetails.jqGrid('saveRowcustom', 'jqg' + (parseInt(res) + 1));

            }
            
        }
    });
}
//==============================================================================

//===========================Sum of debit and credit=============================
function SumDebitCredit(rowid) {
    JQJournaldetails.jqGrid('saveRowcustom', rowid)
    var colSumTotaldebit = JQJournaldetails.jqGrid("getCol", 'DebitAmt', false, 'sum');
    JQJournaldetails.jqGrid('footerData', 'set', { DebitAmt: 'Sum: ' + colSumTotaldebit.toFixed(2) });

    var colSumTotalcredit = JQJournaldetails.jqGrid("getCol", 'CreditAmt', false, 'sum');
    JQJournaldetails.jqGrid('footerData', 'set', { CreditAmt: 'Sum: ' + colSumTotalcredit.toFixed(2) });
}
//==================================================================================
//==============================Clear all control===================================
function fNew() {
    obj.RefreshControll();
    $('#PostingDate').val(obj.CurrentdateBD());
    FindAccountingyearByDate(obj.CurrentdateBD())
    JQJournaldetails.setColProp('Accountcode', { editable: true })
    JQJournaldetails.setColProp('DebitAmt', { editable: true })
    JQJournaldetails.setColProp('CreditAmt', { editable: true })

    JQJournaldetails.jqGrid("clearGridData", true);
    $("#JQJournaldetails").jqGrid('addRow', { position: 'last' }); 

    obj.ReadOnly('TransactionId');
    obj.ReadOnly('DocOriginId');

    obj.Enable('save');
    obj.Disable('search');
}

/*=======================Load Accounting year=========*/

function FindAccountingyearByDate(postingDate) {
    obj.PostHandler({
        AssemblyName: 'TG.MANAGER',
        NameSpaceName: 'TG.MANAGER.Common',
        ClassName: 'CommonMethodManager',
        MethodName: 'FindPeriodObj',
        Parm: [postingDate],
        GetResult: function (data) {
            if (data !== null)
                $('#PeriodCodeid').val(data.Sid);
                $('#periodCode').val(data.PeriodCode);
        }
    });
}
//TransactionId, DocOriginId, DocTypeId, PeriodCode, PostingDate, JournalRemark, Ref1, Ref2, Ref3, JournalNarretion, CanceledDocId
function FindJournalEntry(transId, postingDate, periodCode, ref1, ref2, ref3) {
    obj.TableFinderHTML({
        AssemblyName: 'TG.MANAGER',
        NameSpaceName: 'TG.MANAGER.Accounts.Financial',
        ClassName: 'JournalEntryManager',
        MethodName: 'FindJournalMasterList_1',
        Parm: [transId, postingDate, periodCode, ref1, ref2, ref3],
        ColumnId: [
            { id: 'TransactionId' },
            { id: 'DocOriginId' },
            { id: 'DocTypeId' },
            { id: 'PeriodCodeid' },
            { id: 'PostingDate' },
            { id: 'JournalRemark' },
            { id: 'Ref1' },
            { id: 'Ref2' },
            { id: 'Ref3' },
            { id: 'JournalNarretion' },
            { id: 'CanceledDocId' }
        ],
        CallBackCustomFun: function (selectedValue) {
            if (selectedValue !== null) {                
                $('#TransactionId').val(selectedValue.TransactionId);
                $('#DocOriginId').val(selectedValue.DocOriginId);
                $('#DocTypeId').val(selectedValue.DocTypeId);
                $('#PeriodCodeid').val(selectedValue.PeriodCodeid);
                $('#PostingDate').val(selectedValue.PostingDate);
                $('#JournalRemark').val(selectedValue.JournalRemark);
                $('#Ref1').val(selectedValue.Ref1);
                $('#Ref2').val(selectedValue.Ref2);
                $('#Ref3').val(selectedValue.Ref3);
                $('#JournalNarretion').val(selectedValue.JournalNarretion);
                $('#CanceledDocId').val(selectedValue.CanceledDocId);
                FindAccountingyearByDate(selectedValue.PostingDate)
                alert(selectedValue.DocTypeId)
                setTimeout(function () {
                    JournalDetailsListByTransId(selectedValue.TransactionId)
                }, 1000);

                if (selectedValue.DocTypeId === '3') {
                    obj.ReadOnly('TransactionId');
                    obj.ReadOnly('DocOriginId');
                    obj.Disable('save');
                    obj.Disable('search');
                }                    
                else {
                    obj.ReadOnly('TransactionId');
                    obj.ReadOnly('DocOriginId');
                    obj.Enable('save');
                    obj.Disable('search');
                }
                    
            }
                
        }
    });
}

function JournalDetailsListByTransId(transId) {
    obj.PostHandler({
        AssemblyName: 'TG.MANAGER',
        NameSpaceName: 'TG.MANAGER.Accounts.Financial',
        ClassName: 'JournalEntryManager',
        MethodName: 'FindJournalDetails',
        Parm: [transId],
        GetResult: function (data) {
            //mydata = $.parseJSON(data.responseText); //?
            
            mydata = data;
            jQuery("#JQJournaldetails")
                .jqGrid('setGridParam',
                {
                    datatype: 'local',
                    data: mydata
                })
                .trigger("reloadGrid"); 

            JQJournaldetails.setColProp('Accountcode', { editable: false });
            JQJournaldetails.setColProp('DebitAmt', { editable: false });
            JQJournaldetails.setColProp('CreditAmt', { editable: false });

            var colSumTotaldebit = JQJournaldetails.jqGrid("getCol", 'DebitAmt', false, 'sum');
            JQJournaldetails.jqGrid('footerData', 'set', { DebitAmt: 'Sum: ' + colSumTotaldebit.toFixed(2) });

            var colSumTotalcredit = JQJournaldetails.jqGrid("getCol", 'CreditAmt', false, 'sum');
            JQJournaldetails.jqGrid('footerData', 'set', { CreditAmt: 'Sum: ' + colSumTotalcredit.toFixed(2) });
        }
    });

    
}


function debit() {
    var colSumTotaldebit = JQJournaldetails.jqGrid("getCol", 'DebitAmt', false, 'sum');
    JQJournaldetails.jqGrid('footerData', 'set', { DebitAmt: 'Sum: ' + colSumTotaldebit.toFixed(2) });

    var colSumTotalcredit = JQJournaldetails.jqGrid("getCol", 'CreditAmt', false, 'sum');
    JQJournaldetails.jqGrid('footerData', 'set', { CreditAmt: 'Sum: ' + colSumTotalcredit.toFixed(2) });

    return colSumTotaldebit - colSumTotalcredit;
}
function credit() {
    var colSumTotaldebit = JQJournaldetails.jqGrid("getCol", 'DebitAmt', false, 'sum');
    JQJournaldetails.jqGrid('footerData', 'set', { DebitAmt: 'Sum: ' + colSumTotaldebit.toFixed(2) });

    var colSumTotalcredit = JQJournaldetails.jqGrid("getCol", 'CreditAmt', false, 'sum');
    JQJournaldetails.jqGrid('footerData', 'set', { CreditAmt: 'Sum: ' + colSumTotalcredit.toFixed(2) });

    return colSumTotalcredit - colSumTotaldebit;
}


//PreviewVoucher
function Print() {
    
    var Parmval1 = $('#TransactionId').val();
    var ParmName1 = 'TransId';

    
    obj.PostrptParmCustom({
        url: rootPath + '/AccountJournal/PreviewVoucher',
        values: { ParmName1: ParmName1,Parmval1: Parmval1},
        rptUrl: 'Voucher.rdl'
    });


}