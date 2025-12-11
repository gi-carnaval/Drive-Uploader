using System;
using System.IO;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace DriveUploader
{
  public static class FileHash
  {
    public static async Task<string> ComputeSha1Async(string path)
    {
      using var stream = File.OpenRead(path);
      using var sha1 = SHA1.Create();
      var hash = await sha1.ComputeHashAsync(stream);
      return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
    }
  }
}