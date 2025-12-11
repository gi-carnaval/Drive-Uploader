using System;

namespace DriveUploader.Models
{
  public class UploadedItem
  {
    public string DriveId { get; set; } = "";
    public string Name { get; set; } = "";
    public string Link { get; set; } = "";
    public DateTime Time { get; set; }
    public long Size { get; set; }
  }
}