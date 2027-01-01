using System.ComponentModel;
using System.Reflection;
using Almostengr.Common.DomainServices;
using Almostengr.Common.DomainServices.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Almostengr.Common.Shared;

public static class CommonExtensions
{
    public static void AddCommonServices(this IServiceCollection services)
    {
        services.AddTransient(typeof(ILogger<>), typeof(Logger<>));
        services.AddTransient(typeof(IQueryService<,>), typeof(QueryService<,>));
    }

    public static void AddCommonLookupServices(this IServiceCollection services)
    {
        services.AddTransient(typeof(IAddLookupService<,>), typeof(AddLookupService<,>));
        services.AddTransient(typeof(ILookupMapper<,>), typeof(LookupMapper<>));
        services.AddTransient(typeof(IQueryLookupService<,>), typeof(QueryLookupService<,>));
        services.AddTransient(typeof(IUpdateLookupService<,>), typeof(UpdateLookupService<,>));
        services.AddTransient(typeof(IDeleteLookupService<,>), typeof(DeleteLookupService<,>));
    }

    public static string ToDescription(this Enum enumValue)
    {
        FieldInfo field = enumValue.GetType().GetField(enumValue.ToString());
        if (field == null)
        {
            return enumValue.ToString();
        }
        var attribute = Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute)) as DescriptionAttribute;

        return attribute?.Description ?? enumValue.ToString();
    }
}
