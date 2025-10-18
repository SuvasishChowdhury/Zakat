using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace Oss.Zakat.Controllers
{
    public class ErrorController : Controller
    {
        public ILogger<ErrorController> Logger { get; }
        public ErrorController(ILogger<ErrorController> logger)
        {
            Logger = logger;
        }

        [Route("Error/{statusCode}")]
        public IActionResult HttpStatusCodeHandler(int statusCode)
        {
            var statusCodeResult = HttpContext.Features.Get<IStatusCodeReExecuteFeature>();
            switch (statusCode)
            {
                case 404:
                    ViewBag.ErrorMessage = "Sorry the rosource you requested could not be found";
                    Logger.LogWarning($"404 error occured. path={statusCodeResult.OriginalPath} +" +
                        $"end QueryString = {statusCodeResult.OriginalQueryString}");
                    break;


            }
            return View("NotFound");
        }

        [Route("Error")]
        [AllowAnonymous]
        public IActionResult Error()
        {
            var exceptionDetails = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
            //ViewBag.ExceptionPath = exceptionDetails.Path;
            //ViewBag.ExceptionMessage = exceptionDetails.Error.Message;
            //ViewBag.stackTrace = exceptionDetails.Error.StackTrace;
            Logger.LogError($"The path {exceptionDetails.Path} threw an exception {exceptionDetails.Error}");
            //var statusCodeResult = HttpContext.Features.Get<IStatusCodeReExecuteFeature>();
            return View("Error");
        }
    }
}