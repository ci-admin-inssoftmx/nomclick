using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using com.inssoftmx.Entity;

namespace com.inssoftmx.Data
{
    public class DatCentroDeNotificaciones
    {

        /// <summary>
        /// Variable de log.
        /// </summary>
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        /// <summary>
        /// /// metodo para llenar la lista de notificaciones del trabajador
        /// </summary>
        /// <returns></returns>
        public List<EntCentroDeNotificaciones> obtenerListaNotificaciones(int idEmpleado,int idRol, int idCentroDeTrabajo)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = obtenerNotificaciones(idEmpleado, idRol, idCentroDeTrabajo);
                List<EntCentroDeNotificaciones> lstNotificacionesTrabajador = new List<EntCentroDeNotificaciones>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntCentroDeNotificaciones centroDeNotificacionTrabajador = new EntCentroDeNotificaciones();
                    centroDeNotificacionTrabajador.idDoComp = dr["identificador"].ToString();
                    centroDeNotificacionTrabajador.fecha = Convert.ToDateTime(dr["fecha"]).ToString("dd/MM/yyyy");
                    centroDeNotificacionTrabajador.tipoDeNotificacion = dr["tipoNotificacion"].ToString();
                    centroDeNotificacionTrabajador.empresa = dr["empresaPadre"].ToString();
                    centroDeNotificacionTrabajador.subEmpresa = dr["empresaHija"].ToString();
                    centroDeNotificacionTrabajador.nombreNotificacion = dr["nombre"].ToString();
                    centroDeNotificacionTrabajador.estatus = dr["estatus"].ToString();
                    centroDeNotificacionTrabajador.centroDeTrabajo = dr["centroDeTrabajo"].ToString();
                    if (dr["obligatorio"].ToString() == "1") centroDeNotificacionTrabajador.obligatorio = "Obligatorio";
                    else centroDeNotificacionTrabajador.obligatorio = "No Obligatorio";
                    lstNotificacionesTrabajador.Add(centroDeNotificacionTrabajador);
                }
                return lstNotificacionesTrabajador;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        /// <summary>
        /// metodo para poblar datatable con los valores de base de datos de notificaciones del trabajador
        /// </summary>
        /// <returns></returns>
        private DataTable obtenerNotificaciones(int idEmpleado, int idRol,int idCentroDeTrabajo)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                

                    SqlCommand com = new SqlCommand("Spr_ObtenerNotificaciones", connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@idEmpleado", idEmpleado);
                    com.Parameters.AddWithValue("@tipoAcceso", idRol);
                    com.Parameters.AddWithValue("@idCentroDeTrabajo", idCentroDeTrabajo);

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
    }
}
