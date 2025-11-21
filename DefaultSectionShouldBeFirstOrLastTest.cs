using System;

namespace DefaultSectionShouldBeFirstOrLastTest
{
    public class DefaultSectionShouldBeFirstOrLastTest
    {
        public void ShouldDetectDefaultNotFirstOrLast()
        {
            int value = 2;
            switch (value)
            {
                case 1: Console.WriteLine("One"); break;
                // EMB-ISSUE: DefaultSectionShouldBeFirstOrLast
                default: Console.WriteLine("Default"); break;
                case 2: Console.WriteLine("Two"); break;
            }
        }

        // EMB-ISSUE: DefaultSectionShouldBeFirstOrLast/no-detect
        public void ShouldNotDetectDefaultFirst()
        {
            int value = 1;
            switch (value)
            {
                default: Console.WriteLine("Default"); break;
                case 1: Console.WriteLine("One"); break;
                case 2: Console.WriteLine("Two"); break;
            }
        }

        // EMB-ISSUE: DefaultSectionShouldBeFirstOrLast/no-detect
        public void ShouldNotDetectDefaultLast()
        {
            int value = 1;
            switch (value)
            {
                case 1: Console.WriteLine("One"); break;
                case 2: Console.WriteLine("Two"); break;
                default: Console.WriteLine("Default"); break;
            }
        }
    }
}
