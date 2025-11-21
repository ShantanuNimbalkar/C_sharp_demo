using System;

public class TooManyParametersTest
{
    // EMB-ISSUE: TooManyParameters
    public void ShouldDetect(int a, int b, int c, int d, int e, int f, int g, int h) { }

    // EMB-ISSUE: TooManyParameters/no-detect
    public void ShouldNotDetect(int a, int b, int c, int d, int e, int f, int g) { }
}
