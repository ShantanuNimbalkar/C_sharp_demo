using System;

namespace Acellere.Corona.CSharp.Testing.Tests.TestSources
{
    public class MethodOverloadOptionalParameterTest
    {
        // EMB-ISSUE: MethodOverloadOptionalParameter
        public void Foo(int x, int y = 10) { }
        public void Foo(int x) { }

        // EMB-ISSUE: MethodOverloadOptionalParameter/no-detect
        public void Bar(int x) { }
        public void Bar(int x, int y) { }
    }
}
