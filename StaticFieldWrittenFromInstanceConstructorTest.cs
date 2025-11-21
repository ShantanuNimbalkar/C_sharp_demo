using System;

public class TestClass1
{
    static int x;
    public TestClass1()
    {
        // EMB-ISSUE: StaticFieldWrittenFromInstanceConstructor
        x = 5; // Should trigger
    }
}

public class TestClass5
{
    private static int x;
    public TestClass5()
    {
        // EMB-ISSUE: StaticFieldWrittenFromInstanceConstructor
        x = 5; // Should trigger
    }
}


public class TestClass2
{
    static int y;
    static TestClass2()
    {
        // EMB-ISSUE: StaticFieldWrittenFromInstanceConstructor/no-detect
        y = 10; // Should NOT trigger
    }
}


public class TestClass3
{
    int z;
    public TestClass3()
    {
        // EMB-ISSUE: StaticFieldWrittenFromInstanceConstructor/no-detect
        z = 20; // Should NOT trigger
    }
}
