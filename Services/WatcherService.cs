using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace DriveUploader
{
  public class WatcherService : IDisposable
  {
    private readonly FileSystemWatcher _watcher;
    private readonly QueueService _queueService;
    private readonly Config _cfg;

    public WatcherService(Config cfg, QueueService queueService)
    {
      _cfg = cfg;
      _queueService = queueService;

      _watcher = new FileSystemWatcher(cfg.WatchFolder)
      {
        Filter = "*.*",
        IncludeSubdirectories = false,
        EnableRaisingEvents = false
      };

      // Created event fires when file is created (might still be copying)
      _watcher.Created += OnCreated;
      _watcher.Error += (s, e) => Console.Error.WriteLine("[WATCH ERROR] " + e.GetException()?.Message);
    }

    public void Start()
    {
      _watcher.EnableRaisingEvents = true;
      Console.WriteLine("Watcher iniciado em " + _cfg.WatchFolder);
    }
    private void OnCreated(object sender, FileSystemEventArgs e)
    {
      // Debounce/async fire-and-forget
      _ = Task.Run(async () =>
      {
        try
        {
          var ext = Path.GetExtension(e.FullPath).ToLowerInvariant();
          if (ext != ".jpg" && ext != ".jpeg" && ext != ".png") return;

          Console.WriteLine("[WATCH] novo arquivo detectado: " + Path.GetFileName(e.FullPath));
          // Wait for file to stabilize
          var ok = await WaitForFileCompleteAsync(e.FullPath, stabilityMs: 1000, maxWaitMs: 30000);
          if (!ok)
          {
            Console.WriteLine("[SKIP] arquivo nao estabilizou: " + e.FullPath);
            return;
          }

          await _queueService.EnqueueFileAsync(e.FullPath);
        }
        catch (Exception ex)
        {
          Console.Error.WriteLine("[WATCH HANDLER ERROR] " + ex.Message);
        }
      });
    }

    private async Task<bool> WaitForFileCompleteAsync(string filePath, int stabilityMs = 1000, int maxWaitMs = 30_000)
    {
      var start = DateTime.UtcNow;
      long lastSize = -1;
      while ((DateTime.UtcNow - start).TotalMilliseconds < maxWaitMs)
      {
        try
        {
          var fi = new FileInfo(filePath);
          var size = fi.Length;
          if (size == lastSize) return true;
          lastSize = size;
        }
        catch
        {
          // file may not be present yet
        }
        await Task.Delay(stabilityMs);
      }
      return false;
    }

    public void Dispose()
    {
      _watcher.Dispose();
    }
  }
}