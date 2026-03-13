using System;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace com.inssoftmx.Utils
{
    public class UtEnvioNotificaciones
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public UtEnvioNotificaciones()
        {
                
        }
        //Método que arma el json para envio de Notificaciones 
        public string SendGCMNotification(string apiKey, string deviceId, string postData)
        {
            try
            {
                //logengine.WritteLog(MethodBase.GetCurrentMethod(), "REVISA MSJ:" + apiKey + deviceId + postData);
                string postDataContentType = "application/json";
                ServicePointManager.ServerCertificateValidationCallback += new RemoteCertificateValidationCallback(ValidateServerCertificate);

                //  MESSAGE CONTENT
                byte[] byteArray = Encoding.UTF8.GetBytes(postData);

                //  CREATE REQUEST
                HttpWebRequest Request = (HttpWebRequest)WebRequest.Create("https://android.googleapis.com/gcm/send");
                Request.Method = "POST";
                Request.KeepAlive = false;
                Request.ContentType = postDataContentType;
                Request.Headers.Add(string.Format("Authorization: key={0}", apiKey));
                Request.ContentLength = byteArray.Length;

                Stream dataStream = Request.GetRequestStream();
                dataStream.Write(byteArray, 0, byteArray.Length);
                dataStream.Close();
                //  SEND MESSAGE
                WebResponse Response = Request.GetResponse();
                HttpStatusCode ResponseCode = ((HttpWebResponse)Response).StatusCode;
                if (ResponseCode.Equals(HttpStatusCode.Unauthorized) || ResponseCode.Equals(HttpStatusCode.Forbidden))
                {
                    //var text = "No autoriado - necesitas nuevo token";
                }
                else if (!ResponseCode.Equals(HttpStatusCode.OK))
                {
                    //var text = "Respondio el web sercion no OK";
                }

                StreamReader Reader = new StreamReader(Response.GetResponseStream());
                string responseLine = Reader.ReadToEnd();
                Reader.Close();

                return responseLine;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        public static bool ValidateServerCertificate(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
        {
            return true;
        }
    }
}