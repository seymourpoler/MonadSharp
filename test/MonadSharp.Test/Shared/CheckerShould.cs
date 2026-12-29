using System;
using MonadSharp.Shared;
using Shouldly;
using Xunit;

namespace MonadSharp.Test.Shared;

public class CheckerShould
{
    [Fact]
    public void Throw_exception_when_is_null()
    {
        Action action = () => Checker.Null<ArgumentNullException>(null);

        action.ShouldThrow<ArgumentNullException>();
    }

    [Fact]
    public void Do_nothing_when_is_not_null()
    {
        Action action = () => Checker.Null<ArgumentNullException>("some value");

        action.ShouldNotThrow();
    }
}