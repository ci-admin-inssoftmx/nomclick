using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Text;
using System.Data.SqlClient;
using System.Data;

namespace com.inssoftmx.Data
{
    public class DatEvolucionMedica
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public int AltaNotaMedicaEvolucion(EntEvolucionMedica ConsultaMedica, int IdEmpleado)
        {
            int LineasAfectadas = 0;
            int IdEvolucionMedica = 0;
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_InsertNotaEvolucion", connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@IdEmpleado", ConsultaMedica.Empleado.IdEmpleado);
                    com.Parameters.AddWithValue("@EdadEmpleado", ConsultaMedica.EdadEmpleado);
                    com.Parameters.AddWithValue("@AntiguedadEmpresa", ConsultaMedica.AntiguedadEmpresa);
                    com.Parameters.AddWithValue("@AntiguedadPuesto", ConsultaMedica.AntiguedadPuesto);
                    com.Parameters.AddWithValue("@UnidadOperativa", ConsultaMedica.UnidadOperativaEmpleado.IdCatLugarTrabajo);
                    com.Parameters.AddWithValue("@PuestoEmpleado", ConsultaMedica.PuestoEmpleado.IdCatNivel);
                    com.Parameters.AddWithValue("@ImpresionDiagnostica", ConsultaMedica.ImpresionDiagnostica);
                    com.Parameters.AddWithValue("@FechaAtencion", ConsultaMedica.FechaAtencionMedica);
                    com.Parameters.AddWithValue("@IdCatTipoAtencionMedica", ConsultaMedica.AtencionMedica.IdCatTipoAtencionMedica);
                    com.Parameters.AddWithValue("@IdMedico", ConsultaMedica.Medico.IdEmpleado);
                    com.Parameters.AddWithValue("@Subjetivo", ConsultaMedica.Subjetivo);
                    com.Parameters.AddWithValue("@Objetivo", ConsultaMedica.Objetivo);
                    com.Parameters.AddWithValue("@Evaluacion", ConsultaMedica.Evaluacion);
                    com.Parameters.AddWithValue("@PlanEvolucion", ConsultaMedica.PlanEvolucion);
                    com.Parameters.AddWithValue("@ProximaConsulta", Convert.ToDateTime(ConsultaMedica.ProximaConsulta));
                    com.Parameters.AddWithValue("@Incapacidad", ConsultaMedica.Incapacidad);
                    com.Parameters.AddWithValue("@Observaciones", ConsultaMedica.Observaciones);
                    com.Parameters.AddWithValue("@IdCatTipoConsulta", ConsultaMedica.entTipoConsulta.idTipoConsulta);
                    com.Parameters.AddWithValue("@IdCatGrupoEnfermedad", ConsultaMedica.entGrupoEnfermedades.idGrupoEnfermedad);
                    com.Parameters.AddWithValue("@Archivo", ConsultaMedica.archivoPdf);
                    com.Parameters.AddWithValue("@Extension", ConsultaMedica.Extension);
                    connection.Open();
                    //LineasAfectadas = com.ExecuteNonQuery();
                    SqlDataAdapter da = new SqlDataAdapter(com);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    //if (LineasAfectadas != 0)
                    if (dt.Rows.Count > 0)
                    {
                        //IdEvolucionMedica = GetIdEvolucionMedicaDat(IdEmpleado);
                        //Evitamos realizar otra consulta haciendo que en el insert devuelva el id generado.
                        IdEvolucionMedica = int.Parse(dt.Rows[0]["IdEvolucionMedica"].ToString());
                        EntEvolucionMedica Consulta = GetConsultaPorId(IdEvolucionMedica);
                        LineasAfectadas = AltaBitacoraEvolucioMedica(Consulta.IdEvolucionMedica, Consulta.Medico.IdEmpleado);
                    }

