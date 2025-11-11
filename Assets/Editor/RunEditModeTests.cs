#if UNITY_EDITOR
using System;
using System.IO;
using System.Reflection;
using UnityEngine;
using UnityEditor;
using UnityEditor.TestTools.TestRunner.Api;

public class RunEditModeTests : ICallbacks
{
    private static string _artifacts, _logsDir, _resultsDir, _resultsJson, _resultsNdjson;
    private static int _total, _passed, _failed, _skipped, _inconclusive;

    public static void Run()
    {
        var project = Directory.GetCurrentDirectory();
        _artifacts   = Path.Combine(project, "Artifacts");
        _logsDir     = Path.Combine(_artifacts, "Logs");
        _resultsDir  = Path.Combine(_artifacts, "TestResults");
        Directory.CreateDirectory(_logsDir);
        Directory.CreateDirectory(_resultsDir);

        _resultsJson   = Path.Combine(_resultsDir, "editmode-results.json");
        _resultsNdjson = Path.Combine(_resultsDir, "editmode-tests.ndjson"); // 1 line per test, includes stack

        // fresh NDJSON
        if (File.Exists(_resultsNdjson)) File.Delete(_resultsNdjson);

        var api = ScriptableObject.CreateInstance<TestRunnerApi>();
        api.RegisterCallbacks(new RunEditModeTests());

        var filter = new Filter { testMode = TestMode.EditMode };
        api.Execute(new ExecutionSettings(filter) { runSynchronously = true });
    }

    // ---- ICallbacks ----
    public void RunStarted(ITestAdaptor testsToRun) { }
    public void TestStarted(ITestAdaptor test) { }

    public void TestFinished(ITestResultAdaptor r)
    {
        if (r == null || r.HasChildren) return; // count leaf tests only
        _total++;

        // Status across Unity versions
        string status = GetProp(r, "TestStatus") ?? GetProp(r, "ResultState") ?? "Unknown";
        string fullname = GetProp(r, "FullName") ?? GetProp(r, "Name") ?? "(unknown)";
        string message  = GetProp(r, "Message") ?? "";
        string stack    = GetProp(r, "StackTrace") ?? "";

        switch (status)
        {
            case "Passed":       _passed++; break;
            case "Failed":       _failed++; break;
            case "Skipped":      _skipped++; break;
            case "Inconclusive": _inconclusive++; break;
        }

        AppendNdjson($"{{\"event\":\"test\",\"name\":\"{Esc(fullname)}\",\"status\":\"{Esc(status)}\",\"message\":\"{Esc(message)}\",\"stack\":\"{Esc(stack)}\"}}");
    }

    public void RunFinished(ITestResultAdaptor root)
    {
        using (var sw = new StreamWriter(_resultsJson, false))
        {
            sw.Write("{");
            sw.Write($"\"summary\":{{\"total\":{_total},\"passed\":{_passed},\"failed\":{_failed},\"skipped\":{_skipped},\"inconclusive\":{_inconclusive}}}");
            sw.Write("}");
        }

        // Also copy Unity’s built-in NUnit XML (has full stacks) into Artifacts
        try
        {
            var builtinXml = Path.Combine(Application.persistentDataPath, "TestResults.xml");
            var dest = Path.Combine(_resultsDir, "editmode-results.xml");
            if (File.Exists(builtinXml))
            {
                File.Copy(builtinXml, dest, overwrite: true);
            }
        }
        catch (Exception e)
        {
            AppendNdjson($"{{\"event\":\"warning\",\"note\":\"Could not copy NUnit XML\",\"error\":\"{Esc(e.Message)}\"}}");
        }

        EditorApplication.Exit(_failed > 0 ? 2 : 0);
    }

    // ---- helpers ----
    private static string GetProp(object obj, string name)
    {
        try
        {
            var p = obj.GetType().GetProperty(name, BindingFlags.Public | BindingFlags.Instance);
            var v = p?.GetValue(obj, null);
            // Some Unity versions nest ResultState with a Status property
            if (v != null && name == "ResultState")
            {
                var sp = v.GetType().GetProperty("Status");
                var sv = sp?.GetValue(v, null);
                if (sv != null) return sv.ToString();
            }
            return v?.ToString();
        }
        catch { return null; }
    }

    private static string Esc(string s) =>
        (s ?? "").Replace("\\","\\\\").Replace("\"","\\\"").Replace("\r"," ").Replace("\n"," ");

    private static void AppendNdjson(string line)
    {
        using (var sw = new StreamWriter(_resultsNdjson, append: true)) sw.WriteLine(line);
    }
}
#endif
