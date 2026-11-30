// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using Autofac.Integration.Mvc.Specification.Test.Stubs;

namespace Autofac.Integration.Mvc.Specification.Test;

public class RegistrationTests
{
    [Fact]
    public void AsModelBinderForTypesRegistersInstanceModelBinder()
    {
        var originalResolver = (IDependencyResolver)null!;
        try
        {
            originalResolver = DependencyResolver.Current;
            var builder = new ContainerBuilder();
            var binder = new TestModelBinder();
            builder.RegisterInstance(binder).AsModelBinderForTypes(typeof(TestModel1));
            var container = builder.Build();
            DependencyResolver.SetResolver(new AutofacDependencyResolver(container, new StubLifetimeScopeProvider(container)));
            var provider = new AutofacModelBinderProvider();
            Assert.Same(binder, provider.GetBinder(typeof(TestModel1)));
        }
        finally
        {
            DependencyResolver.SetResolver(originalResolver);
        }
    }

    [Fact]
    public void AsModelBinderForTypesRegistersTypeModelBinder()
    {
        var originalResolver = (IDependencyResolver)null!;
        try
        {
            originalResolver = DependencyResolver.Current;
            var builder = new ContainerBuilder();
            builder.RegisterType<TestModelBinder>().AsModelBinderForTypes(typeof(TestModel1), typeof(TestModel2));
            var container = builder.Build();
            DependencyResolver.SetResolver(new AutofacDependencyResolver(container, new StubLifetimeScopeProvider(container)));
            var provider = new AutofacModelBinderProvider();
            Assert.IsType<TestModelBinder>(provider.GetBinder(typeof(TestModel1)));
            Assert.IsType<TestModelBinder>(provider.GetBinder(typeof(TestModel2)));
        }
        finally
        {
            DependencyResolver.SetResolver(originalResolver);
        }
    }

    [Fact]
    public void DoesNotRegisterControllerTypesThatDoNotEndWithControllerString()
    {
        var builder = new ContainerBuilder();
        builder.RegisterControllers(GetType().Assembly);

        var container = builder.Build();

        Assert.False(container.IsRegistered<IsAControllerNot>());
    }

    [Fact]
    public void InjectActionInvokerSetsControllerActionInvoker()
    {
        var builder = new ContainerBuilder();
        builder.RegisterControllers(GetType().Assembly)
            .InjectActionInvoker();
        builder.RegisterType<TestActionInvoker>().As<IActionInvoker>();
        var container = builder.Build();

        var controller = container.Resolve<TestController>();
        Assert.IsType<TestActionInvoker>(controller.ActionInvoker);
    }

    [Fact]
    public void CustomActivatingHandlerRunsForResolvedController()
    {
        var builder = new ContainerBuilder();
        builder.RegisterControllers(GetType().Assembly)
            .OnActivating(e => ((TestController)e.Instance).Dependency = new object());

        var container = builder.Build();

        var controller = container.Resolve<TestController>();
        Assert.NotNull(controller.Dependency);
    }

    [Fact]
    public void RegisterFilterProviderCanSafelyBeCalledTwice()
    {
        var builder = new ContainerBuilder();
        var exception = Record.Exception(() =>
        {
            builder.RegisterFilterProvider();
            builder.RegisterFilterProvider();
        });
        Assert.Null(exception);
    }

    [Fact]
    public void RegisterFilterProviderRemovesExistingProvider()
    {
        var builder = new ContainerBuilder();
        builder.RegisterFilterProvider();
        Assert.False(FilterProviders.Providers.OfType<FilterAttributeFilterProvider>().Any());
    }
}
