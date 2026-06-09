using AutoMapper;
using BpoTestTask.Application.Common.Exceptions;
using BpoTestTask.Application.Common.Interfaces;
using BpoTestTask.Application.Products.Models;
using BpoTestTask.Domain.Constants;
using MediatR;

namespace BpoTestTask.Application.Products.Queries.GetProductById;

public record GetProductByIdQuery(Guid Id) : IRequest<ProductDto>;

public class GetProductByIdQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser, IMapper mapper)
    : IRequestHandler<GetProductByIdQuery, ProductDto>
{
    public async Task<ProductDto> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var product = await unitOfWork.Products.GetByIdAsync(request.Id, cancellationToken);

        if (product is null)
            throw new NotFoundException("Product not found.");

        var isAdminView = currentUser.Permissions.Contains(PermissionCodes.ProductsCreate);

        if (!isAdminView && (!product.IsAvailable))
            throw new NotFoundException("Product not found.");

        return mapper.Map<ProductDto>(product);
    }
}
