using System;
using System.IO;

namespace TestSources
{
    /// <summary>
    /// Test cases for EmptyCatchBlock rule
    /// Rule ID: EMB-CS-C_SHARP-75
    /// Category: Maintainability
    /// </summary>
    public class EmptyCatchBlockTest
    {
        // ========== POSITIVE TESTS (Should detect) ==========

        public void TestEmptyCatchWithException()
        {
            try
            {
                DoSomething();
            }
            // EMB-ISSUE: EmptyCatchBlock/no-detect
            catch (Exception)
            {
                // Empty catch block with Exception - SHOULD BE DETECTED
            }
        }

        public void TestEmptyCatchNoExceptionType()
        {
            try
            {
                DoSomething();
            }
            // EMB-ISSUE: EmptyCatchBlock
            catch
            {
                // Empty catch with no exception type - SHOULD BE DETECTED
            }
        }

        public void TestEmptyCatchWithIOException()
        {
            try
            {
                File.ReadAllText("test.txt");
            }
            // EMB-ISSUE: EmptyCatchBlock/no-detect
            catch (IOException)
            {
                // Empty catch with IOException (too generic) - SHOULD BE DETECTED
            }
        }

        public void TestEmptyCatchWithArgumentException()
        {
            try
            {
                DoSomething();
            }
            // EMB-ISSUE: EmptyCatchBlock/no-detect
            catch (ArgumentException)
            {
                // Empty catch with ArgumentException (too generic) - SHOULD BE DETECTED
            }
        }

        // ========== NEGATIVE TESTS (Should NOT detect) ==========

        // EMB-ISSUE: EmptyCatchBlock/no-detect
        public void TestCatchWithStatements()
        {
            try
            {
                DoSomething();
            }
            catch (Exception ex)
            {
                // Has statements - SHOULD NOT BE DETECTED
                Console.WriteLine(ex.Message);
                Logger.Log(ex);
            }
        }

        // EMB-ISSUE: EmptyCatchBlock/no-detect
        public void TestCatchWithSpecificException()
        {
            try
            {
                DoSomething();
            }
            catch (CustomException)
            {
                // Specific exception type (not generic) - SHOULD NOT BE DETECTED
            }
        }

        // EMB-ISSUE: EmptyCatchBlock/no-detect
        public void TestCatchWithFilter()
        {
            try
            {
                DoSomething();
            }
            catch (Exception ex) when (ex.HResult == -2147467261)
            {
                // Has exception filter - SHOULD NOT BE DETECTED
            }
        }

        // EMB-ISSUE: EmptyCatchBlock/no-detect
        public void TestCatchWithRethrow()
        {
            try
            {
                DoSomething();
            }
            catch (Exception)
            {
                // Has rethrow statement - SHOULD NOT BE DETECTED
                throw;
            }
        }

        // EMB-ISSUE: EmptyCatchBlock/no-detect
        public void TestCatchWithLogging()
        {
            try
            {
                DoSomething();
            }
            catch (Exception ex)
            {
                // Has logging - SHOULD NOT BE DETECTED
                Logger.Error($"Error: {ex.Message}");
            }
        }

        // Helper methods
        private void DoSomething() 
        { 
            throw new InvalidOperationException("Test exception");
        }
    }

    public class CustomException : Exception
    {
        public CustomException() : base() { }
        public CustomException(string message) : base(message) { }
    }

    public static class Logger
    {
        public static void Log(Exception ex) 
        {
            Console.WriteLine($"Logged: {ex.Message}");
        }
        
        public static void Error(string message) 
        {
            Console.WriteLine($"Error: {message}");
        }
    }
}
