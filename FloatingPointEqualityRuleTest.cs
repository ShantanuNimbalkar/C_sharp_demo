using System;

public class FloatingPointEqualityRuleTest{
    
    public void ShouldDetectEqualityInIf()
    {
        float a = 1.0f;
        float b = 2.0f;
        // EMB-ISSUE: FloatingPointEqualityRule
        if (a == b) // Should trigger
        {
            Console.WriteLine("Equal");
        }
    }

   
    public void ShouldDetectEqualityInWhile6()
    {
        double x = 3.14;
        double y = 2.71;
         // EMB-ISSUE: FloatingPointEqualityRule
        while (x == y) // Should trigger
        {
            x++;
        }
    }


    public void ShouldDetectEqualityInDoWhile5()
    {
        double x = 3.14;
        double y = 2.71;
        do
        {
            x++;
            // EMB-ISSUE: FloatingPointEqualityRule
        } while (x == y); // Should trigger
    }

    
    public void ShouldDetectEqualityOnFloat4()
    {
        float a = 1.0f;
        float b = 2.0f;
        // EMB-ISSUE: FloatingPointEqualityRule
        bool result = a == b; // Should trigger
    }

    public void ShouldDetectEqualityOnDouble3()
    {
        double x = 3.14;
        double y = 2.71;
        // EMB-ISSUE: FloatingPointEqualityRule
        bool result = x != y; // Should trigger
    }

    
    public void ShouldNotDetectOnInt2()
    {
        int a = 1;
        int b = 2;
        // EMB-ISSUE: FloatingPointEqualityRule/no-detect
        bool result = a == b; // Should NOT trigger
    }

    
    public void ShouldNotDetectWithRange1()
    {
        double x = 3.14;
        double y = 3.14;
        // EMB-ISSUE: FloatingPointEqualityRule/no-detect
        bool result = Math.Abs(x - y) < 0.0001; // Should NOT trigger
    }

    
    public void ShouldDetectEqualityInIf2()
    {
        float a = 1.0f;
        float b = 2.0f;
        // EMB-ISSUE: FloatingPointEqualityRule
        if (a == b) // Should trigger
        {
            Console.WriteLine("Equal");
        }
    }

   
    public void ShouldDetectEqualityInWhile()
    {
        double x = 3.14;
        double y = 2.71;
         // EMB-ISSUE: FloatingPointEqualityRule
        while (x == y) // Should trigger
        {
            x++;
        }
    }

   
    public void ShouldDetectEqualityInDoWhile()
    {
        double x = 3.14;
        double y = 2.71;
         
        do
        {
            x++;
            // EMB-ISSUE: FloatingPointEqualityRule
        } while (x == y); // Should trigger
    }
}
