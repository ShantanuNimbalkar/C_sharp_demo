using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class ForeachLoopExplicitConversionTest
{
    
    public void ShouldDetectExplicitConversion()
    {
        object[] arr = { "a", "b" };
        // EMB-ISSUE: ForeachLoopExplicitConversion
        foreach (string s in arr) // Should trigger: explicit conversion from object to string
        {
            Console.WriteLine(s);
        }
    }

    
    public void ShouldNotDetectImplicitConversion()
    {
        string[] arr = { "a", "b" };
        // EMB-ISSUE: ForeachLoopExplicitConversion/no-detect
        foreach (string s in arr) // Should NOT trigger: no explicit conversion
        {
            Console.WriteLine(s);
        }
    }
}
