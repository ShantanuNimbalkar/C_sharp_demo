using System;

namespace TestSources
{
    /// <summary>
    /// Test cases for HardCodedEmailRule
    /// This rule detects hardcoded email addresses formed by concatenating "@" with domain strings
    /// </summary>
    public class HardCodedEmailTest
    {
        // Positive test cases - should detect hardcoded emails

        public void TestEmailWithAtSymbolConcatenatedRight()
        {
            // EMB-ISSUE: HardCodedEmail
            string email = "@" + "example.com";
        }

        public void TestEmailWithAtSymbolConcatenatedLeft()
        {
            // EMB-ISSUE: HardCodedEmail
            string email = "example.com" + "@";
        }

        public void TestEmailInAssignment()
        {
            string domain = "company.com";
            // EMB-ISSUE: HardCodedEmail/no-detect
            string email = "@" + domain;  // Variable, not constant - should NOT detect
        }

        public void TestEmailWithDomainFirst()
        {
            string domain = "test.org";
            // EMB-ISSUE: HardCodedEmail/no-detect
            string email = domain + "@";  // Variable, not constant - should NOT detect
        }

        public void TestInterpolatedStringWithAt()
        {
            string domain = "mysite.com";
            // EMB-ISSUE: HardCodedEmail/no-detect
            string email = $"@" + domain;  // Interpolated + variable - should NOT detect
        }

        // Negative test cases - should NOT detect

        public void TestCompleteEmailString_NoDetect()
        {
            // EMB-ISSUE: HardCodedEmail/no-detect
            string email = "user@example.com";  // Complete string, not concatenation
        }

        public void TestAtSymbolInMiddleOfString_NoDetect()
        {
            // EMB-ISSUE: HardCodedEmail/no-detect
            string text = "contact us at support";  // @ not being concatenated
        }

        public void TestAtSymbolWithVariable_NoDetect()
        {
            string username = "john";
            string domain = "example.com";
            // EMB-ISSUE: HardCodedEmail/no-detect
            string email = username + "@" + domain;  // @ in middle, not at boundary
        }

        public void TestStringWithoutAtSymbol_NoDetect()
        {
            // EMB-ISSUE: HardCodedEmail/no-detect
            string domain = "example" + ".com";  // No @ symbol at all
        }

        public void TestEmailFromMethod_NoDetect()
        {
            // EMB-ISSUE: HardCodedEmail/no-detect
            string email = GetEmailAddress();  // Not a concatenation
        }

        public void TestAtSymbolAlone_NoDetect()
        {
            // EMB-ISSUE: HardCodedEmail/no-detect
            string at = "@";  // Just the @ symbol, no concatenation
        }

        public void TestInterpolatedEmailComplete_NoDetect()
        {
            string username = "user";
            // EMB-ISSUE: HardCodedEmail/no-detect
            string email = $"{username}@example.com";  // Interpolated, not binary concatenation
        }

        // Helper method
        private string GetEmailAddress()
        {
            return "test@example.com";
        }
    }
}
