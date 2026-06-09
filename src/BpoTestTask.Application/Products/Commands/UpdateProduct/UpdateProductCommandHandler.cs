using AutoMapper;
using BpoTestTask.Application.Common.Exceptions;
using BpoTestTask.Application.Common.Interfaces;
using BpoTestTask.Application.Products.Models;
using MediatR;

namespace BpoTestTask.Application.Products.Commands.UpdateProduct;

public record UpdateProductCommand(
    Guid Id,
    string Name,
    string? Description,
    decimal Price,
    bool IsAvailable) : IRequest<ProductDto>;

public class UpdateProductCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateProductCommand, ProductDto>
{
    public async Task<ProductDto> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await unitOfWork.Products.GetByIdAsync(request.Id, cancellationToken);

        if (product is null)
            throw new NotFoundException("Product not found.");

        product.Name = request.Name.Trim();
        product.Description = string.IsNullOrWhiteSpace(request.Description)
            ? null
            : request.Description.Trim();
        product.Price = request.Price;
        product.IsAvailable = request.IsAvailable;

        unitOfWork.Products.Update(product);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return mapper.Map<ProductDto>(product);
    }
}
