using MediatR;
using Microsoft.AspNetCore.Mvc;
using ProductApi.Application.Products;
using ProductApi.Contracts.Products.Requests;
using ProductApi.Contracts.Products.Responses;

namespace ProductApi.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(IMediator mediator) : ControllerBase
{
    // GET api/products?onlyActive=true
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductResponse>>> GetAll(
        [FromQuery] bool onlyActive = false,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 100,
        [FromQuery] string? sortBy = null,
        [FromQuery] string sortDir = "desc")
    {
        var items = await mediator.Send(new ListProductsQuery(onlyActive, page, pageSize, sortBy, sortDir));
        return Ok(items);
    }

    // GET api/products/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductResponse>> GetById([FromRoute]int id)
    {
        var p = await mediator.Send(new GetProductByIdQuery(id));
        if (p == null) return NotFound();
        return Ok(p);
    }

    // POST api/products
    [HttpPost]
    public async Task<ActionResult<ProductResponse>> Create([FromBody] CreateProductRequest dto)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);
        var result = await mediator.Send(new CreateProductCommand(dto));
        return CreatedAtAction(nameof(GetById), new { id = result.Result!.Id }, result.Result);
    }

    // PUT api/products/{id}
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductRequest dto)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);
        var result = await mediator.Send(new UpdateProductCommand(id, dto));
        if (!result.Found) return NotFound();
        return NoContent();
    }

    // POST api/products/{id}/deactivate
    [HttpPost("{id:int}/deactivate")]
    public async Task<IActionResult> Deactivate(int id)
    {
        var found = await mediator.Send(new DeactivateProductCommand(id));
        if (!found) return NotFound();
        return NoContent();
    }
}
