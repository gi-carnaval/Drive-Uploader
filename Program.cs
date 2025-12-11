using System;
using System.IO;
using System.Threading.Tasks;

namespace DriveUploader
{
  internal class Program
  {
    static async Task<int> Main(string[] args)
    {
      Console.WriteLine("DriveUploader (C#) starting...");

      var cfg = Config.Load();

      Directory.CreateDirectory(cfg.WatchFolder);
      Directory.CreateDirectory(cfg.LogFolder);

      var persistence = new Persistence(cfg);
      var queueService = new QueueService(cfg, persistence);
      var watcher = new WatcherService(cfg, queueService);

      await queueService.EnqueueExistingFilesAsync();

      watcher.Start();

      Console.WriteLine("Watcher started. Press Ctrl+C to exit.");

      var exitTcs = new TaskCompletionSource();
      Console.CancelKeyPress += (s, e) =>
      {
        e.Cancel = true;
        exitTcs.SetResult();
      };

      await exitTcs.Task;
      Console.WriteLine("Exiting...");
      watcher.Dispose();
      return 0;
    }
  }
}