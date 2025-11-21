using System;

namespace TestSources
{
    public class ToStringShouldNotReturnNullTest
    {
        // EMB-ISSUE: ToStringShouldNotReturnNull
        public override string ToString()
        {
            return null; // Should trigger the rule
        }

        // EMB-ISSUE: ToStringShouldNotReturnNull/no-detect
        public string ToStringSafe()
        {
            return "safe"; // Should NOT trigger the rule
        }
    }
}
