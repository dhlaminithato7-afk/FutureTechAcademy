using Azure.Storage.Blobs;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace FutureTechAcademy.Models
{
    public class BlobService
    {
        private readonly string _connectionString=ConfigurationManager.AppSettings["BlobConnectionString"];
        private readonly string _containername = ConfigurationManager.AppSettings["BlobContainer"];
        public async Task<string> UploadFileAsync(Stream fileStream, string fileName)
        {
            var container = new BlobContainerClient(_connectionString, _containername);

            await container.CreateIfNotExistsAsync();

            var blob = container.GetBlobClient(fileName);

            await blob.UploadAsync(fileStream, overwrite: true);

            return blob.Uri.ToString();
        }
    }
}