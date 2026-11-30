// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

namespace Autofac.Integration.Mvc.Test;

public class ModelBinderTypeAttributeTests
{
    [Fact]
    public void Ctor_NullTargetType()
    {
        Assert.Throws<ArgumentNullException>(() => new ModelBinderTypeAttribute((Type)null!));
    }

    [Fact]
    public void Ctor_NullTargetTypes()
    {
        Assert.Throws<ArgumentNullException>(() => new ModelBinderTypeAttribute((Type[])null!));
    }
}
