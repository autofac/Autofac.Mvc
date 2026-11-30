// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using System.Reflection;
using System.Web.Mvc.Filters;
using Autofac.Builder;
using Autofac.Features.Metadata;
using Autofac.Integration.Mvc.Test.Stubs;

namespace Autofac.Integration.Mvc.Test;

public class RegistrationExtensionsTests
{
    [Fact]
    public void AsActionFilterFor_ActionScopedFilter()
    {
        AssertFilterRegistration<TestActionFilter, IActionFilter>(
            FilterScope.Action,
            TestController.GetAction1MethodInfo<TestController>(),
            r => r.AsActionFilterFor<TestController>(c => c.Action1(default!), 20),
            AutofacFilterProvider.ActionFilterMetadataKey);
    }

    [Fact]
    public void AsActionFilterFor_NullRegistrationActionScoped()
    {
        var exception = Assert.Throws<ArgumentNullException>(() =>
            Autofac.Integration.Mvc.RegistrationExtensions.AsActionFilterFor<TestController>(
                null!,
                c => c.Action1(default!)));

        Assert.Equal("registration", exception.ParamName);
    }

    [Fact]
    public void AsActionFilterFor_ControllerScopedFilter()
    {
        AssertFilterRegistration<TestActionFilter, IActionFilter>(
            FilterScope.Controller,
            null,
            r => r.AsActionFilterFor<TestController>(20),
            AutofacFilterProvider.ActionFilterMetadataKey);
    }

    [Fact]
    public void AsActionFilterFor_NullRegistrationControllerScoped()
    {
        var exception = Assert.Throws<ArgumentNullException>(
            () => Autofac.Integration.Mvc.RegistrationExtensions.AsActionFilterFor<TestController>(null!));

        Assert.Equal("registration", exception.ParamName);
    }

    [Fact]
    public void AsActionFilterFor_NullActionSelector()
    {
        var builder = new ContainerBuilder();
        var exception = Assert.Throws<ArgumentNullException>(
            () => builder.Register(c => new TestActionFilter()).AsActionFilterFor<TestController>(null!));
        Assert.Equal("actionSelector", exception.ParamName);
    }

    [Fact]
    public void AsActionFilterFor_ServiceTypeNotActionFilter()
    {
        var builder = new ContainerBuilder();

        var exception = Assert.Throws<ArgumentException>(
            () => builder.RegisterInstance(new object()).AsActionFilterFor<TestController>());

        Assert.Equal("registration", exception.ParamName);
    }

    [Fact]
    public void AsAuthenticationFilterFor_ActionScopedFilter()
    {
        AssertFilterRegistration<TestAuthenticationFilter, IAuthenticationFilter>(
            FilterScope.Action,
            TestController.GetAction1MethodInfo<TestController>(),
            r => r.AsAuthenticationFilterFor<TestController>(c => c.Action1(default!), 20),
            AutofacFilterProvider.AuthenticationFilterMetadataKey);
    }

    [Fact]
    public void AsAuthenticationFilterFor_NullRegistrationActionScoped()
    {
        var exception = Assert.Throws<ArgumentNullException>(() =>
            Autofac.Integration.Mvc.RegistrationExtensions.AsAuthenticationFilterFor<TestController>(
                null!,
                c => c.Action1(default!)));

        Assert.Equal("registration", exception.ParamName);
    }

    [Fact]
    public void AsAuthenticationFilterFor_ControllerScopedFilter()
    {
        AssertFilterRegistration<TestAuthenticationFilter, IAuthenticationFilter>(
            FilterScope.Controller,
            null,
            r => r.AsAuthenticationFilterFor<TestController>(20),
            AutofacFilterProvider.AuthenticationFilterMetadataKey);
    }

    [Fact]
    public void AsAuthenticationFilterFor_NullRegistrationControllerScoped()
    {
        var exception = Assert.Throws<ArgumentNullException>(
            () => Autofac.Integration.Mvc.RegistrationExtensions.AsAuthenticationFilterFor<TestController>(null!));

        Assert.Equal("registration", exception.ParamName);
    }

