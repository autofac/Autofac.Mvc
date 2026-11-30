// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

namespace Autofac.Integration.Mvc.Test;

public class RequestLifetimeHttpModuleTests
{
    [Fact]
    public void SetLifetimeScopeProvider_NonNullLifetimeScopeProvider()
    {
        var provider = Substitute.For<ILifetimeScopeProvider>();
        RequestLifetimeHttpModule.SetLifetimeScopeProvider(provider);
        Assert.Equal(provider, RequestLifetimeHttpModule.LifetimeScopeProvider);
    }

    [Fact]
    public void SetLifetimeScopeProvider_NullLifetimeScopeProvider()
    {
        var exception = Assert.Throws<ArgumentNullException>(() => RequestLifetimeHttpModule.SetLifetimeScopeProvider(null!));
        Assert.Equal("lifetimeScopeProvider", exception.ParamName);
    }
}
