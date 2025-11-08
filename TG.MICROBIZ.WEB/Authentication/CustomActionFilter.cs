using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TG.MANAGER.Administration.Security;
using System.Web.Routing;

namespace TG.MICROBIZ.WEB.Authentication
{
    [AttributeUsage(AttributeTargets.All)]
    public class CustomActionFilter: System.Web.Mvc.ActionFilterAttribute
    {
        private readonly IUserinformationMANAGER _iuserManager;
        public CustomActionFilter()
            : this(new UserinformationMANAGER())
        {

        }
        public CustomActionFilter(IUserinformationMANAGER iuserManager)
        {
            this._iuserManager = iuserManager;
        }

        public string ControllerName { get; set; }
        public string ActionName { get; set; }
        public string UserName { get; set; }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            SetActionController(filterContext.RouteData);
            if (GetPermission() == null)
            {
                filterContext.Result = new RedirectToRouteResult(Url());
            }

        }


        public override void OnActionExecuted(ActionExecutedContext filterContext)
        {
            SetActionController(filterContext.RouteData);
            if (GetPermission() == null)
            {
                filterContext.Result = new RedirectToRouteResult(Url());
            }
        }

        public override void OnResultExecuting(ResultExecutingContext filterContext)
        {
            SetActionController(filterContext.RouteData);
            if (GetPermission() == null)
            {
                filterContext.Result = new RedirectToRouteResult(Url());
            }

            var cache = GetCache(filterContext);

            //cache.SetExpires(DateTime.UtcNow.AddDays(-1));
            cache.SetExpires(DateTime.UtcNow.AddHours(-1));
            cache.SetValidUntilExpires(false);
            cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
            cache.SetCacheability(HttpCacheability.NoCache);
            cache.SetNoStore();
        }

        public override void OnResultExecuted(ResultExecutedContext filterContext)
        {
            SetActionController(filterContext.RouteData);
            if (GetPermission() == null)
            {
                filterContext.Result = new RedirectToRouteResult(Url());
            }
        }

        public static string Urj { get; set; }
        public void SetActionController(RouteData routeData)
        {
            ControllerName = routeData.Values["controller"].ToString();
            ActionName = routeData.Values["action"].ToString();
            UserName = System.Web.HttpContext.Current.Session["SystemId"].ToString();

            if (System.Web.HttpContext.Current.Session["SystemId"] == null)
                new RedirectToRouteResult(Url());
            //var message = String.Format("{0} controller:{1} action:{2}", methodName, controllerName, actionName);
            //Urj = String.Format("{0} controller:{1} action:{2}", methodName, controllerName, actionName);
            //Debug.WriteLine(message, "Action Filter Log");

        }

        public RouteValueDictionary Url()
        {
            RouteValueDictionary redirectTargetDictionary = new RouteValueDictionary();
            redirectTargetDictionary.Add("area", "");
            redirectTargetDictionary.Add("action", "ErrorAction");
            redirectTargetDictionary.Add("controller", "ErrorPage");
            return redirectTargetDictionary;
        }

        public object GetPermission()
        {
            if (ControllerName == "Account")
                return null;
            else
                return _iuserManager.GetValidUser(UserName, ControllerName, ActionName);
        }
        protected virtual HttpCachePolicyBase GetCache(ResultExecutingContext filterContext)
        {
            return filterContext.HttpContext.Response.Cache;
        }
    }
}