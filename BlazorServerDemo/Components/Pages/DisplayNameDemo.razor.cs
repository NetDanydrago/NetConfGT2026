using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace BlazorNet11Demo.Components.Pages;

public partial class DisplayNameDemo
{
    private readonly Product product = new();

    public class Product
    {
        [Display(Name = "Nombre del producto")]
        public string Name { get; set; } = "";

        [DisplayName("Precio")]
        public string Price { get; set; } = "";

        [Display(Name = "Categoría")]
        [DisplayName("Nombre alternativo")]
        public string Category { get; set; } = "";

        public string ProductCode { get; set; } = "";
    }
}
