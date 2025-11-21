using System;

namespace TooManyLabelsInSwitchTest
{
    public class TooManyLabelsInSwitchTest
    {
        
        public void ShouldDetectTooManyCases()
        {
            int value = 5;
            // EMB-ISSUE: TooManyLabelsInSwitch
            switch (value)
            {
                case 1: Console.WriteLine("One"); Console.WriteLine("Extra"); break;
                case 2: Console.WriteLine("Two"); Console.WriteLine("Extra"); break;
                case 3: Console.WriteLine("Three"); Console.WriteLine("Extra"); break;
                case 4: Console.WriteLine("Four"); Console.WriteLine("Extra"); break;
                case 5: Console.WriteLine("Five"); Console.WriteLine("Extra"); break;
                case 6: Console.WriteLine("Six"); Console.WriteLine("Extra"); break;
                case 7: Console.WriteLine("Seven"); Console.WriteLine("Extra"); break;
                case 8: Console.WriteLine("Eight"); Console.WriteLine("Extra"); break;
                case 9: Console.WriteLine("Nine"); Console.WriteLine("Extra"); break;
                case 10: Console.WriteLine("Ten"); Console.WriteLine("Extra"); break;
                case 11: Console.WriteLine("Eleven"); Console.WriteLine("Extra"); break;
                case 12: Console.WriteLine("Twelve"); Console.WriteLine("Extra"); break;
                case 13: Console.WriteLine("Thirteen"); Console.WriteLine("Extra"); break;
                case 14: Console.WriteLine("Fourteen"); Console.WriteLine("Extra"); break;
                case 15: Console.WriteLine("Fifteen"); Console.WriteLine("Extra"); break;
                case 16: Console.WriteLine("Sixteen"); Console.WriteLine("Extra"); break;
                case 17: Console.WriteLine("Seventeen"); Console.WriteLine("Extra"); break;
                case 18: Console.WriteLine("Eighteen"); Console.WriteLine("Extra"); break;
                case 19: Console.WriteLine("Nineteen"); Console.WriteLine("Extra"); break;
                case 20: Console.WriteLine("Twenty"); Console.WriteLine("Extra"); break;
                case 21: Console.WriteLine("Twenty-one"); Console.WriteLine("Extra"); break;
                case 22: Console.WriteLine("Twenty-two"); Console.WriteLine("Extra"); break;
                case 23: Console.WriteLine("Twenty-three"); Console.WriteLine("Extra"); break;
                case 24: Console.WriteLine("Twenty-four"); Console.WriteLine("Extra"); break;
                case 25: Console.WriteLine("Twenty-five"); Console.WriteLine("Extra"); break;
                case 26: Console.WriteLine("Twenty-six"); Console.WriteLine("Extra"); break;
                case 27: Console.WriteLine("Twenty-seven"); Console.WriteLine("Extra"); break;
                case 28: Console.WriteLine("Twenty-eight"); Console.WriteLine("Extra"); break;
                case 29: Console.WriteLine("Twenty-nine"); Console.WriteLine("Extra"); break;
                case 30: Console.WriteLine("Thirty"); Console.WriteLine("Extra"); break;
                case 31: Console.WriteLine("Thirty-one"); Console.WriteLine("Extra"); break;
                case 32: Console.WriteLine("Thirty-two"); Console.WriteLine("Extra"); break;
                default: Console.WriteLine("Default"); Console.WriteLine("Extra"); break;
            }
        }

        
        public void ShouldNotDetectWithFewCases()
        {
            int value = 5;
            // EMB-ISSUE: TooManyLabelsInSwitch/no-detect
            switch (value)
            {
                case 1: Console.WriteLine("One"); Console.WriteLine("Extra"); break;
                case 2: Console.WriteLine("Two"); Console.WriteLine("Extra"); break;
                case 3: Console.WriteLine("Three"); Console.WriteLine("Extra"); break;
                default: Console.WriteLine("Default"); break;
            }
        }

        
        public void ShouldNotDetectWithOneLinerCases()
        {
            int value = 5;
            // EMB-ISSUE: TooManyLabelsInSwitch/no-detect
            switch (value)
            {
                case 1: Console.WriteLine("One"); break;
                case 2: Console.WriteLine("Two"); break;
                case 3: Console.WriteLine("Three"); break;
                case 4: Console.WriteLine("Four"); break;
                case 5: Console.WriteLine("Five"); break;
                case 6: Console.WriteLine("Six"); break;
                case 7: Console.WriteLine("Seven"); break;
                case 8: Console.WriteLine("Eight"); break;
                case 9: Console.WriteLine("Nine"); break;
                case 10: Console.WriteLine("Ten"); break;
                case 11: Console.WriteLine("Eleven"); break;
                case 12: Console.WriteLine("Twelve"); break;
                case 13: Console.WriteLine("Thirteen"); break;
                case 14: Console.WriteLine("Fourteen"); break;
                case 15: Console.WriteLine("Fifteen"); break;
                case 16: Console.WriteLine("Sixteen"); break;
                case 17: Console.WriteLine("Seventeen"); break;
                case 18: Console.WriteLine("Eighteen"); break;
                case 19: Console.WriteLine("Nineteen"); break;
                case 20: Console.WriteLine("Twenty"); break;
                case 21: Console.WriteLine("Twenty-one"); break;
                case 22: Console.WriteLine("Twenty-two"); break;
                case 23: Console.WriteLine("Twenty-three"); break;
                case 24: Console.WriteLine("Twenty-four"); break;
                case 25: Console.WriteLine("Twenty-five"); break;
                case 26: Console.WriteLine("Twenty-six"); break;
                case 27: Console.WriteLine("Twenty-seven"); break;
                case 28: Console.WriteLine("Twenty-eight"); break;
                case 29: Console.WriteLine("Twenty-nine"); break;
                case 30: Console.WriteLine("Thirty"); break;
                case 31: Console.WriteLine("Thirty-one"); break;
                case 32: Console.WriteLine("Thirty-two"); break;
                default: Console.WriteLine("Default"); break;
            }
        }

        public enum DayOfWeek
        {
            Monday, Tuesday, Wednesday, Thursday, Friday, Saturday, Sunday
        }

        
        public void ShouldNotDetectForEnumSwitch()
        {
            DayOfWeek day = DayOfWeek.Monday;
            // EMB-ISSUE: TooManyLabelsInSwitch/no-detect
            switch (day)
            {
                case DayOfWeek.Monday: Console.WriteLine("Mon"); Console.WriteLine("Extra"); break;
                case DayOfWeek.Tuesday: Console.WriteLine("Tue"); Console.WriteLine("Extra"); break;
                case DayOfWeek.Wednesday: Console.WriteLine("Wed"); Console.WriteLine("Extra"); break;
                case DayOfWeek.Thursday: Console.WriteLine("Thu"); Console.WriteLine("Extra"); break;
                case DayOfWeek.Friday: Console.WriteLine("Fri"); Console.WriteLine("Extra"); break;
                case DayOfWeek.Saturday: Console.WriteLine("Sat"); Console.WriteLine("Extra"); break;
                case DayOfWeek.Sunday: Console.WriteLine("Sun"); Console.WriteLine("Extra"); break;
                default: Console.WriteLine("Unknown"); break;
            }
        }
    }
}
