using Microsoft.Azure.Storage;
using Microsoft.Azure.Storage.Blob;
using Newtonsoft.Json;
using System;
using System.Text;
using System.Threading.Tasks;

namespace Petronas.Domain.Helpers
{
    public class AzureBlobStorageThrottle
    {
        private readonly CloudBlobContainer _blobContainer;
        private readonly TimeSpan _expiryDuration; // Expiry duration for tracking requests

        public AzureBlobStorageThrottle(string containerName, TimeSpan expiryDuration)
        {
            var storageAccount = CloudStorageAccount.Parse(System.Configuration.ConfigurationManager.AppSettings["StorageConnectionString"]);
            var blobClient = storageAccount.CreateCloudBlobClient();
            _blobContainer = blobClient.GetContainerReference(containerName);
            _blobContainer.CreateIfNotExistsAsync().Wait();
            _expiryDuration = expiryDuration;
        }

        public async Task<bool> IsThrottledAsync(string key, int maxRequests)
        {
            var blockBlob = _blobContainer.GetBlockBlobReference(key);

            if (await blockBlob.ExistsAsync())
            {
                string json = await blockBlob.DownloadTextAsync();
                var requestLog = JsonConvert.DeserializeObject<RequestLog>(json);

                // 🔹 Reset the count if the expiry time has passed
                if (requestLog.Expiry < DateTime.UtcNow)
                {
                    requestLog.RequestCount = 1; // Reset count
                    requestLog.Expiry = DateTime.UtcNow.Add(_expiryDuration); // Extend expiry
                }
                else
                {
                    requestLog.RequestCount++;
                }

                await SaveAsync(key, requestLog);

                if (requestLog.RequestCount > maxRequests)
                    return true;
            }
            else
            {
                var newLog = new RequestLog { RequestCount = 1, Expiry = DateTime.UtcNow.Add(_expiryDuration) };
                await SaveAsync(key, newLog);
            }

            return false;
        }

        private async Task SaveAsync(string key, RequestLog log)
        {
            var blockBlob = _blobContainer.GetBlockBlobReference(key);
            string json = JsonConvert.SerializeObject(log);
            await blockBlob.UploadTextAsync(json, Encoding.UTF8, null, null, null);
        }

        public async Task CleanupExpiredRequestsAsync()
        {
            BlobContinuationToken token = null;
            do
            {
                var resultSegment = await _blobContainer.ListBlobsSegmentedAsync(null, token);
                token = resultSegment.ContinuationToken;

                foreach (var blob in resultSegment.Results)
                {
                    if (blob is CloudBlockBlob blockBlob)
                    {
                        string json = await blockBlob.DownloadTextAsync();
                        var requestLog = JsonConvert.DeserializeObject<RequestLog>(json);

                        if (requestLog.Expiry < DateTime.UtcNow)
                            await blockBlob.DeleteIfExistsAsync();
                    }
                }
            } while (token != null);
        }

        private class RequestLog
        {
            public int RequestCount { get; set; }
            public DateTime Expiry { get; set; }
        }
    }
}
