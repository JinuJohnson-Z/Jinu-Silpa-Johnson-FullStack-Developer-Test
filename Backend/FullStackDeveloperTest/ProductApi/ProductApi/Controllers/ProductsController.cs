using Microsoft.AspNetCore.Mvc;
using ProductApi.Models;
using ProductApi.Services;

namespace ProductApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(
        IProductService productService)
    {
        _productService = productService;
    }

    // GET api/products
    [HttpGet]
    [ProducesResponseType(
        StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<Product>> GetAll()
    {
        IEnumerable<Product> products =
            _productService.GetAll();

        return Ok(products);
    }

    // GET api/products/1
    [HttpGet("{id:int}")]
    [ProducesResponseType(
        typeof(Product),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        StatusCodes.Status404NotFound)]
    public ActionResult<Product> GetById(int id)
    {
        Product? product =
            _productService.GetById(id);

        if (product is null)
        {
            return NotFound(new
            {
                Message = $"Product with ID {id} was not found."
            });
        }

        return Ok(product);
    }

    // POST api/products
    [HttpPost]
    [ProducesResponseType(
        typeof(Product),
        StatusCodes.Status201Created)]
    [ProducesResponseType(
        StatusCodes.Status400BadRequest)]
    public ActionResult<Product> Create(
        [FromBody] Product product)
    {
        Product createdProduct =
            _productService.Create(product);

        return CreatedAtAction(
            nameof(GetById),
            new { id = createdProduct.Id },
            createdProduct);
    }

    // PUT api/products/1
    [HttpPut("{id:int}")]
    [ProducesResponseType(
        StatusCodes.Status204NoContent)]
    [ProducesResponseType(
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        StatusCodes.Status404NotFound)]
    public IActionResult Update(
        int id,
        [FromBody] Product product)
    {
        bool updated =
            _productService.Update(id, product);

        if (!updated)
        {
            return NotFound(new
            {
                Message = $"Product with ID {id} was not found."
            });
        }

        return NoContent();
    }

    // DELETE api/products/1
    [HttpDelete("{id:int}")]
    [ProducesResponseType(
        StatusCodes.Status204NoContent)]
    [ProducesResponseType(
        StatusCodes.Status404NotFound)]
    public IActionResult Delete(int id)
    {
        bool deleted =
            _productService.Delete(id);

        if (!deleted)
        {
            return NotFound(new
            {
                Message = $"Product with ID {id} was not found."
            });
        }

        return NoContent();
    }
}