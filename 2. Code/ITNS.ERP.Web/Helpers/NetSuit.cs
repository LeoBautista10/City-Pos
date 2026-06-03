using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;

namespace ITNS.ERP.Web.Helpers
{
    public class NetSuit
    { 
        public static string Gettable(string table, string startAt, string endAt, int maxResults , int offset)
        {
            var url = ConfigurationManager.AppSettings["NetSuit_URL"]+$"{table}?maxResults={maxResults}&offset={offset}&startAt={startAt}&endAt={endAt}";
            var request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "GET";
            request.ContentType = "application/json";
            request.Accept = "application/json";
            request.Headers.Add("x-api-key", ConfigurationManager.AppSettings["NetSuit_Key"]);
            string responseBody = "";
            try
            {
                using (WebResponse response = request.GetResponse())
                {
                    using (Stream strReader = response.GetResponseStream())
                    {
                        if (strReader == null) 
                            return "";
                        using (StreamReader objReader = new StreamReader(strReader))
                        {
                              responseBody = objReader.ReadToEnd();
                        }
                    }
                }
            }
            catch (WebException ex)
            {
            }

            return responseBody;
        }
    }
}