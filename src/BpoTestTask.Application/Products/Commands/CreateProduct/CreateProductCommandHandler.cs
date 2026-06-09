using AutoMapper;
using BpoTestTask.Application.Common.Interfaces;
using BpoTestTask.Application.Products.Models;
using BpoTestTask.Domain.Entities;
using MediatR;

namespace BpoTestTask.Application.Products.Commands.CreateProduct;

public record CreateProductCommand(
    string Name,
    string? Description,
    decimal Price,
    bool IsAvailable) : IRequest<ProductDto>;

public class CreateProductCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateProductCommand, ProductDto>
{
    public async Task<ProductDto> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            Description = string.IsNullOrWhiteSpace(request.Description)
                ? null
                : request.Description.Trim(),
            Price = request.Price,
            IsAvailable = request.IsAvailable
        };

        unitOfWork.Products.Add(product);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return mapper.Map<ProductDto>(product);
    }
}
