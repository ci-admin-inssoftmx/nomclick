using System;
using System.Collections.Generic;
using com.inssoftmx.Data;
using com.inssoftmx.Entity;

namespace com.inssoftmx.Business
{
    public class BusPanelGeneral
    {
        /// <summary>
        /// Variable de instancia que hace referencia al objeto de Data.
        /// El objeto Data se encarga de hacer las peticiones a BBDD.
        /// </summary>
        private DatPanelGeneral datPanelGeneral = new DatPanelGeneral();

        /// <summary>
        /// Medoto que permite recuperar los ciclos de evaluacion con base a la empresa y centro de trabajo.
        /// </summary>
        /// <param name="idEmpresa">Identificador de la empresa.</param>
        /// <param name="idCentroDeTrabajo">Identificador del centro de trabajo</param>
        /// <returns>Conjunto de ciclos</returns>
        public List<EntEvaluacion> obtenerCiclosEvaluacion(int idEmpresa, int idCentroDeTrabajo)
        {
            return datPanelGeneral.obtenerCiclosEvaluacion(idEmpresa, idCentroDeTrabajo);
        }

        /// <summary>
        /// Recupera el total de trabajadores por empresa y centro de trabajo.
        /// </summary>
        /// <param name="info">Datos del filtrado.</param>
        /// <returns>Total de trabajadores</returns>
        public int obtenerTotalTrabajadores(EntPanelGeneral info)
        {
            return datPanelGeneral.obtenerTotalTrabajadores(info);
        }

        /// <summary>
        /// Recupera el total de trabajadores por empresa, centro de trabajo y genero.
        /// </summary>
        /// <param name="info">Datos del filtrado.</param>
        /// <param name="idGenero">Identificador del genero</param>
        /// <returns>Total de trabajadores</returns>
        public int obtenerTotalTrabajadoresGenero(EntPanelGeneral info, int idGenero)
        {
            return datPanelGeneral.obtenerTotalTrabajadoresGenero(info, idGenero);
        }

        /// <summary>
        /// Recupera el total de trabajadores por empresa, centro de trabajo y genero que han tenido un avance.
        /// </summary>
        /// <param name="info">Datos del filtrado.</param>
        /// <param name="idGenero">Identificador del genero</param>
        /// <returns>Total de trabajadores</returns>
        public int obtenerTotalTrabajadoresAvanceGenero(EntPanelGeneral info, int idGenero)
        {
            return datPanelGeneral.obtenerTotalTrabajadoresAvanceGenero(info, idGenero);
        }

        /// <summary>
        /// Recupera el total de trabajadores por empresa, centro de trabajo y genero que han tenido un avance
        /// del conjunto de trabajadores de una muestra minima.
        /// </summary>
        /// <param name="info">Datos del filtrado.</param>
        /// <param name="idGenero">Identificador del genero</param>
        /// <returns>Total de trabajadores</returns>
        public int obtenerTotalTrabajadoresAvanceRandomGenero(EntPanelGeneral info, int idGenero)
        {
            return datPanelGeneral.obtenerTotalTrabajadoresAvanceRandomGenero(info, idGenero);
        }

        /// <summary>
        /// Recupera el conjunto de Categorias, Dominios y Dimensiones de una evaluacion.
        /// </summary>
        /// <param name="idEvaluacion">Identificador de la evaluacion.</param>
        /// <returns>Conjunto de Categorias, Dominios y Dimensiones.</returns>
        public EntListasNom035 obtenerCategoriasDominiosDimensiones(int idEvaluacion)
        {
            return datPanelGeneral.obtenerCategoriasDominiosDimensiones(idEvaluacion);
        }

        /// <summary>
        /// Recupera el promedio por dominio del conjunto de trabajadores evaluados.
        /// </summary>
        /// <param name="info">Datos del filtrado.</param>
        /// <param name="idDominio">Identificador del domino.</param>
        /// <returns>Promedio del domino.</returns>
        public double obtenerPromedioDominio(EntPanelGeneral info, int idDominio)
        {
            return datPanelGeneral.obtenerPromedioDominio(info, idDominio);
        }

        /// <summary>
        /// Recupera con base al promedio el nivel de riesgo del dominio.
        /// </summary>
        /// <param name="idEvaluacion">Identificador de la evaluacion.</param>
        /// <param name="idDominio">Identificador del dominio.</param>
        /// <param name="promedioDominio">Promedio del total el dominio de los trabajadores evaluados.</param>
        /// <returns>Nivel de riesgo.</returns>
        public string obtenerNivelRiesgoDominio(int idEvaluacion, int idDominio, double promedioDominio)
        {
            return datPanelGeneral.obtenerNivelRiesgoDominio(idEvaluacion, idDominio, promedioDominio);
        }

        /// <summary>
        /// Recupera con base al promedio el nivel de riesgo de la categoria.
        /// </summary>
        /// <param name="idEvaluacion">Identificador de la evaluacion.</param>
        /// <param name="idCategoria">Identificador de la categoria.</param>
        /// <param name="promedioCategoria">Promedio del total de la categoria de los trabajadores evaluados.</param>
        /// <returns>Nivel de riesgo.</returns>
        public string obtenerNivelRiesgoCategoria(int idEvaluacion, int idCategoria, double promedioCategoria)
        {
            return datPanelGeneral.obtenerNivelRiesgoCategoria(idEvaluacion, idCategoria, promedioCategoria);
        }

        /// <summary>
        /// Recupera con base al promedio el nivel de riesgo de la calificacion final.
        /// </summary>
        /// <param name="idEvaluacion">Identificador de la evaluacion.</param>
        /// <param name="promedioCalFinal">Promedio del total de la categoria de los trabajadores evaluados.</param>
        /// <returns>Nivel de riesgo</returns>
        public string obtenerNivelRiesgoCalificacionFinal(int idEvaluacion, double promedioCalFinal)
        {
            return datPanelGeneral.obtenerNivelRiesgoCalificacionFinal(idEvaluacion, promedioCalFinal);
        }

        public bool cumpleMinimoSeguimiento(int idEvaluacion)
        {
            return datPanelGeneral.cumpleMinimoSeguimiento(idEvaluacion);
        }
    }
}
