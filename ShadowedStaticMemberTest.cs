using System;

namespace TestSources
{
    /// <summary>
    /// Tests for ShadowedStaticMember
    /// </summary>
    public class ShadowedStaticMemberTest
    {
        // ========== POSITIVE TESTS ========== 
        public class OuterClass
        {
            public static int Value;
            public class InnerClass
            {
                // EMB-ISSUE: ShadowedStaticMember
                public int Value; // Should trigger: shadows static member in outer class
            }
        }

        // ========== NEGATIVE TESTS ========== 
        public class OuterClass2
        {
            public static int StaticValue;
            public class InnerClass2
            {
                // EMB-ISSUE: ShadowedStaticMember/no-detect
                public int DifferentName; // Should NOT trigger
            }
        }
    }
}
