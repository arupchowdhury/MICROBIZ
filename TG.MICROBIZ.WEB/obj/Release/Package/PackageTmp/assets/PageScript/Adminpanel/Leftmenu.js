var obj = new Suraya();
$(function () {
    Loadleftmenu();
})

function Loadleftmenu()
{
    var data = obj.Getdata({
        url: rootPath +'/Adminpanel/Populateleftmenu',
        values: {}
    });
    if(data!=0)
        $('#leftmenu').append(data);
    else
    {
        //var abc = '@Url.Action("Home","Search")';
        var url = rootPath + "/Account/LogOut";
        window.location.href = url;
        //window.open(url);
    }
}