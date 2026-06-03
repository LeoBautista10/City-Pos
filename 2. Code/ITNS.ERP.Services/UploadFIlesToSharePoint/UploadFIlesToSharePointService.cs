using System;
using System.IO;
using System.Security;
using Microsoft.SharePoint.Client;

namespace ITNS.ERP.Services.UploadFIlesToSharePointService
{
    #region Interfaces
    public interface IUploadFIlesToSharePoint
    {
        bool UploadFile( string PathFile, string SharePointSite, string UserName, string Password);
        bool UploadFolderFiles(string PathFile, string SharePointSite, string UserName, string Password);
    }
    #endregion

    #region Services

    public class UploadFIlesToSharePointService : IUploadFIlesToSharePoint
    {
        public bool UploadFile(string PathFile,string SharePointSite , string UserName, string Password)
        {

            //Uri targetWeb = new Uri("https://contoso.sharepoint.com");
            //string targetRealm = TokenHelper.GetRealmFromTargetUrl(targetWeb);
            //var responseToken = TokenHelper.GetAppOnlyAccessToken(TokenHelper.SharePointPrincipal, targetWeb.Authority, targetRealm);
            //ClientContext clientContext = TokenHelper.GetClientContextWithAccessToken(targetWeb.ToString(), responseToken.AccessToken);


            //using (ClientContext clientContext = new ClientContext("https://landmfoods.sharepoint.com/sites/AzulSync"))
            //{
            //    SecureString passWord = new SecureString();

            //    foreach (char c in Password.ToCharArray()) passWord.AppendChar(c);

            //    clientContext.Credentials = new SharePointOnlineCredentials(UserName, passWord);

            //    Web web = clientContext.Web;

            //    clientContext.Load(web);

            //    clientContext.ExecuteQuery();

            //    Console.WriteLine(web.Title);

            //    Console.ReadLine();
            //}


            ////using (ClientContext clientContext = new ClientContext(SharePointSite))
            ////{
            ////    SecureString pass = new SecureString();
            ////    foreach (char ch in Password)
            ////    {
            ////        pass.AppendChar(ch);
            ////    }
            ////    clientContext.Credentials = new SharePointOnlineCredentials(UserName, pass);
            ////    Web web = clientContext.Web;
            ////    clientContext.Load(web, w => w.ServerRelativeUrl);
            ////    //clientContext.Load(web);
            ////    clientContext.ExecuteQuery();

            ////    Console.WriteLine(web.Title);

            ////    Folder targetFolder = web.GetFolderByServerRelativeUrl(web.ServerRelativeUrl  + "TestUpload");
            ////    //clientContext.ExecuteQuery();

            ////    //if (!string.IsNullOrWhiteSpace("a"))
            ////    //{
            ////    //    CreateFolder(clientContext.Web, "/sites/AzulSync/", "TestUpload");
            ////    //}
            ////    //clientContext.ExecuteQuery();

            ////    var fileCreationInfo = new FileCreationInformation
            ////    {
            ////        Content = System.IO.File.ReadAllBytes(PathFile),
            ////        Overwrite = true,
            ////        Url = Path.GetFileName(PathFile)
            ////    };


            ////    string barRootFolderRelativeUrl = "/Apps/TestUpload";
            ////    //Folder uploadFolderUrl = web.GetFolderByServerRelativeUrl(barRootFolderRelativeUrl);

            ////    //var targetFolder = clientContext.Web.GetFolderByServerRelativeUrl(barRootFolderRelativeUrl);
            ////    var uploadFile = targetFolder.Files.Add(fileCreationInfo);
            ////    clientContext.Load(uploadFile);
            ////    clientContext.ExecuteQuery();

            ////}

            //using (FileStream fs = new FileStream(file, FileMode.Open))
            //{
            //    Microsoft.SharePoint.Client.File.SaveBinaryDirect
            //        (clientContext, $"{this.uploadPath}{this.subFolderPath}/{fileName}", fs, true);
            //}




            using (ClientContext clientContext = new ClientContext(SharePointSite))
            {
                SecureString passWord = new SecureString();
                foreach (char c in Password.ToCharArray()) passWord.AppendChar(c);
                clientContext.Credentials = new SharePointOnlineCredentials(UserName, passWord);


                //clientContext.Credentials = new NetworkCredential(UserName, Password, SharePointSite);
                Web web = clientContext.Web;

                //clientContext.Load(web, w => w.ServerRelativeUrl);
                clientContext.Load(web);


                clientContext.ExecuteQuery();

                Console.WriteLine(web?.Title);


                //Get the required RootFolder
                string barRootFolderRelativeUrl = "/Documents/TestUpload";
                Folder barFolder = web.GetFolderByServerRelativeUrl(barRootFolderRelativeUrl);


                //Add file to new Folder
                //Folder currentRunFolder =  web.GetFolderByServerRelativeUrl(barRootFolderRelativeUrl);
                Folder currentRunFolder = web.GetFolderByServerRelativeUrl(web.ServerRelativeUrl + "sites/AzulSync/" + "TestUpload");
                FileCreationInformation newFile = new FileCreationInformation
                {
                    Content = System.IO.File.ReadAllBytes(PathFile),
                    Url = Path.GetFileName(PathFile),
                    Overwrite = true
                };
                currentRunFolder.Files.Add(newFile);

                var uploadFile = currentRunFolder.Files.Add(newFile);

                clientContext.Load(uploadFile);

                //currentRunFolder.Update();


                clientContext.ExecuteQuery();

                //Return the URL of the new uploaded file
                string NewUrlFIle = SharePointSite + barRootFolderRelativeUrl + "/" + Path.GetFileName(PathFile);



                Console.ReadLine();
            }



            return true;
        }

        public bool UploadFolderFiles(string PathFile, string SharePointSite, string UserName, string Password)
        {
            throw new NotImplementedException();
        }

        #region Private 

       private static void CreateFolder(Web web, string relativePath, string fullFolderPath)
        {
            if (web == null)
            {
                throw new ArgumentNullException(nameof(web));
            }

            if (string.IsNullOrWhiteSpace(relativePath))
            {
                throw new ArgumentNullException(nameof(relativePath));
            }

            if (string.IsNullOrWhiteSpace(fullFolderPath))
            {
                throw new ArgumentNullException(fullFolderPath);
            }

            Folder relativeFolder = web.GetFolderByServerRelativeUrl(relativePath);
            CreateFolderInternal(web, relativeFolder, fullFolderPath);
        }

        private static Folder CreateFolderInternal(Web web, Folder parentFolder, string fullFolderPath)
        {
            var folderUrls = fullFolderPath.Split(new char[] { '/' }, StringSplitOptions.RemoveEmptyEntries);
            string folderUrl = folderUrls[0];
            var curFolder = parentFolder.Folders.Add(folderUrl);
            //web.Context.Load(curFolder);
            try
            {
                web.Context.ExecuteQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }


            if (folderUrls.Length > 1)
            {
                var folderPath = string.Join("/", folderUrls, 1, folderUrls.Length - 1);
                return CreateFolderInternal(web, curFolder, folderPath);
            }

            return curFolder;
        }

        #endregion
    }


    #endregion



}
