using System;

public class DisposeNotImplementingDisposeTest
{
    // EMB-ISSUE: DisposeNotImplementingDispose
    public class BadClass
    {
        public void Dispose() { }
    }

    // EMB-ISSUE: DisposeNotImplementingDispose/no-detect
    public class GoodClass : IDisposable
    {
        public void Dispose() { }
    }

    // EMB-ISSUE: DisposeNotImplementingDispose/no-detect
    public class NoDisposeMethod
    {
        public void Close() { }
    }
}
