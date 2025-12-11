using System;
using System.IO;
using System.Text.Json;

namespace DriveUploader
{
  public class Config
  {
    public string WatchFolder { get; set; } = null!;
    public string LogFolder { get; set; } = null!;
    public string QueueFile { get; set; } = null!;
    public string UploadedFile { get; set; } = null!;
    public int BatchSize { get; set; }
    public int Concurrency { get; set; }
    public int MaxRetries { get; set; }
    public string DriveFolderId { get; set; } = null!;
    public string ServiceAccountFile { get; set; } = null!;

    public static Config Load()
    {
      var baseDir = AppContext.BaseDirectory;
      var jsonPath = Path.Combine(baseDir, "config.json");

      Config cfg;

      if (File.Exists(jsonPath))
      {
        var json = File.ReadAllText(jsonPath);
        cfg = JsonSerializer.Deserialize<Config>(json) ?? new Config();
      }
      else
      {
        cfg = new Config
        {
          WatchFolder = Path.Combine(baseDir, "watch"),
          LogFolder = Path.Combine(baseDir, "uploader-logs"),
          DriveFolderId = "root",
          ServiceAccountFile = Path.Combine(baseDir, "service-account.json"),
          BatchSize = 10,
          Concurrency = 3,
          MaxRetries = 5
        };

        var template = JsonSerializer.Serialize(cfg, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(jsonPath, template);
      }

      cfg.WatchFolder = Environment.GetEnvironmentVariable("WATCH_FOLDER") ?? cfg.WatchFolder;
      cfg.LogFolder = Environment.GetEnvironmentVariable("LOG_FOLDER") ?? cfg.LogFolder;
      cfg.DriveFolderId = Environment.GetEnvironmentVariable("DRIVE_FOLDER_ID") ?? cfg.DriveFolderId;
      cfg.ServiceAccountFile = Environment.GetEnvironmentVariable("SERVICE_ACCOUNT_FILE") ?? cfg.ServiceAccountFile;

      if (int.TryParse(Environment.GetEnvironmentVariable("BATCH_SIZE"), out var b)) cfg.BatchSize = b;
      if (int.TryParse(Environment.GetEnvironmentVariable("CONCURRENCY"), out var c)) cfg.Concurrency = c;
      if (int.TryParse(Environment.GetEnvironmentVariable("MAX_RETRIES"), out var r)) cfg.MaxRetries = r;

      Directory.CreateDirectory(cfg.WatchFolder);
      Directory.CreateDirectory(cfg.LogFolder);

      cfg.QueueFile = Path.Combine(cfg.LogFolder, "queue.json");
      cfg.UploadedFile = Path.Combine(cfg.LogFolder, "uploaded.json");

      return cfg;
    }
  }
}