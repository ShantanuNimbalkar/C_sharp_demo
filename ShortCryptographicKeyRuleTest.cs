using System;
using System.Security.Cryptography;

namespace TestSources
{
    public class ShortCryptographicKeyRuleTest
    {
        public void TestWeakRsaKey()
        {
            // EMB-ISSUE: ShortCryptographicKeyRule
            var rsa = new RSACryptoServiceProvider(1024); // Should trigger
        }

        public void TestStrongRsaKey()
        {
            // EMB-ISSUE: ShortCryptographicKeyRule/no-detect
            var rsa = new RSACryptoServiceProvider(4096); // Should NOT trigger
        }
    }
}
