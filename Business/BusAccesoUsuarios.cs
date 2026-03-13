using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using com.inssoftmx.Data;
using com.inssoftmx.Entity;
using System.Configuration;
using com.inssoftmx.Utils;

namespace com.inssoftmx.Business
{
    public class BusAccesoUsuarios : BusAbstracta
    {

        protected BusEnvioCorreo busEnvioCorreo = new BusEnvioCorreo();
        public EntAccesoUsuarios ObtenerUsuarioColaborador(int IdEmpleado)
        {
            EntAccesoUsuarios ObjUsuarios = new DatAccesoUsuarios().GetUsuarioColaborador(IdEmpleado);
            return ObjUsuarios;
        }


        public int InsertaUsuarioColaborador(EntAccesoUsuarios entAccesoUsuarios, string TipoUsuario)
        {
            int regreso = new DatAccesoUsuarios().InsertaUsuarioColaborador(entAccesoUsuarios);
            string BanderaEnvioCorreo = ConfigurationManager.AppSettings["valueEnvioCorreoUsuario"].ToString();
            if (regreso == 1)
            {
                if (BanderaEnvioCorreo == "1")
                {
                    busEnvioCorreo.EnviaCorreo(entAccesoUsuarios, TipoUsuario);
                }
            }
            return regreso;
        }

        public int ActualizaUsuarioColaborador(EntAccesoUsuarios entAccesoUsuarios, bool RestableceContrasenia, string TipoUsuario)
        {
            string BanderaEnvioCorreo = ConfigurationManager.AppSettings["valueEnvioCorreoUsuario"].ToString();
            int regreso = new DatAccesoUsuarios().ActualizaUsuarioColaborador(entAccesoUsuarios, RestableceContrasenia);
            if (regreso == 1)
            {
                if (BanderaEnvioCorreo == "1")
                {
                    if (RestableceContrasenia)
                    {
                        busEnvioCorreo.EnviaCorreo(entAccesoUsuarios, TipoUsuario);
                    }
                }
            }
            return regreso;
        }

        public int EliminaUsuarioColaborador(int IdEmpleado)
        {
            int regreso = new DatAccesoUsuarios().EliminaUsuarioColaborador(IdEmpleado);
            return regreso;
        }


        //STAFF

        public EntAccesoUsuarios ObtenerUsuarioStaff(int IdEmpleado)
        {
            DatAccesoUsuarios datAccesoUsuarios = new DatAccesoUsuarios();
            EntAccesoUsuarios ObjStaff = datAccesoUsuarios.GetUsuarioStaff(IdEmpleado);
            ObjStaff.centrosDetrabajoAsignados = datAccesoUsuarios.obtenerCentrosDeTrabajoAsignados(IdEmpleado);
            return ObjStaff;
        }

        public int InsertaUsuarioStaff(EntAccesoUsuarios entAccesoUsuarios, string TipoUsuario)
        {
            string BanderaEnvioCorreo = ConfigurationManager.AppSettings["valueEnvioCorreoUsuario"].ToString();
            int regreso = new DatAccesoUsuarios().InsertaUsuarioStaff(entAccesoUsuarios);
            if (regreso == 1)
            {
                
                if (BanderaEnvioCorreo == "1")
                {
                    busEnvioCorreo.EnviaCorreo(entAccesoUsuarios, TipoUsuario);
                }
            }
            return regreso;
        }

        public int ActualizaUsuarioStaff(EntAccesoUsuarios entAccesoUsuarios, bool RestableceContrasenia, string TipoUsuario)
        {
            string BanderaEnvioCorreo = ConfigurationManager.AppSettings["valueEnvioCorreoUsuario"].ToString();
            int regreso = new DatAccesoUsuarios().ActualizaUsuarioStaff(entAccesoUsuarios, RestableceContrasenia);
            if (regreso == 1)
            {
                if (BanderaEnvioCorreo == "1")
                {
                    if (RestableceContrasenia)
                    {
                        busEnvioCorreo.EnviaCorreo(entAccesoUsuarios, TipoUsuario);
                    }
                }
            }
            return regreso;
        }

