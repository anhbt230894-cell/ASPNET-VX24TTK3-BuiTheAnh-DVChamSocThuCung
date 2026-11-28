using System.Globalization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace ChamSocThuCung.Helpers;

public sealed class DecimalInputBinder : IModelBinder
{
    public Task BindModelAsync(ModelBindingContext context)
    {
        var input = context.ValueProvider.GetValue(context.ModelName);
        if (input == ValueProviderResult.None)
            return Task.CompletedTask;

        context.ModelState.SetModelValue(context.ModelName, input);
        if (string.IsNullOrWhiteSpace(input.FirstValue))
            context.Result = ModelBindingResult.Success(null);
        else if (decimal.TryParse(input.FirstValue.Trim().Replace(',', '.'), NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
            CultureInfo.InvariantCulture, out var value))
            context.Result = ModelBindingResult.Success(value);
        else
            context.ModelState.TryAddModelError(context.ModelName, $"{context.ModelMetadata.GetDisplayName()} phải là số.");
        return Task.CompletedTask;
    }
}
