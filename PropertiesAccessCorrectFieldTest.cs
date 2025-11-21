using System;

namespace TestSources
{
    /// <summary>
    /// Tests for PropertiesAccessCorrectField
    /// </summary>
    public class PropertiesAccessCorrectFieldTest
    {
        // ========== POSITIVE TESTS ========== 
        // EMB-ISSUE: PropertiesAccessCorrectField
        public string Name
        {
            get { return "constant"; } // Should trigger: not using backing field
            set { }
        }

        // ========== NEGATIVE TESTS ========== 
        // EMB-ISSUE: PropertiesAccessCorrectField/no-detect
        private string _age;
        public string Age
        {
            get { return _age; } // Should NOT trigger: uses backing field
            set { _age = value; }
        }
    }
}
