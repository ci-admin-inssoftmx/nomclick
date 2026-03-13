using com.inssoftmx.Entity;
using System.Collections.Generic;
using com.inssoftmx.Data;
using com.inssoftmx.Utils;
using System;

namespace com.inssoftmx.Business
{
    public class BusEvolucionMedica
    {
        public int AltaNotaMedicaEvolucion(EntEvolucionMedica ConsultaMedica,EntEmpleado Empleado) {

            int IdEvolucionMedica = new DatEvolucionMedica().AltaNotaMedicaEvolucion(ConsultaMedica,Empleado.IdEmpleado);

            if (IdEvolucionMedica != 0) {
                EntEmpleado EntEmpleado = new BusEmpleado().ObtenerEmpleado(Empleado.IdEmpleado);//SESSION DEL USUARIO 
                //EntSchedulerConfig DatosCorreo = new DatSchedulerConfig().GetDatosCorreo(EntEmpleado.Empresa.IdEmpresa, 4);
                //Correos.EnvioCorreosProximaConsulta(DatosCorreo, EntEmpleado, ConsultaMedica);
            }

            return IdEvolucionMedica;
        }

        public List<EntEvolucionMedica> ObtenerListaConsultasMedicas(int IdEmpleado) {
            List<EntEvolucionMedica> ConsultasMedicas = new DatEvolucionMedica().GetListaConsultasMedicasEmpleado(IdEmpleado);
            return ConsultasMedicas;
        }

        public EntEvolucionMedica ObtenerConsultaPorId(int IdEvolucionMedica) {
            EntEvolucionMedica ConsultaMedica = new DatEvolucionMedica().GetConsultaPorId(IdEvolucionMedica);
            return ConsultaMedica;
        }

        public string getArchivoPdfConsultaEvolucion (int idEvolucionMedica)
        {
            return new DatEvolucionMedica().getArchivoPdfConsultaEvolucion(idEvolucionMedica);
        }

        //public void EnviarNotificacionConsulta(EntEvolucionMedica ConsultaMedica)
        //{
        //    List<EntPushNotification> PushNotifications = new DatPushNotification().GetPushNotificationPorId(ConsultaMedica.Empleado.IdEmpleado);
        //    EntConfiguracionEmpresas ConfiguracionesEmpresa = new BusConfiguracionesEmpresas().GetConfiguracionesPorIdEmpresa(1);
        //    string Identificador = UtIdentificadoresPush.GetIdentificadoresPush["01"];

        //    foreach (var PushNotification in PushNotifications)
        //    {
        //        var x = SetEnvioNotificationConsultaMedica(PushNotification, ConfiguracionesEmpresa, Identificador);               
        //    }
        //}

        //private string SetEnvioNotificationConsultaMedica(EntPushNotification PushNotification, EntConfiguracionEmpresas ConfiguracionesEmpresa, string Idetificador)
        //{
        //    string PostData = string.Empty;
        //    string Regreso = string.Empty;
        //    string IdDevice = string.Empty;


        //    string[] Mensaje = GetMensajeConsultaMedica(Idetificador, PushNotification.CatIdiomas.IdCatIdioma);


        //    switch ((Dispositivo)Enum.Parse(typeof(Dispositivo), PushNotification.Device.IdCatDevice.ToString()))
        //    {
        //        case Dispositivo.Ios:

        //            break;
        //    }

        //    return "En desarrollo ";
        //}




        ///// <summary>
        ///// Regresa el mensaje de la notificacion en el lenguaje especificado 
        ///// </summary>
        ///// <param name="Identificador"></param>
        ///// <param name="IdIdioma"></param>
        ///// <returns></returns>
        //private string[] GetMensajeConsultaMedica(string Identificador, int IdIdioma ) {
        //    string[] mensajes = new string[4];

        //    switch ((Idiomas)Enum.Parse(typeof(Idiomas), IdIdioma.ToString()))
        //    {
        //        case Idiomas.Español:
        //            mensajes[0] = "Proxima Consulta "; 
        //            break;


        //    }

        //    return mensajes;
        //}

        public int ModificacionNotaMedicaEvolucion(EntEvolucionMedica ConsultaMedica, int IdEmpleado) {
            int LineasAfectadas = new DatEvolucionMedica().ModificacionAltaNotaMedicaEvolucion(ConsultaMedica,IdEmpleado);
            return LineasAfectadas;
        }

        public int GetIdEvolucionMedica(int IdEmpleado) {

            int IdEvolucionMedica = new DatEvolucionMedica().GetIdEvolucionMedicaDat(IdEmpleado);
            return IdEvolucionMedica;
        }

        public List<String> getChunkedNEE(int idFichaMedica, int idTipoAuxiliar)
        {
            List<String> listChuked = new DatEvolucionMedica().getChunkedNE(idFichaMedica, idTipoAuxiliar);
            return listChuked;
        }

        public int insertChunkNE(string fragmento, int idFichaMedica, int idTipoAuxiliar)
        {
            int insertaux = new DatEvolucionMedica().insertChunkedNE(fragmento, idFichaMedica, idTipoAuxiliar);
            return insertaux;
        }
        public int deleteChunkedArchivosNE(int idHistoriaClinica, int idTipoAuxiliar)
        {
            return new DatEvolucionMedica().deleteChunkedArchivosNEE(idHistoriaClinica, idTipoAuxiliar);
        }
        public int insertArchivoNE(EntEvolucionMedica ConsultaMedica)
        {
            return new DatEvolucionMedica().insertArchivoNEE(ConsultaMedica);
        }
        
        public int ingresaArchivoNotaEvolucion(byte[] Archivo, string Extension, string NombreArchivo, string IdEvolucionMedica)
        {
            return new DatEvolucionMedica().ActualizaArchivo(Archivo,Extension,NombreArchivo,IdEvolucionMedica);
        }

        public List<Dictionary<string, string>> ConfiguracionesGenerales()
        {
            return new DatEvolucionMedica().configuracionesGenerales();
        }
    }

    public enum Idiomas
    {
        Español = 1,
        Ingles = 2,
        Portugues = 3
    }

    public enum Dispositivo {
        Ios = 1,
        Android = 2,
    }

 
}
