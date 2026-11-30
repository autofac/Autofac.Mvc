// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

namespace Autofac.Integration.Mvc.Test;

public class RequestLifetimeScopeProviderTests
{
    [Fact]
    public void Ctor_NullContainer()
    {
        var exception = Assert.Throws<ArgumentNullException>(() => new RequestLifetimeScopeProvider(null!));
        Assert.Equal("container", exception.ParamName);
    }

    [Fact]
    public void GetLifetimeScope_HttpContextNotAvailable()
    {
        var container = new ContainerBuilder().Build();
        var provider = new RequestLifetimeScopeProvider(container);
        var exception = Assert.Throws<InvalidOperationException>(() => provider.GetLifetimeScope(b => { }));
        Assert.Equal(RequestLifetimeScopeProviderResources.HttpContextNotAvailable, exception.Message);
    }

    [Fact]
    public void Ctor_ValidContainer()
    {
        var container = new ContainerBuilder().Build();
        var provider = new RequestLifetimeScopeProvider(container);
        Assert.Equal(provider, RequestLifetimeHttpModule.LifetimeScopeProvider);
    }
}