                    return IdEvolucionMedica;

                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }


        public int AltaBitacoraEvolucioMedica(int IdEvolucionMedica, int IdMedico)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    int LineasAfectadas = 0;
                    Query.Append(@"INSERT INTO tb_BitacoraEvolucionMedica (IdEvolucionMedica, IdMedico, FechaModificacion) 
                                values (" + IdEvolucionMedica + "," + IdMedico + ",CONVERT(datetime,GETDATE(),121))");

                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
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
        public int ModificacionAltaNotaMedicaEvolucion(EntEvolucionMedica ConsultaMedica, int IdEmpleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    int LineasAfectadas = 0;
                    int IdEvolucionMedica = 0;

                    SqlCommand com = new SqlCommand("Spr_UpdateNotaEvolucion", connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@EdadEmpleado", ConsultaMedica.EdadEmpleado);
                    com.Parameters.AddWithValue("@AntiguedadEmpresa", ConsultaMedica.AntiguedadEmpresa);
                    com.Parameters.AddWithValue("@AntiguedadPuesto", ConsultaMedica.AntiguedadPuesto);
                    com.Parameters.AddWithValue("@UnidadOperativa", ConsultaMedica.UnidadOperativaEmpleado.IdCatLugarTrabajo);
                    com.Parameters.AddWithValue("@PuestoEmpleado", ConsultaMedica.PuestoEmpleado.IdCatNivel);
                    com.Parameters.AddWithValue("@ImpresionDiagnostica", ConsultaMedica.ImpresionDiagnostica);
                    com.Parameters.AddWithValue("@FechaAtencion", ConsultaMedica.FechaAtencionMedica);
                    com.Parameters.AddWithValue("@IdCatTipoAtencionMedica", ConsultaMedica.AtencionMedica.IdCatTipoAtencionMedica);
                    com.Parameters.AddWithValue("@IdMedico", ConsultaMedica.Medico.IdEmpleado);
                    com.Parameters.AddWithValue("@Subjetivo", ConsultaMedica.Subjetivo);
                    com.Parameters.AddWithValue("@Objetivo", ConsultaMedica.Objetivo);
                    com.Parameters.AddWithValue("@Evaluacion", ConsultaMedica.Evaluacion);
                    com.Parameters.AddWithValue("@PlanEvolucion", ConsultaMedica.PlanEvolucion);
                    com.Parameters.AddWithValue("@ProximaConsulta", Convert.ToDateTime(ConsultaMedica.FechaProximaConsultaMedica));
                    com.Parameters.AddWithValue("@Incapacidad", ConsultaMedica.Incapacidad);
                    com.Parameters.AddWithValue("@Observaciones", ConsultaMedica.Observaciones);
                    com.Parameters.AddWithValue("@IdCatTipoConsulta", ConsultaMedica.entTipoConsulta.idTipoConsulta);
                    com.Parameters.AddWithValue("@IdCatGrupoEnfermedad", ConsultaMedica.entGrupoEnfermedades.idGrupoEnfermedad);
                    com.Parameters.AddWithValue("@Archivo", ConsultaMedica.archivoPdf);
                    com.Parameters.AddWithValue("@IdEvolucionMedica", ConsultaMedica.IdEvolucionMedica);
                    com.Parameters.AddWithValue("@Extension", ConsultaMedica.Extension);
                    connection.Open();
                    LineasAfectadas = com.ExecuteNonQuery();

                    if (LineasAfectadas != 0)
                    {
                        IdEvolucionMedica = GetIdEvolucionMedicaDat(IdEmpleado);
                        EntEvolucionMedica Consulta = GetConsultaPorId(IdEvolucionMedica);
                        LineasAfectadas = AltaBitacoraEvolucioMedica(Consulta.IdEvolucionMedica, Consulta.Medico.IdEmpleado);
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



        private DataTable ObtenerListaConsultasEmpleado(int IdEmpleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append(@"SELECT dbo.decryptValue(Emp.Nombres) Nombres, dbo.decryptValue(Emp.ApellidoPaterno) ApellidoPaterno, 
                            dbo.decryptValue(Emp.ApellidoMaterno)ApellidoMaterno, Con.IdEvolucionMedica, Con.IdEmpleado, 
                            Con.EdadEmpleado, Con.AntiguedadEmpresa, Con.AntiguedadPuesto, Con.UnidadOperativaEmpleado, Con.PuestoEmpleado,
                            Con.ImpresionDiagnostica, Con.FechaAtencion, Con.IdCatTipoAtencionMedica, Con.IdMedico, Con.Subjetivo,Con.Objetivo,
                            Con.Evaluacion, Con.PlanEvolucion, Con.ProximaConsulta, Con.Archivo, Con.Incapacidad, Con.Observaciones
                            FROM tb_EvolucionMedica Con INNER JOIN tb_Empleados Emp ON Con.IdMedico = Emp.IdEmpleado
                            WHERE Con.IdEmpleado = " + IdEmpleado + " ORDER BY IdEvolucionMedica DESC");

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
        public List<EntEvolucionMedica> GetListaConsultasMedicasEmpleado(int IdEmpleado)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerListaConsultasEmpleado(IdEmpleado);
                List<EntEvolucionMedica> ConsultasEmpleado = new List<EntEvolucionMedica>();

                foreach (DataRow dr in dt.Rows)
                {
                    EntEvolucionMedica Consulta = new EntEvolucionMedica();
                    //byte[] archivoByte = null;
                    //string archivoBase64 = "";
                    Consulta.IdEvolucionMedica = int.Parse(dr["IdEvolucionMedica"].ToString());
                    Consulta.Empleado = new EntEmpleado();
                    Consulta.Empleado.IdEmpleado = int.Parse(dr["IdEmpleado"].ToString());
                    Consulta.EdadEmpleado = int.Parse(dr["EdadEmpleado"].ToString());
                    Consulta.AntiguedadEmpresa = dr["AntiguedadEmpresa"].ToString();
                    Consulta.AntiguedadPuesto = dr["AntiguedadPuesto"].ToString();
                    Consulta.UnidadOperativaEmpleado = new EntCatLugaresTrabajo();
                    Consulta.UnidadOperativaEmpleado.IdCatLugarTrabajo = int.Parse(dr["UnidadOperativaEmpleado"].ToString());
                    Consulta.PuestoEmpleado = new EntCatNivelesEmpresa();
                    Consulta.PuestoEmpleado.IdCatNivel = int.Parse(dr["PuestoEmpleado"].ToString());
                    Consulta.ImpresionDiagnostica = dr["ImpresionDiagnostica"].ToString();
                    Consulta.FechaAtencion = Convert.ToDateTime(dr["FechaAtencion"]);
                    Consulta.fechaStr = Convert.ToDateTime(dr["FechaAtencion"]).ToString("dd/MM/yyyy");
                    Consulta.AtencionMedica = new EntCatTipoAtencionMedica();
                    Consulta.AtencionMedica.IdCatTipoAtencionMedica = int.Parse(dr["IdCatTipoAtencionMedica"].ToString());
                    Consulta.Medico = new EntEmpleado();
                    Consulta.Medico.IdEmpleado = int.Parse(dr["IdMedico"].ToString());
                    Consulta.Medico.Nombres = dr["Nombres"].ToString();
                    Consulta.Medico.ApellidoPaterno = dr["ApellidoPaterno"].ToString();
                    Consulta.Medico.ApellidoMaterno = dr["ApellidoMaterno"].ToString();
                    Consulta.Subjetivo = dr["Subjetivo"].ToString();
                    Consulta.Objetivo = dr["Objetivo"].ToString();
                    Consulta.Evaluacion = dr["Evaluacion"].ToString();
                    Consulta.PlanEvolucion = dr["PlanEvolucion"].ToString();
                    Consulta.ProximaConsulta = Convert.ToDateTime(dr["ProximaConsulta"]);
                    Consulta.fechaStrProximaConsulta = Convert.ToDateTime(dr["ProximaConsulta"]).ToString("dd/MM/yyyy hh:mm:ss.mmm");
                    //archivoByte = (byte[])dr["Archivo"];
                    //archivoBase64 = Convert.ToBase64String(archivoByte);
                    //Consulta.archivoPdf = (byte[])dr["Archivo"];
                    //Consulta.Archivo = dr["Archivo"].ToString();
                    Consulta.Incapacidad = int.Parse(dr["Incapacidad"].ToString());
                    Consulta.Observaciones = dr["Observaciones"].ToString();
                    ConsultasEmpleado.Add(Consulta);

                }

                return ConsultasEmpleado;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private DataTable ObtenerConsultaPorId(int IdEvolucionMedica)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append(@"SELECT  (select DescCatGrupoEnfermedad from tb_CatGrupoEnfermedadesNotaEvolucion where IdCatGrupoEnfermedad = (select IdCatGrupoEnfermedad from tb_EvolucionMedica where IdEvolucionMedica = " + IdEvolucionMedica + ")) descGrupoEnfermedad, " +
                            " IdCatGrupoEnfermedad idGrupoEnfermedad, IdCatTipoConsulta idTipoConsulta, (select  DescTipoConsulta from tb_CatTipoConsultaNotaEvolucion where IdCatTipoConsulta = (select IdCatTipoConsulta from tb_EvolucionMedica where IdEvolucionMedica =  " + IdEvolucionMedica + ")) descTipoConsulta, " +
                            " dbo.decryptValue(Emp.Nombres) NombresEmpleado, dbo.decryptValue(Emp.ApellidoPaterno) ApellidoPaternoEmpleado, " +
                            " dbo.decryptValue(Emp.ApellidoMaterno) ApellidoMaternoEmpleado, Atencion.DescTipoAtencionMedica, " +
                            " Con.IdEvolucionMedica, Con.IdEmpleado, Con.EdadEmpleado, Con.AntiguedadEmpresa,Con.AntiguedadPuesto, " +
                            " Con.UnidadOperativaEmpleado, Con.PuestoEmpleado, Con.ImpresionDiagnostica, Con.FechaAtencion," +
                            " Con.IdCatTipoAtencionMedica,Con.IdMedico, Con.Subjetivo,Con.Objetivo, Con.Evaluacion, Con.PlanEvolucion," +
                            " Con.ProximaConsulta, Con.Incapacidad, Con.Observaciones, place.DescCatLugarTrabajo,Nivel.DescCatNivel, Con.NombreArchivo, Con.Extension" +
                            " FROM tb_EvolucionMedica Con " +
                            " INNER JOIN tb_Empleados Emp ON  Con.IdEmpleado = Emp.IdEmpleado " +
                            " INNER JOIN tb_CatTipoAtencionMedica Atencion on Con.IdCatTipoAtencionMedica  = Atencion.IdCatTipoAtencionMedica " +
                            " FULL JOIN tb_CatLugaresTrabajo place ON place.IdCatLugarTrabajo = Emp.IdCatLugarTrabajo " +
                            " FULL JOIN tb_CatNivelesEmpresa Nivel ON Nivel.IdCatNivel = Emp.IdCatNivel" +
                            " WHERE Con.IdEvolucionMedica = " + IdEvolucionMedica + " ORDER BY IdEvolucionMedica DESC");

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

        public string getArchivoPdfConsultaEvolucion(int idEvolucionMedica)
        {
            string resultado = "";
            try
            {
                string archivoBase64 = "", extension = "", NombreArchivo = "";
                DataTable dt = new DataTable();
                dt = obtenerArchivoPdfBaseConsultaEvolucion(idEvolucionMedica);
                foreach (DataRow dr in dt.Rows)
                {
                    NombreArchivo = dr["NombreArchivo"].ToString();
                    extension = dr["Extension"].ToString();
                    archivoBase64 = Convert.ToBase64String((byte[])dr["Archivo"]);
                }
                resultado = string.Format("{0}|{1}|{2}", NombreArchivo, extension, archivoBase64);
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
            }
            return resultado;
        }

        private DataTable obtenerArchivoPdfBaseConsultaEvolucion(int idEvolucionMedica)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT Archivo, Extension, NombreArchivo FROM dbo.tb_EvolucionMedica " +
                            " WHERE IdEvolucionMedica = " + idEvolucionMedica);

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

        public EntEvolucionMedica GetConsultaPorId(int IdEvolucionMedica)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerConsultaPorId(IdEvolucionMedica);
                EntEvolucionMedica Consulta = new EntEvolucionMedica();

                foreach (DataRow dr in dt.Rows)
                {
                    Consulta.Medico = new EntEmpleado();
                    Consulta.Empleado = new EntEmpleado();
                    Consulta.UnidadOperativaEmpleado = new EntCatLugaresTrabajo();
                    Consulta.PuestoEmpleado = new EntCatNivelesEmpresa();
                    Consulta.AtencionMedica = new EntCatTipoAtencionMedica();
                    //byte[] archivoByte = null;
                    //string archivoBase64 = "";

                    Consulta.IdEvolucionMedica = int.Parse(dr["IdEvolucionMedica"].ToString());
                    Consulta.Empleado.IdEmpleado = int.Parse(dr["IdEmpleado"].ToString());
                    Consulta.Empleado.Nombres = dr["NombresEmpleado"].ToString();
                    Consulta.Empleado.ApellidoPaterno = dr["ApellidoPaternoEmpleado"].ToString();
                    Consulta.Empleado.ApellidoMaterno = dr["ApellidoMaternoEmpleado"].ToString();
                    Consulta.EdadEmpleado = int.Parse(dr["EdadEmpleado"].ToString());
                    Consulta.AntiguedadEmpresa = dr["AntiguedadEmpresa"].ToString();
                    Consulta.AntiguedadPuesto = dr["AntiguedadPuesto"].ToString();
                    Consulta.UnidadOperativaEmpleado.IdCatLugarTrabajo = int.Parse(dr["UnidadOperativaEmpleado"].ToString());
                    Consulta.UnidadOperativaEmpleado.DescCatLugarTrabajo = dr["DescCatLugarTrabajo"].ToString();
                    Consulta.PuestoEmpleado.IdCatNivel = int.Parse(dr["PuestoEmpleado"].ToString());
                    Consulta.PuestoEmpleado.DescCatNivel = dr["DescCatNivel"].ToString();
                    Consulta.ImpresionDiagnostica = dr["ImpresionDiagnostica"].ToString();
                    Consulta.FechaAtencion = Convert.ToDateTime(dr["FechaAtencion"]);
                    Consulta.AtencionMedica.IdCatTipoAtencionMedica = int.Parse(dr["IdCatTipoAtencionMedica"].ToString());
                    Consulta.AtencionMedica.DescTipoAtencionMedica = dr["DescTipoAtencionMedica"].ToString();
                    Consulta.Medico.IdEmpleado = Convert.ToInt32(dr["IdMedico"]);
                    Consulta.Subjetivo = dr["Subjetivo"].ToString();
                    Consulta.Objetivo = dr["Objetivo"].ToString();
                    Consulta.Evaluacion = dr["Evaluacion"].ToString();
                    Consulta.PlanEvolucion = dr["PlanEvolucion"].ToString();
                    Consulta.ProximaConsulta = Convert.ToDateTime(dr["ProximaConsulta"]);
                    Consulta.fechaStrProximaConsulta = Convert.ToDateTime(dr["ProximaConsulta"]).ToString("dd/MM/yyyy hh:mm");
                    //archivoByte = (byte[])dr["Archivo"];
                    //archivoBase64 = Convert.ToBase64String(archivoByte);
                    //Consulta.archivoPdf = (byte[])dr["Archivo"];
                    //Consulta.Archivo = dr["Archivo"].ToString();
                    Consulta.Incapacidad = int.Parse(dr["Incapacidad"].ToString());
                    Consulta.Observaciones = dr["Observaciones"].ToString();

                    Consulta.entGrupoEnfermedades = new EntGrupoEnfermedades();
                    Consulta.entGrupoEnfermedades.idGrupoEnfermedad = int.Parse(dr["idGrupoEnfermedad"].ToString());
                    Consulta.entGrupoEnfermedades.descGrupoEnfermedad = dr["descGrupoEnfermedad"].ToString();
                    Consulta.entTipoConsulta = new EntTipoConsulta();
                    Consulta.entTipoConsulta.idTipoConsulta = int.Parse(dr["idTipoConsulta"].ToString());
                    Consulta.entTipoConsulta.descTipoConsulta = dr["descTipoConsulta"].ToString();

                    Consulta.Extension = dr["Extension"].ToString();
                    Consulta.NombreArchivo = dr["NombreArchivo"].ToString();
                }

                return Consulta;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }


        private DataTable ObtnerIdEvolucionMedica(int IdEmpleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select MAX(IdEvolucionMedica) IdEvolucionMedica  from tb_EvolucionMedica where IdEmpleado = " + IdEmpleado);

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

        public int GetIdEvolucionMedicaDat(int IdEmpleado)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtnerIdEvolucionMedica(IdEmpleado);
                int IdEvolucionMedica = 0;

                IdEvolucionMedica = Convert.ToInt32(dt.Rows[0]["IdEvolucionMedica"]);

                return IdEvolucionMedica;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int insertChunkedNE(string fragmento, int idFichaMedica, int idTipoAuxiliar)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    int insertChunk = 0;

                    StringBuilder Query = new StringBuilder();
                    Query.Append("insert into ChunkArchive (chunk,tipoAuxiliar,idIdentificador) " +
                                 "values('" + fragmento + "'," + idTipoAuxiliar + "," + idFichaMedica + ")");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    connection.Open();
                    insertChunk = com.ExecuteNonQuery();
                    connection.Close();


                    return insertChunk;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public List<String> getChunkedNE(int idFichaMedica, int idTipoAuxiliar)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = getChunkeddNE(idFichaMedica, idTipoAuxiliar);
                List<String> listaAux = new List<String>();
                foreach (DataRow dr in dt.Rows)
                {
                    String chunkedFile = (dr["chunk"].ToString());
                    listaAux.Add(chunkedFile);
                }
                return listaAux;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }


        public DataTable getChunkeddNE(int idFichaMedica, int idTipoAuxiliar)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    // se deja como id HistoriaClinica para la reutilizacion de la tabla
                    Query.Append("SELECT chunk,tipoAuxiliar,idIdentificador FROM ChunkArchive where tipoAuxiliar = " + idTipoAuxiliar + " and idIdentificador =" + idFichaMedica + " order by idChunk asc");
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

        public int deleteChunkedArchivosNEE(int idFichaMedica, int idTipoAuxiliara)
        {
            int LineasAfectadas = 0;
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder query = new StringBuilder();
                    query.Append(" DELETE FROM ChunkArchive " +
                                " where tipoAuxiliar = " + idTipoAuxiliara + " and idIdentificador =" + idFichaMedica);
                    SqlCommand comm = new SqlCommand(query.ToString(), connection);
                    connection.Open();
                    comm.ExecuteNonQuery();
                    connection.Close();
                    return LineasAfectadas;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

        }

        public int insertArchivoNEE(EntEvolucionMedica consultaMedica)
        {
            int LineasAfectadas = 0;
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_InsertArchivoNotaEvolucion", connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@Archivo", consultaMedica.archivoPdf);
                    com.Parameters.AddWithValue("@IdEvolucionMedica", consultaMedica.IdEvolucionMedica);
                    com.Parameters.AddWithValue("@ExtensionArchivo", consultaMedica.Extension);
                    connection.Open();
                    LineasAfectadas = com.ExecuteNonQuery();

                    connection.Close();
                }
                return LineasAfectadas;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public int ActualizaArchivo(byte[] Archivo, string Extension, string NombreArchivo, string IdEvolucionMedica)
        {
            int LineasAfectadas = 0;
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_ActualizaTbEvolucionMedicaArchivo", connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@Archivo", Archivo);
                    com.Parameters.AddWithValue("@Extension", Extension);
                    com.Parameters.AddWithValue("@NombreArchivo", NombreArchivo);
                    com.Parameters.AddWithValue("@IdEvolucionMedica", IdEvolucionMedica);
                    connection.Open();
                    LineasAfectadas = com.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
            return LineasAfectadas;
        }

        public List<Dictionary<string, string>> configuracionesGenerales()
        {
            DataTable dt = new DataTable();
            List < Dictionary < string,string>> resultado = new List<Dictionary<string, string>>();
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_ConsultaTbConfiguracionGeneral", connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@Seccion", "NOTAEVOLUCION");
                    SqlDataAdapter da = new SqlDataAdapter(com);
                    da.Fill(dt);
                }
                foreach (DataRow dr in dt.Rows)
                {
                    Dictionary<string, string> fila = new Dictionary<string, string>();
                    foreach (DataColumn dc in dt.Columns)
                    {
                        fila.Add(dc.ColumnName, dr[dc].ToString());
                    }
                    resultado.Add(fila);
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
            return resultado;
        }

    }
}