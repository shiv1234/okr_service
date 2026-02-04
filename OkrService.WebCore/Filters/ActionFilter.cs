using Microsoft.AspNetCore.Mvc.Filters;
using System;

namespace OKRService.WebCore.Filters
{
    public class ActionFilter : ActionFilterAttribute
    {
        public override void OnActionExecuted(ActionExecutedContext context)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.SuppressFinalize(this);
        }
    }
}
