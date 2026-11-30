// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

namespace Autofac.Integration.Mvc.Specification.Test;

public class ExtensibleActionInvokerTests : IClassFixture<ExtensibleActionInvokerTestContext>
{
    public ExtensibleActionInvokerTests(ExtensibleActionInvokerTestContext testContext)
    {
        this.TestContext = testContext;
    }

    public ExtensibleActionInvokerTestContext TestContext
    {
        get; private set;
    }

    [Fact]
    public void ActionParameterIsResolvedWithoutPropertyInjection()
    {
        var invoker = this.TestContext.Container.Resolve<IActionInvoker>();
        invoker.InvokeAction(this.TestContext.ControllerContext, "Index");
        var dependency = Assert.IsAssignableFrom<ExtensibleActionInvokerTestContext.IActionDependency>(this.TestContext.Controller.Dependency);
        Assert.Null(dependency.Property);
    }
}
