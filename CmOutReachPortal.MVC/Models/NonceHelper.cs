using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;

namespace CmOutReachPortal.MVC.Models
{      
    public static class NonceHelper
    {
        public static IHtmlContent ScriptWithNonce(this IHtmlHelper htmlHelper)
        {
            var nonce = htmlHelper.ViewContext.HttpContext.Items["Nonce"] as string;
            return new HtmlString(nonce);
        }
       
    }
}
