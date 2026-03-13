using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using com.inssoftmx.Entity;

namespace com.inssoftmx.Data
{
    public class DatPushNotification 
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private DataTable ObtenerPushNotificationPorId(int IdEmpleado) {
            StringBuilder Query = new StringBuilder();
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    Query.Append(@"SELECT IdNotificacion, IdEmpleado, IdToken, IdEstatus, FechaNotificacion, Width, Height, IdCatDevice,
                         IdCatIdioma FROM tb_PushNotification WHERE IdEmpleado " + IdEmpleado);

                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    SqlDataAdapter da = new SqlDataAdapter(com);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    return dt;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public List<EntPushNotification> GetPushNotificationPorId(int IdEmpleado ) {
            try {
                DataTable dt = new DataTable();
                dt = ObtenerPushNotificationPorId(IdEmpleado);
                List<EntPushNotification> PushNotifications = new List<EntPushNotification>();

                foreach (DataRow dr in dt.Rows)
                {
                    EntPushNotification Notification = new EntPushNotification();

                    Notification.IdNotificacion = int.Parse(dr["IdNotificacion"].ToString());
                    Notification.Empleado = new EntEmpleado();
                    Notification.Empleado.IdEmpleado = int.Parse(dr["IdEmpleado"].ToString());
                    Notification.IdToken = dr["IdToken"].ToString();
                    Notification.IdEstatus = int.Parse(dr["IdEstatus"].ToString());
                    Notification.FechaNotificacion = Convert.ToDateTime(dr["FechaNotificacion"]);
                    Notification.Width = int.Parse(dr["Width"].ToString());
                    Notification.Height = int.Parse(dr["Height"].ToString());
                    Notification.Device = new EntCatDevice();
                    Notification.Device.IdCatDevice = int.Parse(dr["IdCatDevice"].ToString());
                    Notification.CatIdiomas = new EntCatIdiomas();
                    Notification.CatIdiomas.IdCatIdioma = int.Parse(dr["IdCatIdioma"].ToString());

                    PushNotifications.Add(Notification);
                }

                return PushNotifications;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
    }
}