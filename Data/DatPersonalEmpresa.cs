using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace com.inssoftmx.Data
{
    public class DatPersonalEmpresa 
    {
         private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private const int ID_GRUPO_ASIGNACION_CENTRO_TRABAJO = 42;
        private const string CLAVE_ORIGEN_CENTO_TRABAJO = "1";
        public int InsertPersonalEmpleadoSinFoto(EntEmpleado PersonalEmpresa)
        {
            var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
            SqlConnection connection = new SqlConnection(connectionString);

            try
            {
                using (connection)
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("INSERT INTO dbo.tb_Empleados");
                    Query.Append("(IdEmpresa,");
                    Query.Append("NoColaborador,");
                    Query.Append("ApellidoPaterno,");
                    Query.Append("ApellidoMaterno,");
                    Query.Append("Nombres,");
                    Query.Append("IdGenero,");
                    Query.Append("FechaNacimiento,");
                    Query.Append("Edad,");
                    Query.Append("CURP,");
                    Query.Append("RFC,");
                    Query.Append("IdCatEstadoCivil,");
                    Query.Append("LugarNacimiento,");
                    Query.Append("IdCatNacionalidad,");
                    Query.Append("IdCatEscolaridad,");
                    Query.Append("Calle,");
                    Query.Append("Numero,");
                    Query.Append("IdCP,");
                    Query.Append("TelefonoParticular,");
                    Query.Append("TelefonoOficina,");
                    Query.Append("ExtensionOficina,");
                    Query.Append("Celular,");
                    Query.Append("EMail,");
                    Query.Append("FechaAltaEmpresa,");
                    Query.Append("FechaAltaPrograma,");
                    Query.Append("IdCatNivel,");
                    Query.Append("IdCatLugarTrabajo,");
                    Query.Append("IdServicioMedico,");
                    Query.Append("DescServiciomedico,");
                    Query.Append("IdCatReligion,");
                    Query.Append("TipoColaborador,");
                    Query.Append("Estatus,");
                    Query.Append("CedulaProfesional,");
                    Query.Append("IdCatAreaSalud,");
                    Query.Append("IdCatDivision,");
                    Query.Append("IdCatTerritorio,");
                    Query.Append("IdCatEstatalBinomio,");
                    Query.Append("IdCatRegionPlanta,");
                    Query.Append("IdCatUnidadNegocio,");
                    Query.Append("IdCatNivelPuesto)");
                    Query.Append(" OUTPUT inserted.IdEmpleado ");
                    Query.Append("VALUES(" + PersonalEmpresa.Empresa.IdEmpresa + ",");
                    Query.Append("'" + PersonalEmpresa.NoColaborador + "',");
                    Query.Append(" dbo.encriptionValue('" + PersonalEmpresa.ApellidoPaterno + "') ,");
                    Query.Append(" dbo.encriptionValue('" + PersonalEmpresa.ApellidoMaterno + "') ,");
                    Query.Append(" dbo.encriptionValue('" + PersonalEmpresa.Nombres + "') ,");
                    Query.Append("" + PersonalEmpresa.IdGenero + ",");
                    Query.Append(" dbo.encriptionValue('" + PersonalEmpresa.FechaNacimiento + "') ,");
                    Query.Append(" dbo.encriptionValue('" + PersonalEmpresa.Edad + "') ,");
                    Query.Append(" dbo.encriptionValue('" + PersonalEmpresa.CURP + "') ,");
                    Query.Append(" dbo.encriptionValue('" + PersonalEmpresa.RFC + "') ,");
                    Query.Append("" + PersonalEmpresa.EstadoCivil.IdCatEstadoCivil + ",");
                    Query.Append("'" + PersonalEmpresa.LugarNacimiento + "',");
                    Query.Append("" + PersonalEmpresa.Nacionalidades.IdCatNacionalidad + ",");
                    Query.Append("" + PersonalEmpresa.Escolaridad.IdCatEscolaridad + ",");
                    Query.Append(" dbo.encriptionValue('" + PersonalEmpresa.Calle + "') ,");
                    Query.Append(" dbo.encriptionValue('" + PersonalEmpresa.Numero + "') ,");
                    Query.Append("" + PersonalEmpresa.CodigoPostal.IdCP + ",");
                    Query.Append("'" + PersonalEmpresa.TelefonoParticular + "',");
                    Query.Append("'" + PersonalEmpresa.TelefonoOficina + "',");
                    Query.Append("'" + PersonalEmpresa.ExtOficina + "',");
                    Query.Append(" dbo.encriptionValue('" + PersonalEmpresa.Celular + "') ,");
                    Query.Append(" dbo.encriptionValue('" + PersonalEmpresa.Email + "') ,");
                    Query.Append("'" + formatDate(PersonalEmpresa.FechaAltaEmpresa) + "',");
                    Query.Append("'" + formatDate(PersonalEmpresa.FechaAltaPrograma)+ "',");
                    Query.Append("" + PersonalEmpresa.NivelEmpresa.IdCatNivel + ",");
                    Query.Append("" + PersonalEmpresa.LugarDeTrabajo.IdCatLugarTrabajo + ",");
                    Query.Append("" + PersonalEmpresa.IdServicioMedico + ",");
                    Query.Append(" dbo.encriptionValue('" + PersonalEmpresa.DescServiciomedico + "') ,");
                    Query.Append("" + PersonalEmpresa.Religion.IdCatReligion + ",");
                    Query.Append("" + PersonalEmpresa.TipoColaborador + ",");
                    Query.Append("" + 1 + ",");
                    Query.Append(" dbo.encriptionValue('" + PersonalEmpresa.CedulaProfesional + "') ,");// 1)
                    Query.Append("" + PersonalEmpresa.AreadeSalud.IdCatAreaSalud + ",");
                    Query.Append("" + PersonalEmpresa.Division.IdCatDivision + ",");
                    Query.Append("" + PersonalEmpresa.Territorio.IdCatTerritorio + ",");
                    Query.Append("" + PersonalEmpresa.EstatalBinomio.IdCatEstatalBinomio + ",");
                    Query.Append("" + PersonalEmpresa.RegionPlanta.IdCatRegionPlanta + ",");
                    Query.Append("" + PersonalEmpresa.UnidadNegocio.IdCatUnidadNegocio + ",");
                    Query.Append("" + PersonalEmpresa.NivelPuesto.IdCatNivelPuesto + " )");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    int idEmpleado = 0;
                    connection.Open();
                    idEmpleado = Convert.ToInt32(com.ExecuteScalar());

                    return idEmpleado;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }

        public string obtenerMensageLicencias(int tipoCatalogo)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT ");
                    Query.Append("cv.valor ");
                    Query.Append("from tb_CatValores cv ");
                    Query.Append("where cv.idGrupo = " + tipoCatalogo);
                    Query.Append("and cv.clave = 'NOM35MNHL' ");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    string mensaje = string.Empty;
                    connection.Open();
                    mensaje = com.ExecuteScalar().ToString();
                    return mensaje;

                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private string formatDate(string value) {
            string[] words = value.Split('/');
            string result = "";
            foreach (var data in words.Reverse())
            {
                result = result + data;
            }

            return result;
        }
        public int InsertPersonalEmpleadoConFoto(EntEmpleado PersonalEmpresa)
        {
            var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
            SqlConnection connection = new SqlConnection(connectionString);

            try
            {
                using (connection)
                {
                    SqlCommand com = new SqlCommand("Spr_InsertEmpleado", connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@IdEmpresa", PersonalEmpresa.Empresa.IdEmpresa);
                    com.Parameters.AddWithValue("@NoColaborador", PersonalEmpresa.NoColaborador);
                    com.Parameters.AddWithValue("@ApellidoPaterno", PersonalEmpresa.ApellidoPaterno);
                    com.Parameters.AddWithValue("@ApellidoMaterno", PersonalEmpresa.ApellidoMaterno);
                    com.Parameters.AddWithValue("@Nombres", PersonalEmpresa.Nombres);
                    com.Parameters.AddWithValue("@IdGenero", PersonalEmpresa.IdGenero);
                    com.Parameters.AddWithValue("@FechaNacimiento", PersonalEmpresa.FechaNacimiento);
                    com.Parameters.AddWithValue("@Edad", PersonalEmpresa.Edad);
                    com.Parameters.AddWithValue("@CURP", PersonalEmpresa.CURP);
                    com.Parameters.AddWithValue("@RFC", PersonalEmpresa.RFC);
                    com.Parameters.AddWithValue("@IdEstadoCivil", PersonalEmpresa.EstadoCivil.IdCatEstadoCivil);
                    com.Parameters.AddWithValue("@LugarNacimiento", PersonalEmpresa.LugarNacimiento);
                    com.Parameters.AddWithValue("@IdNacionalidad", PersonalEmpresa.Nacionalidades.IdCatNacionalidad);
                    com.Parameters.AddWithValue("@IdEscolaridad", PersonalEmpresa.Escolaridad.IdCatEscolaridad);
                    com.Parameters.AddWithValue("@Fotografia", PersonalEmpresa.Fotografia);
                    com.Parameters.AddWithValue("@Calle", PersonalEmpresa.Calle);
                    com.Parameters.AddWithValue("@Numero", PersonalEmpresa.Numero);
                    com.Parameters.AddWithValue("@IdcodigoPostal", PersonalEmpresa.CodigoPostal.IdCP);
                    com.Parameters.AddWithValue("@TelefonoParticular", PersonalEmpresa.TelefonoParticular);
                    com.Parameters.AddWithValue("@TelefonoOficina", PersonalEmpresa.TelefonoOficina);
                    com.Parameters.AddWithValue("@ExtensionOficina", PersonalEmpresa.ExtOficina);
                    com.Parameters.AddWithValue("@Celular", PersonalEmpresa.Celular);
                    com.Parameters.AddWithValue("@Email", PersonalEmpresa.Email);
                    com.Parameters.AddWithValue("@FechaAltaEmpresa", PersonalEmpresa.FechaAltaEmpresa);
                    com.Parameters.AddWithValue("@FechaAltaPrograma", PersonalEmpresa.FechaAltaPrograma);
                    com.Parameters.AddWithValue("@IdCatNivel", (PersonalEmpresa.NivelEmpresa.IdCatNivel == 0 ? string.Empty : PersonalEmpresa.NivelEmpresa.IdCatNivel.ToString()));
                    com.Parameters.AddWithValue("@IdLugarTrabajo", PersonalEmpresa.LugarDeTrabajo.IdCatLugarTrabajo);
                    com.Parameters.AddWithValue("@IdServicioMedico", PersonalEmpresa.IdServicioMedico);
                    com.Parameters.AddWithValue("@DescServicioMedico", PersonalEmpresa.DescServiciomedico);
                    com.Parameters.AddWithValue("@IdReligion", PersonalEmpresa.Religion.IdCatReligion);
                    com.Parameters.AddWithValue("@TipoColaborador", PersonalEmpresa.TipoColaborador);
                    com.Parameters.AddWithValue("@Estatus", PersonalEmpresa.Estatus);
                    com.Parameters.AddWithValue("@CedulaProfesional", PersonalEmpresa.CedulaProfesional);
                    com.Parameters.AddWithValue("@IdCatAreaSalud", PersonalEmpresa.AreadeSalud.IdCatAreaSalud);
                    com.Parameters.AddWithValue("@IdCatDivision", PersonalEmpresa.Division.IdCatDivision);
                    com.Parameters.AddWithValue("@IdCatTerritorio", PersonalEmpresa.Territorio.IdCatTerritorio);
                    com.Parameters.AddWithValue("@IdCatEstatalBinomio", PersonalEmpresa.EstatalBinomio.IdCatEstatalBinomio);
                    com.Parameters.AddWithValue("@IdCatRegionPlanta", PersonalEmpresa.RegionPlanta.IdCatRegionPlanta);
                    com.Parameters.AddWithValue("@IdCatUnidadNegocio", PersonalEmpresa.UnidadNegocio.IdCatUnidadNegocio);
                    com.Parameters.AddWithValue("@IdCatNivelPuesto", PersonalEmpresa.NivelPuesto.IdCatNivelPuesto);
                    int idEmpleado = 0;
                    connection.Open();
                    idEmpleado = Convert.ToInt32(com.ExecuteScalar());

                    return idEmpleado;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }


        public void InsertInformacionCatalogoNom035(int idEmpleado, int idGrupo, string clave)
        {
            var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
            SqlConnection connection = new SqlConnection(connectionString);

            try
            {
                using (connection)
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("INSERT INTO dbo.tb_EmpleadoInfoCat ");
                    Query.Append("(idEmpleado,");
                    Query.Append("idGrupo,");
                    Query.Append("clave ) ");
                    Query.Append("VALUES("+idEmpleado+ ",");
                    Query.Append(""+ idGrupo + ",");
                    Query.Append("'" + clave + "')");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    int Estatus = 0;
                    connection.Open();
                    Estatus = com.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }

        public void UpdateInformacionCatalogoNom035(int idEmpleado, int idGrupo, string clave)
        {
            var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
            SqlConnection connection = new SqlConnection(connectionString);

            try
            {
                using (connection)
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append(" UPDATE tb_EmpleadoInfoCat ");
                    Query.Append(" SET clave ='"+clave+"' ");
                    Query.Append(" WHERE idEmpleado =" + idEmpleado+" ");
                    Query.Append(" and idGrupo = " + idGrupo+"");
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    int Estatus = 0;
                    connection.Open();
                    Estatus = com.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }


        public int UpdatePersonalEmpleado(EntEmpleado PersonalEmpresa)
        {
            var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
            SqlConnection connection = new SqlConnection(connectionString);

            try
            {
                using (connection)
                {
                    SqlCommand com = new SqlCommand("Spr_UpdateEmpleado", connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@IdEmpresa", PersonalEmpresa.Empresa.IdEmpresa);
                    com.Parameters.AddWithValue("@IdEmpleado", PersonalEmpresa.IdEmpleado);
                    com.Parameters.AddWithValue("@NoColaborador", PersonalEmpresa.NoColaborador);
                    com.Parameters.AddWithValue("@ApellidoPaterno", PersonalEmpresa.ApellidoPaterno);
                    com.Parameters.AddWithValue("@ApellidoMaterno", PersonalEmpresa.ApellidoMaterno);
                    com.Parameters.AddWithValue("@Nombres", PersonalEmpresa.Nombres);
                    com.Parameters.AddWithValue("@IdGenero", PersonalEmpresa.IdGenero);
                    com.Parameters.AddWithValue("@FechaNacimiento", PersonalEmpresa.FechaNacimiento);
                    com.Parameters.AddWithValue("@Edad", PersonalEmpresa.Edad);
                    com.Parameters.AddWithValue("@CURP", PersonalEmpresa.CURP);
                    com.Parameters.AddWithValue("@RFC", PersonalEmpresa.RFC);
                    com.Parameters.AddWithValue("@IdEstadoCivil", PersonalEmpresa.EstadoCivil.IdCatEstadoCivil);
                    com.Parameters.AddWithValue("@LugarNacimiento", PersonalEmpresa.LugarNacimiento);
                    com.Parameters.AddWithValue("@IdNacionalidad", PersonalEmpresa.Nacionalidades.IdCatNacionalidad);
                    com.Parameters.AddWithValue("@IdEscolaridad", PersonalEmpresa.Escolaridad.IdCatEscolaridad);
                    com.Parameters.AddWithValue("@Fotografia", (PersonalEmpresa.Fotografia == null ? new byte[0] : PersonalEmpresa.Fotografia));
                    com.Parameters.AddWithValue("@Calle", PersonalEmpresa.Calle);
                    com.Parameters.AddWithValue("@Numero", PersonalEmpresa.Numero);
                    com.Parameters.AddWithValue("@IdCp", PersonalEmpresa.CodigoPostal.IdCP);
                    com.Parameters.AddWithValue("@TelefonoParticular", PersonalEmpresa.TelefonoParticular);
                    com.Parameters.AddWithValue("@TelefonoOficina", PersonalEmpresa.TelefonoOficina);
                    com.Parameters.AddWithValue("@ExtensionOficina", PersonalEmpresa.ExtOficina);
                    com.Parameters.AddWithValue("@Celular", PersonalEmpresa.Celular);
                    com.Parameters.AddWithValue("@Email", PersonalEmpresa.Email);
                    com.Parameters.AddWithValue("@FechaAltaEmpresa", PersonalEmpresa.FechaAltaEmpresa);
                    com.Parameters.AddWithValue("@IdCatNivel", (PersonalEmpresa.NivelEmpresa.IdCatNivel == 0 ? string.Empty : PersonalEmpresa.NivelEmpresa.IdCatNivel.ToString()));
                    com.Parameters.AddWithValue("@IdLugarTrabajo", PersonalEmpresa.LugarDeTrabajo.IdCatLugarTrabajo);
                    com.Parameters.AddWithValue("@IdServicioMedico", PersonalEmpresa.IdServicioMedico);
                    com.Parameters.AddWithValue("@DescServicioMedico", PersonalEmpresa.DescServiciomedico);
                    com.Parameters.AddWithValue("@IdReligion", PersonalEmpresa.Religion.IdCatReligion);
                    com.Parameters.AddWithValue("@IdTipoColaborador", PersonalEmpresa.TipoColaborador);
                    com.Parameters.AddWithValue("@Estatus", PersonalEmpresa.Estatus);
                    com.Parameters.AddWithValue("@CedulaProfesional", PersonalEmpresa.CedulaProfesional);
                    com.Parameters.AddWithValue("@IdCatAreaSalud", PersonalEmpresa.AreadeSalud.IdCatAreaSalud);
                    com.Parameters.AddWithValue("@IdCatDivision", PersonalEmpresa.Division.IdCatDivision);
                    com.Parameters.AddWithValue("@IdCatTerritorio", PersonalEmpresa.Territorio.IdCatTerritorio);
                    com.Parameters.AddWithValue("@IdCatEstatalBinomio", PersonalEmpresa.EstatalBinomio.IdCatEstatalBinomio);
                    com.Parameters.AddWithValue("@IdCatRegionPlanta", PersonalEmpresa.RegionPlanta.IdCatRegionPlanta);
                    com.Parameters.AddWithValue("@IdCatUnidadNegocio", PersonalEmpresa.UnidadNegocio.IdCatUnidadNegocio);
                    com.Parameters.AddWithValue("@IdCatNivelPuesto", PersonalEmpresa.NivelPuesto.IdCatNivelPuesto);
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
            finally
            {
                connection.Close();
            }
        }

        public int UpdatePErsonalEmpoleadoSnFoto(EntEmpleado PersonalEmpresa)
        {
            var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
            SqlConnection connection = new SqlConnection(connectionString);

            try
            {
                using (connection)
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append(" UPDATE tb_Empleados " +
                    "SET IdEmpresa = " + PersonalEmpresa.Empresa.IdEmpresa + ", " +
                    "NoColaborador = '" + PersonalEmpresa.NoColaborador + "', " +
                    "ApellidoPaterno = dbo.encriptionValue('" + PersonalEmpresa.ApellidoPaterno + "'), " +
                    "ApellidoMaterno = dbo.encriptionValue('" + PersonalEmpresa.ApellidoMaterno + "'), " +
                    "Nombres = dbo.encriptionValue('" + PersonalEmpresa.Nombres + "'), " +
                    "IdGenero = " + PersonalEmpresa.IdGenero + ", " +
                    "FechaNacimiento = dbo.encriptionValue('" + PersonalEmpresa.FechaNacimiento + "'), " +
                    "Edad = dbo.encriptionValue('" + PersonalEmpresa.Edad + "'), " +
                    "CURP = dbo.encriptionValue('" + PersonalEmpresa.CURP + "'), " +
                    "RFC = dbo.encriptionValue('" + PersonalEmpresa.RFC + "'), " +
                    "IdCatEstadoCivil = " + PersonalEmpresa.EstadoCivil.IdCatEstadoCivil + ", " +
                    "LugarNacimiento = '" + PersonalEmpresa.LugarNacimiento + "', " +
                    "IdCatNacionalidad = " + PersonalEmpresa.Nacionalidades.IdCatNacionalidad + ", " +
                    "IdCatEscolaridad = " + PersonalEmpresa.Escolaridad.IdCatEscolaridad + "," +
                    "Fotografia = NULL, " + 
                    "Calle = dbo.encriptionValue('" + PersonalEmpresa.Calle + "')," +
                    "Numero = dbo.encriptionValue('" + PersonalEmpresa.Numero + "')," +
                    "IdCP = " + PersonalEmpresa.CodigoPostal.IdCP + "," +
                    "TelefonoParticular = '" + PersonalEmpresa.TelefonoParticular + "'," +
                    "TelefonoOficina = '" + PersonalEmpresa.TelefonoOficina + "'," +
                    "ExtensionOficina = '" + PersonalEmpresa.ExtOficina + "'," +
                    "Celular = dbo.encriptionValue('" + PersonalEmpresa.Celular + "')," +
                    "EMail = dbo.encriptionValue('" + PersonalEmpresa.Email + "')," +
                    "FechaAltaEmpresa = '" + PersonalEmpresa.FechaAltaEmpresa + "'," +
                    "IdCatNivel = " + PersonalEmpresa.NivelEmpresa.IdCatNivel + "," +
                    "IdCatLugarTrabajo = " + PersonalEmpresa.LugarDeTrabajo.IdCatLugarTrabajo + "," +
                    "IdServicioMedico = " + PersonalEmpresa.IdServicioMedico + "," +
                    "DescServiciomedico = dbo.encriptionValue('" + PersonalEmpresa.DescServiciomedico + "')," +
                    "IdCatReligion = " + PersonalEmpresa.Religion.IdCatReligion + "," +
                    "TipoColaborador = " + PersonalEmpresa.TipoColaborador + "," +
                    "CedulaProfesional = dbo.encriptionValue('" + PersonalEmpresa.CedulaProfesional + "')," +
                    "Estatus = " + PersonalEmpresa.Estatus + ", " +
                    "IdCatAreaSalud = " + PersonalEmpresa.AreadeSalud.IdCatAreaSalud + "," +
                    "IdCatDivision = " + PersonalEmpresa.Division.IdCatDivision + "," +
                    "IdCatTerritorio = " + PersonalEmpresa.Territorio.IdCatTerritorio + "," +
                    "IdCatEstatalBinomio = " + PersonalEmpresa.EstatalBinomio.IdCatEstatalBinomio + "," +
                    "IdCatRegionPlanta = " + PersonalEmpresa.RegionPlanta.IdCatRegionPlanta + "," +
                    "IdCatUnidadNegocio = " + PersonalEmpresa.UnidadNegocio.IdCatUnidadNegocio + "," +
                    "IdCatNivelPuesto = " + PersonalEmpresa.NivelPuesto.IdCatNivelPuesto + " " +
                    "WHERE IdEmpleado = " + PersonalEmpresa.IdEmpleado);// 1)
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    int Estatus = 0;
                    connection.Open();
                    Estatus = com.ExecuteNonQuery();

                    return Estatus;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }

        public int BajaLogicaPersonalEmpleado(int IdEmpleado)
        {
            var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
            SqlConnection connection = new SqlConnection(connectionString);

            try
            {
                using (connection)
                {
                    SqlCommand com = new SqlCommand("Spr_DeleteEmpleado", connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@IdEmpleado", IdEmpleado);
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
            finally
            {
                connection.Close();
            }
        }

        public DataTable ObtenerPersonalEmpleado(int IdEmpresa,int centroDeTrabajo,
            EntSegmentacionOrganizacional privilegios, string colaborador, int idNivelSegmento, int idNivelArea, int idNivelPuesto)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT Empleado.IdEmpleado, Empleado.NoColaborador, " +
                                    "dbo.decryptValue(Empleado.ApellidoPaterno) AS ApellidoPaterno, " +
                                    "dbo.decryptValue(Empleado.ApellidoMaterno) AS ApellidoMaterno, " +
                                    "dbo.decryptValue(Empleado.Nombres) AS Nombres, " +
                                    "Empresa.IdEmpresa, Empresa.DescEmpresa, " +
                                    " CASE  WHEN  Area.DescCatAreaSalud IS NULL  THEN 'Sin información'    ELSE  Area.DescCatAreaSalud  END  AS DescCatAreaSalud " +
                                    "FROM tb_Empleados Empleado " +
                                    " FULL OUTER  join tb_CatAreadeSalud as Area on Empleado.IdCatAreaSalud = Area.IdCatAreaSalud  AND Empleado.IdEmpresa = Area.IdEmpresa " +
                                    "INNER JOIN tb_Empresas Empresa " +
                                    "ON Empresa.IdEmpresa = Empleado.IdEmpresa " +
                                    "INNER JOIN tb_EmpleadoCentroDeTrabajo empCent " +
                                    "ON empCent.idEmpleado = Empleado.IdEmpleado " +
                                    " AND empCent.idCentroDeTrabajo = " + centroDeTrabajo+ " AND empCent.clave='1' " +
                                    " {0} " +
                                    "WHERE Empresa.Estatus = 1 " +
                                    "AND (Empleado.IdEmpresa = " + IdEmpresa + " OR Empresa.IdEmpresaPadre = " + IdEmpresa + ") " +
                                    "AND (Empleado.NoColaborador LIKE '%" + colaborador + "%' " +
                                    "OR dbo.decryptValue(Empleado.Nombres) + ' ' + dbo.decryptValue(Empleado.ApellidoPaterno) + ' ' + dbo.decryptValue(Empleado.ApellidoMaterno) LIKE '%" + colaborador + "%') " +
                                    /*"AND Empleado.IdCatAreaSalud IN (SELECT * FROM dbo.splitString('" + privilegios.IdAreaSalud + "')) " +
                                    "AND Empleado.IdCatDivision IN (SELECT * FROM dbo.splitString('" + privilegios.IdDivision + "')) " +
                                    "AND Empleado.IdCatTerritorio IN (SELECT * FROM dbo.splitString('" + privilegios.IdTerritorio + "')) " +
                                    "AND Empleado.IdCatEstatalBinomio IN (SELECT * FROM dbo.splitString('" + privilegios.IdEstatalBinomio + "')) " +
                                    "AND Empleado.IdCatRegionPlanta IN (SELECT * FROM dbo.splitString('" + privilegios.IdRegionPlanta + "')) " +
                                    "AND Empleado.IdCatLugarTrabajo IN (SELECT * FROM dbo.splitString('" + privilegios.IdLugarTrabajo + "')) " +
                                    "AND Empleado.IdCatUnidadNegocio IN (SELECT * FROM dbo.splitString('" + privilegios.IdUnidadNegocio + "')) " +*/
                                    "ORDER BY dbo.decryptValue(Empleado.Nombres) + ' ' + dbo.decryptValue(Empleado.ApellidoPaterno) + ' ' + dbo.decryptValue(Empleado.ApellidoMaterno) ASC");

                    string queryGenerado = Query.ToString();

                    if (idNivelSegmento > 0 || idNivelArea > 0 || idNivelPuesto > 0)
                    {
                        string joinNivelesAsignados = string.Empty;

                        if (idNivelSegmento > 0)
                        {
                            joinNivelesAsignados += " INNER JOIN tb_EmpleadoCentroDeTrabajoNiveles ectnSegmento " +
                                "ON ectnSegmento.idEmpleadoCentroDeTrabajo = empCent.idEmpleadoCentroDeTrabajo AND ectnSegmento.idNivel = {0} ";
                            joinNivelesAsignados = string.Format(joinNivelesAsignados, idNivelSegmento);
                        }

                        if (idNivelArea > 0)
                        {
                            joinNivelesAsignados += " INNER JOIN tb_EmpleadoCentroDeTrabajoNiveles ectnArea " +
                                "ON ectnArea.idEmpleadoCentroDeTrabajo = empCent.idEmpleadoCentroDeTrabajo AND ectnArea.idNivel = {0} ";
                            joinNivelesAsignados = string.Format(joinNivelesAsignados, idNivelArea);
                        }

                        if (idNivelPuesto > 0)
                        {
                            joinNivelesAsignados += " INNER JOIN tb_EmpleadoCentroDeTrabajoNiveles ectnPuesto " +
                                "ON ectnPuesto.idEmpleadoCentroDeTrabajo = empCent.idEmpleadoCentroDeTrabajo AND ectnPuesto.idNivel = {0} ";
                            joinNivelesAsignados = string.Format(joinNivelesAsignados, idNivelPuesto);
                        }

                        queryGenerado = string.Format(queryGenerado, joinNivelesAsignados);
                    } else
                    {
                        queryGenerado = string.Format(queryGenerado, "");
                    }                   

                    SqlCommand com = new SqlCommand(queryGenerado, connection);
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
        public List<EntEmpleado> GetListPersonalEmpleado(int IdEmpresa,int centroDeTrabajo,
            EntSegmentacionOrganizacional privilegios, string colaborador, int idNivelSegmento, int idNivelArea, int idNivelPuesto)
        {
            try
            {
                DataTable table = ObtenerPersonalEmpleado(IdEmpresa, centroDeTrabajo, privilegios, colaborador, idNivelSegmento, idNivelArea, idNivelPuesto);
                List<EntEmpleado> lstEmpresa = new List<EntEmpleado>();
                foreach (DataRow dr in table.Rows)
                {
                    EntEmpleado EntEmp = new EntEmpleado();
                    EntEmp.Empresa = new EntEmpresas();
                    EntEmp.IdEmpleado = Convert.ToInt32(dr["IdEmpleado"]);
                    EntEmp.Empresa.IdEmpresa = Convert.ToInt32(dr["IdEmpresa"]);
                    EntEmp.Empresa.DescEmpresa = Convert.ToString(dr["DescEmpresa"]);
                    EntEmp.ApellidoPaterno = Convert.ToString(dr["ApellidoPaterno"]);
                    EntEmp.ApellidoMaterno = Convert.ToString(dr["ApellidoMaterno"]);
                    EntEmp.Nombres = Convert.ToString(dr["Nombres"]);
                    EntEmp.NoColaborador = Convert.ToString(dr["NoColaborador"]);
                    EntEmp.AreadeSalud = new EntCatAreaDeSalud();
                    EntEmp.AreadeSalud.DescCatAreaSalud = Convert.ToString(dr["DescCatAreaSalud"]);
                    EntEmp.nivelesAsignados = obtenerNivelesAsignados(EntEmp.IdEmpleado, centroDeTrabajo);

                    lstEmpresa.Add(EntEmp);
                }
                return lstEmpresa;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public DataTable ObtenerPersonalEmpleadoActivos(int IdEmpresa,int centroDeTrabajo, 
            EntSegmentacionOrganizacional privilegios, string colaborador, int idNivelSegmento, int idNivelArea, int idNivelPuesto)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT Empleado.IdEmpleado, Empleado.NoColaborador, " +
                                    "dbo.decryptValue(Empleado.ApellidoPaterno) AS ApellidoPaterno, " +
                                    "dbo.decryptValue(Empleado.ApellidoMaterno) AS ApellidoMaterno, " +
                                    "dbo.decryptValue(Empleado.Nombres) AS Nombres, " +
                                    "Empresa.IdEmpresa, Empresa.DescEmpresa, " +
                                    " CASE  WHEN  Area.DescCatAreaSalud IS NULL  THEN 'Sin información'    ELSE  Area.DescCatAreaSalud  END  AS DescCatAreaSalud "+
                                    "FROM tb_Empleados Empleado " +
                                    " FULL OUTER  join tb_CatAreadeSalud as Area on Empleado.IdCatAreaSalud = Area.IdCatAreaSalud  AND Empleado.IdEmpresa = Area.IdEmpresa " +
                                    "INNER JOIN tb_Empresas Empresa " +
                                    "ON Empresa.IdEmpresa = Empleado.IdEmpresa " +
                                    "INNER JOIN tb_EmpleadoCentroDeTrabajo empCent " +
                                    " {0} " +
                                    "ON empCent.idEmpleado= Empleado.IdEmpleado  " +
                                    "AND empCent.idCentroDeTrabajo =" + centroDeTrabajo+ " AND empCent.clave='1'  " +
                                    "WHERE Empleado.Estatus = 1 " +
                                    "AND Empresa.Estatus = 1 " +
                                    "AND (Empleado.IdEmpresa = " + IdEmpresa + " OR Empresa.IdEmpresaPadre = " + IdEmpresa + ") " +
                                    "AND (Empleado.NoColaborador LIKE '%" + colaborador + "%' " +
                                    "OR dbo.decryptValue(Empleado.Nombres) + ' ' + dbo.decryptValue(Empleado.ApellidoPaterno) + ' ' + dbo.decryptValue(Empleado.ApellidoMaterno) LIKE '%" + colaborador + "%') " +
                                    /*"AND Empleado.IdCatAreaSalud IN (SELECT * FROM dbo.splitString('" + privilegios.IdAreaSalud + "')) " +
                                    "AND Empleado.IdCatDivision IN (SELECT * FROM dbo.splitString('" + privilegios.IdDivision + "')) " +
                                    "AND Empleado.IdCatTerritorio IN (SELECT * FROM dbo.splitString('" + privilegios.IdTerritorio + "')) " +
                                    "AND Empleado.IdCatEstatalBinomio IN (SELECT * FROM dbo.splitString('" + privilegios.IdEstatalBinomio + "')) " +
                                    "AND Empleado.IdCatRegionPlanta IN (SELECT * FROM dbo.splitString('" + privilegios.IdRegionPlanta + "')) " +
                                    "AND Empleado.IdCatLugarTrabajo IN (SELECT * FROM dbo.splitString('" + privilegios.IdLugarTrabajo + "')) " +
                                    "AND Empleado.IdCatUnidadNegocio IN (SELECT * FROM dbo.splitString('" + privilegios.IdUnidadNegocio + "')) " +*/
                                    "ORDER BY dbo.decryptValue(Empleado.Nombres) + ' ' + dbo.decryptValue(Empleado.ApellidoPaterno) + ' ' + dbo.decryptValue(Empleado.ApellidoMaterno) ASC");

                    string queryGenerado = Query.ToString();

                    if (idNivelSegmento > 0 || idNivelArea > 0 || idNivelPuesto > 0)
                    {
                        string joinNivelesAsignados = string.Empty;

                        if (idNivelSegmento > 0)
                        {
                            joinNivelesAsignados += " INNER JOIN tb_EmpleadoCentroDeTrabajoNiveles ectnSegmento " +
                                "ON ectnSegmento.idEmpleadoCentroDeTrabajo = empCent.idEmpleadoCentroDeTrabajo AND ectnSegmento.idNivel = {0} ";
                            joinNivelesAsignados = string.Format(joinNivelesAsignados, idNivelSegmento);
                        }

                        if (idNivelArea > 0)
                        {
                            joinNivelesAsignados += " INNER JOIN tb_EmpleadoCentroDeTrabajoNiveles ectnArea " +
                                "ON ectnArea.idEmpleadoCentroDeTrabajo = empCent.idEmpleadoCentroDeTrabajo AND ectnArea.idNivel = {0} ";
                            joinNivelesAsignados = string.Format(joinNivelesAsignados, idNivelArea);
                        }

                        if (idNivelPuesto > 0)
                        {
                            joinNivelesAsignados += " INNER JOIN tb_EmpleadoCentroDeTrabajoNiveles ectnPuesto " +
                                "ON ectnPuesto.idEmpleadoCentroDeTrabajo = empCent.idEmpleadoCentroDeTrabajo AND ectnPuesto.idNivel = {0} ";
                            joinNivelesAsignados = string.Format(joinNivelesAsignados, idNivelPuesto);
                        }

                        queryGenerado = string.Format(queryGenerado, joinNivelesAsignados);
                    }
                    else
                    {
                        queryGenerado = string.Format(queryGenerado, "");
                    }

                    SqlCommand com = new SqlCommand(queryGenerado, connection);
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
        public List<EntEmpleado> GetListPersonalEmpleadoActivos(int IdEmpresa, int centroDeTrabajo,
            EntSegmentacionOrganizacional privilegios, string colaborador, int idNivelSegmento, int idNivelArea, int idNivelPuesto)
        {
            try
            {
                DataTable table = ObtenerPersonalEmpleadoActivos(IdEmpresa, centroDeTrabajo, privilegios, colaborador, idNivelSegmento, idNivelArea, idNivelPuesto);
                List<EntEmpleado> lstEmpresa = new List<EntEmpleado>();
                foreach (DataRow dr in table.Rows)
                {
                    EntEmpleado EntEmp = new EntEmpleado();
                    EntEmp.IdEmpleado = Convert.ToInt32(dr["IdEmpleado"]);
                    EntEmp.Empresa = new EntEmpresas();
                    EntEmp.Empresa.IdEmpresa = Convert.ToInt32(dr["IdEmpresa"]);
                    EntEmp.Empresa.DescEmpresa = Convert.ToString(dr["DescEmpresa"]);
                    EntEmp.ApellidoPaterno = Convert.ToString(dr["ApellidoPaterno"]);
                    EntEmp.ApellidoMaterno = Convert.ToString(dr["ApellidoMaterno"]);
                    EntEmp.Nombres = Convert.ToString(dr["Nombres"]);
                    EntEmp.NoColaborador = Convert.ToString(dr["NoColaborador"]);
                    EntEmp.AreadeSalud = new EntCatAreaDeSalud();
                    EntEmp.AreadeSalud.DescCatAreaSalud = Convert.ToString(dr["DescCatAreaSalud"]);
                    EntEmp.nivelesAsignados = obtenerNivelesAsignados(EntEmp.IdEmpleado, centroDeTrabajo);

                    lstEmpresa.Add(EntEmp);
                }
                return lstEmpresa;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        public EntEmpleado GetPersonalIdEmpleadoId(int IdEmpleado)
        {
            try
            {

                List<EntCentroDeTrabajo> entCentroDeTrabajoList = obtenerCentrosDeTrabajoPorIdEmpleado(IdEmpleado);
                List<EntCatNom035> catNom035List = ObtenerCatalogoNom035PorIdEmpleado(IdEmpleado);
                DataTable table = ObtenerPersonalEmpleadoId(IdEmpleado);

                EntEmpleado EntEmp = new EntEmpleado();
                if (table.Rows.Count != 0)
                {
                    DataRow dr = table.Rows[0];
                    EntEmp.IdEmpleado = Convert.ToInt32(dr["IdEmpleado"]);
                    EntEmp.Empresa = new EntEmpresas();
                    EntEmp.Empresa.IdEmpresa = Convert.ToInt32(dr["IdEmpresa"]);
                    EntEmp.Empresa.DescEmpresa = Convert.ToString(dr["DescEmpresa"]);
                    EntEmp.NoColaborador = Convert.ToString(dr["NoColaborador"]);
                    EntEmp.ApellidoPaterno = Convert.ToString(dr["ApellidoPaterno"]);
                    EntEmp.ApellidoMaterno = Convert.ToString(dr["ApellidoMaterno"]);
                    EntEmp.Nombres = Convert.ToString(dr["Nombres"]);
                    EntEmp.IdGenero = Convert.ToInt32(dr["IdGenero"]);
                    EntEmp.FechaNacimiento = dr["FechaNacimiento"].ToString();
                    EntEmp.Edad = Convert.ToInt32(dr["Edad"]);
                    EntEmp.CURP = Convert.ToString(dr["CURP"]);
                    EntEmp.RFC = Convert.ToString(dr["RFC"]);
                    EntEmp.EstadoCivil = new EntCatEstadoCivil();
                    EntEmp.EstadoCivil.IdCatEstadoCivil = Convert.ToInt32(dr["IdCatEstadoCivil"]);
                    EntEmp.EstadoCivil.DescCatEstadoCivil = Convert.ToString(dr["DescCatEstadoCivil"]);
                    EntEmp.LugarNacimiento = Convert.ToString(dr["LugarNacimiento"]);
                    EntEmp.Nacionalidades = new EntCatNacionalidades();
                    EntEmp.Nacionalidades.IdCatNacionalidad = Convert.ToInt32(dr["IdCatNacionalidad"]);
                    EntEmp.Nacionalidades.DescCatNacionalidad = Convert.ToString(dr["DescCatNacionalidad"]);
                    EntEmp.Escolaridad = new EntCatEscolaridades();
                    EntEmp.Escolaridad.IdCatEscolaridad = Convert.ToInt32(dr["IdCatEscolaridad"]);
                    EntEmp.Escolaridad.DescCatEscolaridad = Convert.ToString(dr["DescCatEscolaridad"]);
                    EntEmp.Fotografia = string.IsNullOrEmpty(dr["Fotografia"].ToString()) ? new byte[0] : (byte[])dr["Fotografia"];
                    if (EntEmp.Fotografia != null) EntEmp.FotografiaStr = Convert.ToBase64String(EntEmp.Fotografia);
                    EntEmp.Calle = Convert.ToString(dr["Calle"]);
                    EntEmp.Numero = Convert.ToString(dr["Numero"]);
                    EntEmp.CodigoPostal = new EntCodigosPostales();
                    EntEmp.CodigoPostal.IdCP = Convert.ToInt32(dr["IdCP"].ToString());
                    EntEmp.CodigoPostal.CodigoPostal = validarTextoPorDefault(dr["CodigoPostal"].ToString());
                    EntEmp.CodigoPostal.IdColonia = dr["IdColonia"].ToString();
                    EntEmp.CodigoPostal.DescColonia = validarTextoPorDefault(dr["DescColonia"].ToString());
                    EntEmp.CodigoPostal.DescDelegacionMunicipio = validarTextoPorDefault(dr["DescDelegMunic"].ToString());
                    EntEmp.CodigoPostal.DescCiudad = validarTextoPorDefault(dr["DescCiudad"].ToString());
                    EntEmp.CodigoPostal.DescEstado = validarTextoPorDefault(dr["DescEstado"].ToString());
                    EntEmp.CodigoPostal.DescPais = string.Empty.Equals(EntEmp.CodigoPostal.CodigoPostal) ? string.Empty: dr["DescPais"].ToString();
                    EntEmp.TelefonoParticular = Convert.ToString(dr["TelefonoParticular"]);
                    EntEmp.TelefonoOficina = Convert.ToString(dr["TelefonoOficina"]);
                    EntEmp.ExtOficina = Convert.ToString(dr["ExtensionOficina"]);
                    EntEmp.Celular = Convert.ToString(dr["Celular"]);
                    EntEmp.Email = Convert.ToString(dr["EMail"]);
                    EntEmp.FechaAltaEmpresa = dr["FechaAltaEmpresa"].ToString();
                    EntEmp.FechaBajaEmpresa = dr["FechaBajaEmpresa"].ToString();
                    EntEmp.FechaAltaPrograma = dr["FechaAltaPrograma"].ToString();
                    EntEmp.FechaBajaPrograma = dr["FechaBajaPrograma"].ToString();
                    EntEmp.NivelEmpresa = new EntCatNivelesEmpresa();
                    EntEmp.NivelEmpresa.IdCatNivel = string.IsNullOrEmpty(dr["IdCatNivel"].ToString()) ? 0 : Convert.ToInt32(dr["IdCatNivel"]);
                    EntEmp.NivelEmpresa.DescCatNivel = dr["DescCatNivel"].ToString();
                    EntEmp.NivelEmpresa.NivelEmpresa = new EntNivelesEmpresa();
                    EntEmp.NivelEmpresa.NivelEmpresa.IdNivel = string.IsNullOrEmpty(dr["IdNivel"].ToString()) ? 0 : Convert.ToInt32(dr["IdNivel"]);
                    EntEmp.LugarDeTrabajo = new EntCatLugaresTrabajo();
                    EntEmp.LugarDeTrabajo.IdCatLugarTrabajo = Convert.ToInt32(dr["IdCatLugarTrabajo"]);
                    EntEmp.LugarDeTrabajo.DescCatLugarTrabajo = Convert.ToString(dr["DescCatLugarTrabajo"]);
                    EntEmp.IdServicioMedico = Convert.ToInt32(dr["IdServicioMedico"]);
                    EntEmp.DescServiciomedico = Convert.ToString(dr["DescServiciomedico"]);
                    EntEmp.Religion = new EntCatReligiones();
                    EntEmp.Religion.IdCatReligion = Convert.ToInt32(dr["IdCatReligion"]);
                    EntEmp.Religion.DescCatReligion = Convert.ToString(dr["DescCatReligion"]);
                    EntEmp.TipoColaborador = Convert.ToInt32(dr["TipoColaborador"]);
                    EntEmp.Estatus = Convert.ToInt32(dr["Estatus"]);
                    EntEmp.CedulaProfesional = Convert.ToString(dr["CedulaProfesional"]);
                    EntEmp.AreadeSalud = new EntCatAreaDeSalud();
                    EntEmp.AreadeSalud.IdCatAreaSalud = Convert.ToInt32(dr["IdCatAreaSalud"]);
                    EntEmp.AreadeSalud.DescCatAreaSalud = Convert.ToString(dr["DescCatAreaSalud"]);
                    EntEmp.Division = new EntCatDivision();
                    EntEmp.Division.IdCatDivision = Convert.ToInt32(dr["IdCatDivision"]);
                    EntEmp.Division.DescCatDivision = Convert.ToString(dr["DescCatDivision"]);
                    EntEmp.Territorio = new EntCatTerritorio();
                    EntEmp.Territorio.IdCatTerritorio = Convert.ToInt32(dr["IdCatTerritorio"]);
                    EntEmp.Territorio.DescCatTerritorio = Convert.ToString(dr["DescCatTerritorio"]);
                    EntEmp.EstatalBinomio = new EntCatEstatalBinomio();
                    EntEmp.EstatalBinomio.IdCatEstatalBinomio = Convert.ToInt32(dr["IdCatEstatalBinomio"]);
                    EntEmp.EstatalBinomio.DescCatEstatalBinomio = Convert.ToString(dr["DescCatEstatalBinomio"]);
                    EntEmp.RegionPlanta = new EntCatRegionPlanta();
                    EntEmp.RegionPlanta.IdCatRegionPlanta = Convert.ToInt32(dr["IdCatRegionPlanta"]);
                    EntEmp.RegionPlanta.DescCatRegionPlanta = Convert.ToString(dr["DescCatRegionPlanta"]);
                    EntEmp.UnidadNegocio = new EntCatUnidadNegocio();
                    EntEmp.UnidadNegocio.IdCatUnidadNegocio = Convert.ToInt32(dr["IdCatUnidadNegocio"]);
                    EntEmp.UnidadNegocio.DescCatUnidadNegocio = Convert.ToString(dr["DescCatUnidadNegocio"]);
                    EntEmp.NivelPuesto = new EntCatNivelPuesto();
                    EntEmp.NivelPuesto.IdCatNivelPuesto = Convert.ToInt32(dr["IdCatNivelPuesto"]);
                    EntEmp.NivelPuesto.DescCatNivelPuesto = Convert.ToString(dr["DescCatNivelPuesto"]);
                    EntEmp.CatNom035List = catNom035List;
                    EntEmp.EntCentroDeTrabajoList = entCentroDeTrabajoList;
                }
                return EntEmp;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }


        private string validarTextoPorDefault(string valor) {
       
            return "Sin Delegación".Equals(valor) || "Sin colonia".Equals(valor) 
                || "Sin ciudad".Equals(valor) || "sin Estado".Equals(valor) || "00000".Equals(valor)
                || "México".Equals(valor) ? "": valor;
        }


        public List<EntCatNom035>  ObtenerCatalogoNom035PorIdEmpleado(int IdEmpleado)
        {
            try
            {
                List<EntCatNom035> EntCatNom035List = new List<EntCatNom035>();
                EntCatNom035 EntCatNom035Object;
                DataTable table = ObtenerCatNom035PorEmpleado(IdEmpleado);
                EntEmpleado EntEmp = new EntEmpleado();
                if (table.Rows.Count != 0)
                {
                    for (int i = 0; i < table.Rows.Count; i++)
                    {
                        DataRow dr = table.Rows[i];
                        EntCatNom035Object = new EntCatNom035();
                        EntCatNom035Object.idGrupo = Convert.ToInt32(dr["idGrupo"]);
                        EntCatNom035Object.clave = Convert.ToString(dr["clave"]);
                        EntCatNom035Object.valor = Convert.ToString(dr["valor"]);
                        EntCatNom035List.Add(EntCatNom035Object);
                    }
                   

                }
                return EntCatNom035List;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public List<EntCentroDeTrabajo> obtenerCentrosDeTrabajoPorIdEmpleado(int IdEmpleado)
        {
            try
            {
                List<EntCentroDeTrabajo> EntCentroDeTrabajoList = new List<EntCentroDeTrabajo>();
                EntCentroDeTrabajo EntCentroDeTrabajo;
                DataTable table = ObtenerCentrosDeTrabajoPorEmpleado(IdEmpleado);
                EntEmpleado EntEmp = new EntEmpleado();
                if (table.Rows.Count != 0)
                {
                    for (int i = 0; i < table.Rows.Count; i++)
                    {
                        DataRow dr = table.Rows[i];
                        EntCentroDeTrabajo = new EntCentroDeTrabajo();
                        EntCentroDeTrabajo.idCentroDeTrabajo = Convert.ToInt32(dr["idCentroDeTrabajo"]);
                        EntCentroDeTrabajo.nombre = Convert.ToString(dr["nombre"]);
                        EntCentroDeTrabajoList.Add(EntCentroDeTrabajo);
                    }
                }
                return EntCentroDeTrabajoList;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        public DataTable ObtenerPersonalEmpleadoId(int IdEmpleado)
        {
            var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
            SqlConnection connection = new SqlConnection(connectionString);

            try
            {
                using (connection)
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT Empleado.IdEmpleado, Empleado.NoColaborador, "+
                                    "dbo.decryptValue(Empleado.ApellidoPaterno) as ApellidoPaterno, dbo.decryptValue(Empleado.ApellidoMaterno) as ApellidoMaterno, dbo.decryptValue(Empleado.Nombres) as Nombres, " +
                                    "Empleado.IdGenero, dbo.decryptValue(Empleado.FechaNacimiento) as FechaNacimiento, dbo.decryptValue(Empleado.Edad) as Edad, dbo.decryptValue(Empleado.CURP) as CURP, " +
                                    "dbo.decryptValue(Empleado.RFC) as RFC, Empleado.LugarNacimiento, Empleado.Fotografia, dbo.decryptValue(Empleado.Calle) as Calle, dbo.decryptValue(Empleado.Numero) as Numero, " +
                                    "Empleado.IdCP, Empleado.TelefonoParticular, Empleado.TelefonoOficina, Empleado.ExtensionOficina, dbo.decryptValue(Empleado.Celular) as Celular, " +
                                    "dbo.decryptValue(Empleado.EMail) as EMail, Empleado.FechaAltaEmpresa, Empleado.FechaBajaEmpresa, Empleado.FechaAltaPrograma, Empleado.FechaBajaPrograma, " +
                                    "Empleado.IdServicioMedico, dbo.decryptValue(Empleado.DescServiciomedico) as DescServiciomedico, Empleado.TipoColaborador, " +
                                    "dbo.decryptValue(Empleado.CedulaProfesional) as CedulaProfesional, Empresa.IdEmpresa, Empresa.DescEmpresa, Empleado.Estatus, " +
                                    "Religion.IdCatReligion, Religion.DescCatReligion, EstadoCivil.IdCatEstadoCivil, EstadoCivil.DescCatEstadoCivil, Escolaridad.IdCatEscolaridad, Escolaridad.DescCatEscolaridad, " +
                                    "LugarTrabajo.IdCatLugarTrabajo, LugarTrabajo.DescCatLugarTrabajo, NivelEmpresa.IdCatNivel, NivelEmpresa.DescCatNivel, NivelEmpresa.IdNivel, Nacionalidad.IdCatNacionalidad, Nacionalidad.DescCatNacionalidad, " +
                                    "CP.IdCP, CP.CodigoPostal, CP.IdColonia, CP.DescColonia, CP.DescDelegMunic, CP.DescCiudad, CP.DescEstado, CP.DescPais, " +
                                    "Area.IdCatAreaSalud, Area.DescCatAreaSalud, Div.IdCatDivision, Div.DescCatDivision, Terri.IdCatTerritorio, Terri.DescCatTerritorio, Estatal.IdCatEstatalBinomio, Estatal.DescCatEstatalBinomio, " +
                                    "Region.IdCatRegionPlanta, Region.DescCatRegionPlanta, Unidad.IdCatUnidadNegocio, Unidad.DescCatUnidadNegocio, Nivel.IdCatNivelPuesto, Nivel.DescCatNivelPuesto " +
                                    "FROM tb_Empleados Empleado " +
                                    "INNER JOIN tb_Empresas Empresa " +
                                    "ON Empresa.IdEmpresa = Empleado.IdEmpresa " +
                                    "INNER JOIN tb_CatReligiones Religion " +
                                    "ON Religion.IdCatReligion = Empleado.IdCatReligion " +
                                    "INNER JOIN tb_CatEstadoCivil  EstadoCivil " +
                                    "ON EstadoCivil.IdCatEstadoCivil = Empleado.IdCatEstadoCivil " +
                                    "INNER JOIN tb_CatNacionalidades Nacionalidad " +
                                    "ON Nacionalidad.IdCatNacionalidad = Empleado.IdCatNacionalidad " +
                                    "INNER JOIN tb_CatEscolaridades  Escolaridad " +
                                    "ON Escolaridad.IdCatEscolaridad = Empleado.IdCatEscolaridad " +
                                    "FULL join tb_CatNivelesEmpresa  NivelEmpresa " +
                                    "ON NivelEmpresa.IdCatNivel = Empleado.IdCatNivel " +
                                    "INNER join dbo.tb_CodigosPostales CP " +
                                    "ON CP.IdCP = Empleado.IdCP " +
                                    "INNER join tb_CatAreadeSalud Area " +
                                    "ON Area.IdCatAreaSalud = Empleado.IdCatAreaSalud and Area.IdEmpresa = Empleado.IdEmpresa " +
                                    "INNER join tb_CatDivision Div " +
                                    "ON Div.IdCatDivision = Empleado.IdCatDivision and Div.IdEmpresa = Empleado.IdEmpresa " +
                                    "INNER join tb_CatTerritorio Terri " +
                                    "ON Terri.IdCatTerritorio = Empleado.IdCatTerritorio and Terri.IdEmpresa = Empleado.IdEmpresa " +
                                    "INNER join tb_CatEstatalBinomio Estatal " +
                                    "ON Estatal.IdCatEstatalBinomio = Empleado.IdCatEstatalBinomio and Estatal.IdEmpresa = Empleado.IdEmpresa " +
                                    "INNER join tb_CatRegionPlanta Region " +
                                    "ON Region.IdCatRegionPlanta = Empleado.IdCatRegionPlanta and Region.IdEmpresa = Empleado.IdEmpresa " +
                                    "INNER JOIN tb_CatLugaresTrabajo  LugarTrabajo " +
                                    "ON LugarTrabajo.IdCatRegionPlanta = Region.IdCatRegionPlanta and LugarTrabajo.IdEmpresa = Empleado.IdEmpresa " +
                                    "INNER join tb_CatUnidadNegocio Unidad " +
                                    "ON Unidad.IdCatUnidadNegocio = Empleado.IdCatUnidadNegocio and Unidad.IdEmpresa = Empleado.IdEmpresa " +
                                    "INNER join tb_CatNivelPuesto Nivel " +
                                    "ON Nivel.IdCatNivelPuesto = Empleado.IdCatNivelPuesto " +
                                    "WHERE Empleado.IdEmpleado = " + IdEmpleado);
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
            finally
            {
                connection.Close();
            }
        }



        public DataTable ObtenerCatNom035PorEmpleado(int IdEmpleado)
        {
            var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
            SqlConnection connection = new SqlConnection(connectionString);

            try
            {
                using (connection)
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT empleadoCat.[idEmpleado]" +
                                  ", empleadoCat.[idGrupo]" +
                                  ", empleadoCat.[clave]" +
                                 ", catValores.[valor] " +
                             " FROM tb_EmpleadoInfoCat empleadoCat, tb_CatValores catValores"+
                              " where empleadoCat.[idEmpleado] =" + IdEmpleado + ""+
                              " and empleadoCat.[clave] = catValores.[clave]" +
                              " and empleadoCat.[idGrupo] = catValores.[idGrupo]");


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
            finally
            {
                connection.Close();
            }
        }


        public DataTable ObtenerCentrosDeTrabajoPorEmpleado(int IdEmpleado)
        {
            var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
            SqlConnection connection = new SqlConnection(connectionString);

            try
            {
                using (connection)
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append(" SELECT ct.idCentroDeTrabajo, ct.nombre "+
                                  " FROM tb_CentroDeTrabajo ct "+
                                  " INNER JOIN tb_EmpleadoCentroDeTrabajo empCentro"+
                                  " ON empCentro.idCentroDeTrabajo = ct.idCentroDeTrabajo"+
                                  " WHERE empCentro.idEmpleado ="+ IdEmpleado);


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
            finally
            {
                connection.Close();
            }
        }


        public int ListConsecutivoPersonalEmpleado(int IdEmpresa, int IdTipoEmpleado)
        {
            var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    //DataTable table = ObtenerConsecutivoPersonalEmpleado(IdEmpresa, IdTipoEmpleado);
                    //int ConsecutivoEmpresa = 0;
                    //var lstColaborador = new List<int>();
                    //foreach (DataRow dr in table.Rows)
                    //{
                    //    lstColaborador.Add(Convert.ToInt32(dr["Consecutivo"]));
                    //}
                    //if (lstColaborador.Count != 0)
                    //{
                    //    ConsecutivoEmpresa = lstColaborador.Max();
                    //}

                    //return ConsecutivoEmpresa;

                    int Consecutivo = ObtenerConsecutivoPersonalEmpleado(IdEmpresa, IdTipoEmpleado);
                    return Consecutivo;
                }
                catch (Exception ex)
                {
                    log.Error(this, ex);
                    throw new ApplicationException(ex.Message);
                }
            }
        }

        public int ObtenerConsecutivoPersonalEmpleado(int IdEmpresa, int IdTipoEmpleado)
        {
            var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    //StringBuilder Query = new StringBuilder();
                    //Query.Append("SELECT " +
                    //             "SUBSTRING(Empleado.NoColaborador, 11, CHARINDEX('-', Empleado.NoColaborador)) Consecutivo " +
                    //             "FROM tb_Empleados Empleado " +
                    //             "INNER JOIN tb_Empresas Empresa " +
                    //             "ON Empresa.IdEmpresa = Empleado.IdEmpresa " +
                    //             "WHERE Empleado.TipoColaborador = " + IdTipoEmpleado +
                    //             "AND (Empleado.IdEmpresa = " + IdEmpresa + " OR Empresa.IdEmpresaPadre = " + IdEmpresa + ") " +
                    //             "AND Empleado.NoColaborador like '%CANDIDATO%' ");
                    //SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    //SqlDataAdapter da = new SqlDataAdapter(com);
                    //DataTable dt = new DataTable();
                    //da.Fill(dt);

                    //return dt;

                    int Consecutivo = 0;
                    SqlCommand com = new SqlCommand("SELECT NEXT VALUE FOR AutoIncrementoCandidato", connection);
                    connection.Open();
                    Consecutivo = Convert.ToInt32(com.ExecuteScalar());

                    return Consecutivo;
                }
                catch (Exception ex)
                {
                    log.Error(this, ex);
                    throw new ApplicationException(ex.Message);
                }
            }
        }


        #region ValidarNoColaborador
        public DataTable ObtenerNoColaborador(int IdEmpresa)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select NoColaborador from tb_Empleados where IdEmpresa="+ IdEmpresa + " ");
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

        public List<EntEmpleado> GetNoColaborador(int IdEmpresa)
        {
            try
            {
              
                DataTable table = ObtenerNoColaborador(IdEmpresa);
                List<EntEmpleado> lstEmp = new List<EntEmpleado>();
                foreach (DataRow dr in table.Rows)
                {
                    EntEmpleado EntEmp = new EntEmpleado();
                    EntEmp.NoColaborador = dr["NoColaborador"].ToString();
                    lstEmp.Add(EntEmp);
                }    
                return lstEmp;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public string ValidarNoColaborador(int IdEmpresa, int idCentroDeTrabajo, string NoColaborador)
        {
            var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
            SqlConnection connection = new SqlConnection(connectionString);

            try
            {
                using (connection)
                {
                    string LineasAfectadas = "";
                    SqlCommand com = new SqlCommand(@"SELECT TOP 1 CASE WHEN EXISTS(SELECT empleado.IdEmpleado FROM dbo.tb_Empleados empleado 
                        INNER JOIN tb_EmpleadoCentroDeTrabajo emct ON empleado.IdEmpleado = emct.idEmpleado AND emct.clave='1' " +
                        "WHERE empleado.IdEmpresa = " + IdEmpresa + " " +
                        "AND empleado.NoColaborador = '" + NoColaborador + "' " +
                        "AND emct.idCentroDeTrabajo = " + idCentroDeTrabajo + ") " +
                        @"THEN 1 WHEN NOT EXISTS(SELECT empleado.IdEmpleado FROM dbo.tb_Empleados empleado
                        INNER JOIN tb_EmpleadoCentroDeTrabajo emct ON empleado.IdEmpleado = emct.idEmpleado  AND emct.clave='1' " +
                        "WHERE empleado.IdEmpresa = " + IdEmpresa + " " +
                        "AND empleado.NoColaborador = '" + NoColaborador + "' " +
                        "AND emct.idCentroDeTrabajo = " + idCentroDeTrabajo + ") " +
                        "THEN 0 END FROM dbo.tb_Empleados", connection);
                    connection.Open();
                    LineasAfectadas = com.ExecuteScalar().ToString();

                    return LineasAfectadas;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }

        #endregion


        public int ObtenerIdEmpleado(int IdEmpresa, string NumeroEmpleado)
        {
            var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {

                    int idEmpleado = 0;
                    SqlCommand com = new SqlCommand("select IdEmpleado from dbo.tb_Empleados WHERE IdEmpresa = " + IdEmpresa + " AND NoColaborador = '" + NumeroEmpleado+"'", connection);
                    connection.Open();
                    idEmpleado = Convert.ToInt32(com.ExecuteScalar());
               
                    return idEmpleado;
                }
                catch (Exception ex)
                {
                    log.Error(this, ex);
                    throw new ApplicationException(ex.Message);
                }
            }
        }

        public int asignarCentroDeTrabajo(int idEmpleado, int idCentroDeTrabajo)
        {
            int resultado = 0;

            var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
            SqlConnection connection = new SqlConnection(connectionString);

            try
            {
                using (connection)
                {
                    string insert = @"INSERT tb_EmpleadoCentroDeTrabajo(idEmpleado, idCentroDeTrabajo,idGrupo,clave) 
                                        OUTPUT inserted.idEmpleadoCentroDeTrabajo VALUES(@idEmpleado, @idCentroDeTrabajo,@idGrupo,@clave)";

                    SqlCommand comInsert = new SqlCommand(insert, connection);
                    comInsert.Parameters.Add("@idEmpleado", SqlDbType.Int);
                    comInsert.Parameters["@idEmpleado"].Value = idEmpleado;
                    comInsert.Parameters.Add("@idCentroDeTrabajo", SqlDbType.Int);
                    comInsert.Parameters["@idCentroDeTrabajo"].Value = idCentroDeTrabajo;
                    comInsert.Parameters.Add("@idGrupo", SqlDbType.Int);
                    comInsert.Parameters["@idGrupo"].Value = ID_GRUPO_ASIGNACION_CENTRO_TRABAJO;
                    comInsert.Parameters.Add("@clave", SqlDbType.NVarChar);
                    comInsert.Parameters["@clave"].Value = CLAVE_ORIGEN_CENTO_TRABAJO;

                    connection.Open();

                    resultado = (int)comInsert.ExecuteScalar();
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return resultado;
        }

        public int reasignarCentroDeTrabajo(int idEmpleado, int idCentroDeTrabajoNuevo, int idCentroDeTrabajoAnterior)
        {
            int resultado = 0;

            var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
            SqlConnection connection = new SqlConnection(connectionString);

            try
            {
                int idAsignacion = obtenerIdAsignacionCentroDeTrabajo(idEmpleado, idCentroDeTrabajoAnterior);

                using (connection)
                {
                    string update = @"UPDATE tb_EmpleadoCentroDeTrabajo SET idCentroDeTrabajo = @idCentroDeTrabajoNuevo
                                        WHERE idEmpleado = @idEmpleado
                                        AND idEmpleadoCentroDeTrabajo = @idAsignacion";

                    SqlCommand comUpdate = new SqlCommand(update, connection);
                    comUpdate.Parameters.Add("@idEmpleado", SqlDbType.Int);
                    comUpdate.Parameters["@idEmpleado"].Value = idEmpleado;
                    comUpdate.Parameters.Add("@idCentroDeTrabajoNuevo", SqlDbType.Int);
                    comUpdate.Parameters["@idCentroDeTrabajoNuevo"].Value = idCentroDeTrabajoNuevo;
                    comUpdate.Parameters.Add("@idAsignacion", SqlDbType.Int);
                    comUpdate.Parameters["@idAsignacion"].Value = idAsignacion;

                    connection.Open();

                    int numFilasUpdate = comUpdate.ExecuteNonQuery();

                    if (numFilasUpdate > 0)
                    {
                        resultado = idAsignacion;
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return resultado;
        }

        private int obtenerIdAsignacionCentroDeTrabajo(int idEmpleado, int idCentroDeTrabajoAnterior)
        {
            int resultado = 0;

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT ect.idEmpleadoCentroDeTrabajo FROM tb_EmpleadoCentroDeTrabajo ect 
                                        WHERE ect.idEmpleado = @idEmpleado AND ect.idCentroDeTrabajo = @idCentroDeTrabajo OR ect.idEmpleado = @idEmpleado";

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idEmpleado", SqlDbType.Int);
                    comQuery.Parameters["@idEmpleado"].Value = idEmpleado;
                    comQuery.Parameters.Add("@idCentroDeTrabajo", SqlDbType.Int);
                    comQuery.Parameters["@idCentroDeTrabajo"].Value = idCentroDeTrabajoAnterior;

                    connection.Open();

                    resultado = (int)comQuery.ExecuteScalar();

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return resultado;
        }

        public List<EntNivel> obtenerNivelesAsignados(int idEmpleado, int idCentroDeTrabajo)
        {
            List<EntNivel> niveles = new List<EntNivel>();

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT subNivel.idNivel, subNivel.descripcion, subNivel.idPadre, nivel.descripcion AS descPadre
                                        FROM tb_NivelesOrganizacionales subNivel
                                        INNER JOIN tb_NivelesOrganizacionales nivel 
                                        ON subNivel.idPadre = nivel.idNivel
                                        INNER JOIN tb_EmpleadoCentroDeTrabajoNiveles ectn 
                                        ON subNivel.idNivel = ectn.idNivel AND subNivel.idPadre = ectn.idNivelPadre
                                        INNER JOIN tb_EmpleadoCentroDeTrabajo ect 
                                        ON ectn.idEmpleadoCentroDeTrabajo = ect.idEmpleadoCentroDeTrabajo
                                        WHERE ect.idEmpleado = @idEmpleado
                                        AND ect.idCentroDeTrabajo = @idCentroDeTrabajo";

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
                            EntNivel nivel = new EntNivel();
                            nivel.idNivel = Convert.ToInt32(dr["idPadre"]);
                            nivel.descripcion = Convert.ToString(dr["descPadre"]);
                            nivel.subNiveles = new List<EntNivel>();
                            EntNivel subNivel = new EntNivel();
                            subNivel.idNivel = Convert.ToInt32(dr["idNivel"]);
                            subNivel.descripcion = Convert.ToString(dr["descripcion"]);
                            subNivel.idPadre = nivel.idNivel;
                            nivel.subNiveles.Add(subNivel);

                            niveles.Add(nivel);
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

            return niveles;
        }

        public bool asignarNivel(int idAsignacion, EntNivel nivel)
        {
            bool resultado = false;

            var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
            SqlConnection connection = new SqlConnection(connectionString);

            try
            {
                using (connection)
                {
                    string insert = @"INSERT INTO tb_EmpleadoCentroDeTrabajoNiveles(idEmpleadoCentroDeTrabajo, idNivel, idNivelPadre)
                                        VALUES(@idEmpleadoCentroDeTrabajo, @idNivel, @idNivelPadre)";

                    SqlCommand comInsert = new SqlCommand(insert, connection);
                    comInsert.Parameters.Add("@idEmpleadoCentroDeTrabajo", SqlDbType.Int);
                    comInsert.Parameters["@idEmpleadoCentroDeTrabajo"].Value = idAsignacion;
                    comInsert.Parameters.Add("@idNivel", SqlDbType.Int);
                    comInsert.Parameters["@idNivel"].Value = nivel.idNivel;
                    comInsert.Parameters.Add("@idNivelPadre", SqlDbType.Int);
                    comInsert.Parameters["@idNivelPadre"].Value = nivel.idPadre;

                    connection.Open();

                    int numFilasInsert = comInsert.ExecuteNonQuery();

                    resultado = numFilasInsert > 0;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return resultado;
        }

        public bool eliminarNivelesAsignados(int idAsignado)
        {
            bool resultado = false;

            var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
            SqlConnection connection = new SqlConnection(connectionString);

            try
            {
                using (connection)
                {
                    string delete = @"DELETE FROM tb_EmpleadoCentroDeTrabajoNiveles 
                                        WHERE idEmpleadoCentroDeTrabajo = @idEmpleadoCentroDeTrabajo;";

                    SqlCommand comDelete = new SqlCommand(delete, connection);
                    comDelete.Parameters.Add("@idEmpleadoCentroDeTrabajo", SqlDbType.Int);
                    comDelete.Parameters["@idEmpleadoCentroDeTrabajo"].Value = idAsignado;

                    connection.Open();

                    int numFilasDelete = comDelete.ExecuteNonQuery();

                    resultado = numFilasDelete > 0;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
            finally
            {
                connection.Close();
            }

            return resultado;
        }
    }
}