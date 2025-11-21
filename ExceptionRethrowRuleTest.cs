using System;
namespace Corona.TestSources
{
    public class ExceptionRethrowRuleTest
    {
        public void TestPositive()
        {
            try
            {
                throw new Exception("fail");
            }
            catch (Exception ex)
            {
                // EMB-ISSUE: ExceptionRethrowRule
                throw ex; // should trigger
            }
        }

        public void TestNegative()
        {
            try
            {
                throw new Exception("fail");
            }
            catch (Exception ex)
            {
                // EMB-ISSUE: ExceptionRethrowRule/no-detect
                throw; // should NOT trigger
            }
        }
    }
}
