using Microsoft.Extensions.DependencyInjection;
using UTM_Market.Application.Customers;
using UTM_Market.Application.Products;
using UTM_Market.Application.Sales;
using UTM_Market.Core.UseCases.Customers;
using UTM_Market.Core.UseCases.Products;
using UTM_Market.Core.UseCases.Sales;

namespace UTM_Market.Application.DependencyInjection;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Products
        services.AddScoped<IGetAllProductsUseCase, GetAllProductsUseCaseImpl>();
        services.AddScoped<IGetProductByIdUseCase, GetProductByIdUseCaseImpl>();
        services.AddScoped<ISearchProductsUseCase, SearchProductsUseCaseImpl>();
        services.AddScoped<ICreateProductUseCase, CreateProductUseCaseImpl>();
        services.AddScoped<IUpdateProductUseCase, UpdateProductUseCaseImpl>();
        services.AddScoped<IUpdateProductStockUseCase, UpdateProductStockUseCaseImpl>();

        // Sales
        services.AddScoped<IFetchAllSalesUseCase, FetchAllSalesUseCaseImpl>();
        services.AddScoped<IFetchSaleByIdUseCase, FetchSaleByIdUseCaseImpl>();
        services.AddScoped<IFetchSalesByFilterUseCase, FetchSalesByFilterUseCaseImpl>();
        services.AddScoped<ICreateSaleUseCase, CreateSaleUseCaseImpl>();
        services.AddScoped<IUpdateSaleStatusUseCase, UpdateSaleStatusUseCaseImpl>();

        // Customers
        services.AddScoped<IFetchAllCustomersUseCase, FetchAllCustomersUseCaseImpl>();
        services.AddScoped<IFetchCustomerByIdUseCase, FetchCustomerByIdUseCaseImpl>();
        services.AddScoped<IFetchCustomerByEmailUseCase, FetchCustomerByEmailUseCaseImpl>();
        services.AddScoped<ISearchCustomersUseCase, SearchCustomersUseCaseImpl>();
        services.AddScoped<ICreateCustomerUseCase, CreateCustomerUseCaseImpl>();
        services.AddScoped<IUpdateCustomerUseCase, UpdateCustomerUseCaseImpl>();
        services.AddScoped<IUpdateCustomerStatusUseCase, UpdateCustomerStatusUseCaseImpl>();

        return services;
    }
}
