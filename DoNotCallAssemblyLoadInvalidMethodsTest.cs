using System;
using System.Reflection;

namespace TestSources
{
    public class DoNotCallAssemblyLoadInvalidMethodsTest
    {
        
        public void ShouldDetectInvalidAssemblyLoad()
        {
            // EMB-ISSUE: DoNotCallAssemblyLoadInvalidMethodsRule
            var asm = Assembly.LoadFrom("foo.dll");
            // EMB-ISSUE: DoNotCallAssemblyLoadInvalidMethodsRule
            var asm2 = Assembly.LoadFile("bar.dll");
            // EMB-ISSUE: DoNotCallAssemblyLoadInvalidMethodsRule
            var asm3 = Assembly.LoadWithPartialName("baz");
        }

        
        public void ShouldNotDetectInsideResolutionHandler(object sender, ResolveEventArgs args)
        {
            // EMB-ISSUE: DoNotCallAssemblyLoadInvalidMethodsRule/no-detect
            var asm = Assembly.LoadFrom("foo.dll"); // Allowed in handler
        }
    }
}
