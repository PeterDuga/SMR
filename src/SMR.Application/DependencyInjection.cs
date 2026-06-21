using System.Reflection;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using SMR.Application.Common.Behaviours;
using SMR.Application.Interfaces.Services;
using SMR.Application.Services;

namespace SMR.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehaviour<,>));
        services.AddValidatorsFromAssembly(assembly);

        services.AddScoped<IReservationService, ReservationService>();
        services.AddScoped<IMechanicService, MechanicService>();
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IGarageService, GarageService>();
        services.AddScoped<IServiceTypeService, ServiceTypeService>();

        return services;
    }
}
