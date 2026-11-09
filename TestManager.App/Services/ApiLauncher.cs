using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace TestManager.App.Services;

public class ApiLauncher
{
    private const string BaseUrl = "http://localhost:5091";

    private Process? process;

    public string? Error { get; private set; }

    public async Task<bool> EnsureRunningAsync()
    {
        if (await IsAliveAsync())
            return true;

        var exe = FindApiExecutable();
        if (exe is null)
        {
            Error = "не знайдено TestManager.Api.exe (спершу зберіть рішення)";
            return false;
        }

        try
        {
            process = Process.Start(new ProcessStartInfo
            {
                FileName = exe,
                Arguments = $"--urls {BaseUrl} --parent-pid {Environment.ProcessId}",
                WorkingDirectory = Path.GetDirectoryName(exe)!,
                UseShellExecute = false,
                CreateNoWindow = true
            });
        }
        catch (Exception ex)
        {
            Error = ex.Message;
            return false;
        }

        for (var attempt = 0; attempt < 30; attempt++)
        {
            if (process is { HasExited: true })
            {
                Error = "Api одразу завершився (перевірте MySQL і змінну TESTMANAGER_DB)";
                return false;
            }

            if (await IsAliveAsync())
                return true;

            await Task.Delay(500);
        }

        Error = "Api не відповів за 15 секунд";
        return false;
    }

    public void Stop()
    {
        try
        {
            if (process is { HasExited: false })
                process.Kill(entireProcessTree: true);
        }
        catch
        {
            
        }
    }

    private static async Task<bool> IsAliveAsync()
    {
        try
        {
            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(1) };
            var response = await http.GetAsync($"{BaseUrl}/health");
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    private static string? FindApiExecutable()
    {
        var packaged = Path.Combine(AppContext.BaseDirectory, "api", "TestManager.Api.exe");
        if (File.Exists(packaged))
            return packaged;

        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            var apiBin = Path.Combine(dir.FullName, "TestManager.Api", "bin");
            if (Directory.Exists(apiBin))
            {
                return Directory
                    .EnumerateFiles(apiBin, "TestManager.Api.exe", SearchOption.AllDirectories)
                    .OrderByDescending(File.GetLastWriteTimeUtc)
                    .FirstOrDefault();
            }

            dir = dir.Parent;
        }

        return null;
    }
}