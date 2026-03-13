using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using com.inssoftmx.Entity;
using System.Data;
using System.Data.SqlClient;
using com.inssoftmx.Utils;

namespace com.inssoftmx.Data
{
    public class DatAyuda
    {
        /// <summary>
        /// Variable de log.
        /// </summary>
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public List<EntPreguntasFrecuentes> obtenerPreguntasFrecuentes(int idRol)
        {
            List<EntPreguntasFrecuentes> preguntasFrecuentes = new List<EntPreguntasFrecuentes>();
            string query = "";
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {

                    query = UtQueries.OBTENER_TODAS_PREGUNTAS_FRECUENTES;
                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idRol", SqlDbType.Int);
                    comQuery.Parameters["@idRol"].Value = idRol;
                    connection.Open();

                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            EntPreguntasFrecuentes preguntaFrecuente = new EntPreguntasFrecuentes();
                            preguntaFrecuente.idPreguntaFrecuente = Convert.ToInt32(dr["idPreguntaFrecuente"]);
                            preguntaFrecuente.idRol = Convert.ToInt32(dr["idRol"]);
                            preguntaFrecuente.pregunta = Convert.ToString(dr["pregunta"]);
                            preguntaFrecuente.respuesta = Convert.ToString(dr["respuesta"]);
                            preguntasFrecuentes.Add(preguntaFrecuente);
                        }
                    }

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return preguntasFrecuentes;
        }

        public List<EntCatVideosNom035> obtenerVideosNom035()
        {
            List<EntCatVideosNom035> videos = new List<EntCatVideosNom035>();
            string query = "";
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {

                    query = UtQueries.OBTENER_TODOS_VIDEOS_NOM035;
                    SqlCommand comQuery = new SqlCommand(query, connection);
                    connection.Open();

                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            EntCatVideosNom035 video = new EntCatVideosNom035();
                            video.idTema = Convert.ToInt32(dr["idTema"]);
                            video.nombreTema = Convert.ToString(dr["nombreTema"]);
                            video.urlVideo = Convert.ToString(dr["urlVideo"]);
                            video.mensaje = Convert.ToString(dr["mensaje"]);
                            video.mensajeVideo = Convert.ToString(dr["mensajeVideo"]);
                            videos.Add(video);
                        }
                    }

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return videos;
        }

        public List<EntModulo> obtenerModulosHerramienta( int idRol)
        {
            List<EntModulo> modulos = new List<EntModulo>();
            string query = "";
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {

                    query = UtQueries.OBTENER_MODULOS_HERRAMIENTA;
                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idRol", SqlDbType.Int);
                    comQuery.Parameters["@idRol"].Value = idRol;
                    connection.Open();

                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            EntModulo modulo = new EntModulo();
                            modulo.modulo     = Convert.ToString(dr["modulo"]);
                            modulo.subModulo  = Convert.ToString(dr["subModulo"]);
                            modulo.opcion     = Convert.ToString(dr["opcion"]);
                            modulo.tooltip    = Convert.ToString(dr["tooltip"]);
                            modulo.video      = Convert.ToString(dr["video"]);
                            modulo.mensaje    = Convert.ToString(dr["mensaje"]);
                            modulo.pdf = Convert.ToString(dr["pdf"]);
                            modulos.Add(modulo);
                        }
                    }

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return modulos;
        }

    }
}
