using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace com.inssoftmx.Data
{
    public class DatEstiloDeVida 
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private DataTable ObtenerPreguntasEstiloDeVida()
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT IdCatPregunta, DescCatPregunta " +
                                    "FROM tb_CatPreguntasEstiloDevida");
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

        public List<EntCatPreguntasEstiloDeVida> GetPreguntasEstiloDeVida()
        {
            try {
                DataTable dt = new DataTable();
                dt = ObtenerPreguntasEstiloDeVida();
                List<EntCatPreguntasEstiloDeVida> LstPreguntas = new List<EntCatPreguntasEstiloDeVida>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntCatPreguntasEstiloDeVida Preguntas = new EntCatPreguntasEstiloDeVida();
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

        private DataTable ObtenerRespuestasPorPregunta(int IdPregunta)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT IdCatRespuesta, DescCatRespuesta, ValorRespuesta " +
                                    "FROM tb_CatRespuestasEstiloDeVida " +
                                    "WHERE IdCatPregunta = " + IdPregunta + " " +
                                    "AND IdCatRespuesta NOT IN (SELECT IdCatRespuesta FROM dbo.tb_CatRespuestasEstiloDeVida WHERE IdCatPregunta = 11 AND ValorRespuesta = 0)");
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

        public List<EntCatRespuestasEstiloDeVida> GetRespuestasPorPregunta(int IdPregunta)
        {
            try {
                DataTable dt = new DataTable();
                dt = ObtenerRespuestasPorPregunta(IdPregunta);
                List<EntCatRespuestasEstiloDeVida> LstRespuestas = new List<EntCatRespuestasEstiloDeVida>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntCatRespuestasEstiloDeVida Respuestas = new EntCatRespuestasEstiloDeVida();
                    Respuestas.IdCatRespuesta = Convert.ToInt32(dr["IdCatRespuesta"]);
                    Respuestas.DescCatRespuesta = dr["DescCatRespuesta"].ToString();
                    Respuestas.ValorRespuesta = Convert.ToInt32(dr["ValorRespuesta"]);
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

        private DataTable ObtenerRespuestasPorId(int IdRespuesta)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT IdCatRespuesta, DescCatRespuesta, IdCatPregunta, ValorRespuesta " +
                                    "FROM dbo.tb_CatRespuestasEstiloDeVida " +
                                    "WHERE IdCatRespuesta = " + IdRespuesta);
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

        public List<EntCatRespuestasEstiloDeVida> GetRespuestasPorId(int IdRespuesta)
        {
            try {
                DataTable dt = new DataTable();
                dt = ObtenerRespuestasPorId(IdRespuesta);
                List<EntCatRespuestasEstiloDeVida> LstRespuestas = new List<EntCatRespuestasEstiloDeVida>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntCatRespuestasEstiloDeVida Respuestas = new EntCatRespuestasEstiloDeVida();
                    Respuestas.IdCatRespuesta = Convert.ToInt32(dr["IdCatRespuesta"]);
                    Respuestas.DescCatRespuesta = dr["DescCatRespuesta"].ToString();
                    Respuestas.PreguntasEstiloDeVida = new EntCatPreguntasEstiloDeVida();
                    Respuestas.PreguntasEstiloDeVida.IdCatPregunta = Convert.ToInt32(dr["IdCatPregunta"]);
                    Respuestas.ValorRespuesta = Convert.ToInt32(dr["ValorRespuesta"]);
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

        public int InsertarEncuestaEstiloDeVida(EntEncuestaEstiloDeVida EncuestaEstiloDeVida)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_InsertEncuestaEstiloDeVida", connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@IdEmpleado", EncuestaEstiloDeVida.Empleado.IdEmpleado);
                    com.Parameters.AddWithValue("@TipoRiesgo", EncuestaEstiloDeVida.TipoRiesgoEstiloDeVida);
                    com.Parameters.AddWithValue("@Calificacion", EncuestaEstiloDeVida.Calificacion);
                    com.Parameters.AddWithValue("@IdMedico", EncuestaEstiloDeVida.Medico.IdEmpleado);
                    int IdEstiloVida = 0;
                    connection.Open();
                    IdEstiloVida = Convert.ToInt32(com.ExecuteScalar());

                    return IdEstiloVida;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int InsertarEncuestaEstiloDeVidaDetalle(List<EntRespuestasEstiloDeVida> LstRespuestasEstiloDevida, int IdEmpleado)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int LineasAfectadas = 0;
                    foreach (EntRespuestasEstiloDeVida RespuestasEstiloDeVida in LstRespuestasEstiloDevida)
                    {
                        StringBuilder Query = new StringBuilder();
                        Query.Append("INSERT INTO dbo.tb_RespuestasEstiloDeVida " +
                                        "(IdCatPregunta, IdCatRespuesta, TipoRiesgo, IdEstiloVida, DescRespuesta) " +
                                        "VALUES(" + RespuestasEstiloDeVida.Pregunta.IdCatPregunta + ", " +
                                          RespuestasEstiloDeVida.Respuesta.IdCatRespuesta + ", " +
                                          RespuestasEstiloDeVida.TipoRiesgo + ", " +
                                          RespuestasEstiloDeVida.EstiloVida.IdEstiloDeVida + ", " +
                                          "'" + RespuestasEstiloDeVida.DescRespuesta + "')");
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

        private DataTable ObtenerEncuestasEstiloDeVidaPorIdEmpleado(int IdEmpleado)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT Encuesta.IdEstiloVida, Empleado.NoColaborador, " +
                                    "dbo.decryptValue(Empleado.ApellidoPaterno) AS ApellidoPaterno, " +
                                    "dbo.decryptValue(Empleado.ApellidoMaterno) AS ApellidoMaterno, " +
                                    "dbo.decryptValue(Empleado.Nombres) AS Nombres, " +
                                    "Encuesta.Calificacion, RespuestasEstatura.DescRespuesta AS Estatura, RespuestasPeso.DescRespuesta AS Peso, " +
                                    "RespuestasIMC.DescRespuesta AS IMC, Encuesta.TipoRiesgoEstiloVida, " +
                                    "Encuesta.FechaAplicacion " +
                                    "FROM dbo.tb_EncuestaEstiloDeVida Encuesta " +
                                    "INNER JOIN dbo.tb_Empleados Empleado " +
                                    "ON Empleado.IdEmpleado = Encuesta.IdEmpleado " +
                                    "INNER JOIN dbo.tb_RespuestasEstiloDeVida RespuestasEstatura " +
                                    "ON RespuestasEstatura.IdEstiloVida = Encuesta.IdEstiloVida " +
                                    "INNER JOIN dbo.tb_RespuestasEstiloDeVida RespuestasPeso " +
                                    "ON RespuestasPeso.IdEstiloVida = Encuesta.IdEstiloVida " +
                                    "INNER JOIN dbo.tb_RespuestasEstiloDeVida RespuestasIMC " +
                                    "ON RespuestasIMC.IdEstiloVida = Encuesta.IdEstiloVida " +
                                    "WHERE Encuesta.IdEmpleado = " + IdEmpleado + " " +
                                    "AND RespuestasEstatura.IdCatPregunta = 1 " +
                                    "AND RespuestasPeso.IdCatPregunta = 2 " +
                                    "AND RespuestasIMC.IdCatPregunta = 3 " +
                                    "ORDER BY FechaAplicacion DESC");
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

        public List<EntRespuestasEstiloDeVida> GetEncuestasEstiloDeVidaPorIdEmpleado(int IdEmpleado)
        {
            try {
                DataTable dt = new DataTable();
                dt = ObtenerEncuestasEstiloDeVidaPorIdEmpleado(IdEmpleado);
                List<EntRespuestasEstiloDeVida> LstEncuestas = new List<EntRespuestasEstiloDeVida>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntRespuestasEstiloDeVida Respuestas = new EntRespuestasEstiloDeVida();
                    Respuestas.EstiloVida = new EntEncuestaEstiloDeVida();
                    Respuestas.EstiloVida.IdEstiloDeVida = Convert.ToInt32(dr["IdEstiloVida"]);
                    Respuestas.EstiloVida.Calificacion = Convert.ToDecimal(dr["Calificacion"]);
                    Respuestas.EstiloVida.FechaAplicacion = Convert.ToDateTime(dr["FechaAplicacion"]).ToString("dd/MM/yyyy");
                    Respuestas.EstiloVida.TipoRiesgoEstiloDeVida = Convert.ToInt32(dr["TipoRiesgoEstiloVida"]);
                    Respuestas.Estatura = dr["Estatura"].ToString();
                    Respuestas.Peso = dr["Peso"].ToString();
                    Respuestas.IMC = dr["IMC"].ToString();
                    Respuestas.EstiloVida.Empleado = new EntEmpleado();
                    Respuestas.EstiloVida.Empleado.NoColaborador = dr["NoColaborador"].ToString();
                    Respuestas.EstiloVida.Empleado.ApellidoPaterno = dr["ApellidoPaterno"].ToString();
                    Respuestas.EstiloVida.Empleado.ApellidoMaterno = dr["ApellidoMaterno"].ToString();
                    Respuestas.EstiloVida.Empleado.Nombres = dr["Nombres"].ToString();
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

        public DataTable ObtenerEncuestaEstiloDeVidaPorId(int IdEstiloVida)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT Encuesta.IdEstiloVida, Encuesta.IdEmpleado, " +
                                    "dbo.decryptValue(Empleado.ApellidoPaterno) AS ApellidoPaterno, " +
                                    "dbo.decryptValue(Empleado.ApellidoMaterno) AS ApellidoMaterno, " +
                                    "dbo.decryptValue(Empleado.Nombres) AS Nombres, " +
                                    "AreaSalud.DescCatAreaSalud, UnidadNegocio.DescCatUnidadNegocio, " +
                                    "Encuesta.FechaAplicacion, Encuesta.TipoRiesgoEstiloVida, Encuesta.Calificacion, Medico.IdEmpleado as IdMedico, " +
                                    "dbo.decryptValue(Medico.ApellidoPaterno) AS ApellidoPaternoMedico, " +
                                    "dbo.decryptValue(Medico.ApellidoMaterno) AS ApellidoMaternoMedico, " +
                                    "dbo.decryptValue(Medico.Nombres) AS NombresMedico, " +
                                    "dbo.decryptValue(Medico.CedulaProfesional) AS CedulaProfesional " +
                                    "FROM dbo.tb_EncuestaEstiloDeVida Encuesta " +
                                    "INNER JOIN dbo.tb_Empleados Empleado " +
                                    "ON Empleado.IdEmpleado = Encuesta.IdEmpleado " +
                                    "INNER JOIN dbo.tb_Empleados Medico " +
                                    "ON Medico.IdEmpleado = Encuesta.IdMedico " +
                                    "FULL OUTER JOIN dbo.tb_CatAreadeSalud AreaSalud " +
                                    "ON AreaSalud.IdCatAreaSalud = Empleado.IdCatAreaSalud AND AreaSalud.IdEmpresa = Empleado.IdEmpresa " +
                                    "FULL OUTER JOIN dbo.tb_CatUnidadNegocio UnidadNegocio " +
                                    "ON UnidadNegocio.IdCatUnidadNegocio = Empleado.IdCatUnidadNegocio AND UnidadNegocio.IdEmpresa = Empleado.IdEmpresa " +
                                    "WHERE Encuesta.IdEstiloVida = " + IdEstiloVida);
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

        public EntEncuestaEstiloDeVida GetEncuestaEstiloDeVidaPorId(int IdEstiloVida)
        {
            try {
                DataTable dt = new DataTable();
                dt = ObtenerEncuestaEstiloDeVidaPorId(IdEstiloVida);
                EntEncuestaEstiloDeVida Encuesta = new EntEncuestaEstiloDeVida();
                foreach (DataRow dr in dt.Rows)
                {
                    Encuesta.IdEstiloDeVida = Convert.ToInt32(dr["IdEstiloVida"]);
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
                    Encuesta.TipoRiesgoEstiloDeVida = Convert.ToInt32(dr["TipoRiesgoEstiloVida"]);
                    Encuesta.Calificacion = Convert.ToDecimal(dr["Calificacion"]);
                    Encuesta.Medico = new EntEmpleado();
                    Encuesta.Medico.IdEmpleado = Convert.ToInt32(dr["IdMedico"]);
                    Encuesta.Medico.ApellidoPaterno = dr["ApellidoPaternoMedico"].ToString();
                    Encuesta.Medico.ApellidoMaterno = dr["ApellidoMaternoMedico"].ToString();
                    Encuesta.Medico.Nombres = dr["NombresMedico"].ToString();
                    Encuesta.Medico.CedulaProfesional = dr["CedulaProfesional"].ToString();
                }

                return Encuesta;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public DataTable ObtenerRespuestasEncuestaEstiloDeVidaPorId(int IdEstiloVida)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select Encuesta.TipoRiesgoEstiloVida,Encuesta.Calificacion,Respuestas.IdRespuesta, Respuestas.TipoRiesgo,Respuestas.IdCatPregunta,respuestas.IdCatRespuesta,Respuestas.DescRespuesta, " +
                                 "CatRespuestas.DescCatRespuesta, CatRespuestas.ValorRespuesta " +
                                 "from tb_EncuestaEstiloDeVida as Encuesta " +
                                 "inner join  tb_RespuestasEstiloDeVida as Respuestas on Encuesta.IdEstiloVida = Respuestas.IdEstiloVida " +
                                 "inner join tb_CatRespuestasEstiloDeVida as CatRespuestas on Respuestas.IdCatRespuesta = CatRespuestas.IdCatRespuesta " +
                                 "WHERE Encuesta.IdEstiloVida = " + IdEstiloVida);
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

        public List<EntRespuestasEstiloDeVida> GetRespuestasEncuestaEstiloDeVidaPorId(int IdEstiloVida)
        {
            try {
                DataTable dt = new DataTable();
                dt = ObtenerRespuestasEncuestaEstiloDeVidaPorId(IdEstiloVida);
                List<EntRespuestasEstiloDeVida> LstRespuestas = new List<EntRespuestasEstiloDeVida>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntRespuestasEstiloDeVida Respuestas = new EntRespuestasEstiloDeVida();
                    Respuestas.IdRepuesta = Convert.ToInt32(dr["IdRespuesta"]);
                    Respuestas.Pregunta = new EntCatPreguntasEstiloDeVida();
                    Respuestas.Pregunta.IdCatPregunta = Convert.ToInt32(dr["IdCatPregunta"]);
                    Respuestas.Respuesta = new EntCatRespuestasEstiloDeVida();
                    Respuestas.Respuesta.IdCatRespuesta = Convert.ToInt32(dr["IdCatRespuesta"]);
                    Respuestas.Respuesta.ValorRespuesta = Convert.ToInt32(dr["ValorRespuesta"]);
                    Respuestas.TipoRiesgo = Convert.ToInt32(dr["TipoRiesgo"]);
                    Respuestas.DescRespuesta = dr["DescRespuesta"].ToString();
                    Respuestas.Respuesta.DescCatRespuesta = dr["DescCatRespuesta"].ToString();
                    Respuestas.EstiloVida = new EntEncuestaEstiloDeVida();
                    Respuestas.EstiloVida.TipoRiesgoEstiloDeVida = Convert.ToInt32(dr["TipoRiesgoEstiloVida"]);
                    Respuestas.EstiloVida.Calificacion = Convert.ToInt32(dr["Calificacion"]);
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

        public int ActualizarEncuestaEstiloDeVida(EntEncuestaEstiloDeVida EncuestaEstiloDeVida)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("UPDATE dbo.tb_EncuestaEstiloDeVida " +
                                    "SET TipoRiesgoEstiloVida = " + EncuestaEstiloDeVida.TipoRiesgoEstiloDeVida + ", " +
                                    "Calificacion = " + EncuestaEstiloDeVida.Calificacion + ", " +
                                    "IdMedico = " + EncuestaEstiloDeVida.Medico.IdEmpleado + " " +
                                    "WHERE IdEstiloVida = " + EncuestaEstiloDeVida.IdEstiloDeVida);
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

        public int ActualizarEncuestaEstiloDeVidaDetalle(List<EntRespuestasEstiloDeVida> LstRespuestas)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int LineasAfectadas = 0;
                    foreach (EntRespuestasEstiloDeVida Respuesta in LstRespuestas)
                    {
                        StringBuilder Query = new StringBuilder();
                        if (Respuesta.Pregunta.IdCatPregunta == 5)
                        {
                            Query.Append("UPDATE dbo.tb_RespuestasEstiloDeVida " +
                                        "SET IdCatRespuesta = " + Respuesta.Respuesta.IdCatRespuesta + ", " +
                                        "TipoRiesgo = " + Respuesta.TipoRiesgo + ", " +
                                        "DescRespuesta = '" + Respuesta.DescRespuesta + "' " +
                                        "WHERE IdCatPregunta = " + Respuesta.Pregunta.IdCatPregunta + " " +
                                        "AND IdEstiloVida = " + Respuesta.EstiloVida.IdEstiloDeVida + " " +
                                        "AND IdCatRespuesta = " + Respuesta.Respuesta.IdCatRespuesta);
                        }
                        else
                        {
                            Query.Append("UPDATE dbo.tb_RespuestasEstiloDeVida " +
                                        "SET IdCatRespuesta = " + Respuesta.Respuesta.IdCatRespuesta + ", " +
                                        "TipoRiesgo = " + Respuesta.TipoRiesgo + ", " +
                                        "DescRespuesta = '" + Respuesta.DescRespuesta + "' " +
                                        "WHERE IdCatPregunta = " + Respuesta.Pregunta.IdCatPregunta + " " +
                                        "AND IdEstiloVida = " + Respuesta.EstiloVida.IdEstiloDeVida);
                        }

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

        public int ObtenerIdEstiloDeVida(int IdEmpleado)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT TOP 1 IdEstiloVida " +
                                    "FROM dbo.tb_EncuestaEstiloDeVida " +
                                    "WHERE IdEmpleado = " + IdEmpleado + " " +
                                    "ORDER BY IdEstiloVida DESC");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    int IdEstiloVida = 0;
                    connection.Open();
                    IdEstiloVida = Convert.ToInt32(com.ExecuteScalar());

                    return IdEstiloVida;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        
        public DataTable ObtenerResultados(int IdEstiloVida)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_ObtenerResultadosEstiloDeVida", connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@IdEstiloVida", IdEstiloVida);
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

        public DataTable ObtenerRespuestasSodio(string IdRespuestas)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    string idRespuestass = IdRespuestas == "" ? "0" : IdRespuestas;
                    Query.Append("SELECT DescCatRespuesta " +
                                "FROM dbo.tb_CatRespuestasEstiloDeVida " +
                                "WHERE IdCatRespuesta IN(" + idRespuestass + ");");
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

        public List<EntCatRespuestasEstiloDeVida> GetRespuestasSodio(string IdRespuestas)
        {
            try {
                DataTable dt = new DataTable();
                dt = ObtenerRespuestasSodio(IdRespuestas);
                List<EntCatRespuestasEstiloDeVida> LstRespuestas = new List<EntCatRespuestasEstiloDeVida>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntCatRespuestasEstiloDeVida Respuesta = new EntCatRespuestasEstiloDeVida();
                    Respuesta.DescCatRespuesta = dr["DescCatRespuesta"].ToString();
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

        public bool VerificarFechaRegistro(int IdEmpleado)
        {
            try {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT 1 FROM dbo.tb_EncuestaEstiloDeVida " +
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

        public int ActualizarMediciones(List<EntRespuestasEstiloDeVida> LstRespuestasEstiloDevida, int IdEmpleado)
        {
            string Peso = string.Empty;
            string Talla = string.Empty;
            string IMC = string.Empty;
            string Colesterol = string.Empty;
            string Glucosa = string.Empty;

            var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                foreach (EntRespuestasEstiloDeVida RespuestasEstiloDeVida in LstRespuestasEstiloDevida)
                {
                    switch (RespuestasEstiloDeVida.Pregunta.IdCatPregunta)
                    {
                        case 1:
                            Talla = RespuestasEstiloDeVida.DescRespuesta;
                            break;
                        case 2:
                            Peso = RespuestasEstiloDeVida.DescRespuesta;
                            break;
                        case 3:
                            IMC = RespuestasEstiloDeVida.DescRespuesta;
                            break;
                        case 12:
                            Colesterol = RespuestasEstiloDeVida.DescRespuesta;
                            break;
                        case 13:
                            Glucosa = RespuestasEstiloDeVida.DescRespuesta;
                            break;
                    }
                }

                SqlCommand com = new SqlCommand("Spr_InsertMedicionEstiloDeVida", connection);
                com.CommandType = CommandType.StoredProcedure;
                com.Parameters.AddWithValue("@Peso", Peso);
                com.Parameters.AddWithValue("@Talla", Talla);
                com.Parameters.AddWithValue("@IMC", IMC);
                com.Parameters.AddWithValue("@IdEmpleado", IdEmpleado);
                int LineasAfectadas = 0;
                connection.Open();
                LineasAfectadas = com.ExecuteNonQuery();
                return LineasAfectadas;
            }

        }

        public DataTable ObtenerInfoExploracionFisica(int IdEmpleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT TOP 1 Peso, Talla, IMC " +
                                    "FROM dbo.tb_ExploracionFisicaA " +
                                    "WHERE IdEmpleado = " + IdEmpleado + " " +
                                    "ORDER BY Fecha DESC");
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

        public EntExploracionFisicaA GetInfoExploracionFisica(int IdEmpleado)
        {
            DataTable dt = new DataTable();
            dt = ObtenerInfoExploracionFisica(IdEmpleado);
            EntExploracionFisicaA ExploracionFisica = new EntExploracionFisicaA();
            foreach (DataRow dr in dt.Rows)
            {
                ExploracionFisica.Peso = Convert.ToDecimal(dr["Peso"]);
                ExploracionFisica.Talla = Convert.ToDecimal(dr["Talla"]);
                ExploracionFisica.IMC = dr["IMC"].ToString();
            }
            return ExploracionFisica;
        }
    }
}