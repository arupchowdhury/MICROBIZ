function Suraya() {
    var st = new UIStyle();
    var selectedValue;
    //*********************** Save function*********************
    this.Save = function (object) {
        st.loading();
        $.ajax({
            url: object.url,
            type: 'POST',
            data: object.form,
            //contentType: "application/json; charset=utf-8",
            contentType: false,       // The content type used when sending data to the server.
            cache: false,             // To unable request pages to be cached
            processData: false,
            async: false,
            success: function (data) {
                st.hideloading();
                setTimeout(function () {
                    if (data == 'success')
                        st.success();
                    else {
                        msgSmall({
                            message: data,
                            RetunFun: function () {
                                st.error();
                                return false;
                            }
                        });
                        
                    }
                        
                }, 1000);

                return false;
            },
            error: function () {
                st.hideloading();
                setTimeout(function () {
                    st.error();
                }, 1000);

                return false;
            }
        });

    };
    //******************** Delete function***********************
    this.Delete = function (object) {
        $.ajax({
            url: object.url,
            type: 'POST',
            data: object,
            success: function () {
            },
            error: function () {
                alert('error');
            }
        });
    }

    //*****************Delete list data *********************
    this.DeleteBulk = function (object) {
        st.loading();
        $.ajax({
            url: object.url,
            type: 'POST',
            data: object.form,
            //contentType: "application/json; charset=utf-8",
            contentType: false,       // The content type used when sending data to the server.
            cache: false,             // To unable request pages to be cached
            processData: false,
            async: false,
            success: function (data) {
                st.hideloading();
                setTimeout(function () {
                    if (data == 'success')
                        st.delete();
                    else
                        st.error();
                }, 1000);

                return false;
            },
            error: function () {
                st.hideloading();
                setTimeout(function () {
                    st.error();
                }, 1000);

                return false;
            }
        });

    };

    //******************* Gete data function*************************
    this.Getdata = function (object) {
        st.loading();
        var result = '';
        if (!object.values) {
            $.ajax({
                url: object.url,
                type: 'POST',
                dataType: 'json',
                //data:object,
                async: false,
                success: function (data) {
                    result = data;
                    st.hideloading();
                },
                //error: function () {
                //    st.hideloading();
                //	//alert('error');
                //}
            });
        }
        else if (object.values) {
            $.ajax({
                url: object.url,
                type: 'POST',
                data: object.values,
                dataType: 'json',
                async: false,
                success: function (data) {
                    //if(data!='null')
                    result = data;
                    st.hideloading();
                },
                //error: function (data) {
                //    alert('No data found');
                //    st.hideloading();
                //}
            });
        }
        st.hideloading();
        return result;
    }
    //**************** Load drop down ***********************
    this.loaddrop = function (url, object, select) {
        //st.loading(); 
        select.empty();
        $.ajax({
            url: url,
            type: 'POST',
            dataType: 'json',
            data: object,
            async: false,
            success: function (data) {
                select.append('<option value="">Please select</option>');
                $.each(data, function (i, item) {
                    select.append('<option value="' + data[i].key + '">' + data[i].val + '</option>');
                });
                //st.hideloading();     
            }
        });
    }

    //**************--Load drop down for view bag--***********************
    this.loaddropV = function (object) {
        //st.loading(); 
        object.select.empty();
        $.ajax({
            url: object.url,
            type: 'POST',
            dataType: 'json',
            data: object.values,
            async: false,
            success: function (data) {
                $.each(data, function (i, item) {
                    object.select.append('<option value="' + data[i].Value + '">' + data[i].Text + '</option>');
                });
                //st.hideloading();     
            }
        });
    }

    // ******************Drop down for JQgrid Column-***************
    this.JQGridDropDown = function (object) {
        var data = this.Getdata(object);
        var res = {};
        for (i = 0; i < data.length; i++) {
            res[data[i].Value] = data[i].Text;
        }
        return res;
    }


    //********************Populate Finder Table*************************
    this.loadtableFinder = function (object) {
        selectedValue = {};
        var table = $('<table class="table" id="tableData" style="border: 1px #DDD solid;"></table>')
        var THEAD = $('<thead></thead>');
        var TBODY = $('<tbody></tbody>');

        var tHead = '';
        var tBody = '';

        $.ajax({
            url: object.url,
            type: 'POST',
            dataType: 'json',
            data: object.values,
            async: false,
            success: function (data) {
                //var object = data[0].ProductionDate;
                // var res = st.ARUP(object);
                tHead += '<tr>';
                for (var j = 0; j < object.ColumnHead.length; j++) {
                    tHead += '<th data-field="prenom" data-filter-control="input" data-sortable="true">' + object.ColumnHead[j] + '</th>';
                }
                tHead += '</tr>';
                THEAD.append(tHead);
                for (var i = 0; i < data.length; i++) {
                    tBody += '<tr>'
                    for (var j = 0; j < object.ColumnHead.length; j++) {
                        if (object.ColumnVal[j].type == 'date')
                            tBody += '<td class="td">' + st.FormatDateString(data[i][object.ColumnVal[j].id]) + '</td>';////alert(data[i][object.ColumnVal[j]]); 
                        else
                            tBody += '<td class="td">' + data[i][object.ColumnVal[j].id] + '</td>';////alert(data[i][object.ColumnVal[j]]); 
                    }
                    tBody += '</tr>';
                }
                TBODY.append(tBody);
                table.append(THEAD);
                table.append(TBODY);

                // $('td:nth-child(1)').hide();
                //*********************Modal*****************************

                var $textAndPic = $('<div style="overflow-y:scroll;max-height:300px;min-height:100px"></div>');

                $textAndPic.append(table);
                //**********************************************
                for (var j = 0; j < object.ColumnVal.length; j++) {
                    if (object.ColumnVal[j].hidden == true)
                        $('tr td:nth-child(' + j + '),tr th:nth-child(' + j + ')').hide();
                }
                //****************************************************

                //$('#tableData').DataTable();

                //*****************************************************
                //$(this).find('td').eq(0).css({"background-color":"F50"});
                //*************************************************** Text

                BootstrapDialog.show({
                    title: 'Search',
                    message: $textAndPic,
                    buttons: [{
                        label: 'OK',
                        action: function (dialogRef) {
                            for (var j = 0; j < object.ColumnVal.length; j++) {
                                selectedValue[object.ColumnVal[j].id] = $(".table tr.selected").find("td").eq(j).html();
                            }
                            if (selectedValue != null)
                                object.CallBackFunction(selectedValue);
                            dialogRef.close();
                        }
                    }, {
                        label: 'Cancel',
                        action: function (dialogRef) {
                            dialogRef.close();
                        }
                    }]
                });

                $(document).on("click", ".table tr", function (e) {
                    //event.stopImmediatePropagation();
                    $(this).addClass('selected').siblings().removeClass('selected');
                });
            }
        });
    }

    //********************Populate table finfer small******************************
    this.loadtableFinderSmall = function (object) {
        selectedValue = {};
        var table = $('<table class="table" id="tableData" style="border: 1px #DDD solid;"></table>')
        var THEAD = $('<thead></thead>');
        var TBODY = $('<tbody></tbody>');

        var tHead = '';
        var tBody = '';



        tHead += '<tr>';
        for (var j = 0; j < object.ColumnHead.length; j++) {
            tHead += '<th data-field="prenom" data-filter-control="input" data-sortable="true">' + object.ColumnHead[j] + '</th>';
        }
        tHead += '</tr>';
        THEAD.append(tHead);
        for (var i = 0; i < object.data.length; i++) {
            tBody += '<tr>'
            for (var j = 0; j < object.ColumnHead.length; j++) {
                if (object.ColumnVal[j].type == 'date')
                    tBody += '<td class="td">' + st.FormatDateString(object.data[i][object.ColumnVal[j].id]) + '</td>';////alert(data[i][object.ColumnVal[j]]); 
                else
                    tBody += '<td class="td">' + object.data[i][object.ColumnVal[j].id] + '</td>';////alert(data[i][object.ColumnVal[j]]); 
            }
            tBody += '</tr>';
        }

        TBODY.append(tBody);
        table.append(THEAD);
        table.append(TBODY);



        // $('td:nth-child(1)').hide();
        //*********************Modal*****************************

        var $textAndPic = $('<div style="overflow-y:scroll;max-height:300px;min-height:100px;width:100%"></div>');
        var txtlabel = '<input type="text" id="myInput" value="' + object.message + '" class="form-control" readonly="readonly">';
        // var txtlabel = '<label for="inputWarning" class="col-lg-12 col-md-12 col-xs-12 col-sm-12 control-label no-padding-right"><span>' + object.message + '</span></label>';
        $textAndPic.append(txtlabel);

        $textAndPic.append(table);
        //**********************************************
        for (var j = 0; j < object.ColumnVal.length; j++) {
            if (object.ColumnVal[j].hidden == true)
                $('tr td:nth-child(' + j + '),tr th:nth-child(' + j + ')').hide();
        }
        //****************************************************

        BootstrapDialog.show({
            title: 'Search',
            message: $textAndPic,
            buttons: [{
                label: 'OK',
                action: function (dialogRef) {
                    for (var j = 0; j < object.ColumnVal.length; j++) {
                        selectedValue[object.ColumnVal[j].id] = $(".table tr.selected").find("td").eq(j).html();
                    }
                    if (selectedValue != null)
                        object.CallBackFunction(selectedValue);
                    dialogRef.close();
                }
            }, {
                label: 'Cancel',
                action: function (dialogRef) {
                    dialogRef.close();
                }
            }]
        });


        $(document).on("click", ".table tr", function (e) {
            //event.stopImmediatePropagation();
            $(this).addClass('selected').siblings().removeClass('selected');
        });
    }

    //********************Populate Finder Table New*************************

    this.loadtableFinderNew = function (object) {
        selectedValue = {};
        var table = $('<table class="table" id="tableDataA" style="border: 1px #DDD solid;"></table>')
        var THEAD = $('<thead></thead>');
        var TBODY = $('<tbody></tbody>');

        var tHead = '';
        var tBody = '';

        $.ajax({
            url: object.url,
            type: 'POST',
            dataType: 'json',
            data: object.values,
            async: false,
            success: function (data) {
                //var object = data[0].ProductionDate;
                // var res = st.ARUP(object);
                tHead += '<tr>';
                for (var j = 0; j < object.ColumnHead.length; j++) {
                    if (object.ColumnVal[j].hidden == true)
                        tHead += '<th data-field="prenom" data-filter-control="input" data-sortable="true" style="display:none">' + object.ColumnHead[j] + '</th>';
                    else
                        tHead += '<th data-field="prenom" data-filter-control="input" data-sortable="true">' + object.ColumnHead[j] + '</th>';
                }
                tHead += '</tr>';
                THEAD.append(tHead);
                for (var i = 0; i < data.length; i++) {
                    tBody += '<tr>'
                    for (var j = 0; j < object.ColumnHead.length; j++) {
                        if (object.ColumnVal[j].hidden == true) {
                            if (object.ColumnVal[j].type == 'date')
                                tBody += '<td class="td" style="display:none">' + st.FormatDateString(data[i][object.ColumnVal[j].id]) + '</td>';////alert(data[i][object.ColumnVal[j]]); 
                            else
                                tBody += '<td class="td" style="display:none">' + data[i][object.ColumnVal[j].id] + '</td>';////alert(data[i][object.ColumnVal[j]]); 
                        }
                        else {
                            if (object.ColumnVal[j].type == 'date')
                                tBody += '<td class="td">' + st.FormatDateString(data[i][object.ColumnVal[j].id]) + '</td>';////alert(data[i][object.ColumnVal[j]]); 
                            else
                                tBody += '<td class="td">' + data[i][object.ColumnVal[j].id] + '</td>';////alert(data[i][object.ColumnVal[j]]); 
                        }

                    }
                    tBody += '</tr>';
                }
                TBODY.append(tBody);
                table.append(THEAD);
                table.append(TBODY);

                //**********************************************
                for (var j = 0; j < object.ColumnVal.length; j++) {
                    if (object.ColumnVal[j].hidden == true) {
                        //$('#tableDataA tr td:nth-child(' + j + '),th:nth-child(' + j + ')').hide();
                        //$("#tableDataA tr th:nth-child(" + j + "), #tableDataA tr td:nth-child(" + j + ")").hide();
                        //var col = $("table tr th:nth-child(" + j + "), table tr td:nth-child(" + j + ")");
                        // col.hide();


                       // $('table thead tr th').eq(j).hide();
                        //$('table tbody tr td').eq(j).hide();
                    }
                    // $('.table tr td:nth-child('+j+'),tr th:nth-child('+j+')').hide();
                }

                // $('td:nth-child(1)').hide();
                //*********************Modal*****************************

                var $textAndPic = $('<div style="overflow-y:scroll;max-height:300px;min-height:100px"></div>');

                var txtsearch = '<input type="text" id="myInput" placeholder="Search........" class="form-control">';
                $textAndPic.append(txtsearch);


                $textAndPic.append(table);

                //****************************************************

                //$('#tableData').DataTable();

                //*****************************************************
                $("#tableDataA").find('td').eq(0).css({ "background-color": "F50" });
                //*************************************************** Text




                //$('.ok').on('click', function (e) {
                //    var selected = [];
                //    $("#table tr.selected").each(function () {
                //        selected.push($('td:first', this).html());
                //    });
                //    alert(selected);
                //});

                BootstrapDialog.show({
                    title: 'Search',
                    message: $textAndPic,
                    buttons: [{
                        label: 'OK',
                        action: function (dialogRef) {
                            for (var j = 0; j < object.ColumnVal.length; j++) {
                                selectedValue[object.ColumnVal[j].id] = $(".table tr.selected").find("td").eq(j).html();
                            }
                            if (selectedValue != null)
                                object.CallBackFunction(selectedValue);
                            dialogRef.close();
                        }
                    }, {
                        label: 'Cancel',
                        action: function (dialogRef) {
                            dialogRef.close();
                        }
                    }]
                });

                //$("#tableData tr").click(function () {
                //    $(this).toggleClass('selected');
                //    var value = $(this).find('td:first').html();
                //    alert(value);
                //});

                $(document).on("click", ".table tr", function (e) {
                    //event.stopImmediatePropagation();
                    $(this).addClass('selected').siblings().removeClass('selected');
                    //$(this).toggleClass('selected');
                    //var value = $(this).find('td:first').html();
                    //alert(value);
                });


                //$(document).on("click", ".table > thead > tr", function () {
                //    var ii = $("tr th:nth", $(this).closest("table")).index(this);
                //})
                var index = 0;
                $(document).on("click", ".table thead tr th", function () {
                    index = $(this).index();
                })

                $(document).on("keyup", "#myInput", function (e) {
                    var input, filter, table, tr, td, i;
                    input = document.getElementById("myInput");
                    filter = input.value.toUpperCase();
                    table = document.getElementById("tableDataA");
                    tr = table.getElementsByTagName("tr");

                    // Loop through all table rows, and hide those who don't match the search query
                    for (i = 0; i < tr.length; i++) {
                        td = tr[i].getElementsByTagName("td")[index];
                        if (td) {
                            if (td.innerHTML.toUpperCase().indexOf(filter) > -1) {
                                tr[i].style.display = "";
                            } else {
                                tr[i].style.display = "none";
                            }
                        }
                    }
                });
            }
        });
    }

    //********************Populate Finder Table Multiple Rows selecttion*************************
    this.loadtableFinderMultipleRSelection = function (object) {
        var selectedValue = [];
        var table = $('<table class="table" id="tableData1" style="border: 1px #DDD solid;"></table>')
        var THEAD = $('<thead></thead>');
        var TBODY = $('<tbody></tbody>');

        var tHead = '';
        var tBody = '';

        $.ajax({
            url: object.url,
            type: 'POST',
            dataType: 'json',
            data: object.values,
            async: false,
            success: function (data) {
                //var object = data[0].ProductionDate;
                // var res = st.ARUP(object);
                tHead += '<tr>';
                for (var j = 0; j < object.ColumnHead.length; j++) {
                    //tHead += '<th data-field="prenom" data-filter-control="input" data-sortable="true">' + object.ColumnHead[j] + '</th>';

                    if (object.ColumnVal[j].hidden == true)
                        tHead += '<th data-field="prenom" data-filter-control="input" data-sortable="true" style="display:none">' + object.ColumnHead[j] + '</th>';
                    else
                        tHead += '<th data-field="prenom" data-filter-control="input" data-sortable="true">' + object.ColumnHead[j] + '</th>';
                }
                tHead += '</tr>';
                THEAD.append(tHead);
                for (var i = 0; i < data.length; i++) {
                    tBody += '<tr>'
                    for (var j = 0; j < object.ColumnHead.length; j++) {
                        //if (object.ColumnVal[j].type == 'date')
                        //    tBody += '<td class="td">' + st.FormatDateString(data[i][object.ColumnVal[j].id]) + '</td>';////alert(data[i][object.ColumnVal[j]]); 
                        //else
                        //    tBody += '<td class="td">' + data[i][object.ColumnVal[j].id] + '</td>';////alert(data[i][object.ColumnVal[j]]); 



                        if (object.ColumnVal[j].hidden == true) {
                            if (object.ColumnVal[j].type == 'date')
                                tBody += '<td class="td" style="display:none">' + st.FormatDateString(data[i][object.ColumnVal[j].id]) + '</td>';////alert(data[i][object.ColumnVal[j]]); 
                            else
                                tBody += '<td class="td" style="display:none">' + data[i][object.ColumnVal[j].id] + '</td>';////alert(data[i][object.ColumnVal[j]]); 
                        }
                        else {
                            if (object.ColumnVal[j].type == 'date')
                                tBody += '<td class="td">' + st.FormatDateString(data[i][object.ColumnVal[j].id]) + '</td>';////alert(data[i][object.ColumnVal[j]]); 
                            else
                                tBody += '<td class="td">' + data[i][object.ColumnVal[j].id] + '</td>';////alert(data[i][object.ColumnVal[j]]); 
                        }
                    }
                    tBody += '</tr>';
                }
                TBODY.append(tBody);
                table.append(THEAD);
                table.append(TBODY);

                // $('td:nth-child(1)').hide();
                //*********************Modal*****************************

                var $textAndPic = $('<div style="overflow-y:scroll;max-height:300px;min-height:100px"></div>');
                $textAndPic.append(table);
                //**********************************************
                /*for (var j = 0; j < object.ColumnVal.length; j++) {
                    if (object.ColumnVal[j].hidden == true)
                        $('.table tr td:nth-child(1),tr th:nth-child(1)').hide();
                }*/
                //****************************************************

                //$('#tableData').DataTable();

                //*****************************************************
                //$(this).find('td').eq(0).css({"background-color":"F50"});
                //*************************************************** Text


                var $textAndPic = $('<div style="overflow-y:scroll;max-height:300px;min-height:100px"></div>');

                var txtsearch = '<input type="text" id="myInput" placeholder="Search........" class="form-control">';
                $textAndPic.append(txtsearch);


                $textAndPic.append(table);

                //****************************************************

                //$('#tableData').DataTable();

                //*****************************************************
                $("#tableData1").find('td').eq(0).css({ "background-color": "F50" });
                //*************************************************** Text




                BootstrapDialog.show({
                    title: 'Search',
                    message: $textAndPic,
                    buttons: [{
                        label: 'OK',
                        action: function (dialogRef) {
                            if ($("#tableData1 tr.selected").length == 0) {
                                dialogRef.close();
                            }
                            else {
                                $("#tableData1 tr.selectedM").each(function () {
                                    //var vall = $('td:first', this).html().Value;//$(".table tr.selected").find("td").eq(j).html(); $(.table tr.selected).find('td:first').html();
                                    //selectedValue.push("''" + $('.table tr.selected').find('td:first').html() + "''");
                                    //alert($(this).find('td:first').html());
                                    selectedValue.push("''" + $(this).find('td:first').html() + "''");

                                    //var vall = $('td:first', this).html().Value;//$(".table tr.selected").find("td").eq(j).html(); $(.table tr.selected).find('td:first').html();
                                    //selectedValue.push("''" + $('.table tr.selected').find('td:first').html() + "''");
                                    //alert($(this).find('td:first').html());
                                    //selectedValue.push("''" + $(this).find('td:first').html() + "''");
                                });
                                if (selectedValue != null)
                                    object.CallBackFunction(selectedValue);
                                dialogRef.close();
                            }
                        }
                    }, {
                        label: 'Cancel',
                        action: function (dialogRef) {
                            dialogRef.close();
                        }
                    }]
                });

                //$("#tableData tr").click(function () {
                //    $(this).toggleClass('selected');
                //    var value = $(this).find('td:first').html();
                //    alert(value);
                //});

                $(document).on("click", "#tableData1 tbody tr", function (event) {

                    event.stopImmediatePropagation();
                    //$(this).toggleClass('selected');
                    //$(this).addClass('selected');
                    $(this).toggleClass('selectedM');
                    //$(this).addClass('selected').siblings().removeClass('selected');
                    return false;
                    //var value = $(this).find('td:first').html();
                    //alert(value);
                });


                var index = 0;
                $(document).on("click", ".table thead tr th", function () {
                    index = $(this).index();
                })

                $(document).on("keyup", "#myInput", function (e) {
                    var input, filter, table, tr, td, i;
                    input = document.getElementById("myInput");
                    filter = input.value.toUpperCase();
                    table = document.getElementById("tableData1");
                    tr = table.getElementsByTagName("tr");

                    // Loop through all table rows, and hide those who don't match the search query
                    for (i = 0; i < tr.length; i++) {
                        td = tr[i].getElementsByTagName("td")[index];
                        if (td) {
                            if (td.innerHTML.toUpperCase().indexOf(filter) > -1) {
                                tr[i].style.display = "";
                            } else {
                                tr[i].style.display = "none";
                            }
                        }
                    }
                });
                
            }
        });
    }


    //********************Populate Finder Table Multiple Rows selecttion (TEST)*************************
    //this.loadtableFinderMultipleRSelection1 = function (object) {
    //    var selectedValue = [];
    //    var table = $('<table class="table" id="tableData1" style="border: 1px #DDD solid;"></table>')
    //    var THEAD = $('<thead></thead>');
    //    var TBODY = $('<tbody></tbody>');

    //    var tHead = '';
    //    var tBody = '';

    //    $.ajax({
    //        url: object.url,
    //        type: 'POST',
    //        dataType: 'json',
    //        data: object.values,
    //        async: false,
    //        success: function (data) {
    //            var object = data[0].ProductionDate;
    //             var res = st.ARUP(object);
    //            tHead += '<tr>';
    //            for (var j = 0; j < object.ColumnHead.length; j++) {
    //                tHead += '<th data-field="prenom" data-filter-control="input" data-sortable="true">' + object.ColumnHead[j] + '</th>';
    //            }
    //            tHead += '</tr>';
    //            THEAD.append(tHead);
    //            for (var i = 0; i < data.length; i++) {
    //                tBody += '<tr>'
    //                for (var j = 0; j < object.ColumnHead.length; j++) {
    //                    if (object.ColumnVal[j].type == 'date')
    //                        tBody += '<td class="td">' + st.FormatDateString(data[i][object.ColumnVal[j].id]) + '</td>';////alert(data[i][object.ColumnVal[j]]); 
    //                    else
    //                        tBody += '<td class="td">' + data[i][object.ColumnVal[j].id] + '</td>';////alert(data[i][object.ColumnVal[j]]); 
    //                }
    //                tBody += '</tr>';
    //            }
    //            TBODY.append(tBody);
    //            table.append(THEAD);
    //            table.append(TBODY);

    //             $('td:nth-child(1)').hide();
    //            *********************Modal*****************************

    //            var $textAndPic = $('<div style="overflow-y:scroll;max-height:300px;min-height:100px"></div>');
    //            $textAndPic.append(table);
    //            **********************************************
    //            for (var j = 0; j < object.ColumnVal.length; j++) {
    //                if (object.ColumnVal[j].hidden == true)
    //                    $('.table tr td:nth-child(1),tr th:nth-child(1)').hide();
    //            }
    //            ****************************************************

    //            $('#tableData').DataTable();

    //            *****************************************************
    //            $(this).find('td').eq(0).css({"background-color":"F50"});
    //            *************************************************** Text

    //            BootstrapDialog.show({
    //                title: 'Search',
    //                message: $textAndPic,
    //                buttons: [{
    //                    label: 'OK',
    //                    action: function (dialogRef) {
    //                        if ($("#tableData1 tr.selected").length == 0) {
    //                            dialogRef.close();
    //                        }
    //                        else {
    //                            $("#tableData1 tr.selected").each(function () {
    //                                var vall = $('td:first', this).html().Value;//$(".table tr.selected").find("td").eq(j).html(); $(.table tr.selected).find('td:first').html();
    //                                selectedValue.push("''" + $('.table tr.selected').find('td:first').html() + "''");
    //                                alert($(this).find('td:first').html());
    //                                selectedValue.push("''" + $(this).find('td:first').html() + "''");
    //                            });
    //                            if (selectedValue != null)
    //                                object.CallBackFunction(selectedValue);
    //                            dialogRef.close();
    //                        }
    //                    }
    //                }, {
    //                    label: 'Cancel',
    //                    action: function (dialogRef) {
    //                        dialogRef.close();
    //                    }
    //                }]
    //            });

    //            $("#tableData tr").click(function () {
    //                $(this).toggleClass('selected');
    //                var value = $(this).find('td:first').html();
    //                alert(value);
    //            });

    //            $(document).on("click", "#tableData1 tr", function (event) {

    //                event.stopImmediatePropagation();
    //                $(this).toggleClass('selected');

    //                return false;
    //                var value = $(this).find('td:first').html();
    //                alert(value);
    //            });
    //        }
    //    });
    //}

    //********************Populate Finder Table For Report Viewer*************************
    this.loadReportTableFinder = function (object) {
        $.ajax({
            url: object.url,
            type: 'POST',
            dataType: 'json',
            data: object.values,
            async: false,
            success: function (data) {
                //*********************Modal*****************************
                var $textAndPic = $('<div style="overflow-y:scroll;width:100%;max-height:300px;min-height:100px"></div>');
                $textAndPic.append(data);
                //*************************************************** Text
                $('#tableData tr').click(function (event) {
                    alert($(this).attr('id')); //trying to alert id of the clicked row          

                });
                BootstrapDialog.show({
                    title: 'Search Report Parameter',
                    message: $textAndPic,
                    buttons: [{
                        label: 'OK',
                        action: function (dialogRef) {
                            object.CallBackCustomFun($(".table tr.selected").find("td").eq(0).html());
                            dialogRef.close();
                        }
                    }, {
                        label: 'Cancel',
                        action: function (dialogRef) {
                            dialogRef.close();
                        }
                    }]
                });

                $(document).on("click", ".table tr", function (e) {
                    $(this).addClass('selected').siblings().removeClass('selected');
                });
            }
        });

    }

    /*=============================Html Finder Table For Data Handler=====================*/

    this.TableFinderHTML = function (object) {
        selectedValue = {};
        $.ajax({
            url: rootPath + '/CustomDataHandler/DataHandler.ashx',
            type: 'POST',
            data: JSON.stringify({
                'AssemblyName': object.AssemblyName,
                'NameSpaceName': object.NameSpaceName,
                'ClassName': object.ClassName,
                'MethodName': object.MethodName,
                'Parm': object.Parm
            }),
            dataType: 'json',
            contentType: 'application/json',
            success: function (data) {
                //*********************Modal*****************************
                var $textAndPic = $('<div style="overflow-y:scroll;width:100%;max-height:300px;min-height:100px"></div>');

                var $textAndPic = $('<div style="overflow-y:scroll;max-height:300px;min-height:100px"></div>');

                var txtsearch = '<input type="text" id="myInput" placeholder="Search........" class="form-control">';
                $textAndPic.append(txtsearch);
                $textAndPic.append(data);
                //*************************************************** Text
                $('#tableData tr').click(function (event) {
                    //alert($(this).attr('id')); //trying to alert id of the clicked row          

                });
                BootstrapDialog.show({
                    title: 'Search Report Parameter',
                    message: $textAndPic,
                    buttons: [{
                        label: 'OK',
                        action: function (dialogRef) {
                            
                            for (var j = 0; j < object.ColumnId.length; j++) {
                                selectedValue[object.ColumnId[j].id] = $(".table tr.selected").find("td").eq(j).html();  
                            }
                            if (selectedValue != null)
                                object.CallBackCustomFun(selectedValue);
                            dialogRef.close();
                        }
                        
                    }, {
                        label: 'Cancel',
                        action: function (dialogRef) {
                            dialogRef.close();
                        }
                    }]
                });

                $(document).on("click", ".table tr", function (e) {
                    $(this).addClass('selected').siblings().removeClass('selected');
                });

                var index = 0;
                $(document).on("click", ".table thead tr th", function () {
                    index = $(this).index();
                })

                $(document).on("keyup", "#myInput", function (e) {
                    var input, filter, table, tr, td, i;
                    input = document.getElementById("myInput");
                    filter = input.value.toUpperCase();
                    table = document.getElementById("tableDataA");
                    tr = table.getElementsByTagName("tr");

                    // Loop through all table rows, and hide those who don't match the search query
                    for (i = 0; i < tr.length; i++) {
                        td = tr[i].getElementsByTagName("td")[index];
                        if (td) {
                            if (td.innerHTML.toUpperCase().indexOf(filter) > -1) {
                                tr[i].style.display = "";
                            } else {
                                tr[i].style.display = "none";
                            }
                        }
                    }
                });
            }
        });

    }


    //*********************** Post Report Parameter*********************

    this.PostrptParm = function (object) {
        st.loading();
        $.ajax({
            url: object.url,
            type: 'POST',
            data: object.form,
            //contentType: "application/json; charset=utf-8",
            contentType: false,       // The content type used when sending data to the server.
            cache: false,             // To unable request pages to be cached
            processData: false,
            async: false,
            success: function (data) {
                st.hideloading();
                setTimeout(function () {
                    if (data == 'success') {
                        window.open(rootPath + '/ReportViewer/ReportViewer.aspx?ReportName=' + object.rptUrl)
                    }

                    else
                        st.error();
                }, 1000);

                return false;
            },
            error: function () {
                st.hideloading();
                setTimeout(function () {
                    st.error();
                }, 1000);

                return false;
            }
        });

    };

    //**************************************Post Custom parm**************
    this.PostrptParmCustom = function (object) {
        st.loading();
        $.ajax({
            url: object.url,
            type: 'POST',
            data: object.values,
            //contentType: "application/json; charset=utf-8",
            //contentType: false,       // The content type used when sending data to the server.
            dataType: 'json',
            async: false,
            success: function (data) {
                st.hideloading();
                setTimeout(function () {
                    if (data == 'success') {
                        window.open(rootPath + '/ReportViewer/ReportViewer.aspx?ReportName=' + object.rptUrl)
                    }

                    else
                        st.error();
                }, 1000);

                return false;
            },
            error: function () {
                st.hideloading();
                setTimeout(function () {
                    st.error();
                }, 1000);

                return false;
            }
        });

    };

    //*******************-- Post Report For Special pupose--*********************
    this.PostrptParmSpecial = function (object) {
        st.loading();
        $.ajax({
            url: object.url,
            type: 'POST',
            data: object.values,
            datType: 'json',
            //contentType: "application/json; charset=utf-8",
            //contentType: false,       // The content type used when sending data to the server.
            //cache: false,             // To unable request pages to be cached
            //processData: false,
            async: false,
            success: function (data) {
                st.hideloading();
                setTimeout(function () {
                    if (data == 'success') {
                        window.open(rootPath + '/ReportViewer/ReportViewer.aspx?ReportName=' + object.rptUrl)
                    }

                    else
                        st.error();
                }, 1000);

                return false;
            },
            error: function () {
                st.hideloading();
                setTimeout(function () {
                    st.error();
                }, 1000);

                return false;
            }
        });

    };

    //*******************Refresh all controll************************

    this.RefreshControll = function () {
        $('form').find('input:text, input:password, input:file,input:hidden, select, textarea').val('');
        $('form').find('input:radio, input:checkbox').prop('checked', false).prop('selected', false);
    }

    this.EnableControl = function () {
        $('form').find('input:text, input:password, input:file,input:hidden, select, textarea').prop("disabled", false);
    }
    this.DisableControl = function () {
        $('form').find('input:text, input:password, input:file,input:hidden, select, textarea').prop("disabled", true);
    }
    //*******************Append List with form Data**************************** 
    this.addListWithForm = function (formdata, list, objectname) {
        for (index = 0; index < list.length; ++index) {
            for (var key in list[index]) {
                var value = list[index][key];
                formdata.append(objectname + '[' + index + '].' + key, value);
            }
        }
        return formdata;
    }
    //****************-- Neumeric field validation--************************
    this.NumericValidaton = function (txtid, msgid) {
        txtid.keypress(function (e) {
            //if the letter is not digit then display error and don't type anything
            if (e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {
                //display error message
                msgid.html("Digits Only").show().fadeOut("slow");
                return false;
            }
        });
    }
    //*********************-- Date picker function--*****************************
    this.DatePicker = function () {
        $('.date-picker').datepicker({
            format: "mm/dd/yyyy",
            autoclose: true,
            todayHighlight: true

        })
    }


    this.DatePickerBD = function () {
        $('.date-picker').datepicker({
            format: "dd/mm/yyyy",
            autoclose: true,
            todayHighlight: true,
            //Default: moment.locale(),
            //Accepts: string, moment.local('locale')

        })
    }

    this.Currentdate = function () {
        var fullDate = new Date();
        var twoDigitMonth = ((fullDate.getMonth().length + 1) === 1) ? (fullDate.getMonth() + 1) : '0' + (fullDate.getMonth() + 1);
        var currentDate = twoDigitMonth + "/" + fullDate.getDate() + "/" + fullDate.getFullYear();
        return currentDate;
    }

    this.CurrentdateBD = function () {
        var fullDate = new Date();
        var twoDigitMonth = ((fullDate.getMonth().length + 1) === 1) ? (fullDate.getMonth() + 1) : (fullDate.getMonth() + 1);
        var currentDate = this.Pad(fullDate.getDate(), 2) + "/" + this.Pad(twoDigitMonth, 2) + "/" + fullDate.getFullYear();
        return currentDate;
    }

    this.Disable = function (name) {
        $('#' + name.toLowerCase() + '').prop('disabled', true);
    }

    this.Enable = function (name) {
        $('#' + name.toLowerCase() + '').prop('disabled', false);
    }

    this.ReadOnly = function (name) {
        $('#' + name + '').prop('readonly', true);
    }
    this.WriteMode = function (name) {
        $('#' + name + '').prop('readonly', false);
    }

    this.Pad = function (str, max) {
        str = str.toString();
        return str.length < max ? this.Pad("0" + str, max) : str;
    }

    //*******************-- Alert message--************************
    this.ValidationMessage = function (message) {
        $('.modal-content').css({ 'width': '20%', 'height': '50px', 'margin': '30px auto' });
        var p = '<p>' + message + '</p>'
        var $textAndPic = $('<div style="width:50%;max-height:50px;min-height:50px"></div>');
        $textAndPic.append(p);

        BootstrapDialog.show({
            title: 'Message',
            message: $textAndPic,
            buttons: [{
                label: 'OK',
                action: function (dialogRef) {
                    dialogRef.close();
                }
            }]
        });
    }

    this.builtstring = function (object) {

    }


    this.Popupform = function (object) {

        var $textAndPic = $('<div style="overflow-y:scroll;max-height:300px;min-height:100px"></div>');
        //object.css({ 'display': 'block' })
        $textAndPic.append(object.form);



        BootstrapDialog.show({
            title: 'Search',
            message: $textAndPic,
            buttons: [{
                label: 'OK',
                action: function (dialogRef) {
                    //object.css({ 'display': 'block' })
                    alert(object.form)
                    alert(object.form1)
                    object.form1.append(object.form);
                    dialogRef.close();
                }
            }, {
                label: 'Cancel',
                action: function (dialogRef) {
                    //object.css({ 'display': 'none' })
                    dialogRef.close();
                }
            }]
        });
    }

    //this.Todateafteryear = function (object) {
    //    var arr = object.fromdate.split('/');
    //    var myStr = arr[1] + '/' + arr[0] + '/' + arr[2];
    //    var numOfYears = parseInt(object.year);
    //    var expireDate = new Date(myStr);
    //    expireDate.setFullYear(expireDate.getFullYear() + numOfYears);
    //    expireDate.setDate(expireDate.getDate() - 1);

    //    var someFormattedDate =
    //        expireDate.toLocaleString("en", { day: "numeric" }) + ' ' +
    //        expireDate.toLocaleString("en", { month: "short" }) + ' ' +
    //        expireDate.toLocaleString("en", { year: "numeric" });

    //    var dd = expireDate.getDate();
    //    var mm = expireDate.getMonth() + 1;
    //    var yyyy = expireDate.getFullYear();
    //    //var todate = mm + "/" + dd + "/" + y;
    //    var todate = dd + "/" + mm + "/" + yyyy;

    //    return todate;

    //    //st.FormatDateString
    //}

    this.Todateafteryear = function (object) {
        var arr = object.fromdate.split('/');
        var myStr = arr[1] + '/' + arr[0] + '/' + arr[2];
        var numOfYears = parseInt(object.year);
        var expireDate = new Date(myStr);
        expireDate.setFullYear(expireDate.getFullYear() + numOfYears);
        expireDate.setDate(expireDate.getDate() - 1);

        var someFormattedDate =
            expireDate.toLocaleString("en", { day: "numeric" }) + ' ' +
            expireDate.toLocaleString("en", { month: "short" }) + ' ' +
            expireDate.toLocaleString("en", { year: "numeric" });

        var dd = expireDate.getDate();
        var mm = expireDate.getMonth() + 1;
        var yyyy = expireDate.getFullYear();
        //var todate = mm + "/" + dd + "/" + y;
        var todate = dd + "/" + mm + "/" + yyyy;

        return todate;

        //st.FormatDateString
    }


    this.Getyearfromdate = function (fromdate) {
        var myStr = fromdate;
        var expireDate = new Date(myStr);
        expireDate.setFullYear(expireDate.getFullYear());
        return expireDate.getFullYear();
    }

    /**
     * 
     * Save function with before event and after event
     */
    this.SaveData = function (object) {
        st.loading();
        var formdata = new FormData(object.form);
        object.beforeSaveEvent(formdata)
        //alert(object.url);
        $.ajax({
            url: object.url,
            type: 'POST',
            data: formdata,
            contentType: false,
            cache: false,
            processData: false,
            async: false,
            success: function (data) {
                st.hideloading();
                setTimeout(function () {
                    if (data == 'success') {
                        object.afterSaveEvent();
                        st.success();
                    }
                    else {
                        object.afterErrorEvent(data);
                        st.error();
                    }
                        
                }, 1000);

                return false;
            },
            error: function (message) {
                st.hideloading();
                object.afterErrorEvent(message);
                setTimeout(function () {
                    st.error();
                }, 1000);

                return false;
            }
        });

    };
    /*====================End-------------------*/

    /*============================Handler method==============*/
    this.PostHandler = function (object) {
        $.ajax({
            url: rootPath+'/CustomDataHandler/DataHandler.ashx',
            type: 'POST',
            data: JSON.stringify({
                'AssemblyName': object.AssemblyName,
                'NameSpaceName': object.NameSpaceName,
                'ClassName': object.ClassName,
                'MethodName': object.MethodName,
                'Parm': object.Parm
            }),
            dataType: 'json',
            contentType: 'application/json',
            success: function (data) {
                object.GetResult(data);
            }
        });
    }
    /*========================End====================*/

    //PostHandler({
    //    AssemblyName: 'Model',
    //    NameSpaceName: 'Model',
    //    ClassName: 'EmployeeNew',
    //    MethodName: 'EmployeeList',
    //    Parm: [],
    //    GetResult: function (data) {
    //        for (i = 0; i < data.length; i++) {
    //            alert(data[i].EmployeeCode + '---------' + data[i].EmployeeName + '---------' + data[i].Salary);
    //        }
    //    }
    //});

}



function Controller() {
    this.Save = function (object) {
        var form1 = object.Beforesaveevent();

        $.ajax({
            url: object.url,
            type: 'POST',
            data: object.form,
            //contentType: "application/json; charset=utf-8",
            contentType: false,       // The content type used when sending data to the server.
            cache: false,             // To unable request pages to be cached
            processData: false,
            async: false,
            success: function (data) {
                st.hideloading();
                setTimeout(function () {
                    if (data == 'success')
                        st.success();
                    else
                        st.error();
                }, 1000);

                return false;
            },
            error: function () {
                st.hideloading();
                setTimeout(function () {
                    st.error();
                }, 1000);

                return false;
            }
        });

    }

}

//---------------------------------------------------------------------------


