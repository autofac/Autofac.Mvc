// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

namespace Autofac.Integration.Mvc.Test;

public class AutofacDependencyResolverTests : IClassFixture<DependencyResolverReplacementContext>
{
    [Fact]
    public void NullConfigurationActionThrowsException()
    {
        var container = new ContainerBuilder().Build();

        var exception = Assert.Throws<ArgumentNullException>(
            () => new AutofacDependencyResolver(container, (Action<ContainerBuilder>)null!));
        Assert.Equal("configurationAction", exception.ParamName);

        exception = Assert.Throws<ArgumentNullException>(
            () => new AutofacDependencyResolver(container, Substitute.For<ILifetimeScopeProvider>(), null!));
        Assert.Equal("configurationAction", exception.ParamName);
    }

    [Fact]
    public void NullContainerThrowsException()
    {
        var exception = Assert.Throws<ArgumentNullException>(
            () => new AutofacDependencyResolver(null!));
        Assert.Equal("container", exception.ParamName);

        exception = Assert.Throws<ArgumentNullException>(
            () => new AutofacDependencyResolver(null!, cb => { }));
        Assert.Equal("container", exception.ParamName);

        exception = Assert.Throws<ArgumentNullException>(
            () => new AutofacDependencyResolver(null!, Substitute.For<ILifetimeScopeProvider>()));
        Assert.Equal("container", exception.ParamName);

        exception = Assert.Throws<ArgumentNullException>(
            () => new AutofacDependencyResolver(null!, Substitute.For<ILifetimeScopeProvider>(), cb => { }));
        Assert.Equal("container", exception.ParamName);
    }

    [Fact]
    public void NullLifetimeScopeProviderThrowsException()
    {
        var container = new ContainerBuilder().Build();

        var exception = Assert.Throws<ArgumentNullException>(
            () => new AutofacDependencyResolver(container, (ILifetimeScopeProvider)null!));
        Assert.Equal("lifetimeScopeProvider", exception.ParamName);

        exception = Assert.Throws<ArgumentNullException>(
            () => new AutofacDependencyResolver(container, null!, cb => { }));
        Assert.Equal("lifetimeScopeProvider", exception.ParamName);
    }
}
