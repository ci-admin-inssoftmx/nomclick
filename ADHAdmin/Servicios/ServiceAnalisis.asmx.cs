using com.inssoftmx.Business;
using com.inssoftmx.Entity;
using System.Collections.Generic;
using System.Web.Services;
using System;

namespace ADHAdmin.Servicios
{
    /// <summary>
    /// Servicios disponibles para el modulo de Analisis
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    [System.Web.Script.Services.ScriptService]
    public class ServiceAnalisis : WebService
    {
        /// <summary>
        /// Variable de instancia, que hace referencia al objecto de ServiceNom035.
        /// </summary>
        private ServiceNom035 serviceNom035 = new ServiceNom035();

        /// <summary>
        /// Variable de instancia, que hace referencia al objecto de BusNom035.
        /// El objetos Business se encarga de referenciar al objeto Data.
        /// </summary>
        private BusNom035 busNom035 = new BusNom035();

        /// <summary>
        /// Variable de instancia, que hace referencia al objecto de BusAnalisis.
        /// El objetos Business se encarga de referenciar al objeto Data.
        /// </summary>
        private BusAnalisis busAnalisis = new BusAnalisis();

        /// <summary>
        /// Medoto que permite recuperar las opciones para los valores a mostrar en la seccion de diagnostico.
        /// </summary>
        /// <param name="idEmpresa">Indentificador de la empresa.</param>
        /// <param name="idCentroDeTrabajo">Identificador del centro de trabajo.</param>
        /// <returns>Conjunto de opciones</returns>
        [WebMethod(EnableSession = true)]
        public List<EntCatNom035> obtenerOpcionesValores(int idEmpresa, int idCentroDeTrabajo)
        {
            List<EntCatNom035> opciones = busNom035.obtenerCatalogo(24);

            if (opciones == null)
            {
                opciones = new List<EntCatNom035>();
            }

            EntEvaluacion evaluacion = serviceNom035.obtenerEvaluacionEnCurso(idEmpresa, idCentroDeTrabajo);

            if (evaluacion != null && evaluacion.guiasRef.Count > 0)
            {
                foreach(EntGuiaReferencia guia in evaluacion.guiasRef)
                {
                    EntCatNom035 opcion = new EntCatNom035();
                    opcion.clave = Convert.ToString(guia.idGuia);
                    opcion.valor = guia.desc;

                    opciones.Add(opcion);
                }
            }

            return opciones;
        }

        /// <summary>
        /// Medoto que permite recuperar las opciones para los valores a mostrar en la seccion de diagnostico.
        /// </summary>
        /// <param name="valor">Indentificador de la opcion del valor.</param>
        /// <returns>Conjunto de opciones</returns>
        [WebMethod(EnableSession = true)]
        public List<EntCatNom035> obtenerOpcionesClasificacion(int valor)
        {
            int idGrupo = 0;

            switch(valor)
            {
                case 1:
                    idGrupo = 25;
                    break;
                case 2:
                case 3:
                    idGrupo = 15;
                    break;
                case 4:
                    idGrupo = 26;
                    break;
            }

            return busNom035.obtenerCatalogo(idGrupo);
        }

        /// <summary>
        /// Medoto que permite recuperar las opciones para los valores a mostrar en la seccion de diagnostico.
        /// </summary>
        /// <param name="idEmpresa">Indentificador de la empresa.</param>
        /// <param name="idCentroDeTrabajo">Identificador del centro de trabajo.</param>
        /// <param name="valor">Indentificador de la opcion del valor.</param>
        /// <param name="clasificacion">Indentificador de la opcion de clasificacion.</param>
        /// <returns>Conjunto de trabajadores con diagnostico.</returns>
        [WebMethod(EnableSession = true)]
        public List<EntDiagnostico> obtenerEmpleadosDiagnostico(int idEmpresa, int idCentroDeTrabajo, int valor, int clasificacion)
        {
            List<EntDiagnostico> diagnosticos = new List<EntDiagnostico>();

            if (idEmpresa > 0 && idCentroDeTrabajo > 0)
            {
                EntEvaluacion evaluacion = serviceNom035.obtenerEvaluacionEnCurso(idEmpresa, idCentroDeTrabajo);

                if (evaluacion != null && evaluacion.idEvaluacion > 0)
                {
                    diagnosticos = busAnalisis.obtenerEmpleadosDiagnostico(evaluacion.idEvaluacion, valor, clasificacion);
                }
            }

            return diagnosticos;
        }
    }
}
