using com.inssoftmx.Entity;
using com.inssoftmx.Data;
using System;
using System.Collections.Generic;
using System.Linq;


namespace com.inssoftmx.Business
{
    public class BusPersonalEmpresa
    {

        public int InsertPersonalEmpleado(EntEmpleado EntEmpleado, List<EntCatNom035> list)
        {
            int idEmpleado = 0;
            int IdCodigoPostal = new BusCodigosPostales().ObtenerIdCodigoPostal(EntEmpleado.CodigoPostal.CodigoPostal, EntEmpleado.CodigoPostal.IdColonia);
            EntEmpleado.CodigoPostal.IdCP = IdCodigoPostal;

            if (EntEmpleado.Fotografia != null && EntEmpleado.Fotografia.Length > 0)
            {
                idEmpleado = new DatPersonalEmpresa().InsertPersonalEmpleadoConFoto(EntEmpleado);
            }
            else
            {
                idEmpleado = new DatPersonalEmpresa().InsertPersonalEmpleadoSinFoto(EntEmpleado);
            }

            if (idEmpleado > 0)
            {
                insertarCatInformacionEmpleado(idEmpleado, list);

                if (EntEmpleado.EntCentroDeTrabajoList != null && EntEmpleado.EntCentroDeTrabajoList.Count > 0)
                {
                    int idCentroDeTrabajo = EntEmpleado.EntCentroDeTrabajoList.ElementAt(0).idCentroDeTrabajo;

                    int idAsignacion = asignarCentroDeTrabajo(idEmpleado, idCentroDeTrabajo);

                    asignarNiveles(idAsignacion, EntEmpleado.nivelesAsignados);
                }
            }

            return idEmpleado;
        }


        private void insertarCatInformacionEmpleado(int idEmpleado, List<EntCatNom035> CatalogoInfoList)
        {
            if (idEmpleado > 0)
            {
                insertInformacionCatatoloNom035(idEmpleado, CatalogoInfoList);
            }
        }

        private void actualizarCatInformacionEmpleado(EntEmpleado EntEmpleado, List<EntCatNom035> CatalogoInfoList)
        {
            int idEmpleado = EntEmpleado.IdEmpleado;
            if (idEmpleado > 0)
            {
                foreach (EntCatNom035 item in CatalogoInfoList)
                {
                    if (esValidoParaInsertar(item))
                    {
                        new DatPersonalEmpresa().UpdateInformacionCatalogoNom035(idEmpleado, item.idGrupo, item.clave);
                    }
                }

            }

        }

        private void insertInformacionCatatoloNom035(int idEmpleado, List<EntCatNom035> list)
        {
            foreach (EntCatNom035 item in list)
            {
                if (esValidoParaInsertar(item))
                {
                    new DatPersonalEmpresa().InsertInformacionCatalogoNom035(idEmpleado, item.idGrupo, item.clave);
                }
            }

        }


        private Boolean esValidoParaInsertar(EntCatNom035 item)
        {

            return item.idGrupo > 0 && !item.clave.Equals("0");
        }

        public int BajaLogicaPersonalEmpleado(int IdEmpleado)
        {
            return new DatPersonalEmpresa().BajaLogicaPersonalEmpleado(IdEmpleado);
            
        }

        public int UpdatePersonalEmpleado(EntEmpleado EntEmpleado, List<EntCatNom035> entCatNom035List)
        {
            int IdCodigoPostal = new BusCodigosPostales().ObtenerIdCodigoPostal(EntEmpleado.CodigoPostal.CodigoPostal, EntEmpleado.CodigoPostal.IdColonia);
            EntEmpleado.CodigoPostal.IdCP = IdCodigoPostal;
            int LineasAfectadas = 0;

            if (EntEmpleado.Fotografia != null && EntEmpleado.Fotografia.Length > 0)
            {
                LineasAfectadas = new DatPersonalEmpresa().UpdatePersonalEmpleado(EntEmpleado);
            }
            else
            {
                LineasAfectadas = new DatPersonalEmpresa().UpdatePErsonalEmpoleadoSnFoto(EntEmpleado);
            }

            if (LineasAfectadas > 0)
            {
                actualizarCatInformacionEmpleado(EntEmpleado, entCatNom035List);

                if (EntEmpleado.EntCentroDeTrabajoList != null && EntEmpleado.EntCentroDeTrabajoList.Count > 0)
                {
                    int idCentroDeTrabajoNuevo = EntEmpleado.EntCentroDeTrabajoList.ElementAt(0).idCentroDeTrabajo;
                    int idCentroDeTrabajoAnterior = EntEmpleado.EntCentroDeTrabajoList.ElementAt(1).idCentroDeTrabajo;

                    int idAsignacion = reasignarCentroDeTrabajo(EntEmpleado.IdEmpleado, idCentroDeTrabajoNuevo, idCentroDeTrabajoAnterior);

                    asignarNiveles(idAsignacion, EntEmpleado.nivelesAsignados);
                }
            }

            return LineasAfectadas;
        }



