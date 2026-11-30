// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

namespace Autofac.Integration.Mvc.Specification.Test;

public class RequestLifetimeTests
{
    [Fact]
    public void EndLifetimeScopeDoesNotThrowExceptionWhenHttpContextNotAvailable()
    {
        var container = new ContainerBuilder().Build();
        var provider = new RequestLifetimeScopeProvider(container);
        var ex = Record.Exception(() => provider.EndLifetimeScope());
        Assert.Null(ex);
    }
}
