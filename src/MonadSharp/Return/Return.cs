using System;
using MonadSharp.Shared;

namespace MonadSharp.Return;

public sealed class Return<TError, TSuccess>
{
    public static IReturn<TError, TSuccess> Success(TSuccess success)
    {
        Checker.Null<ArgumentNullException>(success);
        return new Success<TError, TSuccess>(success);
    }

    public static IReturn<TError, TSuccess> Error(TError error)
    {
        Checker.Null<ArgumentNullException>(error);
        return new Error<TError, TSuccess>(error);
    }
}