        public int EliminaUsuarioStaff(int idEmpleado, int IdEmpresa)
        {
            DataTable dt = new BusAccesoUsuarios().ObtenerEstatusInactivo(IdEmpresa);
            int regreso = new DatAccesoUsuarios().EliminaUsuarioStaff(idEmpleado);
            return regreso;
        }



        //GENERALES

        public List<EntCatEstatus> ObtenerListaEstatusPorEmpresa(int IdEmpresa)
        {
            List<EntCatEstatus> LstEstatus = new DatAccesoUsuarios().GetListEstatusEmpresa(IdEmpresa);
            return LstEstatus;
        }

        public List<EntEmpleado> ObtenerUsuariosEmpleados(int TipoEmpleado, string NoColaborador, string Nombre, int IdEmpresa ,string Accion, int idCentroDeTrabajo)
        {
            return new DatAccesoUsuarios().ObtenerUsuariosEmpleados(TipoEmpleado,NoColaborador,Nombre, IdEmpresa,Accion, idCentroDeTrabajo);
        }

        public List<EntEmpleado> ObtenerUsuariosEmpleadosSinUsuario(int TipoEmpleado, string NoColaborador, string Nombre , int IdEmpresa, int idCentroDeTrabajo)
        {
           return new DatAccesoUsuarios().ObtenerUsuariosEmpleadosSinUsuario(TipoEmpleado, NoColaborador, Nombre,IdEmpresa, idCentroDeTrabajo);
        }


        public void ActualizarFechaUltimoAcceso(string tipoAcceso, int IdEmpleado)
        {
            int LineasAfectadas = new DatAccesoUsuarios().ActualizarFechaUltimoAcceso(tipoAcceso, IdEmpleado);
            if (LineasAfectadas == 0)
            {
                throw new ApplicationException("Ocurrió un error al actualizar la fecha de acceso");
            }
        }

        public DataTable ObtenerEstatusInactivo( int IdEmpresa)
        {
            dt = new DatAccesoUsuarios().ObtenerEstatusInactivo(IdEmpresa);
            return dt;
        }

        //Privilegios Staff
        public List<EntCatUnidadNegocio> lstPrivilegios(int idEmpresa)
        {
            return new DatAccesoUsuarios().lstPrivilegiosStaff(idEmpresa);
        }

        public List<EntCatEstatus> obtenerListaEstatusUsuarioColStaff (int idEmpleado)
        {
            List<EntCatEstatus> listaEstatusUsuarioColStaff = new DatAccesoUsuarios().obtenerListaEstatusUsuarioColStaff(idEmpleado);
            return listaEstatusUsuarioColStaff;
        }
        public int actualizarEstatusTbEmpleado(int idEmpleado, int estatus)
        {
            return new DatAccesoUsuarios().actualizarTbEmpleadoEstatus(idEmpleado, estatus);
        }

        public int insertaCentrosDeTrabajoPatron(int idEmpleado, int idCentroDeTrabajo) {
            return new DatAccesoUsuarios().asignarCentroDeTrabajo(idEmpleado, idCentroDeTrabajo);

        }

        public List<EntCentroDeTrabajo> obtenerCentrosPorEmpresa(int idEmpresa) {
            return new DatAccesoUsuarios().obtenerCentrosDeTrabajoPorEmpresa(idEmpresa);
        }

        public int obtenerCentroDeTrabajoOrigen(int idEmpleado) {
            return new DatAccesoUsuarios().obtenerCentroDeTrabajoOrigen(idEmpleado);

        }

        public List<EntCentroDeTrabajo> obtenerCentrosDeTrabajoAsignados(int idEmpleado) {
            return new DatAccesoUsuarios().obtenerCentrosDeTrabajoAsignados(idEmpleado);
        }

        public int eliminaCentrosDeTrabajoAsignados(int idCentroDeTrabajo, int idEmpleado) {
            return new DatAccesoUsuarios().eliminaCentrosDeTrabajoAsignados(idCentroDeTrabajo,idEmpleado);
        }

        /// <summary>
        /// Recupera apartir del idEmpresa las empresas inferiores.
        /// </summary>
        /// <param name="idEmpresa"></param>
        /// <returns></returns>
        public List<EntEmpresas> obtenerEmpresas(int idEmpresa)
        {
            return new DatAccesoUsuarios().obtenerEmpresas(idEmpresa);
        }
    }
}
