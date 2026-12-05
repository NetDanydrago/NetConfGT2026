using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Components;

namespace BlazorNet11Demo.Components.Pages;

public partial class StaticValidationDemo
{
    [SupplyParameterFromForm(Name = nameof(Model))]
    private RegistrationModel? FormModel { get; set; }

    private RegistrationModel Model => FormModel!;
    private bool submitted;
    private int currentCount;

    protected override void OnInitialized() => FormModel ??= new();

    private void HandleValidSubmit() => submitted = true;

    private void IncrementCount() => currentCount++;

    private sealed class RegistrationModel
    {
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(30, MinimumLength = 3, ErrorMessage = "Usa entre 3 y 30 caracteres.")]
        public string Name { get; set; } = "";
    }
}
