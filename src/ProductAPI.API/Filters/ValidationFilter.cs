using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ProductAPI.API.Filters;

/// <summary>
/// Action filter that runs FluentValidation on the first action argument
/// and short-circuits with 400 if validation fails.
/// </summary>
public class ValidationFilter<T> : IAsyncActionFilter
{
    private readonly IValidator<T> _validator;

    public ValidationFilter(IValidator<T> validator) => _validator = validator;

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var model = context.ActionArguments.Values.OfType<T>().FirstOrDefault();

        if (model is null)
        {
            await next();
            return;
        }

        var result = await _validator.ValidateAsync(model);

        if (!result.IsValid)
        {
            var errors = result.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());

            context.Result = new UnprocessableEntityObjectResult(new
            {
                success = false,
                message = "Validation failed.",
                errors
            });
            return;
        }

        await next();
    }
}
