using com.inssoftmx.Data;
using com.inssoftmx.Entity;
using System.Collections.Generic;
using System;

namespace com.inssoftmx.Business
{
    public class BusPoliticas
    {

        protected DatPoliticas datPoliticas = new DatPoliticas();

        public List<EntTipoComunicado> cargaTipoComunicado()
        {
            return datPoliticas.cargaTipoComunicado();
        }
        public List<EntEstatusProceso> cargarEstatusProcesos()
        {
            return datPoliticas.cargarEstatusProcesos();
        }

        public int guardaPolitica(EntPoliticas entPoliticas)
        {
            return datPoliticas.guardaPolitica(entPoliticas);
        }

        public List<EntPoliticas> obtenerPoliticasConsulta(EntPoliticas entPoliticas)
        {
            return datPoliticas.obtenerPoliticasConsulta(entPoliticas);
        }

        public List<EntPoliticas> obtenerPoliticasModificacion(EntPoliticas entPoliticas)
        {
            return datPoliticas.obtenerPoliticasModificacion(entPoliticas);
        }

        public List<EntPoliticas> obtenerPoliticasBaja(EntPoliticas entPoliticas)
        {
            return datPoliticas.obtenerPoliticasBaja(entPoliticas);
        }

        public List<EntPoliticas> obtenerPoliticasActivasConsulta(EntPoliticas entPoliticas)
        {
            return datPoliticas.obtenerPoliticasActivasConsulta(entPoliticas);
        }

        public int bajaPolitica(int idPolitica)
        {
            return datPoliticas.bajaPolitica(idPolitica);
        }

        public EntPoliticas obtenerPolitica(int idDoComp, int idEmpresa)
        {
            return datPoliticas.obtenerPolitica(idDoComp, idEmpresa);
        }

        public int modificarPolitica(EntPoliticas entPoliticas)
        {
            return datPoliticas.modificarPolitica(entPoliticas);
        }

        public List<EntPoliticas> obtenerPoliticasObligatorias(int idEmpleado, int idEmpresa, int idCentroDeTrabajo)
        {
            return datPoliticas.obtenerPoliticasObligatorias(idEmpleado, idEmpresa, idCentroDeTrabajo);
        }

        public int guardarLecturaPorDoc(int idDoComp, int idEmpleado, int clave)
        {
            return datPoliticas.guardarLecturaPorDoc(idDoComp, idEmpleado, clave);
        }

    }
}
