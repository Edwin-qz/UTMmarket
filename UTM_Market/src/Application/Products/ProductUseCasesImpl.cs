using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;
using UTM_Market.Core.UseCases.Products;

namespace UTM_Market.Application.Products;

public sealed class GetAllProductsUseCaseImpl(IProductRepository repository) : IGetAllProductsUseCase
{
    public IAsyncEnumerable<Product> ExecuteAsync(CancellationToken ct = default) 
        => repository.GetAllAsync(ct);
}

public sealed class GetProductByIdUseCaseImpl(IProductRepository repository) : IGetProductByIdUseCase
{
    public Task<Product?> ExecuteAsync(int productId, CancellationToken ct = default) 
        => repository.GetByIdAsync(productId, ct);
}

public sealed class SearchProductsUseCaseImpl(IProductRepository repository) : ISearchProductsUseCase
{
    public IAsyncEnumerable<Product> ExecuteAsync(ProductFilter filter, CancellationToken ct = default) 
        => repository.FindAsync(filter, ct);
}

public sealed class CreateProductUseCaseImpl(IProductRepository repository) : ICreateProductUseCase
{
    public Task<int> ExecuteAsync(Product product, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(product);
        if (string.IsNullOrWhiteSpace(product.Name)) throw new ArgumentException("Product name is required.");
        return repository.AddAsync(product, ct);
    }
}

public sealed class UpdateProductUseCaseImpl(IProductRepository repository) : IUpdateProductUseCase
{
    public Task<bool> ExecuteAsync(Product product, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(product);
        return repository.UpdateAsync(product, ct);
    }
}

public sealed class UpdateProductStockUseCaseImpl(IProductRepository repository) : IUpdateProductStockUseCase
{
    public Task<bool> ExecuteAsync(int productId, int newStock, CancellationToken ct = default)
    {
        if (newStock < 0) throw new ArgumentException("Stock cannot be negative.");
        return repository.UpdateStockAsync(productId, newStock, ct);
    }
}