    [Fact]
    public void AsAuthenticationFilterFor_NullActionSelector()
    {
        var builder = new ContainerBuilder();
        var exception = Assert.Throws<ArgumentNullException>(
            () => builder.Register(c => new TestAuthenticationFilter()).AsAuthenticationFilterFor<TestController>(null!));
        Assert.Equal("actionSelector", exception.ParamName);
    }

    [Fact]
    public void AsAuthenticationFilterFor_ServiceTypeNotAuthenticationFilter()
    {
        var builder = new ContainerBuilder();

        var exception = Assert.Throws<ArgumentException>(
            () => builder.RegisterInstance(new object()).AsAuthenticationFilterFor<TestController>());

        Assert.Equal("registration", exception.ParamName);
    }

    [Fact]
    public void AsAuthorizationFilterFor_ActionScopedFilter()
    {
        AssertFilterRegistration<TestAuthorizationFilter, IAuthorizationFilter>(
            FilterScope.Action,
            TestController.GetAction1MethodInfo<TestController>(),
            r => r.AsAuthorizationFilterFor<TestController>(c => c.Action1(default!), 20),
            AutofacFilterProvider.AuthorizationFilterMetadataKey);
    }

    [Fact]
    public void AsAuthorizationFilterFor_NullRegistrationActionScoped()
    {
        var exception = Assert.Throws<ArgumentNullException>(() =>
            Autofac.Integration.Mvc.RegistrationExtensions.AsAuthorizationFilterFor<TestController>(
                null!,
                c => c.Action1(default!)));

        Assert.Equal("registration", exception.ParamName);
    }

    [Fact]
    public void AsAuthorizationFilterFor_ControllerScopedFilter()
    {
        AssertFilterRegistration<TestAuthorizationFilter, IAuthorizationFilter>(
            FilterScope.Controller,
            null,
            r => r.AsAuthorizationFilterFor<TestController>(20),
            AutofacFilterProvider.AuthorizationFilterMetadataKey);
    }

    [Fact]
    public void AsAuthorizationFilterFor_NullRegistrationControllerScoped()
    {
        var exception = Assert.Throws<ArgumentNullException>(
            () => Autofac.Integration.Mvc.RegistrationExtensions.AsAuthorizationFilterFor<TestController>(null!));

        Assert.Equal("registration", exception.ParamName);
    }

    [Fact]
    public void AsAuthorizationFilterFor_NullActionSelector()
    {
        var builder = new ContainerBuilder();
        var exception = Assert.Throws<ArgumentNullException>(
            () => builder.Register(c => new TestAuthorizationFilter()).AsAuthorizationFilterFor<TestController>(null!));
        Assert.Equal("actionSelector", exception.ParamName);
    }

    [Fact]
    public void AsAuthorizationFilterFor_ServiceTypeNotAuthorizationFilter()
    {
        var builder = new ContainerBuilder();

        var exception = Assert.Throws<ArgumentException>(
            () => builder.RegisterInstance(new object()).AsAuthorizationFilterFor<TestController>());

        Assert.Equal("registration", exception.ParamName);
    }

    [Fact]
    public void AsExceptionFilterFor_ActionScopedFilter()
    {
        AssertFilterRegistration<TestExceptionFilter, IExceptionFilter>(
            FilterScope.Action,
            TestController.GetAction1MethodInfo<TestController>(),
            r => r.AsExceptionFilterFor<TestController>(c => c.Action1(default!), 20),
            AutofacFilterProvider.ExceptionFilterMetadataKey);
    }

    [Fact]
    public void AsExceptionFilterFor_NullRegistrationActionScoped()
    {
        var exception = Assert.Throws<ArgumentNullException>(() =>
            Autofac.Integration.Mvc.RegistrationExtensions.AsExceptionFilterFor<TestController>(
                null!,
                c => c.Action1(default!)));

        Assert.Equal("registration", exception.ParamName);
    }

    [Fact]
    public void AsExceptionFilterFor_ControllerScopedFilter()
    {
        AssertFilterRegistration<TestExceptionFilter, IExceptionFilter>(
            FilterScope.Controller,
            null,
            r => r.AsExceptionFilterFor<TestController>(20),
            AutofacFilterProvider.ExceptionFilterMetadataKey);
    }

