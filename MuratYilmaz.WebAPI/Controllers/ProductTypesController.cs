using MediatR;
using Microsoft.AspNetCore.Mvc;
using MuratYilmaz.Application.Features.ProductTypes.CreateProductType;
using MuratYilmaz.Application.Features.ProductTypes.DeleteProductType;
using MuratYilmaz.Application.Features.ProductTypes.GetAllProductTypes;
using MuratYilmaz.Application.Features.ProductTypes.UpdateProductType;
using MuratYilmaz.WebAPI.Abstractions;

namespace MuratYilmaz.WebAPI.Controllers;

public sealed class ProductTypesController : ApiController
{
    public ProductTypesController(IMediator mediator) : base(mediator)
    {
    }

    [HttpPost]
    public async Task<IActionResult> GetAll(GetAllProductTypesQuery request, CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(request, cancellationToken);
        return StatusCode(response.StatusCode, response);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateProductTypeCommand request, CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(request, cancellationToken);
        return StatusCode(response.StatusCode, response);
    }

    [HttpPost]
    public async Task<IActionResult> Update(UpdateProductTypeCommand request, CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(request, cancellationToken);
        return StatusCode(response.StatusCode, response);
    }

    [HttpPost]
    public async Task<IActionResult> DeleteById(DeleteProductTypeCommand request, CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(request, cancellationToken);
        return StatusCode(response.StatusCode, response);
    }
}