using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;
using UTM_Market.Core.UseCases.Sales;

namespace UTM_Market.Application.Sales;

public sealed class FetchAllSalesUseCaseImpl(ISaleRepository repository) : IFetchAllSalesUseCase
{
    public IAsyncEnumerable<Sale> ExecuteAsync(CancellationToken ct = default) 
        => repository.GetAllAsync(ct);
}

public sealed class FetchSaleByIdUseCaseImpl(ISaleRepository repository) : IFetchSaleByIdUseCase
{
    public Task<Sale?> ExecuteAsync(int saleId, CancellationToken ct = default) 
        => repository.GetByIdAsync(saleId, ct);
}

public sealed class FetchSalesByFilterUseCaseImpl(ISaleRepository repository) : IFetchSalesByFilterUseCase
{
    public IAsyncEnumerable<Sale> ExecuteAsync(SaleFilter filter, CancellationToken ct = default) 
        => repository.FindAsync(filter, ct);
}

public sealed class CreateSaleUseCaseImpl(ISaleRepository repository) : ICreateSaleUseCase
{
    public async Task<Sale> ExecuteAsync(Sale sale, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(sale);
        if (sale.Details.Count == 0) throw new InvalidOperationException("Cannot create a sale without details.");
        
        return await repository.AddAsync(sale, ct);
    }
}

public sealed class UpdateSaleStatusUseCaseImpl(ISaleRepository repository) : IUpdateSaleStatusUseCase
{
    public async Task<bool> ExecuteAsync(int saleId, SaleStatus newStatus, CancellationToken ct = default)
    {
        var sale = await repository.GetByIdAsync(saleId, ct);
        if (sale == null) return false;

        sale.Status = newStatus;
        return await repository.UpdateAsync(sale, ct);
    }
}
