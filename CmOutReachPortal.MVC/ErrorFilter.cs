using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;

namespace CmOutReachPortal.MVC
{
    public class ErrorFilter : Attribute,IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            //Exception exception = context.Exception;
            if (context.Exception is ArgumentException && context.Exception.Message.Contains("null entry for parameter"))
            {
                context.ExceptionHandled = true;
                context.Result = new JsonResult("An error occurred while processing your request.")
                {
                    StatusCode = 400 // Bad Request
                };
            }
            else if (context.Exception.Message.Contains("Value was either too large or too small for an Int32"))
            {
                context.ExceptionHandled = true;
                //context.HttpContext.Response.StatusCode = 302;
                //context.Result = new RedirectResult("/Login/SessionLogout");


                context.Result = new JsonResult("An error occurred while processing your request.")
                {
                    StatusCode = 400 // Bad Request
                };
            }
            //if (exception is OverflowException || exception is NullReferenceException)
            //{
            //    context.HttpContext.Response.StatusCode = StatusCodes.Status403Forbidden;
            //    string host = context.HttpContext.Request.Host.ToString();
            //    string urlPath = "/Login/SessionLogout";
            //    UriBuilder uriBuilder = null;
            //    try
            //    {
            //        uriBuilder = new UriBuilder();
            //        uriBuilder.Scheme = context.HttpContext.Request.Scheme; // Use the scheme (http or https) of the incoming request
            //        uriBuilder.Host = host;
            //        if (host.Contains("arlmsdevtech22"))
            //        {
            //            uriBuilder.Path = "/cmpdoutreach" + urlPath; // For test environment
            //        }
            //        else
            //        {
            //            uriBuilder.Path = urlPath;  // For Prod
            //        }
            //        context.ExceptionHandled = true;
            //        string redirectUrl = uriBuilder.Path.ToString();
            //        context.HttpContext.Response.Redirect(redirectUrl);

            //    }
            //    catch (UriFormatException ex)
            //    {
            //        // Log the error or handle it appropriately
            //        Console.WriteLine("Error constructing URI: " + ex.Message);
            //        // Redirect to a default URL or handle the error in another way
            //        context.HttpContext.Response.Redirect("/Error");
            //        return;
            //    }


            //}

        }
    }
}
