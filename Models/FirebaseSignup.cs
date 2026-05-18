using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Azure.Identity;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Blobs.Specialized;

namespace FutureTechAcademy.Models
{
    public class FirebaseSignup
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}