using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using com.inssoftmx.Entity;
using com.inssoftmx.Utils;

namespace com.inssoftmx.Data
{
    public class DatBuzonDeQuejas
    {
        /// <summary>
        /// Variable de log.
        /// </summary>
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public List<EntClasificacionDenuncia> obtenerClasificacionDenuncia()
        {
            List<EntClasificacionDenuncia> clasificaciones = new List<EntClasificacionDenuncia>();

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT clasificacion.idClasificacion, clasificacion.descripcion 
                        FROM tb_CatClasificacionDenuncia clasificacion";

                    SqlCommand comQuery = new SqlCommand(query, connection);

                    connection.Open();

                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            EntClasificacionDenuncia clasificacion = new EntClasificacionDenuncia();
                            clasificacion.idClasificacionDenuncia = Convert.ToInt32(dr["idClasificacion"]);
                            clasificacion.descripcion = Convert.ToString(dr["descripcion"]);

                            clasificaciones.Add(clasificacion);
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

            return clasificaciones;
        }

        public List<EntCatValores> obtenerEstatusDenuncia()
        {
            List<EntCatValores> listEstatus = new List<EntCatValores>();

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"select idGrupo, clave, valor from tb_CatValores where idGrupo = 35";

                    SqlCommand comQuery = new SqlCommand(query, connection);

                    connection.Open();

                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            EntCatValores estatus = new EntCatValores();
                            estatus.idGrupo = Convert.ToInt32(dr["idGrupo"]);
                            estatus.clave = Convert.ToString(dr["clave"]);
                            estatus.valor = Convert.ToString(dr["valor"]);
                            listEstatus.Add(estatus);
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

            return listEstatus;
        }

        public List<int> contadorArchivosSeguimiento(string idSeguimiento)
        {
            List<int> contador = new List<int>();
            string query = "";
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {

                    query = UtQueries.OBTENER_CONTEO_ARCHIVOS_SEGUIMIENTO;
                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idSeguimiento", SqlDbType.VarChar);
                    comQuery.Parameters["@idSeguimiento"].Value = idSeguimiento;

                    connection.Open();

                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            contador.Add(Convert.ToInt32(dr["idArchivo"]));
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

            return contador;
        }

        public EntRespuesta cambiarEstatusTicket(string ticket, int idEstatus)
        {
            EntRespuesta resultado = new EntRespuesta();
            string update = "";
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    update = UtQueries.ACTUALIZAR_TICKET_QUEJA;

                    SqlCommand comUpdate = new SqlCommand(update, connection);
                    comUpdate.Parameters.Add("@ticket", SqlDbType.VarChar);
                    comUpdate.Parameters["@ticket"].Value = ticket;
                    comUpdate.Parameters.Add("@clave", SqlDbType.VarChar);
                    comUpdate.Parameters["@clave"].Value = idEstatus;
                    connection.Open();
                    int numFilasUpdate = comUpdate.ExecuteNonQuery();
                    resultado.respuesta = numFilasUpdate > 0;

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                update = update.Replace("@ticket", ticket.ToString());
                update = update.Replace("@clave", idEstatus.ToString());
                
                resultado.mensaje = "código de seguimiento No: " + UtRespuesta.siguiente();
                resultado.esExcepcion = true;
                log.Error(resultado.mensaje + " " + update, ex);
                return resultado;
                throw new ApplicationException(resultado.mensaje + ex.Message);
            }

            return resultado;
        }

