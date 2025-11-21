using System;

namespace Acellere.Corona.CSharp.Testing.Tests.TestSources
{
    public class ControlCharacterInStringTest
    {
        public void TestControlCharacterPositive()
        {
            // EMB-ISSUE: ControlCharacterInString
            string s = "Hello\u0001World"; // Should trigger
        }

        public void TestControlCharacterNegative()
        {
            // EMB-ISSUE: ControlCharacterInString/no-detect
            string s = "Hello World"; // Should NOT trigger
        }
    }
}
