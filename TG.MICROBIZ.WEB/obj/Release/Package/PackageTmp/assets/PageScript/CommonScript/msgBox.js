this.msgSmall = function (object) {
    var i = 1;
    var htmlDiv = '';
    htmlDiv =
            '<div style="" id="main" class="msgMain">'
            + '<div  style="" class="top-border">'

            + '</div>'
            + '<div class="alert alert-success1 main-msg-box" style="" id="ch"> '
             + ' <div style="" class="close-button-div"><button type="button" style="float:right" id="close" class="btn btn-warning btn-circle"><i class="glyphicon glyphicon-ok"></i></button></div>'
            + '<div style=""><span class="glyphicon glyphicon-warning-sign"></span><span style="padding-left:2%">' + object.message + '</span></div>'
        + ' </div>'
        + '</div>';
   
        $('body').append(htmlDiv);
        $('#main').height($(window).height());
        $('#main').fadeIn("slow");

   

        $(document).on('click', '#close', function (event) {
            if (i == 1) {
                i = 0;
                event.stopImmediatePropagation();                
                $('#main').fadeOut("slow");                
                $("#ch").parent().remove();
                object.RetunFun();
            }
            else {
                return false;
            }
        });
   
}
this.msgSave = function (message) {
    var i = 1;
    var htmlDiv = '';
    htmlDiv =
            '<div style="" id="main" class="msgMain">'
            + '<div  style="" class="top-border">'

            + '</div>'
            + '<div class="alert alert-success main-msg-box" style="" id="ch"> '           
            + '<div style=""><span class="glyphicon glyphicon-warning-sign"></span><span style="padding-left:2%;text-align:center">' + message + '</span></div>'
        + ' </div>'
        + '</div>';

    $('body').append(htmlDiv);
    $('#main').height($(window).height());
    $('#main').fadeIn("slow");


    setTimeout(function (event) {
        event.stopImmediatePropagation();
        $('#main').fadeOut("slow");
        $("#ch").parent().remove();
    }, 2000);   
}

this.delConfirm = function (object) {
    var i = 1;
    object.event.stopImmediatePropagation();
    var htmlDiv = '';
    htmlDiv +=
            '<div style="" id="main" class="msgMain">'
                + '<div  style="" class="top-border">'

                + '</div>'
                + '<div class="alert alert-success main-msg-box" style="" id="ch"> '            
                    + '<div class="messagebox"><span class="glyphicon glyphicon-warning-sign"></span><span style="padding-left:2%">' + object.message + '</span></div>'
                    + ' <div style="" class="close-button-div">'            
                        + '<button type="button" style="float:right" id="close" onclick="Close()" class="btn btn-warning btn-circle"><i class="glyphicon glyphicon-remove"></i></button>'
                        + '<button type="button" style="float:right" id="ok" class="btn btn-warning btn-circle"><i class="glyphicon glyphicon-ok"></i></button>'
                    +'</div>'
                + ' </div>'
             + '</div>';

    $('body').append(htmlDiv);
    $('#main').height($(window).height());
    $('#main').fadeIn("slow");    

    $(document).on('click', '#close', function (event) {
        if (i == 1) {
            i = 0;
            event.stopImmediatePropagation();
            $('#main').fadeOut("slow");
            $("#ch").parent().remove();
        }
        else {
            return false;
        }
    });
    
    $(document).on('click', '#ok', function (event) {
        if (i == 1) {
            i = 0;
            event.stopImmediatePropagation();
            $('#main').fadeOut("slow");
            $("#ch").parent().remove();
            setTimeout(function Head() {
                object.Delcallback();
                return false;
            }, 1000);
        }
        else {
            return false;
        }
      
    });
   
}

this.SaveConfirm = function (object) {
    var i = 1;
    var htmlDiv = '';
    htmlDiv +=
        '<div style="" id="main" class="msgMain">'
        + '<div  style="" class="top-border">'

        + '</div>'
        + '<div class="alert alert-success main-msg-box" style="" id="ch"> '
        + '<div class="messagebox"><span class="glyphicon glyphicon-warning-sign"></span><span style="padding-left:2%">' + object.message + '</span></div>'
        + ' <div style="" class="close-button-div">'
        + '<button type="button" style="float:right" id="close"  class="btn btn-warning btn-circle"><i class="glyphicon glyphicon-remove"></i></button>'
        + '<button type="button" style="float:right" id="ok" class="btn btn-warning btn-circle"><i class="glyphicon glyphicon-ok"></i></button>'
        + '</div>'
        + ' </div>'
        + '</div>';
    alert(object.message);
    $('body').append(htmlDiv);
    $('#main').height($(window).height());
    $('#main').fadeIn("slow");

    $(document).on('click', '#close', function (event) {
        if (i == 1) {
            i = 0;
            event.stopImmediatePropagation();
            $('#main').fadeOut("slow");
            $("#ch").parent().remove();
        }
        else {
            return false;
        }
    });
    //onclick="Close()"
    $(document).on('click', '#ok', function (event) {
        if (i == 1) {
            i = 0;
            event.stopImmediatePropagation();
            $('#main').fadeOut("slow");
            $("#ch").parent().remove();
            setTimeout(function Head() {
                object.Savecallback();
                return false;
            }, 1000);
        }
        else {
            return false;
        }

    });

}

