using MediaManager.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaManager
{
    class ImageFile
    {
        public string FileName;       // original filename
        public int? ImageId;           // extracted numeric part, e.g., 1 for IMG_01
        public DateTime? Timestamp;   // null if missing
        public string NewFileName;    // filled after interpolation
    }

    internal class HybridTimestampAssigner(ILogger logger)
    {
        private readonly ILogger log = logger ?? throw new ArgumentNullException(nameof(logger));



        public void Run()
        {
            List<ImageFile> images = new List<ImageFile>();

            // Get all .jpg files from a folder
            string folderPath = @"C:\Users\User\Downloads\test folder three";
            string[] files = Directory.GetFiles(folderPath, "*.jpg");

            // Optional: just the file names without the path
            string[] fileNames = files.Select(f => Path.GetFileName(f)).ToArray();

            foreach (string fileName in fileNames)
            {
                ImageFile img = new ImageFile
                {
                    FileName = fileName,
                    ImageId = ExtractImageId(fileName),
                    Timestamp = ExtractTimestamp(fileName)
                };
                images.Add(img);
            }



            // sort by numeric ID to preserve sequence order
            images = images.Where(x => x.ImageId.HasValue).ToList();
            images.Sort((a, b) => a.ImageId.Value.CompareTo(b.ImageId.Value));


            // apply timestamp assignment using the hybrid rule
            TimeSpan OFFSET = TimeSpan.FromMinutes(1);
            TimeSpan THRESHOLD = TimeSpan.FromHours(24);
            AssignTimestamps(images, OFFSET, THRESHOLD);

            // rename files
            RenameFiles(folderPath, images);

            ;
        }

        private void AssignTimestamps(List<ImageFile> images, TimeSpan offset, TimeSpan threshold)
        {
            log.Log($"Assigning timestamps...", LogLevel.Info);

            int lastKnownIndex = -1;
            DateTime lastKnownTimestamp = DateTime.MinValue;

            for (int i = 0; i < images.Count; i++)
            {
                if (images[i].Timestamp.HasValue)
                {
                    lastKnownIndex = i;
                    lastKnownTimestamp = images[i].Timestamp.Value;
                    log.Log($"Found known timestamp at index {i} ({images[i].FileName} → {lastKnownTimestamp}).", LogLevel.Verbose);
                    continue;
                }

                // Find the next image that has a timestamp
                int nextKnownIndex = images.FindIndex(i + 1, x => x.Timestamp.HasValue);
                // -1 when there is no next timestamp, meaning we are at the end
                if (nextKnownIndex == -1)
                {
                    // No next timestamp found → copy last known + small offset
                    for (int j = i; j < images.Count; j++)
                    {
                        // calculate new timestamp and set new file name
                        DateTime newTimestamp = lastKnownTimestamp + offset * (j - lastKnownIndex);
                        images[j].NewFileName = BuildNewFileName(newTimestamp, images[j].FileName);
                        log.Log($"No future timestamp found. Extrapolating for {images[i].FileName}.", LogLevel.Verbose);
                    }                        
                    break;
                }

                // Calculate the time span between known timestamps
                DateTime nextTs = images[nextKnownIndex].Timestamp.Value;
                TimeSpan delta = nextTs - lastKnownTimestamp;
                bool isBoundary = delta > threshold || lastKnownTimestamp.Date != nextTs.Date;
                int nMissing = nextKnownIndex - lastKnownIndex - 1;

                if (isBoundary)
                {
                    // Large or cross-day gap → interpolate across the interval
                    TimeSpan step = TimeSpan.FromTicks(delta.Ticks / (nMissing + 1));
                    log.Log($"Interpolating {nMissing} image(s) across a boundary gap of {delta}.", LogLevel.Verbose);
                    for (int j = 1; j <= nMissing; j++)
                    {
                        // calculate new timestamp and set new file name
                        DateTime newTimestamp = lastKnownTimestamp + TimeSpan.FromTicks(step.Ticks * j);
                        images[lastKnownIndex + j].NewFileName = BuildNewFileName(newTimestamp, images[lastKnownIndex + j].FileName);
                        log.Log($"{images[lastKnownIndex + j].FileName} → {images[lastKnownIndex + j].NewFileName}", LogLevel.Verbose);
                    }
                }
                else
                {
                    // Small gap → copy date and apply incremental offset
                    log.Log($"Assigning {nMissing} image(s) within same session (+{offset} per image).", LogLevel.Verbose);
                    for (int j = 1; j <= nMissing; j++)
                    {
                        // calculate new timestamp and set new file name
                        DateTime newTimestamp = lastKnownTimestamp + offset * j;
                        images[lastKnownIndex + j].NewFileName = BuildNewFileName(newTimestamp, images[lastKnownIndex + j].FileName);
                        log.Log($"{images[lastKnownIndex + j].FileName} → {images[lastKnownIndex + j].NewFileName}", LogLevel.Verbose);
                    }
                }

                // Skip to next known timestamp
                i = nextKnownIndex - 1;
            }
        }

        int? ExtractImageId(string fileName)
        {
            string numberPart = System.Text.RegularExpressions.Regex.Match(fileName, @"IMG_(\d+)").Groups[1].Value;

            if (numberPart == "")
                return null;

            return int.Parse(numberPart);
        }

        DateTime? ExtractTimestamp(string fileName)
        {
            if (System.Text.RegularExpressions.Regex.IsMatch(fileName, @"^\d{8}_\d{6}"))
            {
                string tsPart = fileName.Substring(0, 15);
                return DateTime.ParseExact(tsPart, "yyyyMMdd_HHmmss", null);
            }
            return null;
        }

        private string BuildNewFileName(DateTime timestamp, string originalFileName)
        {
            string formattedTimestamp = timestamp.ToString("yyyyMMdd_HHmmss");

            return $"{formattedTimestamp} {originalFileName}";
        }

        private void RenameFiles(string folderPath, List<ImageFile> images)
        {
            log.Log($"Renaming files...", LogLevel.Info);

            foreach (ImageFile img in images)
            {
                if (string.IsNullOrEmpty(img.NewFileName))
                {
                    log.Log($"Skipping renaming {img.FileName}", LogLevel.Verbose);
                    continue;
                }

                string oldPath = Path.Combine(folderPath, img.FileName);
                string newPath = Path.Combine(folderPath, img.NewFileName);

                try
                {
                    // Check if newPath already exists
                    if (File.Exists(newPath))
                    {
                        log.Log($"File already exists: {newPath}. Skipping.", LogLevel.Error);
                        continue;
                    }

                    File.Move(oldPath, newPath);
                    log.Log($"Renamed: {img.FileName} → {img.NewFileName}", LogLevel.Verbose);
                }
                catch (Exception ex)
                {
                    log.Log($"Failed to rename {img.FileName}: {ex.Message}", LogLevel.Error);
                }
            }
        }
    }
}
