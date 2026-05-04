using System;
using UnityEditor;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEngine;
using UnityEngine.TestTools;

public static class CodexBatchTestRunner
{
    private sealed class CallbackSink : ICallbacks
    {
        public ITestResultAdaptor Result { get; private set; }

        public void RunStarted(ITestAdaptor testsToRun)
        {
            Debug.Log($"Batch test run started: {testsToRun?.Name}");
        }

        public void RunFinished(ITestResultAdaptor result)
        {
            Result = result;
            Debug.Log($"Batch test run finished: result={result?.ResultState} passed={result?.PassCount} failed={result?.FailCount} skipped={result?.SkipCount} inconclusive={result?.InconclusiveCount}");
        }

        public void TestStarted(ITestAdaptor test)
        {
        }

        public void TestFinished(ITestResultAdaptor result)
        {
        }
    }

    public static void Run()
    {
        try
        {
            string assemblyName = GetArgumentValue("-codexTestAssembly");
            string resultsPath = GetArgumentValue("-codexTestResults");
            string groupRegex = GetArgumentValue("-codexGroupRegex");

            if (string.IsNullOrWhiteSpace(assemblyName))
                throw new InvalidOperationException("Missing -codexTestAssembly argument.");
            if (string.IsNullOrWhiteSpace(resultsPath))
                throw new InvalidOperationException("Missing -codexTestResults argument.");

            var filter = new Filter
            {
                testMode = TestMode.EditMode,
                assemblyNames = new[] { assemblyName },
                groupNames = string.IsNullOrWhiteSpace(groupRegex) ? null : new[] { groupRegex }
            };

            var executionSettings = new ExecutionSettings(filter)
            {
                runSynchronously = true
            };

            var api = ScriptableObject.CreateInstance<TestRunnerApi>();
            var callbacks = new CallbackSink();
            api.RegisterCallbacks(callbacks);

            Debug.Log($"Executing batch tests: assembly={assemblyName} groupRegex={groupRegex ?? "<none>"}");
            api.Execute(executionSettings);

            if (callbacks.Result == null)
                throw new InvalidOperationException("No test result was reported by TestRunnerApi.");

            int total = callbacks.Result.PassCount + callbacks.Result.FailCount + callbacks.Result.SkipCount + callbacks.Result.InconclusiveCount;
            TestRunnerApi.SaveResultToFile(callbacks.Result, resultsPath);

            if (total == 0)
                ExitWithCode(4, "Test run completed with zero discovered tests.");
            if (callbacks.Result.FailCount > 0)
                ExitWithCode(3, $"Test run reported failures. failed={callbacks.Result.FailCount}");

            ExitWithCode(0, $"Test run completed successfully. total={total}");
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
            ExitWithCode(2, ex.Message);
        }
    }

    private static string GetArgumentValue(string argumentName)
    {
        string[] args = Environment.GetCommandLineArgs();
        for (int argumentIndex = 0; argumentIndex < args.Length - 1; ++argumentIndex)
        {
            if (args[argumentIndex] == argumentName)
                return args[argumentIndex + 1];
        }

        return null;
    }

    private static void ExitWithCode(int exitCode, string message)
    {
        Debug.Log(message);
        EditorApplication.Exit(exitCode);
    }
}
