using System.Reflection;
using EShop.Api.Controllers;
using EShop.Application;
using EShop.Domain.Accounts;
using EShop.Domain.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace EShop.Domain.Tests;

public sealed class ArchitectureTests
{
    [Fact]
    public void DomainAssembly_ShouldNotReferenceInfrastructureFrameworks()
    {
        Assembly domainAssembly = typeof(UserAccount).Assembly;
        string[] refs = domainAssembly.GetReferencedAssemblies().Select(a => a.Name ?? string.Empty).ToArray();

        Assert.DoesNotContain(refs, n => n.StartsWith("Microsoft.EntityFrameworkCore", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(refs, n => n.StartsWith("Microsoft.AspNetCore", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(refs, n => n.StartsWith("Npgsql", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void ApplicationAssembly_ShouldNotReferenceInfrastructureOrApi()
    {
        Assembly appAssembly = typeof(DependencyInjection).Assembly;
        string[] refs = appAssembly.GetReferencedAssemblies().Select(a => a.Name ?? string.Empty).ToArray();

        Assert.DoesNotContain(refs, n => n.StartsWith("EShop.Infrastructure", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(refs, n => n.StartsWith("EShop.Api", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void ApiControllers_ShouldNotReferenceInfrastructureOrEntityFramework()
    {
        Assembly apiAssembly = typeof(AuthController).Assembly;
        Type[] controllers = apiAssembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract &&
                        (typeof(ControllerBase).IsAssignableFrom(t) ||
                         (t.Namespace is not null && t.Namespace.StartsWith("EShop.Api.Controllers", StringComparison.Ordinal))))
            .ToArray();

        Assert.NotEmpty(controllers);

        foreach (Type controller in controllers)
        {
            HashSet<Type> referencedTypes = CollectReferencedTypes(controller);

            foreach (Type referencedType in referencedTypes)
            {
                AssertNotInfrastructureOrEfCore(controller, referencedType);
            }
        }
    }

    [Fact]
    public void DomainAggregateRoots_ShouldNotExposePublicSetters()
    {
        Type[] aggregates = typeof(AggregateRoot).Assembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && typeof(AggregateRoot).IsAssignableFrom(t))
            .ToArray();

        Assert.NotEmpty(aggregates);

        foreach (Type aggregate in aggregates)
        {
            PropertyInfo[] publicSetters = aggregate.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.SetMethod is not null && p.SetMethod.IsPublic)
                .ToArray();

            Assert.Empty(publicSetters);
        }
    }

    [Fact]
    public void ApplicationFeatureServices_ShouldAllBeRegisteredInAddApplication()
    {
        Type[] featureServices = typeof(DependencyInjection).Assembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && t.IsPublic &&
                        t.Namespace is not null && t.Namespace.StartsWith("EShop.Application.Features.", StringComparison.Ordinal) &&
                        (t.Name.EndsWith("Service", StringComparison.Ordinal) || t.Name.EndsWith("Coordinator", StringComparison.Ordinal)))
            .ToArray();

        ServiceDescriptorCollector collector = [];
        collector.AddApplication();
        HashSet<Type> registered = collector.Select(d => d.ServiceType).ToHashSet();

        foreach (Type serviceType in featureServices)
        {
            Assert.Contains(serviceType, registered);
        }
    }

    private static HashSet<Type> CollectReferencedTypes(Type controller)
    {
        BindingFlags memberFlags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
        HashSet<Type> collected = [];

        foreach (FieldInfo field in controller.GetFields(memberFlags))
        {
            AddTypeGraph(field.FieldType, collected);
        }

        foreach (PropertyInfo property in controller.GetProperties(memberFlags))
        {
            AddTypeGraph(property.PropertyType, collected);
        }

        foreach (ConstructorInfo ctor in controller.GetConstructors(memberFlags))
        {
            foreach (ParameterInfo parameter in ctor.GetParameters())
            {
                AddTypeGraph(parameter.ParameterType, collected);
            }
        }

        foreach (MethodInfo method in controller.GetMethods(memberFlags))
        {
            AddTypeGraph(method.ReturnType, collected);

            foreach (ParameterInfo parameter in method.GetParameters())
            {
                AddTypeGraph(parameter.ParameterType, collected);
            }

            MethodBody? body = method.GetMethodBody();
            if (body is not null)
            {
                foreach (LocalVariableInfo local in body.LocalVariables)
                {
                    AddTypeGraph(local.LocalType, collected);
                }
            }
        }

        foreach (Type nestedType in controller.GetNestedTypes(BindingFlags.Public | BindingFlags.NonPublic))
        {
            foreach (FieldInfo field in nestedType.GetFields(memberFlags))
            {
                AddTypeGraph(field.FieldType, collected);
            }
        }

        return collected;
    }

    private static void AddTypeGraph(Type? type, HashSet<Type> collected)
    {
        if (type is null || !collected.Add(type))
        {
            return;
        }

        if (type.IsGenericType)
        {
            AddTypeGraph(type.GetGenericTypeDefinition(), collected);

            foreach (Type genericArgument in type.GetGenericArguments())
            {
                AddTypeGraph(genericArgument, collected);
            }
        }

        if (type.HasElementType)
        {
            AddTypeGraph(type.GetElementType(), collected);
        }
    }

    private static void AssertNotInfrastructureOrEfCore(Type controller, Type referencedType)
    {
        string fullName = referencedType.FullName ?? referencedType.Name;
        bool isInfrastructure = fullName.StartsWith("EShop.Infrastructure", StringComparison.OrdinalIgnoreCase);
        bool isEntityFramework = fullName.StartsWith("Microsoft.EntityFrameworkCore", StringComparison.OrdinalIgnoreCase)
            || string.Equals(referencedType.Name, "DbContext", StringComparison.Ordinal);

        Assert.False(
            isInfrastructure || isEntityFramework,
            $"Controller {controller.Name} 不得直接相依基礎設施或 EF Core 型別：{fullName}");
    }

    private sealed class ServiceDescriptorCollector : List<ServiceDescriptor>, IServiceCollection { }
}
