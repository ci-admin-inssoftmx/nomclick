using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace com.inssoftmx.Data
{
    public class DatIdentificacion
    {

        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
      
        public List<EntEmpleado> obtenerTrabajadoresPrimeraVez(int idEmpresa, int idCentroDeTrabajo)
        {
            try
            {
                DataTable table = obtenerListaDeTrabajadoresPorSesion(idEmpresa, idCentroDeTrabajo);
                List<EntEmpleado> listaDeEmpleados = new List<EntEmpleado>();
                foreach (DataRow dr in table.Rows)
                {
                    EntEmpleado EntEmp = new EntEmpleado();
                    EntEmp.Empresa = new EntEmpresas();
                    EntEmp.IdEmpleado = Convert.ToInt32(dr["idEmpleado"]);
                    EntEmp.Empresa.IdEmpresa = Convert.ToInt32(dr["idEmpresa"]);
                    EntEmp.ApellidoPaterno = Convert.ToString(dr["apellidoPaterno"]);
                    EntEmp.ApellidoMaterno = Convert.ToString(dr["apellidoMaterno"]);
                    EntEmp.Nombres = Convert.ToString(dr["nombres"]);
                    EntEmp.NoColaborador = Convert.ToString(dr["noColaborador"]);
                    string area = obtenerAreaPorEmpleado(EntEmp.IdEmpleado, idCentroDeTrabajo);
                    EntEmp.area = area;
                    listaDeEmpleados.Add(EntEmp);
                }
                return listaDeEmpleados;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }


        public List<EntEmpleado> obtenerTrabajadoresPrimeraVezSindicato(int idEmpresa, int idCentroDeTrabajo)
        {
            try
            {
                DataTable table = obtenerListaDeTrabajadoresPorSesionSindicato(idEmpresa, idCentroDeTrabajo);
                List<EntEmpleado> listaDeEmpleados = new List<EntEmpleado>();
                foreach (DataRow dr in table.Rows)
                {
                    EntEmpleado EntEmp = new EntEmpleado();
                    EntEmp.Empresa = new EntEmpresas();
                    EntEmp.IdEmpleado = Convert.ToInt32(dr["idEmpleado"]);
                    EntEmp.Empresa.IdEmpresa = Convert.ToInt32(dr["idEmpresa"]);
                    EntEmp.ApellidoPaterno = Convert.ToString(dr["apellidoPaterno"]);
                    EntEmp.ApellidoMaterno = Convert.ToString(dr["apellidoMaterno"]);
                    EntEmp.Nombres = Convert.ToString(dr["nombres"]);
                    EntEmp.NoColaborador = Convert.ToString(dr["noColaborador"]);
                    string area = obtenerAreaPorEmpleado(EntEmp.IdEmpleado, idCentroDeTrabajo);
                    EntEmp.area = area;
                    listaDeEmpleados.Add(EntEmp);
                }
                return listaDeEmpleados;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }




        

       private DataTable obtenerListaDeTrabajadoresPorSesionSindicato(int idEmpresa, int idCentroDeTrabajo)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {

                    string queryPadre = idCentroDeTrabajo == 0 ? @" OR empresa.Estatus = 1 and empresa.IdEmpresaPadre = @idEmpresa "
                             : " AND empleCent.idCentroDeTrabajo =" + idCentroDeTrabajo;

                    string query = @"SELECT TOP 1000 empleado.IdEmpresa idEmpresa, empleado.IdEmpleado idEmpleado, 
                            empleado.NoColaborador noColaborador, dbo.decryptValue(empleado.ApellidoMaterno) apellidoMaterno, 
                            dbo.decryptValue(empleado.ApellidoPaterno) apellidoPaterno, dbo.decryptValue(empleado.Nombres) nombres, 
                            dbo.decryptValue(empleado.EMail) email, empleCent.idCentroDeTrabajo FROM tb_Empleados empleado
                            INNER JOIN tb_AccesoUsuariosColaborador acCol
                            ON acCol.IdEmpleado = empleado.IdEmpleado
                            AND acCol.IdEstatus = 1
                            INNER JOIN tb_EmpleadoCentroDeTrabajo empleCent                           
                            ON empleCent.idEmpleado = acCol.IdEmpleado                           
                            AND empleCent.clave='1'                          
                            INNER JOIN tb_CentroDeTrabajo centro               
                            ON centro.idCentroDeTrabajo = empleCent.idCentroDeTrabajo    
                            AND centro.estatus = 1                          
                            INNER JOIN tb_Empresas empresa             
                            ON empresa.IdEmpresa = centro.idEmpresa     
                            where empresa.Estatus = 1   
                            and empresa.IdEmpresa = @idEmpresa   " + queryPadre;
                   
                    SqlCommand com = new SqlCommand(query, connection);
                    com.Parameters.Add("@idEmpresa", SqlDbType.Int);
                    com.Parameters["@idEmpresa"].Value = idEmpresa;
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
        private DataTable obtenerListaDeTrabajadoresPorSesion(int idEmpresa, int idCentroDeTrabajo)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT empleado.IdEmpresa idEmpresa,"
                                    + " empleado.IdEmpleado idEmpleado,"
                                    + " empleado.NoColaborador noColaborador,"
                                    + " dbo.decryptValue(empleado.ApellidoMaterno) apellidoMaterno,"
                                    + " dbo.decryptValue(empleado.ApellidoPaterno) apellidoPaterno,"
                                    + " dbo.decryptValue(empleado.Nombres) nombres,"
                                    + " dbo.decryptValue(empleado.EMail) email"
                                    + " FROM tb_Empleados empleado"
                                    + " INNER JOIN tb_EmpleadoCentroDeTrabajo empleadoCentro"
                                    + " ON empleadoCentro.idEmpleado = empleado.IdEmpleado AND empleadoCentro.clave='1' "
                                    + " WHERE empleado.IdEmpresa =" + idEmpresa
                                    + " AND empleado.Estatus = 1"
                                    + " AND empleadoCentro.idCentroDeTrabajo =" + idCentroDeTrabajo
                                    + " and empleado.IdEmpleado in(select idEmpleado from tb_AccesoUsuariosColaborador) ");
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

        public List<EntEmpleado> obtenerTrabajadoresNuevoIngreso(int idEmpresa, int idCentroDeTrabajo)
        {
            try
            {
                DataTable table = obtenerListaDeTrabajadoresNuevoIngreso(idEmpresa, idCentroDeTrabajo);
                List<EntEmpleado> listaDeEmpleados = new List<EntEmpleado>();
                EntEmpleado entEmp;
                foreach (DataRow dr in table.Rows)
                {
                    entEmp = new EntEmpleado();
                    entEmp.Empresa = new EntEmpresas();
                    entEmp.IdEmpleado = Convert.ToInt32(dr["idEmpleado"]);
                    entEmp.Empresa.IdEmpresa = Convert.ToInt32(dr["idEmpresa"]);
                    entEmp.ApellidoPaterno = Convert.ToString(dr["apellidoPaterno"]);
                    entEmp.ApellidoMaterno = Convert.ToString(dr["apellidoMaterno"]);
                    entEmp.Nombres = Convert.ToString(dr["nombres"]);
                    entEmp.NoColaborador = Convert.ToString(dr["noColaborador"]);
                    string area = obtenerAreaPorEmpleado(entEmp.IdEmpleado, idCentroDeTrabajo);
                    entEmp.area = area;
                    listaDeEmpleados.Add(entEmp);
                }
                return listaDeEmpleados;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }


        public List<EntEmpleado> obtenerTrabajadoresNuevoIngresoSindicato(int idEmpresa, int idCentroDeTrabajo)
        {
            try
            {
                DataTable table = obtenerListaDeTrabajadoresNuevoIngresoSindicato(idEmpresa, idCentroDeTrabajo);
                List<EntEmpleado> listaDeEmpleados = new List<EntEmpleado>();
                EntEmpleado entEmp;
                foreach (DataRow dr in table.Rows)
                {
                    entEmp = new EntEmpleado();
                    entEmp.Empresa = new EntEmpresas();
                    entEmp.IdEmpleado = Convert.ToInt32(dr["idEmpleado"]);
                    entEmp.Empresa.IdEmpresa = Convert.ToInt32(dr["idEmpresa"]);
                    entEmp.ApellidoPaterno = Convert.ToString(dr["apellidoPaterno"]);
                    entEmp.ApellidoMaterno = Convert.ToString(dr["apellidoMaterno"]);
                    entEmp.Nombres = Convert.ToString(dr["nombres"]);
                    entEmp.NoColaborador = Convert.ToString(dr["noColaborador"]);
                    string area = obtenerAreaPorEmpleado(entEmp.IdEmpleado, idCentroDeTrabajo);
                    entEmp.area = area;
                    listaDeEmpleados.Add(entEmp);
                }
                return listaDeEmpleados;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }


        private DataTable obtenerListaDeTrabajadoresNuevoIngresoSindicato(int idEmpresa, int idCentroDeTrabajo)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string queryComplemento = idCentroDeTrabajo == 0 ? @" OR
                    NOT EXISTS(SELECT * FROM tb_EnvioCuestionarios envio WHERE envio.idEmpleado = empleado.IdEmpleado) 
                    AND empresa.IdEmpresaPadre = @idEmpresa
                    AND empleado.Estatus = 1" : " AND empleadoCentro.idCentroDeTrabajo =" + idCentroDeTrabajo;

                    string query = @"SELECT TOP 1000 empleado.IdEmpresa idEmpresa, empleado.IdEmpleado idEmpleado,
                    empleado.NoColaborador noColaborador, dbo.decryptValue(empleado.ApellidoMaterno) apellidoMaterno, 
                    dbo.decryptValue(empleado.ApellidoPaterno) apellidoPaterno, dbo.decryptValue(empleado.Nombres) nombres, 
                    dbo.decryptValue(empleado.EMail) email, empleadoCentro.idCentroDeTrabajo 
                    FROM tb_Empleados empleado
                    INNER JOIN tb_AccesoUsuariosColaborador acCol
                    ON acCol.IdEmpleado = empleado.IdEmpleado
                    AND acCol.IdEstatus = 1
                    INNER JOIN tb_Empresas empresa
                    ON empresa.IdEmpresa = empleado.IdEmpresa
                    AND empresa.Estatus = 1
                    INNER JOIN tb_EmpleadoCentroDeTrabajo empleadoCentro 
                    ON empleadoCentro.idEmpleado = empleado.IdEmpleado 
                    AND empleadoCentro.clave='1'  
                    INNER JOIN tb_Evaluaciones evaluacion 
                    ON evaluacion.idCentroDeTrabajo = empleadoCentro.idCentroDeTrabajo 
                    AND evaluacion.idEmpresa = empleado.IdEmpresa  
                    AND evaluacion.idGrupo = 12  
                    AND evaluacion.clave =  1  
                    WHERE  NOT EXISTS(SELECT * FROM tb_EnvioCuestionarios envio WHERE envio.idEmpleado = empleado.IdEmpleado) 
                    AND empresa.IdEmpresa = @idEmpresa
                    AND empleado.Estatus = 1  " + queryComplemento;

                    SqlCommand com = new SqlCommand(query, connection);
                    com.Parameters.Add("@idEmpresa", SqlDbType.Int);
                    com.Parameters["@idEmpresa"].Value = idEmpresa;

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



        private DataTable obtenerListaDeTrabajadoresNuevoIngreso(int idEmpresa, int idCentroDeTrabajo)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT TOP 1000 empleado.IdEmpresa idEmpresa,"
                                    + " empleado.IdEmpleado idEmpleado,"
                                    + " empleado.NoColaborador noColaborador,"
                                    + " dbo.decryptValue(empleado.ApellidoMaterno) apellidoMaterno,"
                                    + " dbo.decryptValue(empleado.ApellidoPaterno) apellidoPaterno,"
                                    + " dbo.decryptValue(empleado.Nombres) nombres,"
                                    + " dbo.decryptValue(empleado.EMail) email,"
                                    + " empleadoCentro.idCentroDeTrabajo"
                                    + " FROM tb_Empleados empleado"
                                    + " INNER JOIN tb_EmpleadoCentroDeTrabajo empleadoCentro"
                                    + " ON empleadoCentro.idEmpleado = empleado.IdEmpleado AND empleadoCentro.clave='1' "
                                    + " INNER JOIN tb_Evaluaciones evaluacion "
                                    + " ON evaluacion.idCentroDeTrabajo = empleadoCentro.idCentroDeTrabajo"
                                    + " AND evaluacion.idEmpresa = empleado.IdEmpresa "
                                    + " AND evaluacion.idGrupo = 12 "
                                    + " and evaluacion.clave =  1 "
                                    + " WHERE  NOT EXISTS(SELECT * FROM tb_EnvioCuestionarios envio"
                                    + " WHERE envio.idEmpleado = empleado.IdEmpleado)"
                                    + " AND empleado.IdEmpresa =" + idEmpresa
                                    + " AND empleado.Estatus = 1"
                                    + " AND empleadoCentro.idCentroDeTrabajo =" + idCentroDeTrabajo
                                    + " and empleado.IdEmpleado not in(select idEmpleado from tb_AccesoUsuariosStaff) ");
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

        public List<EntGuiaReferencia> obtenerGuiasDeReferencia(int idEmpresa, int idCentroDeTrabajo)
        {
            try
            {
                DataTable table = obtenerListaDeGuiasDeReferencia(idEmpresa, idCentroDeTrabajo);
                List<EntGuiaReferencia> listaDeGuiasDeReferencia = new List<EntGuiaReferencia>();
                EntGuiaReferencia entGuiaDeReferencia;
                foreach (DataRow dr in table.Rows)
                {
                    entGuiaDeReferencia = new EntGuiaReferencia();
                    entGuiaDeReferencia.idGuia = Convert.ToInt32(dr["idGuia"]);
                    entGuiaDeReferencia.desc = Convert.ToString(dr["descripcion"]);
                    listaDeGuiasDeReferencia.Add(entGuiaDeReferencia);
                }
                return listaDeGuiasDeReferencia;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public List<EntGuiaReferencia> obtenerGuiasDeReferenciaSindicato(int idEmpresa, int idCentroDeTrabajo)
        {
            try
            {
                DataTable table = obtenerListaDeGuiasDeReferenciaSindicato(idEmpresa, idCentroDeTrabajo);
                List<EntGuiaReferencia> listaDeGuiasDeReferencia = new List<EntGuiaReferencia>();
                EntGuiaReferencia entGuiaDeReferencia;
                foreach (DataRow dr in table.Rows)
                {
                    entGuiaDeReferencia = new EntGuiaReferencia();
                    entGuiaDeReferencia.idGuia = Convert.ToInt32(dr["idGuia"]);
                    entGuiaDeReferencia.desc = Convert.ToString(dr["descripcion"]);
                    listaDeGuiasDeReferencia.Add(entGuiaDeReferencia);
                }
                return listaDeGuiasDeReferencia;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        private DataTable obtenerListaDeGuiasDeReferencia(int idEmpresa, int idCentroDeTrabajo)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT guias.idGuia, guias.descripcion FROM tb_GuiasReferencia guias"
                                    + " INNER JOIN tb_EvaluacionGuiasReferencia evaluacionGuia"
                                    + " ON guias.idGuia = evaluacionGuia.idGuia"
                                    + " INNER JOIN tb_Evaluaciones evaluacion"
                                    + " ON  evaluacion.idGrupo = 12 AND evaluacion.clave = 1"
                                    + " AND evaluacionGuia.idEvaluacion = evaluacion.idEvaluacion"
                                    + " WHERE evaluacion.idEmpresa =" + idEmpresa
                                    + " AND evaluacion.idCentroDeTrabajo =" + idCentroDeTrabajo);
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


        private DataTable obtenerListaDeGuiasDeReferenciaSindicato(int idEmpresa, int idCentroDeTrabajo)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = idCentroDeTrabajo == 0 ? "SELECT guias.idGuia, guias.descripcion FROM tb_GuiasReferencia guias"
                    : @"SELECT DISTINCT guias.idGuia, guias.descripcion FROM tb_GuiasReferencia guias 
                        INNER JOIN tb_EvaluacionGuiasReferencia evaluacionGuia
                        ON guias.idGuia = evaluacionGuia.idGuia
                        INNER JOIN tb_Evaluaciones evaluacion
                        ON evaluacion.idGrupo = 12
                        AND evaluacion.clave = 1
                        AND evaluacionGuia.idEvaluacion = evaluacion.idEvaluacion
                        WHERE evaluacion.idEmpresa =" + idEmpresa+@"
                        AND evaluacion.idCentroDeTrabajo = "+idCentroDeTrabajo;


                    SqlCommand com = new SqlCommand(query, connection);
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

        public List<EntEmpleado> obtenerSeguimientoTrabajadoresPorIdGuia(int idEmpresa, int idCentroDeTrabajo, int idGuia)
        {
            try
            {
                DataTable table = obtenerListaTrabajadoresPorIdGuia(idEmpresa, idCentroDeTrabajo, idGuia);
                List<EntEmpleado> listaDeEmpleados = new List<EntEmpleado>();
                EntEmpleado entEmp;
                foreach (DataRow dr in table.Rows)
                {
                    entEmp = new EntEmpleado();
                    entEmp.IdEmpleado = Convert.ToInt32(dr["idEmpleado"]);
                    entEmp.ApellidoPaterno = Convert.ToString(dr["apellidoPaterno"]);
                    entEmp.ApellidoMaterno = Convert.ToString(dr["apellidoMaterno"]);
                    entEmp.Nombres = Convert.ToString(dr["nombres"]);
                    entEmp.NoColaborador = Convert.ToString(dr["noColaborador"]);
                    entEmp.ResultadoGuia = Convert.ToString(dr["resultado"]);
                    entEmp.EstatusGuia = Convert.ToString(dr["estatus"]);
                    entEmp.IdEnvio = Convert.ToInt32(dr["idEnvio"]);
                    string area = obtenerAreaPorEmpleado(entEmp.IdEmpleado, idCentroDeTrabajo);
                    entEmp.area = area;
                    listaDeEmpleados.Add(entEmp);
                }
                return listaDeEmpleados;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public List<EntEmpleado> obtenerSeguimientoTrabajadoresPorIdGuiaSindicato(int idEmpresa, int idCentroDeTrabajo, int idGuia)
        {
            try
            {
                DataTable table = obtenerListaTrabajadoresPorIdGuiaSindicato(idEmpresa, idCentroDeTrabajo, idGuia);
                List<EntEmpleado> listaDeEmpleados = new List<EntEmpleado>();
                EntEmpleado entEmp;
                foreach (DataRow dr in table.Rows)
                {
                    entEmp = new EntEmpleado();
                    entEmp.IdEmpleado = Convert.ToInt32(dr["idEmpleado"]);
                    entEmp.ApellidoPaterno = Convert.ToString(dr["apellidoPaterno"]);
                    entEmp.ApellidoMaterno = Convert.ToString(dr["apellidoMaterno"]);
                    entEmp.Nombres = Convert.ToString(dr["nombres"]);
                    entEmp.NoColaborador = Convert.ToString(dr["noColaborador"]);
                    entEmp.ResultadoGuia = Convert.ToString(dr["resultado"]);
                    entEmp.EstatusGuia = Convert.ToString(dr["estatus"]);
                    entEmp.IdEnvio = Convert.ToInt32(dr["idEnvio"]);
                    string area = obtenerAreaPorEmpleado(entEmp.IdEmpleado, idCentroDeTrabajo);
                    entEmp.area = area;
                    listaDeEmpleados.Add(entEmp);
                }
                return listaDeEmpleados;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        

        public List<EntEmpleado> obtenerListaResultadoGuiasPorTrabajador(int idEmpleado)
        {
            try
            {
                DataTable tableGuia1 = obtenerResultadoGuiaUnoTrabajador(idEmpleado);
                DataTable tableGuias = obtenerResultadoGuiasTrabajador(idEmpleado);


                List<EntEmpleado> listaDeEmpleados = new List<EntEmpleado>();
                EntEmpleado entEmp;
                EntEvaluacion entEvaluacion;
                EntGuiaReferencia entGuiaReferencia;
                EntEnvioEvaluacion envio;
                foreach (DataRow dr in tableGuia1.Rows)
                {
                    entEvaluacion = new EntEvaluacion();
                    entGuiaReferencia = new EntGuiaReferencia();
                    entEmp = new EntEmpleado();
                    envio = new EntEnvioEvaluacion();
                    entEmp.IdEmpleado = Convert.ToInt32(dr["idEmpleado"]);
                    entEmp.ApellidoPaterno = Convert.ToString(dr["apellidoPaterno"]);
                    entEmp.ApellidoMaterno = Convert.ToString(dr["apellidoMaterno"]);
                    entEmp.Nombres = Convert.ToString(dr["nombres"]);
                    entEmp.NoColaborador = Convert.ToString(dr["noColaborador"]);
                    entEmp.ResultadoGuia = Convert.ToString(dr["resultado"]);
                    entEmp.IdEnvio = Convert.ToInt32(dr["idEnvio"]);
                    entEmp.guia = entGuiaReferencia;
                    entEmp.guia.idGuia = Convert.ToInt32(dr["idGuia"]);
                    entEmp.guia.desc = Convert.ToString(dr["descripcion"]);
                    entEmp.evaluacion = entEvaluacion;
                    entEmp.evaluacion.idEvaluacion = Convert.ToInt32(dr["idEvaluacion"]);
                    entEmp.envio = envio;
                    entEmp.envio.estatus = Convert.ToString(dr["estatus"]);
                    entEmp.envio.FechaResolucion = dr["fechaResolucion"].ToString();
                    listaDeEmpleados.Add(entEmp);
                }

                foreach (DataRow dr in tableGuias.Rows)
                {
                    entEvaluacion = new EntEvaluacion();
                    entGuiaReferencia = new EntGuiaReferencia();
                    entEmp = new EntEmpleado();
                    envio = new EntEnvioEvaluacion();
                    entEmp.IdEmpleado = Convert.ToInt32(dr["idEmpleado"]);
                    entEmp.ApellidoPaterno = Convert.ToString(dr["apellidoPaterno"]);
                    entEmp.ApellidoMaterno = Convert.ToString(dr["apellidoMaterno"]);
                    entEmp.Nombres = Convert.ToString(dr["nombres"]);
                    entEmp.NoColaborador = Convert.ToString(dr["noColaborador"]);
                    entEmp.ResultadoGuia = Convert.ToString(dr["resultado"]);
                    entEmp.IdEnvio = Convert.ToInt32(dr["idEnvio"]);
                    entEmp.guia = entGuiaReferencia;
                    entEmp.guia.idGuia = Convert.ToInt32(dr["idGuia"]);
                    entEmp.guia.desc = Convert.ToString(dr["descripcion"]);
                    entEmp.evaluacion = entEvaluacion;
                    entEmp.evaluacion.idEvaluacion = Convert.ToInt32(dr["idEvaluacion"]);
                    entEmp.envio = envio;
                    entEmp.envio.estatus = Convert.ToString(dr["estatus"]);
                    entEmp.envio.FechaResolucion = dr["fechaResolucion"].ToString();
                    listaDeEmpleados.Add(entEmp);
                }
                return listaDeEmpleados;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }
        public string obtenerAreaPorEmpleado(int idEmpleado, int idCentroDeTrabajo)
        {
            try
            {
                string descripcionArea = "";
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder query = new StringBuilder();
                    query.Append("SELECT  distinct subNivel.descripcion"
                                    +" FROM tb_NivelesOrganizacionales subNivel"
                                    + " INNER JOIN tb_NivelesOrganizacionales nivel"
                                    + " ON subNivel.idPadre = nivel.idNivel"
                                    + " AND nivel.descripcion = 'Área'"
                                    + " INNER JOIN tb_EmpleadoCentroDeTrabajoNiveles ectn"
                                    + " ON subNivel.idNivel = ectn.idNivel AND subNivel.idPadre = ectn.idNivelPadre"
                                    + " INNER JOIN tb_EmpleadoCentroDeTrabajo ect"
                                    + " ON ectn.idEmpleadoCentroDeTrabajo = ect.idEmpleadoCentroDeTrabajo"
                                    + " WHERE ect.idEmpleado ="+idEmpleado
                                    + " AND ect.idCentroDeTrabajo ="+idCentroDeTrabajo);
                    SqlCommand com = new SqlCommand(query.ToString(), connection);
                    connection.Open();
                    descripcionArea = Convert.ToString(com.ExecuteScalar());

                    return descripcionArea;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }

        public EntArchivosIdentificacion obtenerArchivoSeguimiento(int idEmpresa, int idCentroDeTrabajo, int idGuia, int idEnvio)
        {
            try
            {
                DataTable table = obtenerArchivosIdentificacion(idEmpresa, idCentroDeTrabajo, idGuia, idEnvio);
                EntArchivosIdentificacion entArchivosIdentificacion = null;
                foreach (DataRow dr in table.Rows)
                {
                    entArchivosIdentificacion = new EntArchivosIdentificacion();
                    entArchivosIdentificacion.IdArchivoIdentificacion = Convert.ToInt32(dr["idArchivosIdentificacion"]);
                    entArchivosIdentificacion.IdEnvio = Convert.ToInt32(dr["idEnvio"]);
                    entArchivosIdentificacion.IdGuia = Convert.ToInt32(dr["idGuia"]);
                    entArchivosIdentificacion.NombreArchivo = Convert.ToString(dr["nombreArchivo"]);


                }
                return entArchivosIdentificacion;
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }



        private DataTable obtenerArchivosIdentificacion(int idEmpresa, int idCentroDeTrabajo, int idGuia, int idEnvio)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder query = new StringBuilder();
                    query.Append("SELECT archivos.idArchivosIdentificacion, archivos.idEnvio, archivos.idGuia, archivos.nombreArchivo FROM tb_ArchivosIdentificacion archivos"
                                    + " INNER JOIN tb_EnvioCuestionarios envio ON envio.idEnvio = archivos.idEnvio"
                                    + " INNER JOIN tb_Evaluaciones evaluacion"
                                    + " ON evaluacion.idGrupo = 12 AND evaluacion.clave = 1"
                                    + " AND evaluacion.idEmpresa = " + idEmpresa + " and evaluacion.idCentroDeTrabajo =" + idCentroDeTrabajo
                                    + "  WHERE archivos.idEnvio = " + idEnvio
                                    + " AND archivos.idGuia =" + idGuia);
                    SqlCommand com = new SqlCommand(query.ToString(), connection);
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



        public byte[] obtenerArchivoBinario(int idArchivo)
        {
            try
            {
                byte[] binario;
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder query = new StringBuilder();
                    query.Append("SELECT archivos.binario FROM tb_ArchivosIdentificacion archivos"
                        + " WHERE archivos.idArchivosIdentificacion =" + idArchivo);
                    SqlCommand com = new SqlCommand(query.ToString(), connection);
                    connection.Open();
                    binario = com.ExecuteScalar() as Byte[];
                   
                    return binario;
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }





        public int eliminarArchivoSeguimiento(int idArchivo)
        {
            int a = 0;
                try
                {
                    var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        StringBuilder query = new StringBuilder();
                        query.Append(" DELETE FROM tb_ArchivosIdentificacion " +
                                    " where idArchivosIdentificacion= " + idArchivo);
                        SqlCommand comm = new SqlCommand(query.ToString(), connection);
                        connection.Open();
                    a = comm.ExecuteNonQuery();
                        connection.Close();
                        return a;
                }
                }
                catch (Exception ex)
                {
                    log.Error(this, ex);
                    throw new ApplicationException(ex.Message);
            }
        }


        private DataTable obtenerListaTrabajadoresPorIdGuia(int idEmpresa, int idCentroDeTrabajo, int idGuia)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand(obtenerQueryPorIdGuia(idEmpresa, idCentroDeTrabajo, idGuia), connection);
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


        private DataTable obtenerListaTrabajadoresPorIdGuiaSindicato(int idEmpresa, int idCentroDeTrabajo, int idGuia)
        {
            DataTable dt = new DataTable();
            try
            {
                string query = obtenerQueryPorIdGuiaSindicato(idEmpresa, idCentroDeTrabajo, idGuia);
                if (!string.IsNullOrWhiteSpace(query)) {

                    var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {

                        SqlCommand com = new SqlCommand(query, connection);
                        com.Parameters.Add("@idEmpresa", SqlDbType.Int);
                        com.Parameters["@idEmpresa"].Value = idEmpresa;
                        SqlDataAdapter da = new SqlDataAdapter(com);
                        dt = new DataTable();
                        da.Fill(dt);
                    }

                }
                
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
            return dt;
        }

        private string obtenerQueryPorIdGuia(int idEmpresa, int idCentroDeTrabajo, int idGuia)
        {
            StringBuilder query = new StringBuilder();

            switch (idGuia)
            {
                case 1:
                    query.Append("SELECT empleado.IdEmpleado idEmpleado, "
                                    + " empleado.IdEmpresa idEmpresa,"
                                    + " empleado.NoColaborador noColaborador,"
                                    + " dbo.decryptValue(empleado.ApellidoPaterno) apellidoPaterno,"
                                    + " dbo.decryptValue(empleado.ApellidoMaterno) apellidoMaterno,"
                                    + " dbo.decryptValue(empleado.Nombres) nombres,"
                                    + " envio.idEnvio,"
                                    + " CASE WHEN resultadoGuia.idEnvio = envio.idEnvio"
                                    + " then valores.valor ELSE 'Pendiente' END AS resultado,"
                                    + " CASE	WHEN envio.clave = '0' or envio.clave = '1' THEN 'Pendiente' "
                                    + " WHEN envio.clave = '2' THEN 'Proceso' ELSE "
                                    + " CASE WHEN(SELECT count(*) from tb_ArchivosIdentificacion ar where ar.idEnvio = envio.idEnvio and ar.idGuia = " + idGuia +") = 0 then 'Completado sin evidencia'"
                                    + " else 'Completado con evidencia' end end as estatus "
                                    + " FROM tb_Empleados empleado"
                                    + " INNER JOIN tb_EnvioCuestionarios envio"
                                    + " ON envio.idEmpleado = empleado.IdEmpleado"
                                    + " INNER JOIN tb_Evaluaciones evaluacion"
                                    + " ON evaluacion.idEvaluacion = envio.idEvaluacion"
                                    + " AND evaluacion.idEmpresa =" + idEmpresa
                                    + " AND evaluacion.idCentroDeTrabajo =" + idCentroDeTrabajo
                                    + " AND evaluacion.idGrupo = 12"
                                    + " AND evaluacion.clave = 1 "                                    
                                    + " INNER JOIN tb_EvaluacionGuiasReferencia evaluacionGuia"
                                    + " ON evaluacionGuia.idEvaluacion = evaluacion.idEvaluacion"
                                    + " AND evaluacionGuia.idGuia =" + idGuia
                                    + " LEFT JOIN tb_ResultadoGuia resultadoGuia"
                                    + " ON resultadoGuia.idEnvio = envio.idEnvio"
                                    + " LEFT JOIN tb_CatValores valores"
                                    + " ON valores.idGrupo = resultadoGuia.idGrupo"
                                    + " AND  valores.clave = resultadoGuia.clave"
                                    + " INNER JOIN tb_EmpleadoCentroDeTrabajo empleadoCentro"
                                    + " ON empleadoCentro.idEmpleado = empleado.IdEmpleado"
                                    + " AND empleadoCentro.idCentroDeTrabajo =" + idCentroDeTrabajo
                                    + " AND empleadoCentro.clave='1' "
                                    + " WHERE empleado.Estatus = 1"
                                    + " and empleado.IdEmpleado in (select idEmpleado from tb_AccesoUsuariosColaborador ) ORDER BY empleado.NoColaborador ASC");

                    break;
                case 2:
                    query.Append(" SELECT DISTINCT empleado.idEmpleado, empleado.NoColaborador noColaborador, ");
                    query.Append(" dbo.decryptValue(empleado.ApellidoPaterno) apellidoPaterno, ");
                    query.Append(" dbo.decryptValue(empleado.ApellidoMaterno) apellidoMaterno, ");
                    query.Append(" dbo.decryptValue(empleado.Nombres) nombres, envio.idEnvio, ");
                    query.Append(" valorRiesgo.valor resultado, ");
                    query.Append(" CASE	WHEN envio.clave = '0' or envio.clave = '1' THEN 'Pendiente' ");
                    query.Append(" WHEN envio.clave = '2' THEN 'Proceso' ELSE ");
                    query.Append(" CASE WHEN(SELECT count(*) from tb_ArchivosIdentificacion ar where ar.idEnvio = envio.idEnvio and ar.idGuia = "+ idGuia + ") = 0 then 'Completado sin evidencia' ");
                    query.Append(" else 'Completado con evidencia' end end as estatus");
                    query.Append(" FROM tb_Empleados empleado INNER JOIN tb_EnvioCuestionarios envio ");
                    query.Append(" ON ENVIO.idEmpleado = empleado.IdEmpleado ");
                    query.Append(" INNER JOIN tb_Evaluaciones evaluacion ON evaluacion.idEvaluacion = envio.idEvaluacion ");
                    query.Append(" AND evaluacion.idEmpresa ="+ idEmpresa + "  AND evaluacion.idCentroDeTrabajo ="+ idCentroDeTrabajo);
                    query.Append(" AND evaluacion.idGrupo = 12 AND evaluacion.clave = 1 ");
                    query.Append(" INNER JOIN tb_EvaluacionGuiasReferencia evaGui ON evaGui.idEvaluacion = evaluacion.idEvaluacion ");
                    query.Append(" AND evaGui.idGuia ="+ idGuia);
                    query.Append(" INNER JOIN tb_Calificacion calificacion ON calificacion.idEnvio = envio.idEnvio ");
                    query.Append(" INNER JOIN tb_RangosGeneral rangoGeneral ON calificacion.idRangosGenerales = rangoGeneral.idRangoGeneral ");
                    query.Append(" and rangoGeneral.idGrupo = 16 and rangoGeneral.clave = 3 and rangoGeneral.idGuia ="+ idGuia);
                    query.Append(" LEFT JOIN tb_RangoNivel rangoNivel ON rangoNivel.idRangoNivel = rangoGeneral.idRangoNivel ");
                    query.Append(" LEFT JOIN tb_CatValores valorRiesgo ON valorRiesgo.idGrupo = rangoNivel.idGrupo ");
                    query.Append(" AND valorRiesgo.clave = rangoNivel.clave ");
                    query.Append(" WHERE empleado.Estatus = 1 ");
                    query.Append(" UNION ALL ");
                    query.Append(" SELECT DISTINCT empleado.idEmpleado, empleado.NoColaborador noColaborador, ");
                    query.Append(" dbo.decryptValue(empleado.ApellidoPaterno) apellidoPaterno, ");
                    query.Append(" dbo.decryptValue(empleado.ApellidoMaterno) apellidoMaterno, ");
                    query.Append(" dbo.decryptValue(empleado.Nombres) nombres, envio.idEnvio, ");
                    query.Append(" 'Pendiente' AS resultado, ");
                    query.Append(" CASE	WHEN envio.clave = '0' or envio.clave = '1' THEN 'Pendiente' ");
                    query.Append(" WHEN envio.clave = '2' THEN 'Proceso' ELSE ");
                    query.Append(" CASE WHEN(SELECT count(*) from tb_ArchivosIdentificacion ar where ar.idEnvio = envio.idEnvio and ar.idGuia = " + idGuia + ") = 0 then 'Completado sin evidencia' ");
                    query.Append(" else 'Completado con evidencia' end end as estatus");
                    query.Append(" FROM tb_Empleados empleado INNER JOIN tb_EnvioCuestionarios envio ");
                    query.Append(" ON ENVIO.idEmpleado = empleado.IdEmpleado ");
                    query.Append(" INNER JOIN tb_Evaluaciones evaluacion ON evaluacion.idEvaluacion = envio.idEvaluacion ");
                    query.Append(" AND evaluacion.idEmpresa ="+ idEmpresa + " AND evaluacion.idCentroDeTrabajo ="+ idCentroDeTrabajo);
                    query.Append(" AND evaluacion.idGrupo = 12 AND evaluacion.clave = 1 ");
                    query.Append(" INNER JOIN tb_EvaluacionGuiasReferencia evaGui ");
                    query.Append(" on evaGui.idEvaluacion = evaluacion.idEvaluacion ");
                    query.Append(" AND evaGui.idGuia ="+ idGuia);
                    query.Append(" WHERE empleado.Estatus = 1 ");
                    query.Append(" AND NOT EXISTS(SELECT * FROM tb_Calificacion cal WHERE cal.idEnvio = envio.idEnvio) ");
                    query.Append(" and empleado.IdEmpleado in (select idEmpleado from tb_AccesoUsuariosColaborador ) ORDER BY empleado.NoColaborador ASC ");
                    break; 

                case 3:
                    query.Append(" SELECT DISTINCT empleado.idEmpleado, empleado.NoColaborador noColaborador, ");
                    query.Append(" dbo.decryptValue(empleado.ApellidoPaterno) apellidoPaterno, ");
                    query.Append(" dbo.decryptValue(empleado.ApellidoMaterno) apellidoMaterno, ");
                    query.Append(" dbo.decryptValue(empleado.Nombres) nombres, envio.idEnvio, ");
                    query.Append(" valorRiesgo.valor resultado, ");
                    query.Append(" CASE	WHEN envio.clave = '0' or envio.clave = '1' THEN 'Pendiente' ");
                    query.Append(" WHEN envio.clave = '2' THEN 'Proceso' ELSE ");
                    query.Append(" CASE WHEN(SELECT count(*) from tb_ArchivosIdentificacion ar where ar.idEnvio = envio.idEnvio and ar.idGuia = " + idGuia + ") = 0 then 'Completado sin evidencia' ");
                    query.Append(" else 'Completado con evidencia' end end as estatus");
                    query.Append(" FROM tb_Empleados empleado INNER JOIN tb_EnvioCuestionarios envio ");
                    query.Append(" ON ENVIO.idEmpleado = empleado.IdEmpleado ");
                    query.Append(" INNER JOIN tb_Evaluaciones evaluacion ON evaluacion.idEvaluacion = envio.idEvaluacion ");
                    query.Append(" AND evaluacion.idEmpresa =" + idEmpresa + "  AND evaluacion.idCentroDeTrabajo =" + idCentroDeTrabajo);
                    query.Append(" AND evaluacion.idGrupo = 12 AND evaluacion.clave = 1 ");
                    query.Append(" INNER JOIN tb_EvaluacionGuiasReferencia evaGui ON evaGui.idEvaluacion = evaluacion.idEvaluacion ");
                    query.Append(" AND evaGui.idGuia =" + idGuia);
                    query.Append(" INNER JOIN tb_Calificacion calificacion ON calificacion.idEnvio = envio.idEnvio ");
                    query.Append(" INNER JOIN tb_RangosGeneral rangoGeneral ON calificacion.idRangosGenerales = rangoGeneral.idRangoGeneral ");
                    query.Append(" and rangoGeneral.idGrupo = 16 and rangoGeneral.clave = 3 and rangoGeneral.idGuia =" + idGuia);
                    query.Append(" LEFT JOIN tb_RangoNivel rangoNivel ON rangoNivel.idRangoNivel = rangoGeneral.idRangoNivel ");
                    query.Append(" LEFT JOIN tb_CatValores valorRiesgo ON valorRiesgo.idGrupo = rangoNivel.idGrupo ");
                    query.Append(" AND valorRiesgo.clave = rangoNivel.clave ");
                    query.Append(" WHERE empleado.Estatus = 1 ");
                    query.Append(" UNION ALL ");
                    query.Append(" SELECT DISTINCT empleado.idEmpleado, empleado.NoColaborador noColaborador, ");
                    query.Append(" dbo.decryptValue(empleado.ApellidoPaterno) apellidoPaterno, ");
                    query.Append(" dbo.decryptValue(empleado.ApellidoMaterno) apellidoMaterno, ");
                    query.Append(" dbo.decryptValue(empleado.Nombres) nombres, envio.idEnvio, ");
                    query.Append(" 'Pendiente' AS resultado, ");
                    query.Append(" CASE	WHEN envio.clave = '0' or envio.clave = '1' THEN 'Pendiente' ");
                    query.Append(" WHEN envio.clave = '2' THEN 'Proceso' ELSE ");
                    query.Append(" CASE WHEN(SELECT count(*) from tb_ArchivosIdentificacion ar where ar.idEnvio = envio.idEnvio and ar.idGuia = " + idGuia + ") = 0 then 'Completado sin evidencia' ");
                    query.Append(" else 'Completado con evidencia' end end as estatus");
                    query.Append(" FROM tb_Empleados empleado INNER JOIN tb_EnvioCuestionarios envio ");
                    query.Append(" ON ENVIO.idEmpleado = empleado.IdEmpleado ");
                    query.Append(" INNER JOIN tb_Evaluaciones evaluacion ON evaluacion.idEvaluacion = envio.idEvaluacion ");
                    query.Append(" AND evaluacion.idEmpresa =" + idEmpresa + " AND evaluacion.idCentroDeTrabajo =" + idCentroDeTrabajo);
                    query.Append(" AND evaluacion.idGrupo = 12 AND evaluacion.clave = 1 ");
                    query.Append(" INNER JOIN tb_EvaluacionGuiasReferencia evaGui ");
                    query.Append(" on evaGui.idEvaluacion = evaluacion.idEvaluacion ");
                    query.Append(" AND evaGui.idGuia =" + idGuia);
                    query.Append(" WHERE empleado.Estatus = 1 ");
                    query.Append(" AND NOT EXISTS(SELECT * FROM tb_Calificacion cal WHERE cal.idEnvio = envio.idEnvio) ");
                    query.Append(" and empleado.IdEmpleado in (select idEmpleado from tb_AccesoUsuariosColaborador ) ORDER BY empleado.NoColaborador ASC ");
                    break;
                default:
                    query.Append("SELECT empleado.IdEmpleado idEmpleado, "
                                      + " empleado.IdEmpresa idEmpresa,"
                                      + " empleado.NoColaborador noColaborador,"
                                      + " dbo.decryptValue(empleado.ApellidoPaterno) apellidoPaterno,"
                                      + " dbo.decryptValue(empleado.ApellidoMaterno) apellidoMaterno,"
                                      + " dbo.decryptValue(empleado.Nombres) nombres,"
                                      + " CASE WHEN resultadoGuia.idEnvio = envio.idEnvio"
                                      + " then valores.valor ELSE 'Pendiente' END AS resultado ,"
                                      + " CASE	WHEN envio.clave = '0' or envio.clave = '1' THEN 'Pendiente' "
                                      + " WHEN envio.clave = '2' THEN 'Proceso' ELSE "
                                      + " CASE WHEN(SELECT count(*) from tb_ArchivosIdentificacion ar where ar.idEnvio = envio.idEnvio and ar.idGuia = " + idGuia + ") = 0 then 'Completado sin evidencia'"
                                      + " else 'Completado con evidencia' end end as estatus "
                                      + " FROM tb_Empleados empleado"
                                      + " INNER JOIN tb_EnvioCuestionarios envio"
                                      + " ON envio.idEmpleado = empleado.IdEmpleado"
                                      + " INNER JOIN tb_Evaluaciones evaluacion"
                                      + " ON evaluacion.idEvaluacion = envio.idEvaluacion"
                                      + " AND evaluacion.idEmpresa =" + idEmpresa
                                      + " AND evaluacion.idCentroDeTrabajo =" + idCentroDeTrabajo
                                      + " AND evaluacion.idGrupo = 12"
                                      + " AND evaluacion.clave = 1 "
                                      + " INNER JOIN tb_EvaluacionGuiasReferencia evaluacionGuia"
                                      + " ON evaluacionGuia.idEvaluacion = evaluacion.idEvaluacion"
                                      + " AND evaluacionGuia.idGuia =" + idGuia
                                      + " LEFT JOIN tb_ResultadoGuia resultadoGuia"
                                      + " ON resultadoGuia.idEnvio = envio.idEnvio"
                                      + " LEFT JOIN tb_CatValores valores"
                                      + " ON valores.idGrupo = resultadoGuia.idGrupo"
                                      + " AND  valores.clave = resultadoGuia.clave"
                                      + " INNER JOIN tb_EmpleadoCentroDeTrabajo empleadoCentro"
                                      + " ON empleadoCentro.idEmpleado = empleado.IdEmpleado"
                                      + " AND empleadoCentro.idCentroDeTrabajo =" + idCentroDeTrabajo
                                      + " AND empleadoCentro.clave='1' "
                                      + " WHERE empleado.Estatus = 1"
                                      + " and empleado.IdEmpleado in (select idEmpleado from tb_AccesoUsuariosColaborador ) ORDER BY empleado.NoColaborador ASC ");
                    break;
            }

          

            return query.ToString();
        }

        private string obtenerQueryPorIdGuiaSindicato(int idEmpresa, int idCentroDeTrabajo, int idGuia)
        {
            
            string queryComplemento = idCentroDeTrabajo == 0 ? @" OR empleado.Estatus = 1 AND empresa.IdEmpresaPadre = @idEmpresa
            ORDER BY empleado.NoColaborador ASC" 
            : @" AND evaluacion.idCentroDeTrabajo ="+ idCentroDeTrabajo + " AND empleadoCentro.idCentroDeTrabajo = "+idCentroDeTrabajo;

            string queryString = "";

            switch (idGuia)
            {
                case 1:
                    queryString = @"SELECT empleado.IdEmpleado idEmpleado,  empleado.IdEmpresa idEmpresa,
                    empleado.NoColaborador noColaborador, dbo.decryptValue(empleado.ApellidoPaterno) apellidoPaterno,
                    dbo.decryptValue(empleado.ApellidoMaterno) apellidoMaterno, dbo.decryptValue(empleado.Nombres) nombres,
                    envio.idEnvio, 
                    CASE WHEN resultadoGuia.idEnvio = envio.idEnvio then valores.valor ELSE 'Pendiente' END AS resultado, 
                    CASE	WHEN envio.clave = '0' or envio.clave = '1' THEN 'Pendiente' 
                    WHEN envio.clave = '2' THEN 'Proceso' ELSE  
                    CASE WHEN(SELECT count(*) from tb_ArchivosIdentificacion ar where ar.idEnvio = envio.idEnvio and ar.idGuia = 1) = 0 
                    then 'Completado sin evidencia' else 'Completado con evidencia' end end as estatus 
                    FROM tb_Empleados empleado INNER JOIN tb_EnvioCuestionarios envio ON envio.idEmpleado = empleado.IdEmpleado
                    INNER JOIN tb_AccesoUsuariosColaborador acCol ON acCol.IdEmpleado = empleado.IdEmpleado
                    AND acCol.IdEstatus = 1
                    INNER JOIN tb_Empresas empresa ON empresa.IdEmpresa = empleado.IdEmpresa
                    AND empresa.Estatus = 1
                    INNER JOIN tb_Evaluaciones evaluacion ON evaluacion.idEvaluacion = envio.idEvaluacion 
                    AND evaluacion.idEmpresa = empresa.IdEmpresa
                    AND evaluacion.idGrupo = 12 AND evaluacion.clave = 1
                    INNER JOIN tb_EvaluacionGuiasReferencia evaluacionGuia ON evaluacionGuia.idEvaluacion = evaluacion.idEvaluacion 
                    AND evaluacionGuia.idGuia =1 LEFT JOIN tb_ResultadoGuia resultadoGuia ON resultadoGuia.idEnvio = envio.idEnvio 
                    LEFT JOIN tb_CatValores valores ON valores.idGrupo = resultadoGuia.idGrupo AND  valores.clave = resultadoGuia.clave
                    INNER JOIN tb_EmpleadoCentroDeTrabajo empleadoCentro ON empleadoCentro.idEmpleado = empleado.IdEmpleado
                    AND empleadoCentro.clave='1' 
                    WHERE empleado.Estatus = 1
                    AND empresa.IdEmpresa = @idEmpresa " + queryComplemento;

                    break;
                case 2:
                case 3:
                    string queryCentro = idCentroDeTrabajo == 0 ? "" : @" AND evaluacion.idCentroDeTrabajo ="+idCentroDeTrabajo;
                    queryString = @"SELECT DISTINCT empleado.idEmpleado, empleado.NoColaborador noColaborador, 
                    dbo.decryptValue(empleado.ApellidoPaterno) apellidoPaterno,  dbo.decryptValue(empleado.ApellidoMaterno) apellidoMaterno, 
                    dbo.decryptValue(empleado.Nombres) nombres, envio.idEnvio,  valorRiesgo.valor resultado, 
                    CASE	WHEN envio.clave = '0' or envio.clave = '1' THEN 'Pendiente'  WHEN envio.clave = '2' THEN 'Proceso' 
                    ELSE  CASE WHEN(SELECT count(*) from tb_ArchivosIdentificacion ar where ar.idEnvio = envio.idEnvio and ar.idGuia ="+idGuia+@" ) = 0
                    then 'Completado sin evidencia'  else 'Completado con evidencia' end end as estatus 
                    FROM tb_Empleados empleado
                    INNER JOIN tb_Empresas empresa ON empresa.IdEmpresa = empleado.IdEmpresa AND empresa.Estatus = 1
                    INNER JOIN tb_EnvioCuestionarios envio  ON ENVIO.idEmpleado = empleado.IdEmpleado  
                    INNER JOIN tb_Evaluaciones evaluacion ON evaluacion.idEvaluacion = envio.idEvaluacion
                    AND evaluacion.idEmpresa = empresa.IdEmpresa "+ queryCentro +@" AND evaluacion.idGrupo = 12 
                    AND evaluacion.clave = 1  INNER JOIN tb_EvaluacionGuiasReferencia evaGui 
                    ON evaGui.idEvaluacion = evaluacion.idEvaluacion  AND evaGui.idGuia = "+idGuia+@"
                    INNER JOIN tb_Calificacion calificacion ON calificacion.idEnvio = envio.idEnvio  
                    INNER JOIN tb_RangosGeneral rangoGeneral ON calificacion.idRangosGenerales = rangoGeneral.idRangoGeneral  
                    and rangoGeneral.idGrupo = 16 and rangoGeneral.clave = 3 and rangoGeneral.idGuia ="+idGuia+@" 
                    LEFT JOIN tb_RangoNivel rangoNivel ON rangoNivel.idRangoNivel = rangoGeneral.idRangoNivel  
                    LEFT JOIN tb_CatValores valorRiesgo ON valorRiesgo.idGrupo = rangoNivel.idGrupo  
                    AND valorRiesgo.clave = rangoNivel.clave  
                    WHERE empleado.Estatus = 1  
                    AND empresa.idEmpresa = @idEmpresa
                    OR
                    empleado.Estatus = 1  
                    AND empresa.idEmpresaPadre = @idEmpresa
                    UNION ALL  SELECT DISTINCT empleado.idEmpleado, empleado.NoColaborador noColaborador, 
                    dbo.decryptValue(empleado.ApellidoPaterno) apellidoPaterno,  dbo.decryptValue(empleado.ApellidoMaterno) apellidoMaterno,
                    dbo.decryptValue(empleado.Nombres) nombres, envio.idEnvio,  'Pendiente' AS resultado,  
                    CASE	WHEN envio.clave = '0' or envio.clave = '1' THEN 'Pendiente'  WHEN envio.clave = '2' THEN 'Proceso' 
                    ELSE  CASE WHEN(SELECT count(*) from tb_ArchivosIdentificacion ar where ar.idEnvio = envio.idEnvio and ar.idGuia ="+idGuia+@") = 0 
                    then 'Completado sin evidencia'  else 'Completado con evidencia' end end as estatus 
                    FROM tb_Empleados empleado 
                    INNER JOIN tb_Empresas empresa ON empresa.IdEmpresa = empleado.IdEmpresa AND empresa.Estatus = 1
                    INNER JOIN tb_EnvioCuestionarios envio  ON ENVIO.idEmpleado = empleado.IdEmpleado  
                    INNER JOIN tb_Evaluaciones evaluacion ON evaluacion.idEvaluacion = envio.idEvaluacion  
                    AND evaluacion.idEmpresa = empresa.IdEmpresa "+queryCentro+@" AND evaluacion.idGrupo = 12 AND evaluacion.clave = 1  
                    INNER JOIN tb_EvaluacionGuiasReferencia evaGui  on evaGui.idEvaluacion = evaluacion.idEvaluacion
                    AND evaGui.idGuia = "+idGuia+@" 
                    WHERE empleado.Estatus = 1  
                    AND NOT EXISTS(SELECT * FROM tb_Calificacion cal WHERE cal.idEnvio = envio.idEnvio)  
                    and empleado.IdEmpleado in (select idEmpleado from tb_AccesoUsuariosColaborador )
                    and empresa.IdEmpresa = @idEmpresa
                    OR
                    empleado.Estatus = 1  
                    AND NOT EXISTS(SELECT * FROM tb_Calificacion cal WHERE cal.idEnvio = envio.idEnvio)  
                    and empleado.IdEmpleado in (select idEmpleado from tb_AccesoUsuariosColaborador )
                    and empresa.IdEmpresaPadre = @idEmpresa
                    ORDER BY empleado.NoColaborador ASC ";
                    
                    break;
                default:
                    queryString = "";
                    break;
            }
            return queryString;
        }

        private DataTable obtenerResultadoGuiaUnoTrabajador(int idEmpleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand(obtenerEvaluacionGuiaUnoPorEmpleado(idEmpleado), connection);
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

        private DataTable obtenerResultadoGuiasTrabajador(int idEmpleado)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand(obtenerQueryPoridEmpleado(idEmpleado), connection);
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

        private string obtenerEvaluacionGuiaUnoPorEmpleado(int idEmpleado) {
            StringBuilder query = new StringBuilder();

            query.Append("SELECT distinct empleado.idEmpleado, ");
            query.Append("empleado.NoColaborador noColaborador, ");
            query.Append("  dbo.decryptValue(empleado.ApellidoPaterno) apellidoPaterno, ");
            query.Append("dbo.decryptValue(empleado.ApellidoMaterno) apellidoMaterno,");
            query.Append("dbo.decryptValue(empleado.Nombres) nombres,");
            query.Append("empleadoCentro.idCentroDeTrabajo, envio.idEnvio,");
            query.Append("envio.fechaResolucion, evaluacion.idEvaluacion,");
            query.Append("guias.idGuia, guias.descripcion,");
            query.Append("CASE WHEN envio.clave = '0' or envio.clave = '1' THEN 'Pendiente' ");
            query.Append("WHEN envio.clave = '2' THEN 'Proceso' ELSE ");
            query.Append("CASE WHEN(SELECT count(*) from tb_ArchivosIdentificacion ar where ar.idEnvio = envio.idEnvio and ar.idGuia = guias.idGuia) = 0 then 'Completado sin evidencia' ");
            query.Append("else 'Completado con evidencia' end end as estatus,");
            query.Append("CASE WHEN resultadoGuia.idResultadoGuia IS NULL THEN ");
            query.Append("'Pendiente' ELSE valorResultado.valor END as resultado ");
            query.Append("FROM tb_Empleados empleado ");
            query.Append("INNER JOIN tb_EmpleadoCentroDeTrabajo empleadoCentro ");
            query.Append("ON empleadoCentro.idEmpleado = empleado.IdEmpleado AND empleadoCentro.clave='1' ");
            query.Append("INNER JOIN tb_EnvioCuestionarios envio ");
            query.Append("ON envio.idEmpleado = empleado.IdEmpleado ");
            query.Append("INNER JOIN tb_Evaluaciones evaluacion ");
            query.Append("ON evaluacion.idEvaluacion = envio.idEvaluacion ");
            query.Append("AND evaluacion.idGrupo = 12 AND evaluacion.clave = 1 ");
            query.Append("LEFT JOIN tb_ResultadoGuia resultadoGuia ");
            query.Append("ON resultadoGuia.idEnvio = envio.idEnvio ");
            query.Append("LEFT JOIN tb_CatValores valorResultado ");
            query.Append("ON valorResultado.idGrupo = resultadoGuia.idGrupo ");
            query.Append("AND valorResultado.clave = resultadoGuia.clave ");
            query.Append("LEFT JOIN tb_EvaluacionGuiasReferencia evaGuias ");
            query.Append("ON evaGuias.idEvaluacion = evaluacion.idEvaluacion ");
            query.Append("INNER JOIN tb_GuiasReferencia guias ");
            query.Append("ON guias.idGuia = evaGuias.idGuia ");
            query.Append("AND guias.idGuia = 1 ");
            query.Append("where empleado.IdEmpleado ="+ idEmpleado);
            query.Append(" and empleado.Estatus = 1");

            return query.ToString();

        }
        private string obtenerQueryPoridEmpleado(int idEmpleado)
        {
StringBuilder query = new StringBuilder();
            query.Append(" SELECT empleado.idEmpleado, ");
            query.Append(" empleado.NoColaborador noColaborador, ");
            query.Append(" dbo.decryptValue(empleado.ApellidoPaterno) apellidoPaterno, ");
            query.Append(" dbo.decryptValue(empleado.ApellidoMaterno) apellidoMaterno, ");
            query.Append(" dbo.decryptValue(empleado.Nombres) nombres, ");
            query.Append(" empleadoCentro.idCentroDeTrabajo, ");
            query.Append(" envio.idEnvio, ");
            query.Append(" envio.fechaResolucion, ");
            query.Append(" evaluacion.idEvaluacion, ");
            query.Append(" evaluacionGuia.idGuia,	 ");
            query.Append(" guias.descripcion, ");
            query.Append(" CASE WHEN envio.clave = '0' or envio.clave = '1' THEN 'Pendiente' ");
            query.Append(" WHEN envio.clave = '2' THEN 'Proceso' ELSE ");
            query.Append(" CASE WHEN(SELECT count(*) from tb_ArchivosIdentificacion ar where ar.idEnvio = envio.idEnvio and ar.idGuia = guias.idGuia) = 0 then 'Completado sin evidencia' ");
            query.Append(" else 'Completado con evidencia' end end as estatus, ");
            query.Append(" CASE WHEN calificacion.idEnvio = envio.idEnvio  THEN valorRiesgo.valor ELSE 'Pendiente' END as resultado ");
            query.Append(" FROM tb_Empleados empleado ");
            query.Append(" inner join tb_EmpleadoCentroDeTrabajo empleadoCentro ");
            query.Append(" on empleadoCentro.idEmpleado = empleado.IdEmpleado and empleadoCentro.clave='1' ");
            query.Append(" inner join tb_EnvioCuestionarios envio ");
            query.Append(" on envio.idEmpleado = empleado.IdEmpleado ");
            query.Append(" inner join tb_Evaluaciones evaluacion ");
            query.Append(" on evaluacion.idCentroDeTrabajo = empleadoCentro.idCentroDeTrabajo ");
            query.Append(" and evaluacion.idEmpresa = empleado.IdEmpresa ");
            query.Append(" and evaluacion.idEvaluacion = envio.idEvaluacion ");
            query.Append(" AND evaluacion.idGrupo = 12 ");
            query.Append(" AND evaluacion.clave = 1 ");
            query.Append(" left join tb_Calificacion calificacion ");
            query.Append(" on calificacion.idEnvio = envio.idEnvio ");
            query.Append(" INNER join tb_RangosGeneral rangoGeneral ");
            query.Append(" on calificacion.idRangosGenerales = rangoGeneral.idRangoGeneral ");
            query.Append(" and rangoGeneral.idGrupo = 16 and rangoGeneral.clave = 3 ");
            query.Append(" left join tb_RangoNivel rangoNivel ");
            query.Append(" on rangoNivel.idRangoNivel = rangoGeneral.idRangoNivel ");
            query.Append(" left join tb_CatValores valorRiesgo ");
            query.Append(" on valorRiesgo.idGrupo = rangoNivel.idGrupo ");
            query.Append(" and valorRiesgo.clave = rangoNivel.clave ");
            query.Append(" inner join tb_EvaluacionGuiasReferencia evaluacionGuia ");
            query.Append(" on evaluacionGuia.idEvaluacion = evaluacion.idEvaluacion ");
            query.Append(" inner join tb_GuiasReferencia guias ");
            query.Append(" on guias.idGuia = evaluacionGuia.idGuia ");
            query.Append(" and guias.idGuia > 1 ");
            query.Append(" WHERE empleado.Estatus = 1 ");
            query.Append(" and empleado.IdEmpleado ="+idEmpleado);
            
            return query.ToString();
        }

        public int guardarArchivo(byte[] archivo, string extension, string nombreArchivo, int idGuia, int idEnvio)
        {
            int LineasAfectadas = 0;
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand com = new SqlCommand("Spr_GuardarArchivosIdentificacion", connection);
                    com.CommandType = CommandType.StoredProcedure;
                    com.Parameters.AddWithValue("@idEnvio", idEnvio);
                    com.Parameters.AddWithValue("@idGuia", idGuia);
                    com.Parameters.AddWithValue("@nombreArchivo", nombreArchivo);
                    com.Parameters.AddWithValue("@extension", extension);
                    com.Parameters.AddWithValue("@binario", archivo);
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

        /// <summary>
        /// Recupera conjunto de empleados con un seguimiento.
        /// </summary>
        /// <param name="idEvaluacion">Indentificador de la evaluacion.</param>
        /// <param name="idGuia">Identificador de la guia de referencia.</param>
        /// <returns>Conjunto de empleados con un seguimiento.</returns>
        public List<EntDiagnostico> obtenerEmpleadosSeguimiento(int idEvaluacion, int idGuia)
        {
            List<EntDiagnostico> seguimientos = new List<EntDiagnostico>();

            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT empleado.idEmpleado, 
                        empleado.idEmpresa, 
                        empleado.noColaborador, 
                        dbo.decryptValue(empleado.nombres) AS nombre, 
                        dbo.decryptValue(empleado.ApellidoPaterno) apellidoPaterno,
                        dbo.decryptValue(empleado.ApellidoMaterno) apellidoMaterno,
                        CASE WHEN valResATS.clave IS NULL THEN 'Pendiente' ELSE valResATS.valor END AS resultadoATS,
                        CASE WHEN valResATS.clave IS NULL AND valResFRP.clave IS NOT NULL THEN 'Pendiente'
                        WHEN valResFRP.clave IS NULL THEN 'Pendiente' ELSE valResFRP.valor END AS resultadoFRP,
                        CASE WHEN (SELECT COUNT(*) FROM tb_ArchivosIdentificacion ari where ari.idEnvio = envio.idEnvio and ari.idGuia = 1 ) > 0 THEN 'SI' ELSE 'NO' END AS evidenciaATS,
                        CASE WHEN (SELECT COUNT(*) FROM tb_ArchivosIdentificacion ari where ari.idEnvio = envio.idEnvio and ari.idGuia >1) > 0 THEN 'SI' ELSE 'NO' END AS evidenciaFRP,
                        cent.nombre centroTrabajo,
                        cent.idCentroDeTrabajo,
                        dbo.decryptValue(empleado.FechaNacimiento) fechaNacimiento,
                        CASE WHEN civil.IdCatEstadoCivil =0 THEN '' ELSE civil.DescCatEstadoCivil END  estadoCivil,
                        CASE WHEN escolar.IdCatEscolaridad = 0 THEN '' ELSE  escolar.DescCatEscolaridad END  escolaridad,
                        empleado.FechaAltaEmpresa,
                        CASE WHEN empleado.TipoColaborador = 0 THEN 'Externo'
	                        ELSE CASE WHEN empleado.TipoColaborador = 1 THEN 'Interno'
	                        ELSE CASE WHEN empleado.TipoColaborador = 2 THEN 'Candidato'
	                        ELSE '' END END END tipoColaborador,
                        empleado.IdGenero genero,
                        empleado.LugarNacimiento,
                        CASE WHEN nacion.IdCatNacionalidad = 0 THEN '' ELSE nacion.DescCatNacionalidad END nacionalidad,
                        empleado.Estatus estatusEmp,
                        (SELECT TOP 1 empresa.DescEmpresa FROM tb_Empresas empresa WHERE empresa.IdEmpresa = 
                        (CASE WHEN  (SELECT TOP 1 IdEmpresaPadre  from tb_Empresas where IdEmpresa = empleado.IdEmpresa) IS NULL THEN empleado.IdEmpresa ELSE (SELECT TOP 1 IdEmpresaPadre  
                         from tb_Empresas where IdEmpresa = empleado.IdEmpresa) END ))  desEmpresa,
                        (Select subEmpresa.DescEmpresa from tb_Empresas subEmpresa where subEmpresa.IdEmpresa = empleado.IdEmpresa and subEmpresa.IdEmpresaPadre > 0) descSubempresa
                        FROM tb_Empleados empleado
                        INNER JOIN tb_AccesoUsuariosColaborador colaborador ON colaborador.IdEmpleado = Empleado.IdEmpleado
                        LEFT JOIN tb_EmpleadoCentroDeTrabajo empc ON  empc.idEmpleado = empleado.IdEmpleado
                        AND empc.clave = '1'
                        LEFT JOIN tb_CentroDeTrabajo cent ON cent.idCentroDeTrabajo = empc.idCentroDeTrabajo
                        LEFT JOIN tb_CatEstadoCivil civil ON civil.IdCatEstadoCivil = empleado.IdCatEstadoCivil
                        LEFT JOIN tb_CatEscolaridades escolar ON escolar.IdCatEscolaridad = empleado.IdCatEscolaridad
                        LEFT JOIN tb_CatNacionalidades nacion ON nacion.IdCatNacionalidad = empleado.IdCatNacionalidad
                        LEFT JOIN tb_EnvioCuestionarios envio ON empleado.IdEmpleado = envio.idEmpleado AND empleado.Estatus = 1
                        {0}
                        LEFT JOIN tb_ResultadoGuia resGuia ON envio.idEnvio = resGuia.idEnvio
                        LEFT JOIN tb_CatValores valResATS ON resGuia.idGrupo = valResATS.idGrupo AND resGuia.clave = valResATS.clave
                        LEFT JOIN tb_Calificacion calificacion ON envio.idEnvio = calificacion.idEnvio
                        AND calificacion.idRangosGenerales in 
                        (select idRangoGeneral from tb_RangosGeneral where idGrupo = 16 and clave=3)
                        LEFT JOIN tb_RangosGeneral rangoGeneral ON calificacion.idRangosGenerales = rangoGeneral.idRangoGeneral
                        LEFT JOIN tb_CatValores valRanGen ON rangoGeneral.idGrupo = valRanGen.idGrupo AND rangoGeneral.clave = valRanGen.clave
                        LEFT JOIN tb_RangoNivel rangoNivel ON rangoGeneral.idRangoNivel = rangoNivel.idRangoNivel
                        LEFT JOIN tb_CatValores valResFRP ON rangoNivel.idGrupo = valResFRP.idGrupo AND rangoNivel.clave = valResFRP.clave
                        WHERE envio.idEvaluacion = @idEvaluacion
                        {1} ";

                    if (idGuia > 0)
                    {
                        query = string.Format(query, 
                            "LEFT JOIN tb_EvaluacionGuiasReferencia egr ON envio.idEvaluacion = egr.idEvaluacion",
                            "AND egr.idGuia = @idGuia");
                    }
                    else
                    {
                        query = string.Format(query, "", "");
                    }

                    SqlCommand comQuery = new SqlCommand(query, connection);
                    comQuery.Parameters.Add("@idEvaluacion", SqlDbType.Int);
                    comQuery.Parameters["@idEvaluacion"].Value = idEvaluacion;
                    comQuery.Parameters.Add("@idGuia", SqlDbType.Int);
                    comQuery.Parameters["@idGuia"].Value = idGuia;

                    connection.Open();

                    SqlDataReader dr = comQuery.ExecuteReader();

                    if (dr != null && dr.HasRows)
                    {
                        while (dr.Read())
                        {
                            EntDiagnostico seguimiento = new EntDiagnostico();
                            seguimiento.empleado = new EntEmpleado();
                            seguimiento.empleado.Empresa = new EntEmpresas();
                            seguimiento.empleado.Empresa.IdEmpresa = Convert.ToInt32(dr["idEmpresa"]);
                            seguimiento.empleado.Empresa.DescEmpresa = dr["desEmpresa"] != DBNull.Value ? Convert.ToString(dr["desEmpresa"]) : "";
                            seguimiento.empleado.Empresa.DescSubEmpresa = dr["descSubempresa"] != DBNull.Value ? Convert.ToString(dr["descSubempresa"]) : "";
                            seguimiento.empleado.IdEmpleado = Convert.ToInt32(dr["idEmpleado"]);
                            seguimiento.empleado.NoColaborador = Convert.ToString(dr["noColaborador"]);
                            seguimiento.empleado.Nombres = Convert.ToString(dr["nombre"]);
                            seguimiento.empleado.apellidoPaterno = Convert.ToString(dr["apellidoPaterno"]);
                            seguimiento.empleado.apellidoMaterno = Convert.ToString(dr["apellidoMaterno"]);
                            seguimiento.empleado.FechaNacimiento = dr["fechaNacimiento"] != DBNull.Value ? Convert.ToString(dr["fechaNacimiento"]) : "";
                            seguimiento.empleado.FechaAltaEmpresa = dr["FechaAltaEmpresa"] != DBNull.Value ? Convert.ToString(dr["FechaAltaEmpresa"]) : "";
                            seguimiento.empleado.descTipoTrabajador = dr["tipoColaborador"] != DBNull.Value ? Convert.ToString(dr["tipoColaborador"]) : "";
                            seguimiento.empleado.IdGenero = dr["genero"] != DBNull.Value ? Convert.ToInt32(dr["genero"]) : 0;
                            seguimiento.empleado.LugarNacimiento = dr["LugarNacimiento"] != DBNull.Value ? Convert.ToString(dr["LugarNacimiento"]) : "";
                            seguimiento.empleado.EstadoCivil = new EntCatEstadoCivil();
                            seguimiento.empleado.EstadoCivil.DescCatEstadoCivil = dr["estadoCivil"] != DBNull.Value ? Convert.ToString(dr["estadoCivil"]) : "";
                            seguimiento.empleado.Escolaridad = new EntCatEscolaridades();
                            seguimiento.empleado.Escolaridad.DescCatEscolaridad = dr["escolaridad"] != DBNull.Value ? Convert.ToString(dr["escolaridad"]) : "";
                            seguimiento.empleado.Nacionalidades = new EntCatNacionalidades();
                            seguimiento.empleado.Nacionalidades.DescCatNacionalidad = dr["nacionalidad"] != DBNull.Value ? Convert.ToString(dr["nacionalidad"]) : "";
                            seguimiento.empleado.Estatus = dr["estatusEmp"] != DBNull.Value ? Convert.ToInt32(dr["estatusEmp"]) :0;
                            seguimiento.resultadoATS = Convert.ToString(dr["resultadoATS"]);
                            seguimiento.resultadoFRP = Convert.ToString(dr["resultadoFRP"]);
                            seguimiento.evidenciaATS = obtenerValorString(dr, "evidenciaATS");
                            seguimiento.evidenciaFRP = obtenerValorString(dr, "evidenciaFRP");
                            EntCentroDeTrabajo centroTrabajo = new EntCentroDeTrabajo();
                            centroTrabajo.nombre = dr["centroTrabajo"] != DBNull.Value ? Convert.ToString(dr["centroTrabajo"] ): "";
                            centroTrabajo.idCentroDeTrabajo = dr["idCentroDeTrabajo"] != DBNull.Value ? Convert.ToInt32(dr["idCentroDeTrabajo"]) : 0;
                            seguimiento.empleado.EntCentroDeTrabajoList = new List<EntCentroDeTrabajo>();
                            seguimiento.empleado.EntCentroDeTrabajoList.Add(centroTrabajo);
                            seguimiento.empleado.nivelesAsignados = new DatPersonalEmpresa().
                                obtenerNivelesAsignados(seguimiento.empleado.IdEmpleado, centroTrabajo.idCentroDeTrabajo);
                            seguimiento.empleado.descNivelSegmento = obtenerDescripcionesNiveles(seguimiento.empleado.nivelesAsignados, "Segmento");
                            seguimiento.empleado.descNivelPuesto = obtenerDescripcionesNiveles(seguimiento.empleado.nivelesAsignados, "Puesto");
                            seguimiento.empleado.descNivelArea = obtenerDescripcionesNiveles(seguimiento.empleado.nivelesAsignados, "Área");
                            seguimiento.empleado.CatNom035List = new DatPersonalEmpresa().ObtenerCatalogoNom035PorIdEmpleado(seguimiento.empleado.IdEmpleado);
                            seguimiento.empleado.descTipoPuestoNom = obtenerDescripcionCatNom035(seguimiento.empleado.CatNom035List,23);
                            seguimiento.empleado.descTipoContratacionNom = obtenerDescripcionCatNom035(seguimiento.empleado.CatNom035List, 2);
                            seguimiento.empleado.descTipoPersonalNom = obtenerDescripcionCatNom035(seguimiento.empleado.CatNom035List,3);
                            seguimiento.empleado.tipoJornadaTrabajoNom = obtenerDescripcionCatNom035(seguimiento.empleado.CatNom035List, 4);
                            seguimiento.empleado.rotacionTurnoNom = obtenerDescripcionCatNom035(seguimiento.empleado.CatNom035List, 5);
                            seguimiento.empleado.tiempoPuestoActualNom = obtenerDescripcionCatNom035(seguimiento.empleado.CatNom035List, 6);
                            seguimiento.empleado.experienciaLboralNom = obtenerDescripcionCatNom035(seguimiento.empleado.CatNom035List, 7);


                            
                            seguimientos.Add(seguimiento);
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

            return seguimientos;
        }

        private string obtenerDescripcionesNiveles(List<EntNivel> niveles, string clave) {
            StringBuilder builder = new StringBuilder();
            foreach (EntNivel nivel in niveles) {
                if (clave.Equals(nivel.descripcion)) {
                    foreach (EntNivel subNivel in nivel.subNiveles) {
                        builder.Append(subNivel.descripcion);
                        builder.Append("  ");
                    }
                }
            }
            return builder.ToString();
        }


        private string obtenerDescripcionCatNom035(List<EntCatNom035> catalogos, int idGrupo) {

            string descripcion = "";
            foreach (EntCatNom035 cat in catalogos) {
                if (idGrupo == cat.idGrupo) {
                    descripcion = cat.valor;
                }               
            }
            return descripcion;
        }

        /// <summary>
        /// Buscar un valor a traves de una clave y lo convierte en un tipo string.
        /// </summary>
        /// <param name="dr">DataRow datos del query por fila.</param>
        /// <param name="valor">Nombre del la llave a buscar</param>
        /// <returns>Valor string.</returns>
        private string obtenerValorString(SqlDataReader dr, string valor)
        {
            return dr[valor] != DBNull.Value ? Convert.ToString(dr[valor]) : "";
        }


        public List<EntRespuestasGuias> obtenerRespuestasTrabajadorPorGuia(int idGuia, int idEnvio)
        {
            List<EntRespuestasGuias> listaRespuestas = new List<EntRespuestasGuias>();
            try
            {
                DataTable table = obtenerDtRespuestasPorCuestionarioEmpleado(idGuia, idEnvio);
                EntRespuestasGuias entRespuestasGuias = null;
               
                foreach (DataRow dr in table.Rows)
                {
                    entRespuestasGuias = new EntRespuestasGuias();
                    entRespuestasGuias.IdGuia = Convert.ToInt32(dr["idGuia"]);
                    entRespuestasGuias.IdPregunta = Convert.ToInt32(dr["idPregunta"]);
                    entRespuestasGuias.NoPregunta = Convert.ToInt32(dr["noPregunta"]);
                    entRespuestasGuias.Pregunta = Convert.ToString(dr["pregunta"]);
                    entRespuestasGuias.Respuesta = Convert.ToString(dr["respuesta"]);
                    entRespuestasGuias.Seccion = Convert.ToInt32(dr["claveSeccion"]);
                    listaRespuestas.Add(entRespuestasGuias);
                }
                
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return listaRespuestas;
        }
        private DataTable obtenerDtRespuestasPorCuestionarioEmpleado(int idGuia, int idEnvio)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder query = new StringBuilder();
                    query.Append("SELECT distinct pregunta.idPregunta, pregunta.idGuia, "
                                     + " pregunta.noPregunta, pregunta.pregunta,"
                                     + " pregunta.claveSeccion,"
                                      + " CASE WHEN valores.valor IS NULL"
                                      + " THEN '' ELSE  valores.valor END As respuesta"
                                      + " FROM tb_Pregunta pregunta"
                                      + " LEFT JOIN tb_Respuestas respuesta"
                                      + " ON respuesta.idPregunta = pregunta.idPregunta"
                                      + " AND respuesta.idEnvio ="+ idEnvio
                                      + " LEFT JOIN tb_OpcionesPorPregunta opcionPregunta"
                                      + " ON opcionPregunta.idOpcion = respuesta.idOpcion"
                                      + " LEFT JOIN tb_CatValores valores"
                                      + " ON valores.idGrupo = opcionPregunta.idGrupo"
                                      + " AND valores.clave = opcionPregunta.clave"
                                      + " Where pregunta.idGuia =" + idGuia
                                      + " ORDER BY pregunta.claveSeccion, pregunta.noPregunta asc");
                    SqlCommand com = new SqlCommand(query.ToString(), connection);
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



        public List<EntCatNom035> obtenerPlantillaGuia(int idGrupo, string clave)
        {
            List<EntCatNom035> listaEntCatNom035 = new List<EntCatNom035>();
            try
            {
                DataTable table = obtenerDtPlantillaGuia(idGrupo, clave);
                EntCatNom035 entCatNom035 = null;

                foreach (DataRow dr in table.Rows)
                {
                    entCatNom035 = new EntCatNom035();
                    entCatNom035.idGrupo = Convert.ToInt32(dr["idGrupo"]);
                    entCatNom035.clave = Convert.ToString(dr["clave"]);
                    entCatNom035.valor = Convert.ToString(dr["valor"]);
                    listaEntCatNom035.Add(entCatNom035);
                }

            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
            return listaEntCatNom035;
        }

        private DataTable obtenerDtPlantillaGuia(int idGrupo, string clave)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder query = new StringBuilder();
                    query.Append("SELECT valores.idGrupo, valores.clave, valores.valor FROM tb_CatValores valores"
                                    + " INNER JOIN tb_CatGrupos grupos"
                                    + " ON grupos.idGrupo = valores.idGrupo"
                                    + " AND grupos.idGrupo =" + idGrupo
                                    + " WHERE valores.clave ='" + clave + "'");

                    SqlCommand com = new SqlCommand(query.ToString(), connection);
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




        public List<EntCatNom035> obtenerParametrosPlantillaCuestionario(string claveGuia)
        {
            List<EntCatNom035> parametrosPlantilla = new List<EntCatNom035>();
            try
            {
                EntCatNom035 parametros;
                DataTable table = obtenerDtParametrosPlantilla(claveGuia);


                foreach (DataRow dr in table.Rows)
                {
                    parametros = new EntCatNom035();
                    parametros.idGrupo = Convert.ToInt32(dr["idGrupo"]);
                    parametros.clave =Convert.ToString(dr["clave"]);
                    parametros.valor = Convert.ToString(dr["valor"]);
                    parametrosPlantilla.Add(parametros);
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return parametrosPlantilla;
        }


        public EntEmpleado obtenerEmpleadoPorIdEnvio(int idEnvio, int idEvaluacion)
        {
            EntEmpleado entEmpleado = null;
            try
            {
                DataTable table = obtenerDtEmpleadoPorIdEnvio(idEnvio, idEvaluacion);
               

                foreach (DataRow dr in table.Rows)
                {
                    entEmpleado = new EntEmpleado();
                    entEmpleado.noColaborador = Convert.ToString(dr["noColaborador"]);
                    entEmpleado.IdEmpleado = Convert.ToInt32(dr["idEmpleado"]);
                    entEmpleado.ApellidoPaterno = Convert.ToString(dr["apellidoPaterno"]);
                    entEmpleado.ApellidoMaterno = Convert.ToString(dr["apellidoMaterno"]);
                    entEmpleado.Nombres = Convert.ToString(dr["nombres"]);
                    entEmpleado.envio = new EntEnvioEvaluacion();
                    if (dr["fechaResolucion"] != null && !string.IsNullOrEmpty(dr["fechaResolucion"].ToString()))
                    {
                        entEmpleado.envio.fechaHoraResolucion = Convert.ToDateTime(dr["fechaResolucion"]);
                    } else
                    {
                        entEmpleado.envio.fechaHoraResolucion = DateTime.Now;
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return entEmpleado;
        }

        public EntEmpleado obtenerEmpleadoIdEnvio(int idEnvio)
        {
            EntEmpleado entEmpleado = null;
            try
            {
                DataTable table = obtenerDtEmpleadoPorEnvio(idEnvio);


                foreach (DataRow dr in table.Rows)
                {
                    entEmpleado = new EntEmpleado();
                    entEmpleado.noColaborador = Convert.ToString(dr["noColaborador"]);
                    entEmpleado.IdEmpleado = Convert.ToInt32(dr["idEmpleado"]);
                    entEmpleado.IdEmpresa = DBNull.Value.Equals(dr["idEmpresa"]) ? 0 :  Convert.ToInt32(dr["idEmpresa"]);
                    entEmpleado.ApellidoPaterno = Convert.ToString(dr["apellidoPaterno"]);
                    entEmpleado.ApellidoMaterno = Convert.ToString(dr["apellidoMaterno"]);
                    entEmpleado.Nombres = Convert.ToString(dr["nombres"]);
                    entEmpleado.envio = new EntEnvioEvaluacion();
                    entEmpleado.idCentroDeTrabajo = DBNull.Value.Equals(dr["idCentroDeTrabajo"]) ? 0  : Convert.ToInt32(dr["idCentroDeTrabajo"]);
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }

            return entEmpleado;
        }

        private DataTable obtenerDtEmpleadoPorEnvio(int idEnvio)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"SELECT distinct  empleado.IdEmpresa idEmpresa,empleado.IdEmpleado idEmpleado, dbo.decryptValue(empleado.Nombres) nombres,
                    dbo.decryptValue(empleado.ApellidoPaterno) apellidoPaterno,
                    dbo.decryptValue(empleado.ApellidoMaterno) apellidoMaterno,
                    empleado.NoColaborador noColaborador,
                    empCent.idCentroDeTrabajo
                    FROM tb_Empleados empleado
                    INNER JOIN tb_EnvioCuestionarios envio
                    ON envio.idEmpleado = empleado.IdEmpleado
                    AND envio.idEnvio = @idEnvio
                    INNER JOIN tb_EmpleadoCentroDeTrabajo empCent
                    ON empCent.idEmpleado = empleado.IdEmpleado
                    AND empCent.clave = '1'
                    ";
                    SqlCommand com = new SqlCommand(query.ToString(), connection);
                    com.Parameters.Add("@idEnvio", SqlDbType.Int);
                    com.Parameters["@idEnvio"].Value = idEnvio;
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


        private DataTable obtenerDtEmpleadoPorIdEnvio(int idEnvio, int idEvaluacion)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder query = new StringBuilder();
                    query.Append("SELECT empleado.IdEmpleado idEmpleado, dbo.decryptValue(empleado.Nombres) nombres,"
                         + " dbo.decryptValue(empleado.ApellidoPaterno) apellidoPaterno,"
                        + " dbo.decryptValue(empleado.ApellidoMaterno) apellidoMaterno,"
                        + " empleado.NoColaborador noColaborador,"
                        + " envio.fechaResolucion"
                        + " FROM tb_Empleados empleado"
                        + " INNER JOIN tb_EnvioCuestionarios envio"
                        + " ON envio.idEmpleado = empleado.IdEmpleado"
                        + " AND envio.idEnvio =" + idEnvio
                        + " INNER JOIN tb_Evaluaciones evaluacion"
                        + " ON evaluacion.idEvaluacion = envio.idEvaluacion"
                        + " AND evaluacion.idEvaluacion =" + idEvaluacion
                        + " WHERE empleado.Estatus = 1");
                    SqlCommand com = new SqlCommand(query.ToString(), connection);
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


        public int obtenerSeccionesPorGuia(int idGuia)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();                  
                    Query.Append("SELECT COUNT(*) FROM tb_Secciones seccion WHERE seccion.idGuia ="+ idGuia);                  
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    int secciones = 0;
                    connection.Open();
                    secciones = Convert.ToInt32(com.ExecuteScalar());
                    return secciones;

                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
                throw new ApplicationException(ex.Message);
            }
        }


        private DataTable obtenerDtParametrosPlantilla(string claveGuia)
        {
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder query = new StringBuilder();
                    query.Append(" SELECT valores.idGrupo, valores.clave,valores.valor FROM tb_CatValores valores"
                                  +" INNER JOIN tb_CatGrupos grupos"
                                  + " ON valores.idGrupo = grupos.idGrupo"
                                  + " AND grupos.nombre ='"+claveGuia+"'");
                    SqlCommand com = new SqlCommand(query.ToString(), connection);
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

        public byte[] obtenerImagenEmpresa(int idEmpresa)
        {
            byte[] logoEmpresa = null;
            try
            {
                var connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["ADH"].ConnectionString;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    StringBuilder Query = new StringBuilder();
                    Query.Append("SELECT PathLogo FROM tb_Empresas empresa WHERE empresa.IdEmpresa ="+ idEmpresa);
                    SqlCommand com = new SqlCommand(Query.ToString(), connection);
                    SqlDataAdapter da = new SqlDataAdapter(com);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    foreach (DataRow dr in dt.Rows)
                    {
                        logoEmpresa =  DBNull.Value.Equals(dr["PathLogo"]) ? new byte[0] : (byte[])dr["PathLogo"];
                    }
                }
            }
            catch (Exception ex)
            {
                log.Error(this, ex);
            }
            return logoEmpresa;
        }



    }
}
