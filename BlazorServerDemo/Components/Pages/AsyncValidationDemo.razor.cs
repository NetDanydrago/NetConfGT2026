using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Components.Forms;

namespace BlazorNet11Demo.Components.Pages;

public partial class AsyncValidationDemo : IDisposable
{
    private readonly RegistrationModel model = new();
    private EditContext editContext = default!;
    private string? acceptedUsername;

    protected override void OnInitialized()
    {
        editContext = new EditContext(model);
        editContext.OnFieldChanged += HandleFieldChanged;
        editContext.OnValidationStateChanged += HandleValidationStateChanged;
    }

    private void HandleFieldChanged(object? sender, FieldChangedEventArgs args) => ClearResult();

    private void HandleValidationStateChanged(object? sender, ValidationStateChangedEventArgs args) =>
        _ = InvokeAsync(StateHasChanged);

    private void HandleValidSubmit() => acceptedUsername = model.Username;

    private void ClearResult() => acceptedUsername = null;

    public void Dispose()
    {
        editContext.OnFieldChanged -= HandleFieldChanged;
        editContext.OnValidationStateChanged -= HandleValidationStateChanged;
    }

    private sealed class RegistrationModel
    {
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [AvailableUsername]
        public string Username { get; set; } = "";
    }

    private sealed class AvailableUsernameAttribute : AsyncValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext context) =>
            throw new InvalidOperationException("Usa validación asíncrona.");

        protected override async Task<ValidationResult?> IsValidAsync(
            object? value, ValidationContext context, CancellationToken cancellationToken)
        {
            await Task.Delay(750, cancellationToken);
            return value is string name && name.Equals("demo", StringComparison.OrdinalIgnoreCase)
                ? new ValidationResult("Ese nombre está reservado.", [nameof(RegistrationModel.Username)])
                : ValidationResult.Success;
        }
    }
}