    [Fact]
    public void AsExceptionFilterFor_NullRegistrationControllerScoped()
    {
        var exception = Assert.Throws<ArgumentNullException>(
            () => Autofac.Integration.Mvc.RegistrationExtensions.AsExceptionFilterFor<TestController>(null!));

        Assert.Equal("registration", exception.ParamName);
    }

    [Fact]
    public void AsExceptionFilterFor_NullActionSelector()
    {
        var builder = new ContainerBuilder();
        var exception = Assert.Throws<ArgumentNullException>(
            () => builder.Register(c => new TestExceptionFilter()).AsExceptionFilterFor<TestController>(null!));
        Assert.Equal("actionSelector", exception.ParamName);
    }

    [Fact]
    public void AsExceptionFilterFor_ServiceTypeNotExceptionFilter()
    {
        var builder = new ContainerBuilder();

        var exception = Assert.Throws<ArgumentException>(
            () => builder.RegisterInstance(new object()).AsExceptionFilterFor<TestController>());

        Assert.Equal("registration", exception.ParamName);
    }

    [Fact]
    public void AsModelBinderForTypes_EmptyTypeList()
    {
        var types = new Type[0];
        var builder = new ContainerBuilder();
        var registration = builder.RegisterType<TestModelBinder>();
        Assert.Throws<ArgumentException>(() => registration.AsModelBinderForTypes(types));
    }

    [Fact]
    public void AsModelBinderForTypes_NullRegistration()
    {
        var registration = (IRegistrationBuilder<RegistrationExtensionsTests, ConcreteReflectionActivatorData, SingleRegistrationStyle>)null!;
        Assert.Throws<ArgumentNullException>(() => registration.AsModelBinderForTypes(typeof(TestModel1)));
    }

    [Fact]
    public void AsModelBinderForTypes_NullTypeList()
    {
        var types = (Type[])null!;
        var builder = new ContainerBuilder();
        var registration = builder.RegisterType<TestModelBinder>();
        Assert.Throws<ArgumentNullException>(() => registration.AsModelBinderForTypes(types));
    }

    [Fact]
    public void AsModelBinderForTypes_AllTypesNull()
    {
        var builder = new ContainerBuilder();
        var registration = builder.RegisterType<TestModelBinder>();
        Assert.Throws<ArgumentException>(() => registration.AsModelBinderForTypes(null!, null!, null!));
    }

    [Fact]
    public void AsResultFilterFor_ActionScopedFilter()
    {
        AssertFilterRegistration<TestResultFilter, IResultFilter>(
            FilterScope.Action,
            TestController.GetAction1MethodInfo<TestController>(),
            r => r.AsResultFilterFor<TestController>(c => c.Action1(default!), 20),
            AutofacFilterProvider.ResultFilterMetadataKey);
    }

    [Fact]
    public void AsResultFilterFor_NullRegistrationActionScoped()
    {
        var exception = Assert.Throws<ArgumentNullException>(() =>
            Autofac.Integration.Mvc.RegistrationExtensions.AsResultFilterFor<TestController>(
                null!,
                c => c.Action1(default!)));

        Assert.Equal("registration", exception.ParamName);
    }

    [Fact]
    public void AsResultFilterFor_ControllerScopedFilter()
    {
        AssertFilterRegistration<TestResultFilter, IResultFilter>(
            FilterScope.Controller,
            null,
            r => r.AsResultFilterFor<TestController>(20),
            AutofacFilterProvider.ResultFilterMetadataKey);
    }

    [Fact]
    public void AsResultFilterFor_NullRegistrationControllerScoped()
    {
        var exception = Assert.Throws<ArgumentNullException>(
            () => Autofac.Integration.Mvc.RegistrationExtensions.AsResultFilterFor<TestController>(null!));

        Assert.Equal("registration", exception.ParamName);
    }

    [Fact]
    public void AsResultFilterFor_NullActionSelector()
    {
        var builder = new ContainerBuilder();
        var exception = Assert.Throws<ArgumentNullException>(
            () => builder.Register(c => new TestResultFilter()).AsResultFilterFor<TestController>(null!));
        Assert.Equal("actionSelector", exception.ParamName);
    }

