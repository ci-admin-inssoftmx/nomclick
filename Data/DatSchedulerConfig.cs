using com.inssoftmx.Entity;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System;

namespace com.inssoftmx.Data
{
    public class DatSchedulerConfig
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private DataTable ObtenerDatosCorreo(int IdEmpresa, int IdCatTipoCorreo)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();

                    Query.Append(@"SELECT IdSchedulerEncuesta, IdEmpresa, MailRemitente, MailSubject, DiasReminder1, DiasReminder2,
                         LinkPlataformaSocio, BodyHtmlEncuesta, Estatus, IdCatTipoCorreo FROM tb_SchedulerConfig
                         WHERE IdEmpresa =" + IdEmpresa + " AND IdCatTipoCorreo =  " + IdCatTipoCorreo + " AND Estatus = 1 ");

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

        public EntSchedulerConfig GetDatosCorreo(int IdEmpresa,int IdCatTipoCorreo) {
            try {
                DataTable dt = new DataTable();
                dt = ObtenerDatosCorreo(IdEmpresa, IdCatTipoCorreo);
                EntSchedulerConfig SchedulerConfig = new EntSchedulerConfig();

                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        SchedulerConfig.IdSchedulerEncuesta = int.Parse(dr["IdSchedulerEncuesta"].ToString());
                        SchedulerConfig.Empresa = new EntEmpresas();
                        SchedulerConfig.Empresa.IdEmpresa = int.Parse(dr["IdEmpresa"].ToString());
                        SchedulerConfig.MailRemitente = dr["MailRemitente"].ToString();
                        SchedulerConfig.MailSubject = dr["MailSubject"].ToString();
                        SchedulerConfig.DiasReminder1 = int.Parse(dr["DiasReminder1"].ToString());
                        SchedulerConfig.DiasReminder2 = int.Parse(dr["DiasReminder2"].ToString());
                        SchedulerConfig.LinkPlataformaSocio = dr["DiasReminder2"].ToString();
                        SchedulerConfig.BodyHtmlEncuesta = dr["BodyHtmlEncuesta"].ToString();
                        SchedulerConfig.Correo = new EntCatTiposCorreos();
                        SchedulerConfig.Correo.IdCatTipoCorreo = int.Parse(dr["IdCatTipoCorreo"].ToString());
                    }
                }
                else
                {
                    dt = ObtenerDatosCorreo(1, IdCatTipoCorreo);
                    foreach (DataRow dr in dt.Rows)
                    {
                        SchedulerConfig.IdSchedulerEncuesta = int.Parse(dr["IdSchedulerEncuesta"].ToString());
                        SchedulerConfig.Empresa = new EntEmpresas();
                        SchedulerConfig.Empresa.IdEmpresa = int.Parse(dr["IdEmpresa"].ToString());
                        SchedulerConfig.MailRemitente = dr["MailRemitente"].ToString();
                        SchedulerConfig.MailSubject = dr["MailSubject"].ToString();
                        SchedulerConfig.DiasReminder1 = int.Parse(dr["DiasReminder1"].ToString());
                        SchedulerConfig.DiasReminder2 = int.Parse(dr["DiasReminder2"].ToString());
                        SchedulerConfig.LinkPlataformaSocio = dr["DiasReminder2"].ToString();
                        SchedulerConfig.BodyHtmlEncuesta = dr["BodyHtmlEncuesta"].ToString();
                        SchedulerConfig.Correo = new EntCatTiposCorreos();
                        SchedulerConfig.Correo.IdCatTipoCorreo = int.Parse(dr["IdCatTipoCorreo"].ToString());
                    }
                }

                return SchedulerConfig;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
    }
}