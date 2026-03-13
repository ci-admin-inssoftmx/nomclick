using com.inssoftmx.Data;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Business
{
    public class BusCentroDeTrabajo
    {
        /// <summary>
        /// Variables de instancia que hace referencia al objeto de Data.
        /// los objectos Data se encarga de hacer las peticiones a BBDD.
        /// </summary>
        /// 
        private DatEmpresas datEmpresas = new DatEmpresas();
        private DatCentroDeTrabajo datCentroDeTrabajo = new DatCentroDeTrabajo();
        /// <summary>
        /// metodo para obtener subempresas activas
        /// </summary>
        /// <param name="idEmpresa"></param>
        /// <returns>List<EntEmpresas></returns>
        public List<EntEmpresas> obtenerListaSubEmpresasActivas(int idEmpresa)
        {
            return datEmpresas.GetListSubEmpresasActivas(idEmpresa);
        }
        /// <summary>
        /// metodo para obtener empresas activas
        /// </summary>
        /// <param name="idEmpresa"></param>
        /// <returns>List<EntEmpresas></returns>
        public List<EntEmpresas> obtenerEmpresasPadre(int idEmpresa)
        {
            return datEmpresas.GetEmpresasPadre(idEmpresa);
        }

        /// <summary>
        /// metodo para obtener lista de centros de trabajo activos
        /// </summary>
        /// <param name="idEmpresa"></param>
        /// <returns></returns>
        public List<EntCentroDeTrabajo> obtenerListaCentrosDeTrabajoActivos(int idEmpresa)
        {
            return datCentroDeTrabajo.obtenerListaCentrosDeTrabajoActivos(idEmpresa);
        }

        /// <summary>
        /// metodo para obtener lista de centros de trabajo activos e inactivos
        /// </summary>
        /// <param name="idEmpresa"></param>
        /// <returns></returns>
        public List<EntCentroDeTrabajo> obtenerListaCentrosDeTrabajoActivosYnoActivos(int idEmpresa)
        {
            return datCentroDeTrabajo.obtenerListaCentrosDeTrabajoActivosYnoActivos(idEmpresa);
        }
        /// <summary>
        /// metodo para validar si el nombre del centro de trabajo existe
        /// </summary>
        /// <param name="idEmpresa"></param>
        /// <param name="nombreCentro"></param>
        /// <returns></returns>
        public int existeNombreCentroDeTrabajo(int idEmpresa, string nombreCentro)
        {
            return datCentroDeTrabajo.existeNombreCentroDeTrabajo(idEmpresa, nombreCentro);
        }

        /// <summary>
        /// metodo para enviar los datos de la entidad de centro de trabajo a la capa de datos
        /// </summary>
        /// <param name="entCentroDeTrabajo"></param>
        /// <returns></returns>
        public int insertaCentroDeTrabajo(EntCentroDeTrabajo entCentroDeTrabajo)
        {
            int IdCodigoPostal = new BusCodigosPostales().ObtenerIdCodigoPostal(entCentroDeTrabajo.infoCP.CodigoPostal, entCentroDeTrabajo.infoCP.IdColonia);
            entCentroDeTrabajo.infoCP.IdCP = IdCodigoPostal;
            return datCentroDeTrabajo.insertaCentroDeTrabajo(entCentroDeTrabajo);
        }

        /// <summary>
        /// Recupera los centros de trabajo con base al identificador de la empresa/sub-empresa.
        /// </summary>
        /// <param name="idEmpresa">Identificador de la empresa/sub-empresa.</param>
        /// <returns>Coleccion de centros de trabajo.</returns>
        public List<EntCentroDeTrabajo> obtenerCentrosDeTrabajo(int idEmpresa)
        {
            return datCentroDeTrabajo.obtenerCentrosDeTrabajo(idEmpresa);
        }

        /// <summary>
        /// Recupera los centros de trabajo con base al identificador de la empresa/sub-empresa que cuente con trabajadores activos.
        /// </summary>
        /// <param name="idEmpresa">Identificador de la empresa/sub-empresa.</param>
        /// <returns>Coleccion de centros de trabajo.</returns>
        public List<EntCentroDeTrabajo> obtenerCentrosDeTrabajoCarpetaDigital(int idEmpresa)
        {
            return datCentroDeTrabajo.obtenerCentrosDeTrabajoCarpetaDigital(idEmpresa);
        }


        

        /// <summary>
        /// metodo para dar de baja logica un centro de trabajo
        /// </summary>
        /// <param name="idCentroDeTrabajo"></param>
        /// <returns></returns>
        public int bajaLogicaCentroDeTrabajo(int idCentroDeTrabajo)
        {
            return datCentroDeTrabajo.bajaLogicaCentroDeTrabajo(idCentroDeTrabajo);
        }

        /// <summary>
        /// metodo para obtener informacion de un centro de trabajo por id de centro de trabajo
        /// </summary>
        /// <param name="idCentroDeTrabajo"></param>
        /// <returns></returns>
        public EntCentroDeTrabajo obtenerInformacionCentroDeTrabajoPorId(int idCentroDeTrabajo)
        {
            return datCentroDeTrabajo.obtenerInformacionCentroDeTrabajoPorId(idCentroDeTrabajo);
        }

        public int modificarCentroDeTrabajo(EntCentroDeTrabajo entCentroDeTrabajo, int idCentroDeTrabajo)
        {
            int IdCodigoPostal = new BusCodigosPostales().ObtenerIdCodigoPostal(entCentroDeTrabajo.infoCP.CodigoPostal, entCentroDeTrabajo.infoCP.IdColonia);
            entCentroDeTrabajo.infoCP.IdCP = IdCodigoPostal;
            return datCentroDeTrabajo.modificarCentroDeTrabajo(entCentroDeTrabajo, idCentroDeTrabajo);
        }

        public EntCentroDeTrabajo obtenerEmpresayCentro(int idEmpleado)
        {
            return datCentroDeTrabajo.obtenerEmpresayCentro(idEmpleado);
        }

        /// <summary>
        /// Permite recuperar el identificador del nivel del CT.
        /// </summary>
        /// <param name="idCentroDeTrabajo">Identificador del CT</param>
        /// <returns>El identificador del nivel del CT.</returns>
        public int obtenerIdNivelCT(int idCentroDeTrabajo)
        {
            return datCentroDeTrabajo.obtenerIdNivelCT(idCentroDeTrabajo);
        }

        /// <summary>
        /// Permite modificar la desc del CT con base al identificador del nivel del CT.
        /// </summary>
        /// <param name="descripcion">Descripcion/Nombre del CT.</param>
        /// <param name="idNivelCT">Identificador del nivel del CT.</param>
        /// <returns>True si la operacion fue correcta, en caso contrario False.</returns>
        public bool modificarNivelCT(string descripcion, int idNivelCT)
        {
            return datCentroDeTrabajo.modificarNivelCT(descripcion, idNivelCT);
        }

        /// <summary>
        /// Permite obtener los niveles inferiores con base al idPadre de los sub-niveles.
        /// </summary>
        /// <param name="idPadre">Identificador del padre de los sub-niveles.</param>
        /// <returns>Conjunto de objectos con la estructura de los niveles.</returns>
        public List<EntNivel> obtenerSubNiveles(int idPadre)
        {
            return datCentroDeTrabajo.obtenerSubNiveles(idPadre);
        }

        /// <summary>
        /// Valida si el nivel existe.
        /// </summary>
        /// <param name="idNivel">Identificador del nivel.</param>
        /// <returns>True si existe el registro, en caso contrario False.</returns>
        public bool nivelExistente(EntNivel nivel)
        {
            return datCentroDeTrabajo.nivelExistente(nivel);
        }

        /// <summary>
        /// Guarda el nivel con base al identificador unico del nivel del padre.
        /// </summary>
        /// <param name="nivel">Datos del nivel.</param>
        /// <returns>El identificador del nivel guardado, en caso contrario 0.</returns>
        public int guardarNivel(EntNivel nivel)
        {
            return datCentroDeTrabajo.guardarNivel(nivel);
        }

        /// <summary>
        /// Elimina el nivel con base al identificador unico del nivel.
        /// </summary>
        /// <param name="idNivel">Identificador del nivel.</param>
        /// <returns>True si la operacion fue correcta, en caso contrario False.</returns>
        public bool eliminarNivel(int idNivel)
        {
            return datCentroDeTrabajo.eliminarNivel(idNivel);
        }
    }
}
