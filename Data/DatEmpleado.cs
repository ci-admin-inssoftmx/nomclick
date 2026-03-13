using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using com.inssoftmx.Entity;

namespace com.inssoftmx.Data
{
    public class DatEmpleado
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        private DataTable ObtenerEmpleado(int IdEmpleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append(@"SELECT Emp.IdEmpleado, Emp.IdEmpresa, Emp.NoColaborador,dbo.decryptValue(Emp.ApellidoPaterno) ApellidoPaterno,
                               dbo.decryptValue(Emp.ApellidoMaterno) ApellidoMaterno, dbo.decryptValue(Emp.Nombres) Nombres, Emp.IdGenero,
	                           dbo.decryptValue(Emp.FechaNacimiento) FechaNacimiento, dbo.decryptValue(Emp.Edad) Edad, dbo.decryptValue(Emp.CURP) CURP ,
	                           dbo.decryptValue(Emp.RFC) RFC,Emp.IdCatEstadoCivil, Emp.LugarNacimiento, Emp.IdCatNacionalidad, Emp.IdCatEscolaridad, Emp.Fotografia, 
	                           dbo.decryptValue(Emp.Calle) Calle, dbo.decryptValue(Emp.Numero) Numero, Emp.IdCP,Emp.TelefonoParticular, Emp.TelefonoOficina, Emp.ExtensionOficina,
	                           dbo.decryptValue (Emp.Celular) Celular, dbo.decryptValue(Emp.EMail) EMail,dbo.decryptValue(Emp.CedulaProfesional) CedulaProfesional , Emp.FechaAltaEmpresa,
							   Emp.FechaBajaEmpresa, Emp.FechaAltaPrograma, 
	                           Emp.FechaBajaPrograma, Emp.IdCatNivel, Emp.IdCatLugarTrabajo, Emp.IdServicioMedico,
	                           dbo.decryptValue(Emp.DescServiciomedico) DescServiciomedico, Emp.IdCatReligion, Emp.TipoColaborador, Emp.Estatus, place.DescCatLugarTrabajo,
	                           CatNiv.DescCatNivel
                        FROM tb_Empleados Emp
						FULL JOIN tb_CatNivelesEmpresa CatNiv ON Emp.IdCatNivel = CatNiv.IdCatNivel
                        FULL JOIN tb_CatLugaresTrabajo place ON Emp.IdCatLugarTrabajo = place.IdCatLugarTrabajo
                        WHERE Emp.IdEmpleado = " + IdEmpleado + "AND Emp.Estatus = 1");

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

        public EntEmpleado GetEmpleado(int IdEmpleado)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerEmpleado(IdEmpleado);
                EntEmpleado Empleado = new EntEmpleado();

                foreach (DataRow dr in dt.Rows)
                {

                    Empleado.Empresa = new EntEmpresas();
                    Empleado.EstadoCivil = new EntCatEstadoCivil();
                    Empleado.Nacionalidades = new EntCatNacionalidades();
                    Empleado.Escolaridad = new EntCatEscolaridades();
                    Empleado.CodigoPostal = new EntCodigosPostales();
                    Empleado.NivelEmpresa = new EntCatNivelesEmpresa();
                    Empleado.LugarDeTrabajo = new EntCatLugaresTrabajo();
                    Empleado.Religion = new EntCatReligiones();

                    Empleado.IdEmpleado = int.Parse(dr["IdEmpleado"].ToString());
                    Empleado.Empresa.IdEmpresa = int.Parse(dr["IdEmpresa"].ToString());
                    Empleado.NoColaborador = dr["NoColaborador"].ToString();
                    Empleado.ApellidoPaterno = dr["ApellidoPaterno"].ToString();
                    Empleado.ApellidoMaterno = dr["ApellidoMaterno"].ToString();
                    Empleado.Nombres = dr["Nombres"].ToString();
                    Empleado.IdGenero = int.Parse(dr["IdGenero"].ToString());
                    Empleado.FechaNacimiento = dr["FechaNacimiento"].ToString();
                    Empleado.Edad = int.Parse(dr["Edad"].ToString());
                    Empleado.CURP = dr["CURP"].ToString();
                    Empleado.RFC = dr["RFC"].ToString();
                    Empleado.EstadoCivil.IdCatEstadoCivil = int.Parse(dr["IdCatEstadoCivil"].ToString());
                    Empleado.LugarNacimiento = dr["LugarNacimiento"].ToString();
                    Empleado.Nacionalidades.IdCatNacionalidad = Convert.ToInt32(dr["IdCatNacionalidad"]);
                    Empleado.Escolaridad.IdCatEscolaridad = int.Parse(dr["IdCatEscolaridad"].ToString());
                    Empleado.Fotografia = dr["Fotografia"].ToString() != "" ? (byte[])dr["Fotografia"] : null;
                    Empleado.FotografiaString = Empleado.Fotografia == null ? "" : Convert.ToBase64String(Empleado.Fotografia);
                    Empleado.Calle = dr["Calle"].ToString();
                    Empleado.Numero = dr["Numero"].ToString();
                    Empleado.CodigoPostal.IdCP = int.Parse(dr["IdCP"].ToString());
                    Empleado.TelefonoParticular = dr["TelefonoParticular"].ToString();
                    Empleado.TelefonoOficina = dr["TelefonoOficina"].ToString();
                    Empleado.ExtOficina = dr["ExtensionOficina"].ToString();
                    Empleado.Celular = dr["Celular"].ToString();
                    Empleado.Email = dr["EMail"].ToString();
                    Empleado.FechaAltaEmpresa = dr["FechaAltaEmpresa"].ToString();
                    Empleado.FechaBajaEmpresa = dr["FechaBajaEmpresa"].ToString();
                    Empleado.FechaAltaPrograma = dr["FechaAltaPrograma"].ToString();
                    Empleado.FechaBajaPrograma = dr["FechaBajaPrograma"].ToString();
                    Empleado.NivelEmpresa.IdCatNivel = dr["IdCatNivel"].ToString() != "" ? Convert.ToInt32(dr["IdCatNivel"]) : 0;
                    Empleado.NivelEmpresa.DescCatNivel = dr["DescCatNivel"].ToString();
                    Empleado.LugarDeTrabajo.IdCatLugarTrabajo = int.Parse(dr["IdCatLugarTrabajo"].ToString());
                    Empleado.LugarDeTrabajo.DescCatLugarTrabajo = dr["DescCatLugarTrabajo"].ToString();
                    Empleado.Religion.IdCatReligion = Convert.ToInt32(dr["IdCatReligion"]);
                    Empleado.TipoColaborador = int.Parse(dr["TipoColaborador"].ToString());
                    Empleado.Estatus = int.Parse(dr["Estatus"].ToString());
                    Empleado.CedulaProfesional = dr["CedulaProfesional"].ToString();
                }

                return Empleado;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        #region Busqueda Inteligente
        public DataTable BuscarEmpleado()
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("select NoColaborador + '-' + dbo.decryptValue(Nombres) + ' ' + dbo.decryptValue(ApellidoPaterno) + ' ' + dbo.decryptValue(ApellidoMaterno) as NombreCompleto" +
                                  "from tb_Empleados" +
                                  "where idEmpresa = 1" +
                                  "and NoColaborador like '%carlos%'" +
                                  "OR dbo.decryptValue(Nombres) + ' ' + dbo.decryptValue(ApellidoPaterno) + ' ' + dbo.decryptValue(ApellidoMaterno) like '%carlos%'");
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


        #endregion

        #region Busqueda Socio Datos

        private DataTable BusquedaEmpleado(int IdEmpleado)
        {
            StringBuilder Query = new StringBuilder();
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_BusquedaEmpleadoPonderacion", connection);
                    com.CommandType = CommandType.StoredProcedure;

                    com.Parameters.AddWithValue("@IdEmpleado", IdEmpleado);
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

        private DataTable BusquedaEmpleado(int IdEmpresa, string BusquedaColaborador, string nombre, string apPaterno, string apMaterno)
        {
            StringBuilder Query = new StringBuilder();
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    Query.Append(@"select top 1 Empleado.IdEmpleado as Colaborador, NoColaborador,TipoColaborador ,
                                    CASE WHEN ponderacion.IdCatTipoRiesgo IS NULL THEN 0 ELSE  ponderacion.IdCatTipoRiesgo END AS IdCatTipoRiesgo,
                                    CASE WHEN tipoRiesgo.DescCatTipoRiesgo IS NULL THEN 'Sin ponderación' ELSE  tipoRiesgo.DescCatTipoRiesgo END AS DescCatTipoRiesgo,
                                    CASE WHEN tipoRiesgo.DescColor IS NULL THEN  '#213a53' ELSE tipoRiesgo.DescColor END AS DescColor, dbo.decryptValue(Empleado.Nombres) as Nombres, 
                                    dbo.decryptValue(Empleado.ApellidoPaterno) as ApellidoPaterno, dbo.decryptValue(Empleado.ApellidoMaterno) as ApellidoMaterno,
                                    Empleado.Estatus, dbo.decryptValue(Empleado.Edad) as Edad, Empleado.IdCatEstadoCivil, Civil.DescCatEstadoCivil, dbo.decryptValue(Empleado.FechaNacimiento) as FechaNacimiento, Empleado.IdCatEscolaridad,
                                    Esco.DescCatEscolaridad, Lugar.DescCatLugarTrabajo, Empleado.FechaAltaPrograma, Empleado.FechaAltaEmpresa, Fotografia,
                                    Empleado.IdGenero, case (Empleado.IdGenero)when 0 then 'Femenino'else 'Masculino' end as DescGenero,
                                    Empleado.IdCatUnidadNegocio, CASE  WHEN Unidad.DescCatUnidadNegocio IS NULL  THEN 'Sin información'    ELSE  Unidad.DescCatUnidadNegocio  END  AS DescCatUnidadNegocio,
                                    Empleado.IdCatAreaSalud, CASE  WHEN  Area.DescCatAreaSalud IS NULL  THEN 'Sin información'    ELSE  Area.DescCatAreaSalud  END  AS DescCatAreaSalud
                                    , nivel.IdCatNivel, nivel.DescCatNivel
                                    FROM tb_Empleados as Empleado
                                    FULL outer JOIN dbo.tb_PonderacionEmpleado ponderacion ON ponderacion.IdEmpleado = Empleado.IdEmpleado
                                    and ponderacion.FechaPonderacion=  (Select top 1 max(ponderacion1.FechaPonderacion) from dbo.tb_PonderacionEmpleado ponderacion1 where ponderacion1.IdEmpleado = Empleado.IdEmpleado)
                                    FULL OUTER JOIN dbo.tb_CatTiposRiesgo tipoRiesgo ON tipoRiesgo.IdCatTipoRiesgo = ponderacion.IdCatTipoRiesgo
                                    FULL OUTER  join tb_CatEstadoCivil as Civil on Empleado.IdCatEstadoCivil = Civil.IdCatEstadoCivil
                                    FULL OUTER  join tb_CatEscolaridades as Esco on Empleado.IdCatEscolaridad = Esco.IdCatEscolaridad
                                    FULL OUTER  join tb_CatLugaresTrabajo as Lugar on Empleado.IdCatLugarTrabajo = Lugar.IdCatLugarTrabajo AND Empleado.IdEmpresa = Lugar.IdEmpresa
                                    FULL OUTER  join tb_CatAreadeSalud as Area on Empleado.IdCatAreaSalud = Area.IdCatAreaSalud  AND Empleado.IdEmpresa = Area.IdEmpresa
                                    FULL OUTER JOIN tb_CatNivelesEmpresa AS nivel ON nivel.IdCatNivel = Empleado.IdCatNivel
                                    FULL OUTER  join tb_CatUnidadNegocio as Unidad on Empleado.IdCatUnidadNegocio = Unidad.IdCatUnidadNegocio AND Empleado.IdEmpresa = Unidad.IdEmpresa
                                    WHERE Empleado.NoColaborador = '" + BusquedaColaborador + "' AND dbo.decryptValue(Empleado.Nombres) = '" + nombre + "' AND dbo.decryptValue(Empleado.ApellidoPaterno) = '" + apPaterno + "' AND dbo.decryptValue(Empleado.ApellidoMaterno) = '" + apMaterno + "' AND Empleado.IdEmpresa = '" + IdEmpresa + "' AND Empleado.Estatus = 1");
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

        public EntEmpleado GetBusquedaEmpleado(int IdEmpleado)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = BusquedaEmpleado(IdEmpleado);
                EntEmpleado Empleado = new EntEmpleado();

                foreach (DataRow dr in dt.Rows)
                {
                    Empleado.IdEmpleado = Convert.ToInt32(dr["Colaborador"]);
                    Empleado.TipoColaborador = Convert.ToInt32(dr["TipoColaborador"]);
                    Empleado.NoColaborador = (dr["NoColaborador"].ToString());
                    Empleado.Nombres = (dr["Nombres"].ToString());
                    Empleado.ApellidoPaterno = (dr["ApellidoPaterno"].ToString());
                    Empleado.ApellidoMaterno = (dr["ApellidoMaterno"].ToString());
                    Empleado.Estatus = int.Parse((dr["Estatus"].ToString()));
                    Empleado.Edad = Convert.ToInt32(dr["Edad"]);
                    Empleado.IdGenero = Convert.ToInt32(dr["IdGenero"]);
                    Empleado.DesGenero = (dr["DescGenero"].ToString());
                    Empleado.EstadoCivil = new EntCatEstadoCivil();
                    Empleado.EstadoCivil.IdCatEstadoCivil = int.Parse(dr["IdCatEstadoCivil"].ToString());
                    Empleado.EstadoCivil.DescCatEstadoCivil = dr["DescCatEstadoCivil"].ToString();
                    Empleado.FechaNacimiento = dr["FechaNacimiento"].ToString();
                    Empleado.Escolaridad = new EntCatEscolaridades();
                    Empleado.Escolaridad.IdCatEscolaridad = int.Parse(dr["IdCatEscolaridad"].ToString());
                    Empleado.Escolaridad.DescCatEscolaridad = dr["DescCatEscolaridad"].ToString();
                    Empleado.LugarDeTrabajo = new EntCatLugaresTrabajo();
                    Empleado.LugarDeTrabajo.DescCatLugarTrabajo = dr["DescCatLugarTrabajo"].ToString();
                    Empleado.FechaAltaPrograma = dr["FechaAltaPrograma"].ToString();
                    Empleado.FechaAltaEmpresa = dr["FechaAltaEmpresa"].ToString();
                    Empleado.AreadeSalud = new EntCatAreaDeSalud();
                    Empleado.AreadeSalud.DescCatAreaSalud = dr["DescCatAreaSalud"].ToString();
                    Empleado.UnidadNegocio = new EntCatUnidadNegocio();
                    Empleado.UnidadNegocio.DescCatUnidadNegocio = dr["DescCatUnidadNegocio"].ToString();
                    Empleado.NivelEmpresa = new EntCatNivelesEmpresa();
                    Empleado.NivelEmpresa.DescCatNivel = dr["DescCatNivel"].ToString();
                    Empleado.Fotografia = dr["Fotografia"].ToString() != "" ? (byte[])dr["Fotografia"] : null;

                    Empleado.NivelPuesto = new EntCatNivelPuesto();
                    Empleado.NivelPuesto.DescCatNivelPuesto = dr["DescCatNivelPuesto"].ToString();

                    if (Empleado.Fotografia != null && Empleado.Fotografia.Length > 0)
                    {
                        Empleado.FotografiaString = Convert.ToBase64String((byte[])dr["Fotografia"]);
                    }
                    Empleado.Riesgo = new EntRiesgoEmpleado();
                    Empleado.Riesgo.IdRiesgo = Convert.ToInt32(dr["IdCatTipoRiesgo"]);
                    Empleado.Riesgo.DescRiego = dr["DescCatTipoRiesgo"].ToString();
                    Empleado.Riesgo.DescColorRiesgo = dr["DescColor"].ToString();
                }

                return Empleado;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public EntEmpleado GetBusquedaEmpleado(int IdEmpresa, string BusquedaColaborador, string nombre, string apPaterno, string apMaterno)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = BusquedaEmpleado(IdEmpresa, BusquedaColaborador, nombre, apPaterno, apMaterno);
                EntEmpleado Empleado = new EntEmpleado();

                foreach (DataRow dr in dt.Rows)
                {
                    Empleado.IdEmpleado = Convert.ToInt32(dr["Colaborador"]);
                    Empleado.TipoColaborador = Convert.ToInt32(dr["TipoColaborador"]);
                    Empleado.NoColaborador = (dr["NoColaborador"].ToString());
                    Empleado.Nombres = (dr["Nombres"].ToString());
                    Empleado.ApellidoPaterno = (dr["ApellidoPaterno"].ToString());
                    Empleado.ApellidoMaterno = (dr["ApellidoMaterno"].ToString());
                    Empleado.Estatus = int.Parse((dr["Estatus"].ToString()));
                    Empleado.Edad = Convert.ToInt32(dr["Edad"]);
                    Empleado.IdGenero = Convert.ToInt32(dr["IdGenero"]);
                    Empleado.DesGenero = (dr["DescGenero"].ToString());
                    Empleado.EstadoCivil = new EntCatEstadoCivil();
                    Empleado.EstadoCivil.IdCatEstadoCivil = int.Parse(dr["IdCatEstadoCivil"].ToString());
                    Empleado.EstadoCivil.DescCatEstadoCivil = dr["DescCatEstadoCivil"].ToString();
                    Empleado.FechaNacimiento = dr["FechaNacimiento"].ToString();
                    Empleado.Escolaridad = new EntCatEscolaridades();
                    Empleado.Escolaridad.IdCatEscolaridad = int.Parse(dr["IdCatEscolaridad"].ToString());
                    Empleado.Escolaridad.DescCatEscolaridad = dr["DescCatEscolaridad"].ToString();
                    Empleado.LugarDeTrabajo = new EntCatLugaresTrabajo();
                    Empleado.LugarDeTrabajo.DescCatLugarTrabajo = dr["DescCatLugarTrabajo"].ToString();
                    Empleado.FechaAltaPrograma = dr["FechaAltaPrograma"].ToString();
                    Empleado.FechaAltaEmpresa = dr["FechaAltaEmpresa"].ToString();
                    Empleado.AreadeSalud = new EntCatAreaDeSalud();
                    Empleado.AreadeSalud.DescCatAreaSalud = dr["DescCatAreaSalud"].ToString();
                    Empleado.UnidadNegocio = new EntCatUnidadNegocio();
                    Empleado.UnidadNegocio.DescCatUnidadNegocio = dr["DescCatUnidadNegocio"].ToString();
                    Empleado.NivelEmpresa = new EntCatNivelesEmpresa();
                    Empleado.NivelEmpresa.DescCatNivel = dr["DescCatNivel"].ToString();
                    Empleado.Fotografia = dr["Fotografia"].ToString() != "" ? (byte[])dr["Fotografia"] : null;

                    if (Empleado.Fotografia != null && Empleado.Fotografia.Length > 0)
                    {
                        Empleado.FotografiaString = Convert.ToBase64String((byte[])dr["Fotografia"]);
                    }
                    Empleado.Riesgo = new EntRiesgoEmpleado();
                    Empleado.Riesgo.IdRiesgo = Convert.ToInt32(dr["IdCatTipoRiesgo"]);
                    Empleado.Riesgo.DescRiego = dr["DescCatTipoRiesgo"].ToString();
                    Empleado.Riesgo.DescColorRiesgo = dr["DescColor"].ToString();
                }

                return Empleado;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public List<EntEmpleado> GetBusquedaEmpleadoNombre(int IdEmpresa, int idEmpleado, string valorBusquedaNo, int valor, int idCentroDeTrabajo)
        {
            try
            {

                DataTable dt = new DataTable();
                dt = BusquedaEmpleadoNombre(IdEmpresa, idEmpleado, valorBusquedaNo, valor, idCentroDeTrabajo);
                List<EntEmpleado> result = new List<EntEmpleado>();
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        EntEmpleado Empleado = new EntEmpleado();
                        Empleado.Nombres = (dr["Nombres"].ToString());
                        Empleado.ApellidoPaterno = (dr["ApellidoPaterno"].ToString());
                        Empleado.ApellidoMaterno = (dr["ApellidoMaterno"].ToString());
                        Empleado.NoColaborador = (dr["NoColaborador"].ToString());
                        Empleado.IdEmpresa = int.Parse(dr["IdEmpresa"].ToString());
                        result.Add(Empleado);
                    }
                }
                //else
                //{
                //    EntEmpleado Empleado = new EntEmpleado();
                //    Empleado.Nombres = "";
                //    Empleado.ApellidoPaterno = "";
                //    Empleado.ApellidoMaterno = "";
                //    Empleado.NoColaborador = "";
                //    Empleado.IdEmpresa = 1;
                //    result.Add(Empleado);

                //}

                return result;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private DataTable BusquedaEmpleadoNombre(int IdEmpresa, int IdEmpleado, string valorBusquedaNo, int valor, int idCentroDeTrabajo)
        {
            try
            {
                
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_BusquedaEmpleados", connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@IdEmpresa", IdEmpresa);
                    com.Parameters.AddWithValue("@idCentroDeTrabajo", idCentroDeTrabajo);
                    com.Parameters.AddWithValue("@Busqueda", valorBusquedaNo);
                    com.Parameters.AddWithValue("@AmpliarBusqueda", valor);

                    SqlDataAdapter da = new SqlDataAdapter(com);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    return dt;
                }
            }

            #region comentario
            //try
            //{
            //    var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
            //    using (SqlConnection connection = new SqlConnection(connectionString))
            //    {
            //        StringBuilder Query = new StringBuilder();
            //        string querys = string.Empty;
            //        querys += "select top 20 dbo.decryptValue(Empleado.Nombres) as Nombres, " +
            //              "dbo.decryptValue(Empleado.ApellidoPaterno) as ApellidoPaterno, " +
            //              "dbo.decryptValue(Empleado.ApellidoMaterno) as ApellidoMaterno, " +
            //              "Empleado.NoColaborador as NoColaborador, " +
            //              "Empleado.IdEmpresa as IdEmpresa " +
            //              "from tb_Empleados as Empleado " +
            //              "JOIN tb_Empresas as Empresa " +
            //              "ON Empleado.IdEmpresa = Empresa.IdEmpresa " +
            //              " where (Empresa.IdEmpresa = " + IdEmpresa + @" or Empresa.IdEmpresaPadre =" + IdEmpresa + ") " +
            //              "AND Empleado.IdCatAreaSalud IN (SELECT * FROM dbo.splitString('" + privilegios.IdAreaSalud + "')) " +
            //              "AND Empleado.IdCatDivision IN (SELECT * FROM dbo.splitString('" + privilegios.IdDivision + "')) " +
            //              "AND Empleado.IdCatTerritorio IN (SELECT * FROM dbo.splitString('" + privilegios.IdTerritorio + "')) " +
            //              "AND Empleado.IdCatEstatalBinomio IN (SELECT * FROM dbo.splitString('" + privilegios.IdEstatalBinomio + "')) " +
            //              "AND Empleado.IdCatRegionPlanta IN (SELECT * FROM dbo.splitString('" + privilegios.IdRegionPlanta + "')) " +
            //              "AND Empleado.IdCatLugarTrabajo IN (SELECT * FROM dbo.splitString('" + privilegios.IdLugarTrabajo + "')) " +
            //              "AND Empleado.IdCatUnidadNegocio IN (SELECT * FROM dbo.splitString('" + privilegios.IdUnidadNegocio + "')) ";

            //        if (valor == 0)
            //        {
            //            //Busqueda por NoColaborador
            //            querys += " and Empleado.NoColaborador LIKE '" + valorBusquedaNo + @"%' ";
            //        }
            //        else if (valor == 1)
            //        {

            //            querys += "  AND ( UPPER(dbo.decryptValue(Empleado.Nombres)) + ' ' + UPPER(dbo.decryptValue(Empleado.ApellidoPaterno)) + ' ' + UPPER(dbo.decryptValue(Empleado.ApellidoMaterno)))   LIKE '%" + valorBusquedaName + @"%' ";

            //        }
            //        else
            //        {
            //            querys += " and Empleado.NoColaborador LIKE '" + valorBusquedaNo + @"%' ";
            //            querys += "  AND ( UPPER(dbo.decryptValue(Empleado.Nombres)) + ' ' + UPPER(dbo.decryptValue(Empleado.ApellidoPaterno)) + ' ' + UPPER(dbo.decryptValue(Empleado.ApellidoMaterno)))   LIKE '%" + valorBusquedaName + @"%' ";

            //        }


            //        querys += "  AND Empleado.Estatus = 1 ";

            //        Query.Append(querys);

            //        SqlCommand com = new SqlCommand(Query.ToString(), connection);
            //        SqlDataAdapter da = new SqlDataAdapter(com);
            //        DataTable dt = new DataTable();
            //        da.Fill(dt);

            //        return dt;
            //    } 
            #endregion

            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        #region Busqueda Ampliada
        private DataTable BusquedaEmpleadoAmpliadaNombre(int IdEmpresa, string valorBusquedaName, string valorBusquedaNo, int valor)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    string querys = string.Empty;
                    querys += @"select top 20 dbo.decryptValue(Empleado.Nombres) as Nombres, 
                                dbo.decryptValue(Empleado.ApellidoPaterno) as ApellidoPaterno, 
                                dbo.decryptValue(Empleado.ApellidoMaterno) as ApellidoMaterno,
                                Empleado.NoColaborador  as NoColaborador,
                                Empleado.IdEmpresa as IdEmpresa                         
                                from tb_Empleados as Empleado
                                JOIN tb_Empresas as Empresa 
	                            ON Empleado.IdEmpresa = Empresa.IdEmpresa
	                            where (Empresa.IdEmpresa = " + IdEmpresa + @" or Empresa.IdEmpresaPadre =" + IdEmpresa + @") ";

                    if (valor == 0)
                    {
                        //Busqueda por NoColaborador
                        querys += " and Empleado.NoColaborador LIKE '" + valorBusquedaNo + @"%' ";
                    }
                    else if (valor == 1)
                    {

                        querys += "  AND ( UPPER(dbo.decryptValue(Empleado.Nombres)) + ' ' + UPPER(dbo.decryptValue(Empleado.ApellidoPaterno)) + ' ' + UPPER(dbo.decryptValue(Empleado.ApellidoMaterno)))   LIKE '%" + valorBusquedaName + @"%' ";

                    }
                    else
                    {
                        querys += " and Empleado.NoColaborador LIKE '" + valorBusquedaNo + @"%' ";
                        querys += "  AND ( UPPER(dbo.decryptValue(Empleado.Nombres)) + ' ' + UPPER(dbo.decryptValue(Empleado.ApellidoPaterno)) + ' ' + UPPER(dbo.decryptValue(Empleado.ApellidoMaterno)))   LIKE '%" + valorBusquedaName + @"%' ";

                    }


                    querys += "  AND Empleado.Estatus = 1 ";

                    Query.Append(querys);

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


        public List<EntEmpleado> GetBusquedaEmpleadoAmpliadaNombre(int IdEmpresa, string valorBusquedaName, string valorBusquedaNo, int valor)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = BusquedaEmpleadoAmpliadaNombre(IdEmpresa, valorBusquedaName, valorBusquedaNo, valor);
                List<EntEmpleado> result = new List<EntEmpleado>();
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        EntEmpleado Empleado = new EntEmpleado();
                        Empleado.Nombres = (dr["Nombres"].ToString());
                        Empleado.ApellidoPaterno = (dr["ApellidoPaterno"].ToString());
                        Empleado.ApellidoMaterno = (dr["ApellidoMaterno"].ToString());
                        Empleado.NoColaborador = (dr["NoColaborador"].ToString());
                        Empleado.IdEmpresa = int.Parse(dr["IdEmpresa"].ToString());
                        result.Add(Empleado);
                    }
                }
                else
                {
                    EntEmpleado Empleado = new EntEmpleado();
                    Empleado.Nombres = "";
                    Empleado.ApellidoPaterno = "";
                    Empleado.ApellidoMaterno = "";
                    Empleado.NoColaborador = "";
                    Empleado.IdEmpresa = 1;
                    result.Add(Empleado);

                }

                return result;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        #endregion

        #endregion

        public string ObtenerCorreoEmpleado(int IdEmpleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT dbo.decryptValue(EMail) " +
                                    "FROM tb_Empleados " +
                                    "WHERE IdEmpleado = " + IdEmpleado);
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    string Correo = string.Empty;
                    connection.Open();
                    Correo = com.ExecuteScalar().ToString();

                    return Correo;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public DataTable ObtenerFotografiaEmpleado(int IdEmpleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT Fotografia " +
                                    "FROM dbo.tb_Empleados " +
                                    "WHERE IdEmpleado = " + IdEmpleado);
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
        public EntEmpleado GetFotografiaEmpleado(int IdEmpleado)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerFotografiaEmpleado(IdEmpleado);
                EntEmpleado Empleado = new EntEmpleado();

                foreach (DataRow dr in dt.Rows)
                {
                    Empleado.Fotografia = dr["Fotografia"].ToString() != "" ? (byte[])dr["Fotografia"] : null;
                }

                return Empleado;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        public byte[] GetFotografiaEmpleadoByte(int IdEmpleado)
        {
            try
            {
                DataTable dt = new DataTable();
                dt = ObtenerFotografiaEmpleado(IdEmpleado);
                EntEmpleado Empleado = new EntEmpleado();

                foreach (DataRow dr in dt.Rows)
                {
                    Empleado.Fotografia = dr["Fotografia"].ToString() != "" ? (byte[])dr["Fotografia"] : null;
                }

                return Empleado.Fotografia;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
    }
}
//f.5D2qY@d$4T