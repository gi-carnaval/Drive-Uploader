using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using DriveUploader.Models;

namespace DriveUploader
{
  public class QueueService
  {
    private readonly Config _cfg;
    private readonly Persistence _persistence;

    private List<QueueItem> _queue;
    private Dictionary<string, UploadedItem> _uploaded;

    public QueueService(Config cfg, Persistence persistence)
    {
      _cfg = cfg;
      _persistence = persistence;
      _queue = _persistence.ReadQueue();
      _uploaded = _persistence.ReadUploaded();
    }

    public async Task EnqueueExistingFilesAsync()
    {
      var files = Directory.EnumerateFiles(_cfg.WatchFolder)
          .Where(f => IsAllowedExt(f)).ToList();

      foreach (var f in files)
      {
        await EnqueueFileAsync(f);
      }
    }
    private static bool IsAllowedExt(string path)
    {
      var ext = Path.GetExtension(path).ToLowerInvariant();
      return ext == ".jpg" || ext == ".jpeg" || ext == ".png";
    }

    public List<QueueItem> GetQueueSnapshot() => _queue.ToList();

    public async Task EnqueueFileAsync(string filePath)
    {
      try
      {
        var abs = Path.GetFullPath(filePath);
        if (!File.Exists(abs)) return;

        var hash = await FileHash.ComputeSha1Async(abs);
        if (_uploaded.ContainsKey(hash))
        {
          Console.WriteLine("[SKIP] já enviado: " + Path.GetFileName(abs));
          return;
        }

        if (_queue.Any(q => q.Hash == hash))
        {
          Console.WriteLine("[SKIP] já na fila: " + Path.GetFileName(abs));
          return;
        }

        var stat = new FileInfo(abs);
        var item = new QueueItem
        {
          Hash = hash,
          FilePath = abs,
          Retries = 0,
          Mtime = (long)stat.LastWriteTimeUtc.Subtract(DateTime.UnixEpoch).TotalMilliseconds
        };

        _queue.Add(item);
        _persistence.WriteQueue(_queue);
        Console.WriteLine("[ENQUEUE] " + Path.GetFileName(abs));
      }
      catch (Exception ex)
      {
        Console.Error.WriteLine($"Erro ao enfileirar {filePath}: {ex.Message}");
      }
    }
  }
}