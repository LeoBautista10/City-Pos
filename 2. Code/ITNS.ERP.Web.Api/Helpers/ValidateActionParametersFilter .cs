using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using System.Web.Http.ModelBinding;

namespace ITNS.ERP.Web.Api.Helpers
{
    public sealed class ValidateActionParametersFilter : ActionFilterAttribute
    {
        
        public override Task OnActionExecutingAsync(HttpActionContext actionContext, CancellationToken cancellationToken)
        {
            if (actionContext.ActionDescriptor is ReflectedHttpActionDescriptor descriptor)
            {
                var parameters = descriptor.MethodInfo.GetParameters();

                foreach (var parameter in parameters)
                {
                    var argument = actionContext.ActionArguments.ContainsKey(parameter.Name) ?
                        actionContext.ActionArguments[parameter.Name] : null;

                    EvaluateValidationAttributes(parameter, argument, actionContext.ModelState);
                }
            }

            return base.OnActionExecutingAsync(actionContext, cancellationToken);
        }

        private static void EvaluateValidationAttributes(ParameterInfo parameter, object argument, ModelStateDictionary modelState)
        {
            var attributes = parameter.CustomAttributes;

            foreach (var attributeData in attributes)
            {
                var attributeInstance = parameter.GetCustomAttribute(attributeData.AttributeType);

                if (attributeInstance is ValidationAttribute validationAttribute)
                {
                    var isValid = validationAttribute.IsValid(argument);
                    if (!isValid)
                    {
                        modelState.AddModelError(parameter.Name, validationAttribute.FormatErrorMessage(parameter.Name));
                    }
                }
            }
        }
    }
}