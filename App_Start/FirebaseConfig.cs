using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using System;
using System.IO;
using System.Web.Hosting;

public class FirebaseConfig
{
    public static void Initialize()
    {
        if (FirebaseApp.DefaultInstance != null)
            return;

        var path = HostingEnvironment.MapPath("~/App_Data/firebase-adminsdk.json");

        if (string.IsNullOrEmpty(path) || !File.Exists(path))
        {
            throw new Exception("Firebase JSON file NOT FOUND at: " + path);
        }

        FirebaseApp.Create(new AppOptions()
        {
            Credential = GoogleCredential.FromFile(path)
        });
    }
}