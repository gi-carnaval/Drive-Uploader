using System;

namespace DriveUploader.Models
{
  public class QueueItem
  {
    public string Hash { get; set; } = "";
    public string FilePath { get; set; } = "";
    public int Retries { get; set; } = 0;
    public long Mtime { get; set; } = 0;
    public long? NextTry { get; set; } = null;
  }
}