// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

namespace Autofac.Integration.Mvc.Test;

public class ViewRegistrationSourceTests
{
    [Fact]
    public void IsAdapterForIndividualComponents_NewInstance()
    {
        Assert.False(new ViewRegistrationSource().IsAdapterForIndividualComponents);
    }
}
