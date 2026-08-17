using System.Collections.Concurrent;
using ProductApi.Models;

namespace ProductApi.Services;

public class ProductService : IProductService
{
    private readonly ConcurrentDictionary<int, Product> _products =
        new();

    private int _nextId;

    public ProductService()
    {
        Create(new Product
        {
            Name = "Laptop",
            Price = 1200.00m,
            Quantity = 10
        });

        Create(new Product
        {
            Name = "Keyboard",
            Price = 75.00m,
            Quantity = 25
        });
    }

    public IEnumerable<Product> GetAll()
    {
        return _products.Values
            .OrderBy(product => product.Id);
    }

    public Product? GetById(int id)
    {
        _products.TryGetValue(id, out Product? product);

        return product;
    }

    public Product Create(Product product)
    {
        int id = Interlocked.Increment(ref _nextId);

        var newProduct = new Product
        {
            Id = id,
            Name = product.Name,
            Price = product.Price,
            Quantity = product.Quantity
        };

        _products[id] = newProduct;

        return newProduct;
    }

    public bool Update(int id, Product product)
    {
        if (!_products.ContainsKey(id))
        {
            return false;
        }

        var updatedProduct = new Product
        {
            Id = id,
            Name = product.Name,
            Price = product.Price,
            Quantity = product.Quantity
        };

        _products[id] = updatedProduct;

        return true;
    }

    public bool Delete(int id)
    {
        return _products.TryRemove(id, out _);
    }
}