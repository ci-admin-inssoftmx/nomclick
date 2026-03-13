using com.inssoftmx.Entity;
using System;

namespace com.inssoftmx.Utils
{
    public  class UtExcepciones
    {
        public static string GetExceptionMessageByType(Exception ex)
        {
            if (ex != null && ex.Message != null && ex.Message.Length > 0)
            {
                if (Convert.ToString(ex.GetType()).Trim().Contains("ApplicationException"))
                {
                    return ex.Message;
                }
            }
            return "Lo sentimos por el momento su petición no pudo ser procesada, favor de intentar más tarde.";
        }

        public static string ValidateDateFormat(EntEmpleado entEmp)
        {
            if (entEmp != null && entEmp.FechaNacimiento != null
                && entEmp.FechaNacimiento.Length > 0)
            {
                return Convert.ToDateTime(entEmp.FechaNacimiento).ToString("dd/MM/yyyy");
            }
            return "";
        }


    }
}
