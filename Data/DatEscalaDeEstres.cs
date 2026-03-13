using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace com.inssoftmx.Data
{
    public class DatEscalaDeEstres 
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private DataTable ObtenerPreguntasEscalaDeEstres()
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT IdCatPregunta, DescCatPregunta " +
                                    "FROM dbo.tb_CatPreguntasEscalaDeEstres");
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

        public List<EntCatPreguntasEscalaDeEstres> GetPreguntasEscalaDeEstres()
        {
            try {
                DataTable dt = new DataTable();
                dt = ObtenerPreguntasEscalaDeEstres();
                List<EntCatPreguntasEscalaDeEstres> LstPreguntas = new List<EntCatPreguntasEscalaDeEstres>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntCatPreguntasEscalaDeEstres Preguntas = new EntCatPreguntasEscalaDeEstres();
                    Preguntas.IdCatPregunta = Convert.ToInt32(dr["IdCatPregunta"]);
                    Preguntas.DescCatPregunta = dr["DescCatPregunta"].ToString();
                    LstPreguntas.Add(Preguntas);
                }

                return LstPreguntas;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private DataTable ObtenerRespuestasEscalaDeEstres(int Tipo)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT IdCatRespuesta, DescCatRespuesta, ValorRespuesta " +
                                    "FROM dbo.tb_CatRespuestasEscalaDeEstres " +
                                    "WHERE TipoPregunta = " + Tipo);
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

        public List<EntCatRespuestasEscalaDeEstres> GetRespuestasEscalaDeEstres(int Tipo)
        {
            try {
                DataTable dt = new DataTable();
                dt = ObtenerRespuestasEscalaDeEstres(Tipo);
                List<EntCatRespuestasEscalaDeEstres> LstRespuestas = new List<EntCatRespuestasEscalaDeEstres>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntCatRespuestasEscalaDeEstres Respuesta = new EntCatRespuestasEscalaDeEstres();
                    Respuesta.IdCatRespuesta = Convert.ToInt32(dr["IdCatRespuesta"]);
                    Respuesta.DescCatRespuesta = dr["DescCatRespuesta"].ToString();
                    Respuesta.ValorRespuesta = Convert.ToInt32(dr["ValorRespuesta"]);
                    LstRespuestas.Add(Respuesta);
                }

                return LstRespuestas;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int InsertarEncuestaEscalaEstres(EntEncuestaEscalaDeEstres EncuestaEscalaEstres)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_InsertEncuestaEscalaEstres", connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@IdEmpleado", EncuestaEscalaEstres.Empleado.IdEmpleado);
                    com.Parameters.AddWithValue("@Puntuacion", EncuestaEscalaEstres.Puntuacion);
                    com.Parameters.AddWithValue("@IdMedico", EncuestaEscalaEstres.Medico.IdEmpleado);
                    int IdEscalaEstres = 0;
                    connection.Open();
                    IdEscalaEstres = Convert.ToInt32(com.ExecuteScalar());

                    return IdEscalaEstres;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int InsertarEncuestaEscalaEstresDetalle(List<EntRespuestasEscalaDeEstres> LstRespuestas)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int LineasAfectadas = 0;
                    foreach (EntRespuestasEscalaDeEstres Respuestas in LstRespuestas)
                    {
                        StringBuilder Query = new StringBuilder();
                        Query.Append("INSERT INTO dbo.tb_RespuestasEscalaDeEstres " +
                                        "(IdCatPregunta, IdCatRespuesta, IdEscalaEstres) " +
                                        "VALUES(" + Respuestas.Pregunta.IdCatPregunta + ", " +
                                          Respuestas.Respuesta.IdCatRespuesta + ", " +
                                          Respuestas.EscalaEstres.IdEscalaEstres + ")");
                        SqlCommand com = new SqlCommand(Query.ToString(), connection);
                        connection.Open();
                        LineasAfectadas += com.ExecuteNonQuery();
                        connection.Close();
                    }

                    return LineasAfectadas;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private DataTable ObtenerEncuestasEscalaDeEstresPorIdEmpleado(int IdEmpleado)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT Encuesta.IdEscalaEstres, Empleado.NoColaborador, " +
                                    "dbo.decryptValue(Empleado.ApellidoPaterno) AS ApellidoPaterno, " +
                                    "dbo.decryptValue(Empleado.ApellidoMaterno) AS ApellidoMaterno, " +
                                    "dbo.decryptValue(Empleado.Nombres) AS Nombres, " +
                                    "Encuesta.FechaAplicacion, Encuesta.Puntuacion, " +
                                    "dbo.decryptValue(Medico.ApellidoPaterno) AS ApellidoPaternoMedico, " +
                                    "dbo.decryptValue(Medico.ApellidoMaterno) AS ApellidoMaternoMedico, " +
                                    "dbo.decryptValue(Medico.Nombres) AS NombresMedico " +
                                    "FROM dbo.tb_EncuestaEscalaDeEstres Encuesta " +
                                    "INNER JOIN dbo.tb_Empleados Empleado " +
                                    "ON Empleado.IdEmpleado = Encuesta.IdEmpleado " +
                                    "INNER JOIN dbo.tb_Empleados Medico " +
                                    "ON Medico.IdEmpleado = Encuesta.IdMedico " +
                                    "WHERE Empleado.IdEmpleado = " + IdEmpleado + " " +
                                    "ORDER BY Encuesta.FechaAplicacion DESC");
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

        public List<EntEncuestaEscalaDeEstres> GetEncuestasEscalaDeEstresPorIdEmpleado(int IdEmpleado)
        {
            try {
                DataTable dt = new DataTable();
                dt = ObtenerEncuestasEscalaDeEstresPorIdEmpleado(IdEmpleado);
                List<EntEncuestaEscalaDeEstres> LstEncuestas = new List<EntEncuestaEscalaDeEstres>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntEncuestaEscalaDeEstres Respuestas = new EntEncuestaEscalaDeEstres();
                    Respuestas.Empleado = new EntEmpleado();
                    Respuestas.Empleado.NoColaborador = dr["NoColaborador"].ToString();
                    Respuestas.Empleado.ApellidoPaterno = dr["ApellidoPaterno"].ToString();
                    Respuestas.Empleado.ApellidoMaterno = dr["ApellidoMaterno"].ToString();
                    Respuestas.Empleado.Nombres = dr["Nombres"].ToString();
                    Respuestas.FechaAplicacion = Convert.ToDateTime(dr["FechaAplicacion"]).ToShortDateString();
                    Respuestas.IdEscalaEstres = Convert.ToInt32(dr["IdEscalaEstres"]);
                    Respuestas.Puntuacion = Convert.ToInt32(dr["Puntuacion"]);
                    Respuestas.Medico = new EntEmpleado();
                    Respuestas.Medico.ApellidoPaterno = dr["ApellidoPaternoMedico"].ToString();
                    Respuestas.Medico.ApellidoMaterno = dr["ApellidoMaternoMedico"].ToString();
                    Respuestas.Medico.Nombres = dr["NombresMedico"].ToString();
                    LstEncuestas.Add(Respuestas);
                }

                return LstEncuestas;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private DataTable ObtenerEncuestaPorIdEncuesta(int IdEncuesta)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT IdEscalaEstres, IdEmpleado, FechaAplicacion, Puntuacion, IdMedico " +
                                    "FROM dbo.tb_EncuestaEscalaDeEstres " +
                                    "WHERE IdEscalaEstres = " + IdEncuesta);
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

        public EntEncuestaEscalaDeEstres GetEncuestaPorIdEncuesta(int IdEncuesta)
        {
            try {
                DataTable dt = new DataTable();
                dt = ObtenerEncuestaPorIdEncuesta(IdEncuesta);
                EntEncuestaEscalaDeEstres Encuesta = new EntEncuestaEscalaDeEstres();
                foreach (DataRow dr in dt.Rows)
                {
                    Encuesta.IdEscalaEstres = Convert.ToInt32(dr["IdEscalaEstres"]);
                    Encuesta.Empleado = new EntEmpleado();
                    Encuesta.Empleado.IdEmpleado = Convert.ToInt32(dr["IdEmpleado"]);
                    Encuesta.FechaAplicacion = dr["FechaAplicacion"].ToString();
                    Encuesta.Puntuacion = Convert.ToInt32(dr["Puntuacion"]);
                    Encuesta.Medico = new EntEmpleado();
                    Encuesta.Medico.IdEmpleado = Convert.ToInt32(dr["IdMedico"]);
                }

                return Encuesta;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private DataTable ObtenerEncuestaDetallePorIdEncuesta(int IdEncuesta)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT Respuestas.IdRespuesta, Respuestas.IdCatPregunta, Respuestas.IdCatRespuesta, CatRespuestas.ValorRespuesta, Respuestas.IdEscalaEstres " +
                                    "FROM dbo.tb_RespuestasEscalaDeEstres Respuestas " +
                                    "INNER JOIN dbo.tb_CatRespuestasEscalaDeEstres CatRespuestas " +
                                    "ON CatRespuestas.IdCatRespuesta = Respuestas.IdCatRespuesta " +
                                    "WHERE IdEscalaEstres = " + IdEncuesta);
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

        public List<EntRespuestasEscalaDeEstres> GetEncuestaDetallePorIdEncuesta(int IdEncuesta)
        {
            try {
                DataTable dt = new DataTable();
                dt = ObtenerEncuestaDetallePorIdEncuesta(IdEncuesta);
                List<EntRespuestasEscalaDeEstres> LstEncuesta = new List<EntRespuestasEscalaDeEstres>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntRespuestasEscalaDeEstres Respuesta = new EntRespuestasEscalaDeEstres();
                    Respuesta.IdRespuesta = Convert.ToInt32(dr["IdRespuesta"]);
                    Respuesta.Pregunta = new EntCatPreguntasEscalaDeEstres();
                    Respuesta.Pregunta.IdCatPregunta = Convert.ToInt32(dr["IdCatPregunta"]);
                    Respuesta.Respuesta = new EntCatRespuestasEscalaDeEstres();
                    Respuesta.Respuesta.IdCatRespuesta = Convert.ToInt32(dr["IdCatRespuesta"]);
                    Respuesta.Respuesta.ValorRespuesta = Convert.ToInt32(dr["ValorRespuesta"]);
                    Respuesta.EscalaEstres = new EntEncuestaEscalaDeEstres();
                    Respuesta.EscalaEstres.IdEscalaEstres = Convert.ToInt32(dr["IdEscalaEstres"]);
                    LstEncuesta.Add(Respuesta);
                }

                return LstEncuesta;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int ActualizarEncuestaEscalaEstres(EntEncuestaEscalaDeEstres EncuestaEscalaEstres)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("UPDATE dbo.tb_EncuestaEscalaDeEstres " +
                                    "SET Puntuacion = " + EncuestaEscalaEstres.Puntuacion + ", " +
                                    "IdMedico = " + EncuestaEscalaEstres.Medico.IdEmpleado + " " +
                                    "WHERE IdEmpleado = " + EncuestaEscalaEstres.Empleado.IdEmpleado + " " +
                                    "AND IdEscalaEstres = " + EncuestaEscalaEstres.IdEscalaEstres);
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    int LineasAfectadas = 0;
                    connection.Open();
                    LineasAfectadas = com.ExecuteNonQuery();

                    return LineasAfectadas;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int ActualizarEncuestaEscalaEstresDetalle(List<EntRespuestasEscalaDeEstres> LstRespuestas)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int LineasAfectadas = 0;
                    foreach (EntRespuestasEscalaDeEstres Respuestas in LstRespuestas)
                    {
                        StringBuilder Query = new StringBuilder();
                        Query.Append("UPDATE dbo.tb_RespuestasEscalaDeEstres " +
                                        "SET IdCatRespuesta = " + Respuestas.Respuesta.IdCatRespuesta + " " +
                                        "WHERE IdCatPregunta = " + Respuestas.Pregunta.IdCatPregunta + " " +
                                        "AND IdEscalaEstres = " + Respuestas.EscalaEstres.IdEscalaEstres);
                        SqlCommand com = new SqlCommand(Query.ToString(), connection);
                        connection.Open();
                        LineasAfectadas += com.ExecuteNonQuery();
                        connection.Close();
                    }

                    return LineasAfectadas;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public bool VerificarFechaRegistro(int IdEmpleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT 1 FROM dbo.tb_EncuestaEscalaDeEstres " +
                                    "WHERE IdEmpleado = " + IdEmpleado + " " +
                                    "AND FechaAplicacion = '" + DateTime.Now.ToShortDateString() + "'");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    bool Existe = false;
                    connection.Open();
                    Existe = Convert.ToBoolean(com.ExecuteScalar());

                    return Existe;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        #region Pdf
        public DataTable ObtenerEncuestaEscalaEstresPorId(int IdEscalaEstres)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select Encuesta.IdEscalaEstres, Encuesta.IdEmpleado, " +
                                    "dbo.decryptValue(Empleado.ApellidoPaterno) AS ApellidoPaterno, " +
                                    "dbo.decryptValue(Empleado.ApellidoMaterno) AS ApellidoMaterno, " +
                                    "dbo.decryptValue(Empleado.Nombres) AS Nombres, " +
                                    "AreaSalud.DescCatAreaSalud, UnidadNegocio.DescCatUnidadNegocio, " +
                                    "Encuesta.FechaAplicacion, Medico.IdEmpleado as IdMedico, " +
                                    "dbo.decryptValue(Medico.ApellidoPaterno) AS ApellidoPaternoMedico, " +
                                    "dbo.decryptValue(Medico.ApellidoMaterno) AS ApellidoMaternoMedico, " +
                                    "dbo.decryptValue(Medico.Nombres) AS NombresMedico, " +
                                    "dbo.decryptValue(Medico.CedulaProfesional) AS CedulaProfesional, " +
                                    "Encuesta.Puntuacion " +
                                    "FROM dbo.tb_EncuestaEscalaDeEstres Encuesta " +
                                    "INNER JOIN dbo.tb_Empleados Empleado " +
                                    "ON Empleado.IdEmpleado = Encuesta.IdEmpleado " +
                                    "INNER JOIN dbo.tb_Empleados Medico " +
                                    "ON Medico.IdEmpleado = Encuesta.IdMedico " +
                                    "FULL OUTER JOIN dbo.tb_CatAreadeSalud AreaSalud " +
                                    "ON AreaSalud.IdCatAreaSalud = Empleado.IdCatAreaSalud AND AreaSalud.IdEmpresa = Empleado.IdEmpresa " +
                                    "FULL OUTER JOIN dbo.tb_CatUnidadNegocio UnidadNegocio " +
                                    "ON UnidadNegocio.IdCatUnidadNegocio = Empleado.IdCatUnidadNegocio AND UnidadNegocio.IdEmpresa = Empleado.IdEmpresa " +
                                    "WHERE Encuesta.IdEscalaEstres = " + IdEscalaEstres);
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

        public EntEncuestaEscalaDeEstres GetEncuestaEscalaEstresPorId(int IdEscalaEstres)
        {
            try {
                DataTable dt = new DataTable();
                dt = ObtenerEncuestaEscalaEstresPorId(IdEscalaEstres);
                EntEncuestaEscalaDeEstres Encuesta = new EntEncuestaEscalaDeEstres();
                foreach (DataRow dr in dt.Rows)
                {
                    Encuesta.IdEscalaEstres = Convert.ToInt32(dr["IdEscalaEstres"]);
                    Encuesta.Empleado = new EntEmpleado();
                    Encuesta.Empleado.IdEmpleado = Convert.ToInt32(dr["IdEmpleado"]);
                    Encuesta.Empleado.ApellidoPaterno = dr["ApellidoPaterno"].ToString();
                    Encuesta.Empleado.ApellidoMaterno = dr["ApellidoMaterno"].ToString();
                    Encuesta.Empleado.Nombres = dr["Nombres"].ToString();
                    Encuesta.Empleado.AreadeSalud = new EntCatAreaDeSalud();
                    Encuesta.Empleado.AreadeSalud.DescCatAreaSalud = dr["DescCatAreaSalud"].ToString();
                    Encuesta.Empleado.UnidadNegocio = new EntCatUnidadNegocio();
                    Encuesta.Empleado.UnidadNegocio.DescCatUnidadNegocio = dr["DescCatUnidadNegocio"].ToString();
                    Encuesta.FechaAplicacion = Convert.ToDateTime(dr["FechaAplicacion"]).ToString("dd/MM/yyyy");
                    Encuesta.Medico = new EntEmpleado();
                    Encuesta.Medico.IdEmpleado = Convert.ToInt32(dr["IdMedico"]);
                    Encuesta.Medico.ApellidoPaterno = dr["ApellidoPaternoMedico"].ToString();
                    Encuesta.Medico.ApellidoMaterno = dr["ApellidoMaternoMedico"].ToString();
                    Encuesta.Medico.Nombres = dr["NombresMedico"].ToString();
                    Encuesta.Medico.CedulaProfesional = dr["CedulaProfesional"].ToString();
                    Encuesta.Puntuacion = Convert.ToInt32(dr["Puntuacion"]);
                }

                return Encuesta;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public DataTable ObtenerRespuestasEncuestaEscalEstresPorId(int IdEscalaEstres)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select Respuestas.IdRespuesta,Respuestas.IdCatPregunta,Respuestas.IdCatRespuesta,Respuestas.IdEscalaEstres, " +
                                 "CatRespuestas.IdCatRespuesta,CatRespuestas.DescCatRespuesta, CatRespuestas.ValorRespuesta " +
                                 "FROM dbo.tb_RespuestasEscalaDeEstres as Respuestas " +
                                 "INNER JOIN dbo.tb_CatRespuestasEscalaDeEstres as CatRespuestas " +
                                 "ON CatRespuestas.IdCatRespuesta = Respuestas.IdCatRespuesta " +
                                  "WHERE Respuestas.IdEscalaEstres = " + IdEscalaEstres);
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

        public List<EntRespuestasEscalaDeEstres> GetRespuestasEncuesEscalaEstresPorId(int IdEscalaEstres)
        {
            try {
                DataTable dt = new DataTable();
                dt = ObtenerRespuestasEncuestaEscalEstresPorId(IdEscalaEstres);
                List<EntRespuestasEscalaDeEstres> LstRespuestas = new List<EntRespuestasEscalaDeEstres>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntRespuestasEscalaDeEstres Respuestas = new EntRespuestasEscalaDeEstres();
                    Respuestas.IdRespuesta = Convert.ToInt32(dr["IdRespuesta"]);
                    Respuestas.EscalaEstres = new EntEncuestaEscalaDeEstres();
                    Respuestas.EscalaEstres.IdEscalaEstres = Convert.ToInt32(dr["IdEscalaEstres"]);
                    Respuestas.Pregunta = new EntCatPreguntasEscalaDeEstres();
                    Respuestas.Pregunta.IdCatPregunta = Convert.ToInt32(dr["IdCatPregunta"]);
                    Respuestas.Respuesta = new EntCatRespuestasEscalaDeEstres();
                    Respuestas.Respuesta.IdCatRespuesta = Convert.ToInt32(dr["IdCatRespuesta"]);
                    Respuestas.Respuesta.DescCatRespuesta = dr["DescCatRespuesta"].ToString();
                    Respuestas.Respuesta.ValorRespuesta = Convert.ToInt32(dr["ValorRespuesta"]);
                    LstRespuestas.Add(Respuestas);
                }

                return LstRespuestas;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        #endregion
    }
}