        public EntArchivosBuzonQueja obtenerArchivosSeguimiento(int idArchivoSeguimiento)
        {
            EntArchivosBuzonQueja archivo = new EntArchivosBuzonQueja();
            string query = "";
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {

                    query = UtQueries.OBTENER_ARCHIVOS_ID_SEGUIMIENTO;
                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idArchivoSeguimiento", SqlDbType.Int);
                    comQuery.Parameters["@idArchivoSeguimiento"].Value = idArchivoSeguimiento;

                    connection.Open();

                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            archivo.binario = (byte[])dr["binario"];
                            archivo.extension = Convert.ToString(dr["extension"]);
                            archivo.nombre = Convert.ToString(dr["nombre"]);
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

            return archivo;
        }

        public EntRespuesta guardaArchivosQuejaSeguimientos(byte[] archivoBinario, string extension, string nombreArchivo, int idSeguimiento)
        {
            EntRespuesta resultado = new EntRespuesta();
            string insert = "";
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    insert = @"INSERT INTO tb_ArchivosTicketSeguimiento 
                        VALUES(@nombre, @extension, @binario, @idSeguimiento)";

                    SqlCommand comInsert = new SqlCommand(insert, connection);
                    comInsert.Parameters.Add("@nombre", SqlDbType.VarChar);
                    comInsert.Parameters["@nombre"].Value = nombreArchivo;
                    comInsert.Parameters.Add("@extension", SqlDbType.VarChar);
                    comInsert.Parameters["@extension"].Value = extension;
                    comInsert.Parameters.Add("@binario", SqlDbType.VarBinary);
                    comInsert.Parameters["@binario"].Value = archivoBinario;
                    comInsert.Parameters.Add("@idSeguimiento", SqlDbType.Int);
                    comInsert.Parameters["@idSeguimiento"].Value = idSeguimiento;

                    connection.Open();
                    int numFilasInsert = comInsert.ExecuteNonQuery();
                    resultado.respuesta = numFilasInsert > 0;

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                insert = insert.Replace("@nombre", nombreArchivo.ToString());
                insert = insert.Replace("@extension", extension.ToString());
                //insert = insert.Replace("@binario", archivoBinario.ToString());
                insert = insert.Replace("@idSeguimiento", idSeguimiento.ToString());

                resultado.mensaje = "código de seguimiento No: " + UtRespuesta.siguiente();
                resultado.esExcepcion = true;
                log.Error(resultado.mensaje + " " + insert, ex);
                return resultado;
                throw new ApplicationException(resultado.mensaje + ex.Message);
            }

            return resultado;
        }

        public EntRespuesta guardaSeguimiento(EntSeguimientoQueja seguimiento)
        {
            EntRespuesta resultado = new EntRespuesta();
            string insert = "";
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    
                    insert = @"INSERT INTO tb_SeguimientoBuzon 
                        VALUES(@ticket, @titulo,@seguimiento)";
                    string query = @"select idSeguimiento from tb_SeguimientoBuzon where titulo = @titulo
                        and ticket = @ticket";

                    SqlCommand comInsert = new SqlCommand(insert, connection);
                    comInsert.Parameters.Add("@ticket", SqlDbType.VarChar);
                    comInsert.Parameters["@ticket"].Value = seguimiento.ticket;
                    comInsert.Parameters.Add("@titulo", SqlDbType.VarChar);
                    comInsert.Parameters["@titulo"].Value = seguimiento.titulo;
                    comInsert.Parameters.Add("@seguimiento", SqlDbType.VarChar);
                    comInsert.Parameters["@seguimiento"].Value = seguimiento.seguimiento;
                    SqlCommand comSelect = new SqlCommand(query, connection);
                    comSelect.Parameters.Add("@ticket", SqlDbType.VarChar);
                    comSelect.Parameters["@ticket"].Value = seguimiento.ticket;
                    comSelect.Parameters.Add("@titulo", SqlDbType.VarChar);
                    comSelect.Parameters["@titulo"].Value = seguimiento.titulo;
                    connection.Open();
                    int numFilasInsert = comInsert.ExecuteNonQuery();
                    resultado.respuesta = numFilasInsert > 0;
                    SqlDataReader dr = comSelect.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            resultado.idSeguimiento = Convert.ToInt32(dr["idSeguimiento"]);
                        }
                    }
                     
                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                insert = insert.Replace("@ticket", seguimiento.ticket.ToString());
                insert = insert.Replace("@titulo", seguimiento.titulo.ToString());
                insert = insert.Replace("@seguimiento", seguimiento.seguimiento.ToString());

