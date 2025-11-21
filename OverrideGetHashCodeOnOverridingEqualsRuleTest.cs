using System;

namespace TestSources
{
    public class OverrideGetHashCodeOnOverridingEqualsRuleTest
    {
        // EMB-ISSUE: OverrideGetHashCodeOnOverridingEquals
        public class OnlyEqualsOverride
        {
            public override bool Equals(object obj) => true;
        }

        // EMB-ISSUE: OverrideGetHashCodeOnOverridingEquals/no-detect
        public class BothOverrides
        {
            public override bool Equals(object obj) => true;
            public override int GetHashCode() => 42;
        }

        // EMB-ISSUE: OverrideGetHashCodeOnOverridingEquals
        public struct OnlyEqualsOverrideStruct
        {
            public override bool Equals(object obj) => true;
        }
    }
}
