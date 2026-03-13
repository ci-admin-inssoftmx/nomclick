using System;
using System.Data;
using System.Data.SqlClient;

namespace com.inssoftmx.Data
{
    public class DatUtEnvioCorreos 
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        //Obtiene Informacion para el envio de correo
        public DataTable getInfoCorreo(string tipoUsuario)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    DataTable dt = new DataTable();
                    string Query = "select MailRemitente,MailSubject,LinkPlataformaSocio,BodyHtmlEncuesta from SchedulerConfig where estatus = " + tipoUsuario;
                    SqlDataAdapter da = new SqlDataAdapter(Query, connection);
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

        //Insert de SchedulerNotificaciones

        public int InsertSheduler(string IdEmpleado)
        {
            int Count = 0;
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    DataTable dtFe = new DataTable();
                    dtFe = getFechaSheduler();
                    DateTime FechaEnvio = DateTime.Now;//Convert.ToDateTime( dtFe.Rows[0][0].ToString());
                    DateTime FechaSiguiente = FechaEnvio.AddDays(int.Parse(dtFe.Rows[0][1].ToString()));
                    DataTable dtEncuesta = GetIdEncuesta();
                    int IdEncuesta = int.Parse(dtEncuesta.Rows[0][0].ToString());

                    string Query = "INSERT INTO SchedulerNotificaciones( FechaEnvio,FechaSiguienteNotificacion, IdSocio,IdEstatusNotificacion,  IdSchedulerEncuesta)";
                    Query += " VALUES (CONVERT(date,'" + FechaEnvio.ToShortDateString() + "',103),CONVERT(date,'" + FechaSiguiente.ToShortDateString() + "',103),'" + IdEmpleado + "',10," + IdEncuesta + ")";
                    SqlCommand da = new SqlCommand(Query, connection);
                    Count = da.ExecuteNonQuery();

                    return Count;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public DataTable GetIdEncuesta()
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    DataTable dt = new DataTable();
                    string Query = "select conf.IdSchedulerEncuesta  from SchedulerConfig  conf, tb_encuestas encu  where encu.IdEncuestas = conf.IdEncuesta and EncuestaActiva = 'OPEN' ";
                    SqlDataAdapter da = new SqlDataAdapter(Query, connection);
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
        public DataTable getFechaSheduler()
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    DataTable dt = new DataTable();
                    string QueryFecha = "select FechaArranque,DiasReminder1 from SchedulerConfig ";
                    SqlDataAdapter da = new SqlDataAdapter(QueryFecha, connection);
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
        //Metodo para busacar el email y el nombre del usuario Socio

        public DataTable SearchDataUserPartner(string IdEmpresa, string IdUsuario)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand comm = new SqlCommand("SP_ConsultaEmailUsuariosSocios", connection);
                    DataTable table = new DataTable();
                    SqlDataAdapter da = new SqlDataAdapter(comm);
                    da.SelectCommand.Parameters.Add("@IdEmpresa", SqlDbType.Int);
                    da.SelectCommand.Parameters["@IdEmpresa"].Value = IdEmpresa;
                    da.SelectCommand.Parameters.Add("@IdUsuario", SqlDbType.VarChar, 50);
                    da.SelectCommand.Parameters["IdUsuario"].Value = IdUsuario;
                    da.Fill(table);

                    return table;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        //Metodo para busacar el email y el nombre del usuario Empleado
        public DataTable SearchDataUserEmployee(string IdEmpresa, string IdEmpleado)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand comm = new SqlCommand("SP_ConsultaEmailUsuariosEmpleados", connection);
                    DataTable table = new DataTable();
                    SqlDataAdapter da = new SqlDataAdapter(comm);
                    da.SelectCommand.Parameters.Add("@IdEmpresa", SqlDbType.Int);
                    da.SelectCommand.Parameters["@IdEmpresa"].Value = IdEmpresa;
                    da.SelectCommand.Parameters.Add("@IdEmpleado", SqlDbType.VarChar, 50);
                    da.SelectCommand.Parameters["IdUsuario"].Value = IdEmpleado;
                    da.Fill(table);

                    return table;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
    }
}