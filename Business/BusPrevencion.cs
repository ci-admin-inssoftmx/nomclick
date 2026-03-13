using com.inssoftmx.Data;
using com.inssoftmx.Entity;
using System.Collections.Generic;
using System;

namespace com.inssoftmx.Business
{
    public class BusPrevencion
    {

        public List<EntEmpleado> obtenerListaDeTrabajadores(int idEmpresa, int idCentroDeTrabajo)
        {
            return new DatPrevencion().obtenerListaDeTrabajadoresPrevencion(idEmpresa,idCentroDeTrabajo);
        }
        public int guardaEventoPrevencion(EntEvento evento)
        {
           return new DatPrevencion().guardaCamposEventoPrevencion(evento);
        }
        public int guardaArchivosPorEvento(string nombreArchivo, byte[] binario, int idEvento, string nombreTipo, string nombreOriginal)
        {
            return new DatPrevencion().insertaArchivosPorEvento(idEvento,binario,nombreArchivo, nombreTipo, nombreOriginal);
        }

        public List<EntEvento> obtenerPrevenciones(string modulo, int idEmpresa, int idCentroDeTrabajo)
        {
            return new DatPrevencion().obtenerPrevenciones(modulo, idEmpresa, idCentroDeTrabajo);
        }

        public int bajaPrevencion(int idEvento)
        {
            return new DatPrevencion().bajaPrevencion(idEvento);
        }

        public EntListasNom035 obtenerListasNom035(int idEvaluacion)
        {
            return new DatPrevencion().obtenerListasNom035(idEvaluacion);
        }

        public EntEvento consultaInfoPrevencion(int idPrevencion, int idEmpleado)
        {
            return new DatPrevencion().consultaInfoPrevencion(idPrevencion, idEmpleado);
        }
        public int obtenerIdEvento(int idPlanAccion, int idRecomendacion, string tipoRecomendacion)
        {
            return new DatPrevencion().obtenerIdEvento(idPlanAccion,idRecomendacion,tipoRecomendacion);
        }


        

        public int modificarEventoPrevencion(EntEvento evento)
        {
            return new DatPrevencion().modificarEventoPrevencion(evento);

        }

        public int modificarTrabajadorEventoPrevencion(EntEvento evento)
        {
            return new DatPrevencion().modificarTrabajadorEventoPrevencion(evento);

        }

        public int modificarGruposEvento(EntGruposPrevencion grupo)
        {
            return new DatPrevencion().modificarGruposEvento(grupo);

        }



        public byte[] obtenerArchivoPrevencion(int idEvento, int tipo, int idEmpleado, string tipoDoc)
        {
            return new DatPrevencion().obtenerArchivoBinario(idEvento, tipo, idEmpleado, tipoDoc);

        }

        public string obtenerNombreArchivo(int idEvento, int tipo, int idEmpleado, string tipoDoc)
        {
            return new DatPrevencion().obtenerNombreArchivoBinario(idEvento,tipo,idEmpleado, tipoDoc);

        }

        public int eliminaEventoGuardado(int idEvento)
        {
            return new DatPrevencion().eliminaEvento(idEvento);
        }


        public int eliminaTrabajadoresPorEvento(int idEvento)
        {
            return new DatPrevencion().eliminaTrabajadorPorEvento(idEvento);
        }
        public int eliminaTrabajadoresPorGrupoEvento(int idGrupoEvento,int idTrabajador, int idEvento)
        {
            return new DatPrevencion().eliminaTrabajadorPorGrupoEvento(idGrupoEvento,idTrabajador, idEvento);
        }
        public int guardarEmpleadoPorEvento(int idEmpleado, int idEvento, int tipoAsignacion)
        {
            return new DatPrevencion().insertaTrabajadoresPorEventoIndividual(idEmpleado, idEvento, tipoAsignacion);
        }

        public int guardaGrupo(EntGruposPrevencion grupo)
        {
            return new DatPrevencion().insertarGrupos(grupo);
        }


        public int guardaTrabajadorPorGrupo(EntEmpleado trabajador, int idGrupo)
        {
            return new DatPrevencion().insertarTrabajadorPorGrupo(trabajador,idGrupo);
        }
        


        public List<EntGruposPrevencion> consultaGruposPorEvento(int idEvento, int idCentroDeTrabajo, string tipoAcceso, int idEmpleado)
        {
            return new DatPrevencion().obtenerGruposPorEvento(idEvento, idCentroDeTrabajo, tipoAcceso, idEmpleado);
        }

        public int eliminarGrupoEvento(int idGrupo)
        {
            return new DatPrevencion().eliminaGrupoPorEvento(idGrupo);
        }

        public List<EntEmpleado> obtenerTrabajadoresPorGrupoEvento(int idGrupoEvento)
        {
            return new DatPrevencion().obtenerTrabajadoresPorGrupoEventoGrupal(idGrupoEvento);
        }

        public int confirmarAsistencia(int idEvento, int idEmpleado, string tipoAccion, int tipoAsignacion, string comentarioEvaluacion)
        {
            return new DatPrevencion().confirmarAsistencia(idEvento, idEmpleado, tipoAccion,tipoAsignacion, comentarioEvaluacion);
        }

        public int existeArchivoEvidenciaTrabajador(int idEvento, int idEmpleado)
        {
            return new DatPrevencion().existeArchivoEvidenciaTrabajador(idEvento, idEmpleado);
        }

        public int guardaEvidenciaTrabajador(int idEvento, int idEmpleado, byte[] binario,string nombreArchivo, string tipo, string nombreOriginal)
        {
            return new DatPrevencion().guardaEvidenciaTrabajador(idEvento, idEmpleado, binario,nombreArchivo,tipo,nombreOriginal);
        }

        public int actualizaEvidenciaTrabajador(int idArchivoEvento, int idEvento, int idEmpleado, byte[] binario, string nombreArchivo, string tipo, string nombreOriginal)
        {
            return new DatPrevencion().actualizaEvidenciaTrabajador(idArchivoEvento, idEvento, idEmpleado, binario, nombreArchivo, tipo, nombreOriginal);
        }

        public int aceptoInvitacionEvento(int idEvento, int idEmpleado, int tipoAsignacion)
        {
            return new DatPrevencion().aceptoInvitacionEvento(idEvento,idEmpleado,tipoAsignacion);
        }


        public int cumplioEvento(int idEvento, int idEmpleado, int tipoAsignacion)
        {
            return new DatPrevencion().cumplioEvento(idEvento, idEmpleado, tipoAsignacion);
        }



        public int modificarEstatusRecomendacionPlanAccion(EntEvento evento, string clave)
        {
            return new DatPrevencion().modificarEstatusRecomendacionPlanAccion(evento,clave);

        }


        public int modificarFechaDeRealizacionPlanAccion(EntEvento evento)
        {
            return new DatPrevencion().modificarFechaRealizacionPlanAccion(evento);

        }

        public int eliminarDocumento(int idEvento, int tipo, int idEmpleado, string tipoDoc)
        {
            return new DatPrevencion().eliminarDocumento(idEvento, tipo, idEmpleado, tipoDoc);
        }

        public bool actualizarEstatusEvento(int idEvento) {
            return new DatPrevencion().actualizarEstatusEvento(idEvento);
        }

    }
}
