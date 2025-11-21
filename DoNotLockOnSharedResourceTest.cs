using System;
using System.Threading;

namespace Corona.TestSources
{
    public class DoNotLockOnSharedResourceTest
    {
        public void LockOnString()
        {
            string s = "lock";
            // EMB-ISSUE: DoNotLockOnSharedResourceRule
            lock (s)
            {
                Console.WriteLine("Locked on string");
            }
        }

        public void LockOnType()
        {
            // EMB-ISSUE: DoNotLockOnSharedResourceRule
            lock (typeof(string))
            {
                Console.WriteLine("Locked on type");
            }
        }

        public void LockOnPrivateObject()
        {
            object obj = new object();
            // EMB-ISSUE: DoNotLockOnSharedResourceRule/no-detect
            lock (obj)
            {
                Console.WriteLine("Locked on private object");
            }
        }
    }
}
