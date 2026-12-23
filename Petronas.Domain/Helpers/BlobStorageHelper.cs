using Microsoft.Azure;
using Microsoft.Azure.Storage;
using Microsoft.Azure.Storage.Blob;
using Microsoft.Azure.Storage.RetryPolicies;
using System;
using System.Threading.Tasks;

namespace Petronas.Domain.Helpers
{
    public static class BlobStorageHelper
    {
        public static async Task<bool> CreateStorageBlobAsync(Guid? referenceId, Guid attachmentId, byte[] samplePagedata)
        {
            try
            {
                if (referenceId == null)
                {
                    referenceId = Guid.Empty;
                }
                string containerName = "uauc-attachment-" + referenceId;

                // Retrieve storage account information from connection string
                CloudStorageAccount storageAccount = CreateStorageAccountFromConnectionString();

                // Create a blob client for interacting with the blob service.
                CloudBlobClient blobClient = storageAccount.CreateCloudBlobClient();

                // Create a container for organizing blobs within the storage account.
                //Console.WriteLine("1. Creating Container");
                CloudBlobContainer container = blobClient.GetContainerReference(containerName);
                try
                {
                    // The call below will fail if the sample is configured to use the storage emulator in the connection string, but 
                    // the emulator is not running.
                    // Change the retry policy for this call so that if it fails, it fails quickly.
                    BlobRequestOptions requestOptions = new BlobRequestOptions() { RetryPolicy = new NoRetry() };
                    await container.CreateIfNotExistsAsync(requestOptions, null);
                }
                catch (StorageException)
                {
                    //Console.WriteLine("If you are running with the default connection string, please make sure you have started the storage emulator. Press the Windows key and type Azure Storage to select and run it from the list of applications - then restart the sample.");
                    //Console.ReadLine();
                    //throw;
                    return false;
                }

                // To view the uploaded blob in a browser, you have two options. The first option is to use a Shared Access Signature (SAS) token to delegate 
                // access to the resource. See the documentation links at the top for more information on SAS. The second approach is to set permissions 
                // to allow public access to blobs in this container. Uncomment the line below to use this approach. Then you can view the image 
                // using: https://[InsertYourStorageAccountNameHere].blob.core.windows.net/democontainer/HelloWorld.png
                // await container.SetPermissionsAsync(new BlobContainerPermissions { PublicAccess = BlobContainerPublicAccessType.Blob });

                // Upload a BlockBlob to the newly created container
                Console.WriteLine("2. Uploading BlockBlob");
                CloudBlockBlob blockBlob = container.GetBlockBlobReference(attachmentId.ToString());

                // Set the blob's content type so that the browser knows to treat it as an image.
                if (samplePagedata != null)
                {
                    await blockBlob.UploadFromByteArrayAsync(samplePagedata, 0, samplePagedata.Length);
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static bool CreateStorageBlob(Guid? referenceId, Guid attachmentId, byte[] samplePagedata)
        {
            try
            {
                if (referenceId == null)
                {
                    referenceId = Guid.Empty;
                }
                string containerName = "uauc-attachment-" + referenceId;

                // Retrieve storage account information from connection string
                CloudStorageAccount storageAccount = CreateStorageAccountFromConnectionString();

                // Create a blob client for interacting with the blob service.
                CloudBlobClient blobClient = storageAccount.CreateCloudBlobClient();

                // Create a container for organizing blobs within the storage account.
                //Console.WriteLine("1. Creating Container");
                CloudBlobContainer container = blobClient.GetContainerReference(containerName);
                try
                {
                    // The call below will fail if the sample is configured to use the storage emulator in the connection string, but 
                    // the emulator is not running.
                    // Change the retry policy for this call so that if it fails, it fails quickly.
                    BlobRequestOptions requestOptions = new BlobRequestOptions() { RetryPolicy = new NoRetry() };
                    container.CreateIfNotExists(requestOptions, null);
                }
                catch (StorageException)
                {
                    //Console.WriteLine("If you are running with the default connection string, please make sure you have started the storage emulator. Press the Windows key and type Azure Storage to select and run it from the list of applications - then restart the sample.");
                    //Console.ReadLine();
                    //throw;
                    return false;
                }

                // To view the uploaded blob in a browser, you have two options. The first option is to use a Shared Access Signature (SAS) token to delegate 
                // access to the resource. See the documentation links at the top for more information on SAS. The second approach is to set permissions 
                // to allow public access to blobs in this container. Uncomment the line below to use this approach. Then you can view the image 
                // using: https://[InsertYourStorageAccountNameHere].blob.core.windows.net/democontainer/HelloWorld.png
                // await container.SetPermissionsAsync(new BlobContainerPermissions { PublicAccess = BlobContainerPublicAccessType.Blob });

                // Upload a BlockBlob to the newly created container
                Console.WriteLine("2. Uploading BlockBlob");
                CloudBlockBlob blockBlob = container.GetBlockBlobReference(attachmentId.ToString());

                // Set the blob's content type so that the browser knows to treat it as an image.
                if (samplePagedata != null)
                {
                    blockBlob.UploadFromByteArray(samplePagedata, 0, samplePagedata.Length);
                }
                return true;
            }
            catch
            {
                return false;
            }
        }
        public static async Task ListStorageBlobAsync(Guid? referenceId)
        {
            if (referenceId == null)
            {
                referenceId = Guid.Empty;
            }
            string containerName = "uauc-attachment-" + referenceId;

            // Retrieve storage account information from connection string
            CloudStorageAccount storageAccount = CreateStorageAccountFromConnectionString();

            // Create a blob client for interacting with the blob service.
            CloudBlobClient blobClient = storageAccount.CreateCloudBlobClient();

            // Create a container for organizing blobs within the storage account.
            //Console.WriteLine("1. Creating Container");
            CloudBlobContainer container = blobClient.GetContainerReference(containerName);
            try
            {
                // The call below will fail if the sample is configured to use the storage emulator in the connection string, but 
                // the emulator is not running.
                // Change the retry policy for this call so that if it fails, it fails quickly.
                BlobRequestOptions requestOptions = new BlobRequestOptions() { RetryPolicy = new NoRetry() };
                await container.CreateIfNotExistsAsync(requestOptions, null);
            }
            catch (StorageException)
            {
                Console.WriteLine("If you are running with the default connection string, please make sure you have started the storage emulator. Press the Windows key and type Azure Storage to select and run it from the list of applications - then restart the sample.");
                Console.ReadLine();
                throw;
            }

            //Console.WriteLine("3. List Blobs in Container");
            BlobContinuationToken token = null;
            do
            {
                BlobResultSegment resultSegment = await container.ListBlobsSegmentedAsync(token);
                token = resultSegment.ContinuationToken;
                foreach (IListBlobItem blob in resultSegment.Results)
                {
                    // Blob type will be CloudBlockBlob, CloudPageBlob or CloudBlobDirectory
                    Console.WriteLine("{0} (type: {1}", blob.Uri, blob.GetType());
                }
            }
            while (token != null);
        }

        public static byte[] GetItemFromAzureStorage(Guid? referenceId, Guid attachmentId)
        {
            try
            {
                if (referenceId == null)
                {
                    referenceId = Guid.Empty;
                }
                string containerName = "uauc-attachment-" + referenceId;

                // Retrieve storage account information from connection string
                CloudStorageAccount storageAccount = CreateStorageAccountFromConnectionString();

                // Create a blob client for interacting with the blob service.
                CloudBlobClient blobClient = storageAccount.CreateCloudBlobClient();

                // Create a container for organizing blobs within the storage account.
                //Console.WriteLine("1. Creating Container");
                CloudBlobContainer container = blobClient.GetContainerReference(containerName);

                CloudBlockBlob blockBlob = container.GetBlockBlobReference(attachmentId.ToString());
                blockBlob.FetchAttributes();
                long fileByteLength = blockBlob.Properties.Length;
                byte[] fileContent = new byte[fileByteLength];
                for (int i = 0; i < fileByteLength; i++)
                {
                    fileContent[i] = 0x20;
                }
                blockBlob.DownloadToByteArray(fileContent, 0);
                return fileContent;
            }
            catch
            {
                return null;
            }

        }

        public static CloudStorageAccount CreateStorageAccountFromConnectionString()
        {
            CloudStorageAccount storageAccount;
            const string Message = "Invalid storage account information provided. Please confirm the AccountName and AccountKey are valid in the app.config file - then restart the sample.";

            try
            {
                storageAccount = CloudStorageAccount.Parse(CloudConfigurationManager.GetSetting("StorageConnectionString"));
            }
            catch (FormatException)
            {
                Console.WriteLine(Message);
                Console.ReadLine();
                throw;
            }
            catch (ArgumentException)
            {
                Console.WriteLine(Message);
                Console.ReadLine();
                throw;
            }

            return storageAccount;
        }
    }
}