                resultado.mensaje = "código de seguimiento No: " + UtRespuesta.siguiente();
                resultado.esExcepcion = true;
                log.Error(resultado.mensaje + " " + insert, ex);
                return resultado;
                throw new ApplicationException(resultado.mensaje + ex.Message);
            }

            return resultado;
        }

        public List<int> contadorArchivosQueja(string ticket)
        {
            List<int> contador = new List<int>();
            string query = "";
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {

                    query = UtQueries.OBTENER_CONTEO_ARCHIVOS_TICKET;
                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@ticket", SqlDbType.VarChar);
                    comQuery.Parameters["@ticket"].Value = ticket;

                    connection.Open();

                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            contador.Add(Convert.ToInt32(dr["idArchivo"]));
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

            return contador;
        }

        public EntArchivosBuzonQueja obtenerArchivosTicket(string idArchivoTicket)
        {
            EntArchivosBuzonQueja archivo = new EntArchivosBuzonQueja();
            string query = "";
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {

                    query = UtQueries.OBTENER_ARCHIVOS_TICKET;
                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idArchivoTicket", SqlDbType.VarChar);
                    comQuery.Parameters["@idArchivoTicket"].Value = idArchivoTicket;

                    connection.Open();

                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            archivo.binario = (byte[])dr["binario"];
                            archivo.extension = Convert.ToString(dr["extension"]);
                            archivo.nombre = Convert.ToString(dr["nombre"]);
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

            return archivo;
        }

        public EntBuzonDeQuejas obtenerInfoTicket(string ticket)
        {
            EntBuzonDeQuejas queja = new EntBuzonDeQuejas();
            queja = informacionQueja(ticket);
            //queja.listArchivoTicket = obtenerListaArchivos(ticket);
            queja.listSeguimiento = obtenerListaSeguimientos(ticket);
            return queja;
        }

        private List<EntSeguimientoQueja> obtenerListaSeguimientos(string ticket)
        {
            List<EntSeguimientoQueja> listaSeguimientos = new List<EntSeguimientoQueja>();
            string query = "";
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {

                    query = UtQueries.OBTENER_SEGUIMIENTO_TICKET;
                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@ticket", SqlDbType.VarChar);
                    comQuery.Parameters["@ticket"].Value = ticket;

                    connection.Open();

                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            EntSeguimientoQueja seguimientoQueja = new EntSeguimientoQueja();
                            seguimientoQueja.idSegimiento = Convert.ToInt32(dr["idSeguimiento"]);
                            seguimientoQueja.ticket = Convert.ToString(dr["ticket"]);
                            seguimientoQueja.titulo = Convert.ToString(dr["titulo"]);
                            seguimientoQueja.seguimiento = Convert.ToString(dr["seguimiento"]);
                            listaSeguimientos.Add(seguimientoQueja);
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

            return listaSeguimientos;
        }

        private EntBuzonDeQuejas informacionQueja(string ticket)
        {
            EntBuzonDeQuejas queja = new EntBuzonDeQuejas();
            string query = "";
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    
                    query = UtQueries.OBTENER_INFO_TICKET;
                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@ticket", SqlDbType.VarChar);
                    comQuery.Parameters["@ticket"].Value = ticket;

                    connection.Open();

                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            queja.ticket = Convert.ToString(dr["ticket"]);
                            queja.fechaInicioHechosStr = Convert.ToDateTime(dr["fechaDesde"]).ToString("dd/MM/yyyy");
                            queja.fechaFinHechosStr = Convert.ToDateTime(dr["fechaHasta"]).ToString("dd/MM/yyyy");
                            queja.comoSeDioCuenta = Convert.ToString(dr["como"]);
                            queja.personasInvlucradas = Convert.ToString(dr["personas"]);
                            queja.dondeSucedieronHechos = Convert.ToString(dr["donde"]);
                            queja.direccionHechos = Convert.ToString(dr["direccion"]);
                            queja.descripcionOcurrido = Convert.ToString(dr["descripcion"]);
                            queja.entClasificacionDenuncia = new EntClasificacionDenuncia(); ;
                            queja.entClasificacionDenuncia.descripcion = Convert.ToString(dr["clasificacion"]);
                            queja.entClasificacionDenuncia.idClasificacionDenuncia = Convert.ToInt32(dr["idClasificacion"]);
                            queja.estatus = Convert.ToString(dr["valor"]);
                            queja.archivoEvidenciaStr = Convert.ToString(dr["nombreArchivo"]);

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

            return queja;
        }


        public List<EntBuzonDeQuejas> obtenerQuejas(string tipoAccesoSesion, int idEmpleado,int idCentroDeTrabajo)
        {
            List<EntBuzonDeQuejas> quejas = new List<EntBuzonDeQuejas>();
            string query = "";
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    if (tipoAccesoSesion.Equals("Colaborador"))
                    {
                        query = UtQueries.OBTENER_INFO_TABLA_QUEJAS_TRABAJADOR;
                    }
                    else
                    {
                        query = UtQueries.OBTENER_INFO_TABLA_QUEJAS_PATRON;
                    }
                     

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idEmpleado", SqlDbType.Int);
                    comQuery.Parameters["@idEmpleado"].Value = idEmpleado;
                    comQuery.Parameters.Add("@idCentroDeTrabajo", SqlDbType.Int);
                    comQuery.Parameters["@idCentroDeTrabajo"].Value = idCentroDeTrabajo;

                    

                    connection.Open();

                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            EntBuzonDeQuejas queja = new EntBuzonDeQuejas();
                            EntClasificacionDenuncia clasificacion = new EntClasificacionDenuncia();
                            EntEmpleado entEmpleado = new EntEmpleado();
                            queja.ticket = Convert.ToString(dr["ticket"]);
                            queja.fechaAltaQuejaStr = Convert.ToDateTime(dr["fechaAlta"]).ToString("dd/MM/yyyy");
                            queja.entClasificacionDenuncia = clasificacion;
                            queja.entClasificacionDenuncia.descripcion = Convert.ToString(dr["descripcion"]);
                            queja.entClasificacionDenuncia.idClasificacionDenuncia = Convert.ToInt32(dr["idClasificacion"]);
                            queja.estatus = Convert.ToString(dr["valor"]);
                            queja.entEmpleado = entEmpleado;
                            queja.entEmpleado.IdEmpleado = Convert.ToInt32(dr["idEmpleado"]);
                            queja.entEmpleado.ApellidoPaterno = Convert.ToString(dr["apellidoPaterno"]);
                            queja.entEmpleado.ApellidoMaterno = Convert.ToString(dr["apellidoMaterno"]);
                            queja.entEmpleado.Nombres = Convert.ToString(dr["nombres"]);
                            quejas.Add(queja);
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

            return quejas;
        }

        

        public EntRespuesta guardaArchivosQueja(byte[] archivoBinario, string extension, string nombreArchivo, string ticket)
        {
            EntRespuesta resultado = new EntRespuesta();
            string insert = "";
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    insert = @"INSERT INTO tb_ArchivosTicket 
                        VALUES(@nombre, @extension, @binario, @ticket)";

                    SqlCommand comInsert = new SqlCommand(insert, connection);
                    comInsert.Parameters.Add("@nombre", SqlDbType.VarChar);
                    comInsert.Parameters["@nombre"].Value = nombreArchivo;
                    comInsert.Parameters.Add("@extension", SqlDbType.VarChar);
                    comInsert.Parameters["@extension"].Value = extension;
                    comInsert.Parameters.Add("@binario", SqlDbType.VarBinary);
                    comInsert.Parameters["@binario"].Value = archivoBinario;
                    comInsert.Parameters.Add("@ticket", SqlDbType.VarChar);
                    comInsert.Parameters["@ticket"].Value = ticket;

                    connection.Open();
                    int numFilasInsert = comInsert.ExecuteNonQuery();
                    resultado.respuesta = numFilasInsert > 0;

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                insert = insert.Replace("@nombre", nombreArchivo.ToString());
                insert = insert.Replace("@extension", extension.ToString());
                //insert = insert.Replace("@binario", archivoBinario.ToString());
                insert = insert.Replace("@ticket", ticket.ToString());

                resultado.mensaje = "código de seguimiento No: " + UtRespuesta.siguiente();
                resultado.esExcepcion = true;
                log.Error(resultado.mensaje + " " + insert, ex);
                return resultado;
                throw new ApplicationException(resultado.mensaje + ex.Message);
            }

            return resultado;
        }

        public EntRespuesta guardaQueja(EntBuzonDeQuejas queja)
        {
            EntRespuesta resultado = new EntRespuesta();
            string insert = "";
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    insert = @"INSERT INTO tb_BuzonQuejas 
                    VALUES(@ticket, GETDATE(), @fechaDesde, @fechaHasta, @como,
                    @personas, @donde, @direccion, @descripcion,@idEmpleado,
					@idClasificacion, @idGrupo, @clave)";

                    SqlCommand comInsert = new SqlCommand(insert, connection);
                    comInsert.Parameters.Add("@ticket", SqlDbType.VarChar);
                    comInsert.Parameters["@ticket"].Value = queja.ticket;
                    comInsert.Parameters.Add("@fechaDesde", SqlDbType.DateTime);
                    comInsert.Parameters["@fechaDesde"].Value = queja.fechaInicioHechos;
                    comInsert.Parameters.Add("@fechaHasta", SqlDbType.DateTime);
                    comInsert.Parameters["@fechaHasta"].Value = queja.fechaFinHechos;
                    comInsert.Parameters.Add("@como", SqlDbType.VarChar);
                    comInsert.Parameters["@como"].Value = queja.comoSeDioCuenta;
                    comInsert.Parameters.Add("@personas", SqlDbType.VarChar);
                    comInsert.Parameters["@personas"].Value = queja.personasInvlucradas;
                    comInsert.Parameters.Add("@donde", SqlDbType.VarChar);
                    comInsert.Parameters["@donde"].Value = queja.dondeSucedieronHechos;
                    comInsert.Parameters.Add("@direccion", SqlDbType.VarChar);
                    comInsert.Parameters["@direccion"].Value = queja.direccionHechos;
                    comInsert.Parameters.Add("@descripcion", SqlDbType.VarChar);
                    comInsert.Parameters["@descripcion"].Value = queja.descripcionOcurrido;
                    comInsert.Parameters.Add("@idEmpleado", SqlDbType.Int);
                    comInsert.Parameters["@idEmpleado"].Value = queja.idEmpleado;
                    comInsert.Parameters.Add("@idClasificacion", SqlDbType.Int);
                    comInsert.Parameters["@idClasificacion"].Value = queja.entClasificacionDenuncia.idClasificacionDenuncia;
                    comInsert.Parameters.Add("@idGrupo", SqlDbType.Int);
                    comInsert.Parameters["@idGrupo"].Value = 35;
                    comInsert.Parameters.Add("@clave", SqlDbType.NVarChar);
                    comInsert.Parameters["@clave"].Value = "1";

                    connection.Open();
                    int numFilasInsert = comInsert.ExecuteNonQuery();
                    resultado.respuesta = numFilasInsert > 0;

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                insert = insert.Replace("@ticket", queja.ticket.ToString());
                insert = insert.Replace("@fechaDesde", queja.fechaInicioHechos.ToString());
                insert = insert.Replace("@fechaHasta", queja.fechaFinHechos.ToString());
                insert = insert.Replace("@como", queja.comoSeDioCuenta.ToString());
                insert = insert.Replace("@personas", queja.personasInvlucradas.ToString());
                insert = insert.Replace("@donde", queja.dondeSucedieronHechos.ToString());
                insert = insert.Replace("@direccion", queja.direccionHechos.ToString());
                insert = insert.Replace("@descripcion", queja.descripcionOcurrido.ToString());
                insert = insert.Replace("@idEmpleado", queja.idEmpleado.ToString());
                insert = insert.Replace("@idClasificacion", queja.entClasificacionDenuncia.idClasificacionDenuncia.ToString());
                insert = insert.Replace("@idGrupo", "35");
                insert = insert.Replace("@clave","1");
                
                resultado.mensaje = "código de seguimiento No: " + UtRespuesta.siguiente();
                resultado.esExcepcion = true;
                log.Error(resultado.mensaje + " " + insert, ex);
                return resultado;
                throw new ApplicationException(resultado.mensaje + ex.Message);
            }

            return resultado;
        }
        
    }
}
