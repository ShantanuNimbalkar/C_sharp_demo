using System;

namespace TestSources
{
    public class DoNotThrowFromPropertyGetterTest
    {
        // EMB-ISSUE: DoNotThrowFromPropertyGetter
        public int BadProperty
        {
            get
            {
                throw new Exception("Should not throw from getter");
            }
        }

        // EMB-ISSUE: DoNotThrowFromPropertyGetter/no-detect
        public int GoodProperty
        {
            get
            {
                return 42;
            }
        }
    }
}
