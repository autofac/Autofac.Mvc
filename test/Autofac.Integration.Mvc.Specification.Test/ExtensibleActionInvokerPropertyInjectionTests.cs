// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

namespace Autofac.Integration.Mvc.Specification.Test;

public class ExtensibleActionInvokerPropertyInjectionTests : IClassFixture<ExtensibleActionInvokerPropertyTestContext>
{
    public ExtensibleActionInvokerPropertyInjectionTests(ExtensibleActionInvokerPropertyTestContext testContext)
    {
        this.TestContext = testContext;
    }

    public ExtensibleActionInvokerPropertyTestContext TestContext
    {
        get; private set;
    }

    [Fact]
    public void ActionParameterIsResolvedWithPropertyInjection()
    {
        var invoker = this.TestContext.Container.Resolve<IActionInvoker>();
        invoker.InvokeAction(this.TestContext.ControllerContext, "Index");
        var dependency = Assert.IsAssignableFrom<ExtensibleActionInvokerPropertyTestContext.IActionDependency>(this.TestContext.Controller.Dependency);
        Assert.NotNull(dependency.Property);
    }
}
