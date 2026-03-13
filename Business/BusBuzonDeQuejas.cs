using com.inssoftmx.Data;
using com.inssoftmx.Entity;
using System.Collections.Generic;
using System;

namespace com.inssoftmx.Business
{
    public class BusBuzonDeQuejas
    {
        protected DatBuzonDeQuejas datBuzonDeQuejas = new DatBuzonDeQuejas();

        public List<EntClasificacionDenuncia> obtenerClasificacionDenuncia()
        {
            return datBuzonDeQuejas.obtenerClasificacionDenuncia();
        }

        public EntRespuesta guardaQueja(EntBuzonDeQuejas queja)
        {
            return datBuzonDeQuejas.guardaQueja(queja);
        }

        public EntRespuesta guardaArchivosQueja(byte[] archivoBinario, string extension, string nombreArchivo, string ticket)
        {
            return datBuzonDeQuejas.guardaArchivosQueja(archivoBinario, extension, nombreArchivo, ticket);
        }

        public List<EntBuzonDeQuejas> obtenerQuejas(string tipoAccesoSesion, int idEmpleado, int idCentroDeTrabajo)
        {
            return datBuzonDeQuejas.obtenerQuejas(tipoAccesoSesion, idEmpleado, idCentroDeTrabajo);
        }

        public EntBuzonDeQuejas obtenerInfoTicket(string ticket)
        {
            return datBuzonDeQuejas.obtenerInfoTicket(ticket);
        }

        public EntArchivosBuzonQueja obtenerArchivosTicket(string idArchivoTicket)
        {
            return datBuzonDeQuejas.obtenerArchivosTicket(idArchivoTicket);
        }

        public EntArchivosBuzonQueja obtenerArchivosSeguimiento(int idArchivoSeguimiento)
        {
            return datBuzonDeQuejas.obtenerArchivosSeguimiento(idArchivoSeguimiento);
        }

        public List<int> contadorArchivosQueja(string ticket)
        {
            return datBuzonDeQuejas.contadorArchivosQueja(ticket);
        }

        public EntRespuesta guardaSeguimiento(EntSeguimientoQueja seguimiento)
        {
            return datBuzonDeQuejas.guardaSeguimiento(seguimiento);
        }

        public List<EntCatValores> obtenerEstatusDenuncia()
        {
            return datBuzonDeQuejas.obtenerEstatusDenuncia();
        }

        public EntRespuesta guardaArchivosQuejaSeguimientos(byte[] archivoBinario, string extension, string nombreArchivo, int idSeguimiento)
        {
            return datBuzonDeQuejas.guardaArchivosQuejaSeguimientos(archivoBinario, extension, nombreArchivo, idSeguimiento);
        }

        public EntRespuesta cambiarEstatusTicket(string ticket, int idEstatus)
        {
            return datBuzonDeQuejas.cambiarEstatusTicket(ticket, idEstatus);
        }

        public List<int> contadorArchivosSeguimiento(string idSeguimiento)
        {
            return datBuzonDeQuejas.contadorArchivosSeguimiento(idSeguimiento);
        }
    }
}
