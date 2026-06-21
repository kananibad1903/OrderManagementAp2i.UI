using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderManagementApi.BLL.Dtos;
using OrderManagementApi.BLL.Services;

namespace OrderManagementApi.UI.Controllers;

[ApiController]
[Route("api/products")]
[Authorize] 
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public async Task<ActionResult<List<ProductResponse>>> GetAll()
        => Ok(await _productService.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<ActionResult<ProductResponse>> GetById(int id)
        => Ok(await _productService.GetByIdAsync(id));
}
