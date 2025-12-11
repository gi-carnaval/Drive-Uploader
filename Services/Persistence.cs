using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using DriveUploader.Models;

namespace DriveUploader
{
  public class Persistence
  {
    private readonly Config _cfg;
    private readonly JsonSerializerOptions _opts = new JsonSerializerOptions { WriteIndented = true };

    public Persistence(Config cfg)
    {
      _cfg = cfg;
    }

    public List<QueueItem> ReadQueue()
    {
      try
      {
        if (!File.Exists(_cfg.QueueFile)) return new List<QueueItem>();
        var json = File.ReadAllText(_cfg.QueueFile);
        return JsonSerializer.Deserialize<List<QueueItem>>(json, _opts) ?? new List<QueueItem>();
      }
      catch (Exception ex)
      {
        Console.WriteLine($"Error reading queue file: {ex.Message}");
        return new List<QueueItem>();
      }
    }

    public Dictionary<string, UploadedItem> ReadUploaded()
    {
      try
      {
        if (!File.Exists(_cfg.UploadedFile)) return new Dictionary<string, UploadedItem>();
        var json = File.ReadAllText(_cfg.UploadedFile);
        return JsonSerializer.Deserialize<Dictionary<string, UploadedItem>>(json, _opts) ?? new Dictionary<string, UploadedItem>();
      }
      catch (Exception ex)
      {
        Console.WriteLine($"Error reading uploaded file: {ex.Message}");
        return new Dictionary<string, UploadedItem>();
      }
    }

    private void AtomicWrite(string path, string content)
    {
      var tmp = path + ".tmp";
      File.WriteAllText(tmp, content);
      File.Move(tmp, path, true);
    }

    public void WriteQueue(List<QueueItem> queue)
    {
      try
      {
        var json = JsonSerializer.Serialize(queue, _opts);
        AtomicWrite(_cfg.QueueFile, json);
      }
      catch (Exception ex)
      {
        Console.Error.WriteLine($"Erro gravando queue.json: {ex.Message}");
      }
    }

    public void WriteUploaded(Dictionary<string, UploadedItem> uploaded)
    {
      try
      {
        var json = JsonSerializer.Serialize(uploaded, _opts);
        AtomicWrite(_cfg.UploadedFile, json);
      }
      catch (Exception ex)
      {
        Console.Error.WriteLine($"Erro gravando uploaded.json: {ex.Message}");
      }
    }
  }
}