        public EntEmpleado ObtenerPersonalEmpleadoPorId(int IdEmpleado)
        {
            EntEmpleado entEmpleado = new DatPersonalEmpresa().GetPersonalIdEmpleadoId(IdEmpleado);
            return entEmpleado;
        }
        public List<EntEmpleado> ObtenerListaPersonalEmpleado(int IdEmpresa, int centroDeTrabajo, 
            EntSegmentacionOrganizacional privilegios, string colaborador, int idNivelSegmento, int idNivelArea, int idNivelPuesto)
        {
            List<EntEmpleado> LstEmpleado = new DatPersonalEmpresa().GetListPersonalEmpleado(IdEmpresa, centroDeTrabajo, privilegios, colaborador, idNivelSegmento, idNivelArea, idNivelPuesto);
            return LstEmpleado;
        }

        public List<EntEmpleado> ObtenerNoColaborador(int IdEmpresa)
        {
            List<EntEmpleado> lstNoColaborador = new DatPersonalEmpresa().GetNoColaborador(IdEmpresa);
            return lstNoColaborador;
        }
        public string ValidaEmpleadoNoColaborador(int IdEmpresa, int idCentroDeTrabajo, string NoColaborador)
        {
            string Existe = "";
            Existe = new DatPersonalEmpresa().ValidarNoColaborador(IdEmpresa, idCentroDeTrabajo, NoColaborador);
            return Existe;

        }
        public string obtenerMensageLicencias(int tipoCatalogo)
        {
            string Existe = "";
            Existe = new DatPersonalEmpresa().obtenerMensageLicencias(tipoCatalogo);
            return Existe;

        }

        private int asignarCentroDeTrabajo(int idEmpleado, int idCentroDeTrabajo)
        {
            return new DatPersonalEmpresa().asignarCentroDeTrabajo(idEmpleado, idCentroDeTrabajo);
        }

        private int reasignarCentroDeTrabajo(int idEmpleado, int idCentroDeTrabajoNuevo, int idCentroDeTrabajoAnterior)
        {
            return new DatPersonalEmpresa().reasignarCentroDeTrabajo(idEmpleado, idCentroDeTrabajoNuevo, idCentroDeTrabajoAnterior);
        }

        public List<EntNivel> obtenerNivelesAsignados(int idEmpleado, int idCentroDeTrabajo)
        {
            return new DatPersonalEmpresa().obtenerNivelesAsignados(idEmpleado, idCentroDeTrabajo);
        }

        private void asignarNiveles(int idAsignacion, List<EntNivel> nivelesAsignados)
        {
            if (idAsignacion > 0 && nivelesAsignados != null && nivelesAsignados.Count > 0)
            {
                eliminarNivelesAsignados(idAsignacion);

                foreach (EntNivel nivel in nivelesAsignados)
                {
                    new DatPersonalEmpresa().asignarNivel(idAsignacion, nivel);
                }
            }
        }

        private bool eliminarNivelesAsignados(int idAsignado)
        {
            return new DatPersonalEmpresa().eliminarNivelesAsignados(idAsignado);
        }

        public List<EntEmpleado> GetListPersonalEmpleadoActivos(int idEmpresa, int centroDeTrabajo, EntSegmentacionOrganizacional privilegios, string colaborador, int idNivelSegmento, int idNivelArea, int idNivelPuesto)
        {
            return new DatPersonalEmpresa().GetListPersonalEmpleadoActivos(idEmpresa, centroDeTrabajo, privilegios, colaborador, idNivelSegmento, idNivelArea, idNivelPuesto);
        }

        public EntEmpleado GetPersonalIdEmpleadoId (int IdEmpleado)
        {
            return new DatPersonalEmpresa().GetPersonalIdEmpleadoId(IdEmpleado);
        }

        public int ListConsecutivoPersonalEmpleado(int IdEmpresa, int IdTipoEmpleado)
        {
            return 0;
        }
    }
}
