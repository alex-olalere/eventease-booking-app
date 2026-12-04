//Code adapted from materials provided by:
//Lecturer: Farshida wania
//Course: CLDV6211 - Cloud development
//Semester: 1

//Modification made:
//-changed method structure of uploadimageasync method to take in 2 arguments
//- Added few codes
using Azure.Storage.Blobs;

namespace EventEaseWebApp.Services
{
    public class AzureBlobService
    {
        private readonly BlobServiceClient _serviceClient;
        public AzureBlobService(string connectionString)
        {
            _serviceClient = new BlobServiceClient(connectionString);
        }   
        public async Task<string> UploadImageAsync(IFormFile file, string containerName)
        {
            var containerClient = _serviceClient.GetBlobContainerClient(containerName);
            await containerClient.CreateIfNotExistsAsync();

            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);

            //Get a blob client
            var blobClient = containerClient.GetBlobClient(fileName);

            //Upload the file
            using(var stream = file.OpenReadStream())
            {
                await blobClient.UploadAsync(stream, overwrite: true);
            }
            return blobClient.Uri.ToString();

        }
    }
}
