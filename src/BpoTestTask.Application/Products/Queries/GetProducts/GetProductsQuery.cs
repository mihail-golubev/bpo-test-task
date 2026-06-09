using AutoMapper;
using BpoTestTask.Application.Common.Interfaces;
using BpoTestTask.Application.Products.Models;
using BpoTestTask.Domain.Constants;
using MediatR;

namespace BpoTestTask.Application.Products.Queries.GetProducts;

public record GetProductsQuery : IRequest<IReadOnlyList<ProductDto>>;

public class GetProductsQueryHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUser, IMapper mapper)
    : IRequestHandler<GetProductsQuery, IReadOnlyList<ProductDto>>
{
    public async Task<IReadOnlyList<ProductDto>> Handle(
        GetProductsQuery request,
        CancellationToken cancellationToken)
    {
        var isAdminView = currentUser.Permissions.Contains(PermissionCodes.ProductsCreate);

        var products = isAdminView
            ? await unitOfWork.Products.GetAllAsync(cancellationToken)
            : await unitOfWork.Products.GetAvailableAsync(cancellationToken);

        return products.Select(mapper.Map<ProductDto>).ToList();
    }
}
