using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Utils
{
    public class UtCifradoInformacion
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        /// <summary>
        /// Método que encripta la cadena dde caracteres Password
        /// </summary>
        /// <param name="strPassword"></param>
        /// <returns></returns>
        public String Encriptar(string strPassword)
        {
            try {
                string strSalt = "AllD0H345@LTHY!!";
                string _strPasswordSalt = strPassword + strSalt;
                SHA256Managed _objSha256 = new SHA256Managed();
                byte[] _objTemporal = null;
                try
                {
                    _objTemporal = System.Text.Encoding.UTF8.GetBytes(_strPasswordSalt);
                    _objTemporal = _objSha256.ComputeHash(_objTemporal);
                }
                finally
                {
                    _objSha256.Clear();

                }
                return Convert.ToBase64String(_objTemporal);
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        /// <summary>
        /// Metedo para encriptar la cadena de caracteres password en base 64
        /// </summary>
        /// <param name="cadena"></param>
        /// <returns></returns>
        public string encriptar64(string cadena)
        {
            try {
                string res = string.Empty;
                Byte[] encriptar = System.Text.Encoding.UTF8.GetBytes(cadena);
                res = Convert.ToBase64String(encriptar);

                return res;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        /// <summary>
        ///  Metedo para desencriptar la cadena de caracteres password en base 64
        /// </summary>
        /// <param name="cadena"></param>
        /// <returns></returns>
        public string desencriptar64(string cadena)
        {
            try {
                string res = string.Empty;
                Byte[] desencriptar = Convert.FromBase64String(cadena);
                res = System.Text.Encoding.UTF8.GetString(desencriptar);

                return res;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
    }
}