    [Fact]
    public void AsResultFilterFor_ServiceTypeNotResultFilter()
    {
        var builder = new ContainerBuilder();

        var exception = Assert.Throws<ArgumentException>(
            () => builder.RegisterInstance(new object()).AsResultFilterFor<TestController>());

        Assert.Equal("registration", exception.ParamName);
    }

    [Fact]
    public void CacheInSession_NullRegistration()
    {
        var exception = Assert.Throws<ArgumentNullException>(
            () => Autofac.Integration.Mvc.RegistrationExtensions.CacheInSession<object, SimpleActivatorData, SingleRegistrationStyle>(null!));
        Assert.Equal("registration", exception.ParamName);
    }

    // Action filter override
    [Fact]
    public void OverrideActionFilterFor_NullActionSelector()
    {
        var builder = new ContainerBuilder();
        var exception = Assert.Throws<ArgumentNullException>(
            () => builder.OverrideActionFilterFor<TestController>(null!));
        Assert.Equal("actionSelector", exception.ParamName);
    }

    // Authentication filter override
    [Fact]
    public void OverrideAuthenticationFilterFor_NullActionSelector()
    {
        var builder = new ContainerBuilder();
        var exception = Assert.Throws<ArgumentNullException>(
            () => builder.OverrideAuthenticationFilterFor<TestController>(null!));
        Assert.Equal("actionSelector", exception.ParamName);
    }

    // Authorization filter override
    [Fact]
    public void OverrideAuthorizationFilterFor_NullActionSelector()
    {
        var builder = new ContainerBuilder();
        var exception = Assert.Throws<ArgumentNullException>(
            () => builder.OverrideAuthorizationFilterFor<TestController>(null!));
        Assert.Equal("actionSelector", exception.ParamName);
    }

    // Exception filter override
    [Fact]
    public void OverrideExceptionFilterFor_NullActionSelector()
    {
        var builder = new ContainerBuilder();
        var exception = Assert.Throws<ArgumentNullException>(
            () => builder.OverrideExceptionFilterFor<TestController>(null!));
        Assert.Equal("actionSelector", exception.ParamName);
    }

    [Fact]
    public void RegisterFilterProvider_NullBuilder()
    {
        var exception = Assert.Throws<ArgumentNullException>(
            () => Autofac.Integration.Mvc.RegistrationExtensions.RegisterFilterProvider(null!));
        Assert.Equal("builder", exception.ParamName);
    }

    [Fact]
    public void RegisterModelBinderProvider_NullBuilder()
    {
        var exception = Assert.Throws<ArgumentNullException>(
            () => Autofac.Integration.Mvc.RegistrationExtensions.RegisterModelBinderProvider(null!));
        Assert.Equal("builder", exception.ParamName);
    }

    [Fact]
    public void RegisterModelBinders_NullAssemblies()
    {
        var exception = Assert.Throws<ArgumentNullException>(
            () => new ContainerBuilder().RegisterModelBinders(null!));
        Assert.Equal("modelBinderAssemblies", exception.ParamName);
    }

    [Fact]
    public void RegisterModelBinders_NullBuilder()
    {
        var exception = Assert.Throws<ArgumentNullException>(
            () => Autofac.Integration.Mvc.RegistrationExtensions.RegisterModelBinders(null!, Assembly.GetExecutingAssembly()));
        Assert.Equal("builder", exception.ParamName);
    }

    private static void AssertFilterRegistration<TFilter, TService>(
        FilterScope filterScope,
        MethodInfo? methodInfo,
        Action<IRegistrationBuilder<TFilter, SimpleActivatorData, SingleRegistrationStyle>> configure,
        string metadataKey)
            where TFilter : notnull, new()
    {
        var builder = new ContainerBuilder();
        configure(builder.Register(c => new TFilter()));
        var container = builder.Build();

        var service = container.Resolve<Meta<TService>>();

        var metadataCollection = (FilterMetadataCollection)service.Metadata[metadataKey]!;
        var metadata = Assert.Single(metadataCollection.Filters);

        Assert.Equal(typeof(TestController), metadata.ControllerType);
        Assert.Equal(filterScope, metadata.FilterScope);
        Assert.Equal(methodInfo, metadata.MethodInfo);
        Assert.Equal(20, metadata.Order);
        Assert.IsAssignableFrom<TService>(service.Value);
    }
}
