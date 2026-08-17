using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace ProductApi.Tests;

public class ProductsApiTests
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ProductsApiTests(
        WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetProducts_ReturnsOk()
    {
        HttpResponseMessage response =
            await _client.GetAsync("/api/products");

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode
        );
    }

    [Fact]
    public async Task CreateProduct_ReturnsCreatedProduct()
    {
        var request = new ProductRequest
        {
            Name = "Test Keyboard",
            Price = 79.99m,
            Quantity = 10
        };

        HttpResponseMessage response =
            await _client.PostAsJsonAsync(
                "/api/products",
                request
            );

        ProductResponse? product =
            await response.Content
                .ReadFromJsonAsync<ProductResponse>();

        Assert.Equal(
            HttpStatusCode.Created,
            response.StatusCode
        );

        Assert.NotNull(product);
        Assert.True(product.Id > 0);
        Assert.Equal("Test Keyboard", product.Name);
        Assert.Equal(79.99m, product.Price);
        Assert.Equal(10, product.Quantity);
    }

    [Fact]
    public async Task GetProductById_ReturnsProduct()
    {
        ProductResponse createdProduct =
            await CreateProductAsync(
                "Test Mouse",
                39.99m,
                15
            );

        HttpResponseMessage response =
            await _client.GetAsync(
                $"/api/products/{createdProduct.Id}"
            );

        ProductResponse? returnedProduct =
            await response.Content
                .ReadFromJsonAsync<ProductResponse>();

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode
        );

        Assert.NotNull(returnedProduct);

        Assert.Equal(
            createdProduct.Id,
            returnedProduct.Id
        );

        Assert.Equal(
            "Test Mouse",
            returnedProduct.Name
        );
    }

    [Fact]
    public async Task UpdateProduct_UpdatesExistingProduct()
    {
        ProductResponse createdProduct =
            await CreateProductAsync(
                "Original Product",
                20.00m,
                5
            );

        var updateRequest = new ProductRequest
        {
            Name = "Updated Product",
            Price = 25.50m,
            Quantity = 8
        };

        HttpResponseMessage updateResponse =
            await _client.PutAsJsonAsync(
                $"/api/products/{createdProduct.Id}",
                updateRequest
            );

        HttpResponseMessage getResponse =
            await _client.GetAsync(
                $"/api/products/{createdProduct.Id}"
            );

        ProductResponse? updatedProduct =
            await getResponse.Content
                .ReadFromJsonAsync<ProductResponse>();

        Assert.Equal(
            HttpStatusCode.NoContent,
            updateResponse.StatusCode
        );

        Assert.NotNull(updatedProduct);
        Assert.Equal(
            "Updated Product",
            updatedProduct.Name
        );

        Assert.Equal(
            25.50m,
            updatedProduct.Price
        );

        Assert.Equal(
            8,
            updatedProduct.Quantity
        );
    }

    [Fact]
    public async Task DeleteProduct_RemovesProduct()
    {
        ProductResponse createdProduct =
            await CreateProductAsync(
                "Product To Delete",
                15.00m,
                2
            );

        HttpResponseMessage deleteResponse =
            await _client.DeleteAsync(
                $"/api/products/{createdProduct.Id}"
            );

        HttpResponseMessage getResponse =
            await _client.GetAsync(
                $"/api/products/{createdProduct.Id}"
            );

        Assert.Equal(
            HttpStatusCode.NoContent,
            deleteResponse.StatusCode
        );

        Assert.Equal(
            HttpStatusCode.NotFound,
            getResponse.StatusCode
        );
    }

    [Fact]
    public async Task GetUnknownProduct_ReturnsNotFound()
    {
        HttpResponseMessage response =
            await _client.GetAsync(
                "/api/products/999999"
            );

        Assert.Equal(
            HttpStatusCode.NotFound,
            response.StatusCode
        );
    }

    private async Task<ProductResponse>
        CreateProductAsync(
            string name,
            decimal price,
            int quantity)
    {
        var request = new ProductRequest
        {
            Name = name,
            Price = price,
            Quantity = quantity
        };

        HttpResponseMessage response =
            await _client.PostAsJsonAsync(
                "/api/products",
                request
            );

        response.EnsureSuccessStatusCode();

        ProductResponse? product =
            await response.Content
                .ReadFromJsonAsync<ProductResponse>();

        return product
            ?? throw new InvalidOperationException(
                "The API returned an empty response."
            );
    }

    private sealed class ProductRequest
    {
        public string Name { get; set; } =
            string.Empty;

        public decimal Price { get; set; }

        public int Quantity { get; set; }
    }

    private sealed class ProductResponse
    {
        public int Id { get; set; }

        public string Name { get; set; } =
            string.Empty;

        public decimal Price { get; set; }

        public int Quantity { get; set; }
    }
}