using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using OMSApp.BLL.Services.Interfaces;

namespace OMSApp.WebAPI.Filters
{
    public class CheckProductFilter : IAsyncActionFilter
    {
        private readonly IProductService _productService;

        public CheckProductFilter(IProductService productService)
        {
            _productService = productService;
        }
        
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // Look for an "id" parameter in the action arguments
            if (context.ActionArguments.TryGetValue("id", out var idObj))
            {
                if (idObj == null)
                {
                    context.Result = new BadRequestObjectResult("Id parameter is required.");
                    return;
                }

                int id;
                if (idObj is int i) id = i;
                else if (idObj is long l) id = (int)l;
                else if (!int.TryParse(idObj.ToString(), out id))
                {
                    context.Result = new BadRequestObjectResult("Id parameter is invalid.");
                    return;
                }

                var product = await _productService.GetByIdAsync(id);
                if (product == null)
                {
                    context.Result = new NotFoundObjectResult(new { message = $"Product with id {id} not found." });
                    return;
                }
            }

            // No id to check or product exists - continue
            await next();
        }
    }
}
