// Filters/JwtAuthorizeAttribute.cs
using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Security.Principal;
using System.Threading;
using System.Web;
using System.Web.Http;
using System.Web.Http.Controllers;
using DemoApiProject.Security;

namespace DemoApiProject.Filters
{
    public class JwtAuthorizeAttribute : AuthorizeAttribute
    {
        public override void OnAuthorization(HttpActionContext actionContext)
        {
            // allow [AllowAnonymous]
            if (actionContext.ActionDescriptor.GetCustomAttributes<AllowAnonymousAttribute>().Any() ||
                actionContext.ControllerContext.ControllerDescriptor.GetCustomAttributes<AllowAnonymousAttribute>().Any())
                return;

            var auth = actionContext.Request.Headers.Authorization;
            if (auth == null || !auth.Scheme.Equals("Bearer", StringComparison.OrdinalIgnoreCase) || string.IsNullOrEmpty(auth.Parameter))
            {
                Reject(actionContext, HttpStatusCode.Unauthorized, "Missing bearer token.");
                return;
            }

            ClaimsPrincipal principal;
            string error;
            if (!JwtValidator.TryValidateToken(auth.Parameter, out principal, out error) || principal == null)
            {
                Reject(actionContext, HttpStatusCode.Unauthorized, error ?? "Invalid token.");
                return;
            }

            // attach principal
            Thread.CurrentPrincipal = principal;                 
            if (HttpContext.Current != null)                     
                HttpContext.Current.User = principal;
            if (actionContext.RequestContext != null)            
                actionContext.RequestContext.Principal = principal;
        }

        private static void Reject(HttpActionContext ctx, HttpStatusCode code, string msg)
        {
            var res = ctx.Request.CreateResponse(code, new { message = msg });
            res.Headers.WwwAuthenticate.Add(new AuthenticationHeaderValue("Bearer"));
            ctx.Response = res;
        }
    }
}
