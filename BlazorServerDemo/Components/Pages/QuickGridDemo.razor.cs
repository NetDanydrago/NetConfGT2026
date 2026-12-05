using Microsoft.AspNetCore.Components.QuickGrid;

namespace BlazorNet11Demo.Components.Pages;

public partial class QuickGridDemo
{
    private readonly IQueryable<Product> products = new[]
    {
        new Product("Café", 25), new Product("Té", 18), new Product("Pan", 12),
        new Product("Leche", 20), new Product("Arroz", 30), new Product("Manzana", 10)
    }.AsQueryable();

    private readonly IQueryable<City> cities = new[]
    {
        new City("Madrid", "España"), new City("Monterrey", "México"),
        new City("Lima", "Perú"), new City("Bogotá", "Colombia"),
        new City("Quito", "Ecuador"), new City("Santiago", "Chile")
    }.AsQueryable();

    private readonly PaginationState productsPagination = new() { ItemsPerPage = 3 };
    private readonly PaginationState citiesPagination = new() { ItemsPerPage = 3 };
    private readonly QueryParameterNameOptions cityQueryNames = new("cities_");
    private Product? selectedProduct;

    private void SelectProduct(Product product) => selectedProduct = product;

    private sealed record Product(string Name, int Price);
    private sealed record City(string Name, string Country);
}
