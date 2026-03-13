using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Utils
{
    public static class UtQueries
    {
        /// <summary>
        /// ==================================BUZON DE QUEJAS=========================
        /// </summary>
        /// <summary>
        /// variable estatica para obtener query que obtiene informacion para la tabla 
        /// de quejas para el trabajador
        /// </summary>
        public static string OBTENER_INFO_TABLA_QUEJAS_TRABAJADOR = @"select 
                                                                        buzon.ticket, 
                                                                        buzon.fechaAlta, 
                                                                        clasificacion.descripcion,
                                                                        clasificacion.idClasificacion,
                                                                        estatus.valor,
                                                                        buzon.idEmpleado,
                                                                        dbo.decryptValue(empleado.ApellidoMaterno) apellidoMaterno,
                                                                        dbo.decryptValue(empleado.ApellidoPaterno) apellidoPaterno,
                                                                        dbo.decryptValue(empleado.Nombres) nombres
                                                                        from tb_BuzonQuejas buzon
                                                                        inner join tb_CatClasificacionDenuncia clasificacion
                                                                        on clasificacion.idClasificacion = buzon.idClasificacion
                                                                        inner join tb_CatValores estatus
                                                                        on estatus.idGrupo = buzon.idGrupo
                                                                        and estatus.clave =  buzon.clave
                                                                        inner join tb_Empleados empleado
                                                                        on empleado.IdEmpleado = buzon.idEmpleado
                                                                        where  buzon.idEmpleado =  @idEmpleado";

        /// <summary>
        /// variable estatica para obtener query que obtiene informacion para la tabla 
        /// de quejas para el Patron
        /// </summary>
        public static string OBTENER_INFO_TABLA_QUEJAS_PATRON = @"select 
                                                                buzon.ticket, 
                                                                buzon.fechaAlta, 
                                                                clasificacion.descripcion,
                                                                clasificacion.idClasificacion,
                                                                estatus.valor,
                                                                buzon.idEmpleado,
                                                                dbo.decryptValue(empleado.ApellidoMaterno) apellidoMaterno,
                                                                dbo.decryptValue(empleado.ApellidoPaterno) apellidoPaterno,
                                                                dbo.decryptValue(empleado.Nombres) nombres
                                                                from tb_BuzonQuejas buzon
                                                                inner join tb_CatClasificacionDenuncia clasificacion
                                                                on clasificacion.idClasificacion = buzon.idClasificacion
                                                                inner join tb_CatValores estatus
                                                                on estatus.idGrupo = buzon.idGrupo
                                                                and estatus.clave =  buzon.clave
                                                                inner join tb_Empleados empleado
                                                                on empleado.IdEmpleado = buzon.idEmpleado
                                                                where  buzon.idEmpleado in( select idEmpleado 
                                                                from tb_EmpleadoCentroDeTrabajo 
                                                                where idCentroDeTrabajo in(
                                                                select idCentroDeTrabajo from tb_EmpleadoCentroDeTrabajo where idEmpleado = @idEmpleado and clave= '1'
                                                                and idCentroDeTrabajo = @idCentroDeTrabajo
                                                                ) and clave = '1')";
        /// <summary>
        /// variable estatica para obtener query que obtiene informacion por ticket
        /// </summary>
        public static string OBTENER_INFO_TICKET = @"select 
                                                     buzon.ticket, 
                                                     buzon.fechaAlta, 
                                                     buzon.fechaDesde,
                                                     buzon.fechaHasta,
                                                     buzon.como,
                                                     buzon.personas,
                                                     buzon.donde,
                                                     buzon.direccion,
                                                     buzon.descripcion,
                                                     estatus.valor,
                                                     clasificacion.descripcion clasificacion,
                                                     clasificacion.idClasificacion,
                                                     (select top 1 nombre from tb_ArchivosTicket where ticket = @ticket) as nombreArchivo
                                                     from tb_BuzonQuejas buzon
                                                     inner join tb_CatClasificacionDenuncia clasificacion
                                                     on clasificacion.idClasificacion = buzon.idClasificacion
                                                     inner join tb_CatValores estatus
                                                     on estatus.idGrupo = buzon.idGrupo
                                                     and estatus.clave =  buzon.clave
                                                     where  buzon.ticket = @ticket";

        /// <summary>
        /// variable estatica para obtener seguimiento por ticket
        /// </summary>
        public static string OBTENER_SEGUIMIENTO_TICKET = @"select 
                                                            idSeguimiento,
                                                            ticket, 
                                                            titulo,
                                                            seguimiento 
                                                            from tb_SeguimientoBuzon 
                                                            where ticket =  @ticket";

        /// <summary>
        /// variable estatica para obtener archivos por ticket
        /// </summary>
        public static string OBTENER_ARCHIVOS_TICKET = @"select 
                                                        nombre, 
                                                        extension,
                                                        binario,
                                                        ticket 
                                                        from tb_ArchivosTicket 
                                                        where idArchivo =  @idArchivoTicket";

        /// <summary>
        /// variable estatica para obtener archivos por idArchivo
        /// </summary>
        public static string OBTENER_ARCHIVOS_ID_SEGUIMIENTO = @"select 
                                                        nombre, 
                                                        extension,
                                                        binario,
                                                        idSeguimiento 
                                                        from tb_ArchivosTicketSeguimiento 
                                                        where idArchivo =  @idArchivoSeguimiento";

        /// <summary>
        /// variable estatica para obtener archivos por ticket
        /// </summary>
        public static string OBTENER_CONTEO_ARCHIVOS_TICKET = @"select idArchivo
                                                                from tb_ArchivosTicket
                                                                where ticket =  @ticket";
        /// <summary>
        /// variable estatica para obtener archivos por ticket
        /// </summary>
        public static string OBTENER_CONTEO_ARCHIVOS_SEGUIMIENTO = @"select idArchivo
                                                                    from tb_ArchivosTicketSeguimiento 
                                                                    where idSeguimiento =  @idSeguimiento";

        /// <summary>
        /// variable estatica para obtener query de update s archivos por ticket
        /// </summary>
        public static string ACTUALIZAR_TICKET_QUEJA = @"update tb_BuzonQuejas set clave = @clave
                                                        where idGrupo = 35
                                                        and ticket = @ticket";


        /// <summary>
        /// ==================================AYUDA PREGUNTAS FRECUENTES=========================
        /// </summary>
        /// <summary>
        /// variable estatica para obtener query que obtienetodas las preguntas frecuentes
        /// </summary>
        public static string OBTENER_TODAS_PREGUNTAS_FRECUENTES = @"select idPreguntaFrecuente, 
                                                                    pregunta, respuesta, idRol 
                                                                    from tb_CatPreguntasFrecuentes
                                                                    where idRol = @idRol";

        /// <summary>
        /// variable estatica para obtener query que obtiendo todos los videos de la nom035
        /// </summary>
        public static string OBTENER_TODOS_VIDEOS_NOM035 = @"select 
                                                            idTema, nombreTema, urlVideo, mensaje, mensajeVideo
                                                            from tb_CatVideosNom035 where 
                                                            idGrupo = 12 and clave = 1";
        /// <summary>
        /// variable estatica para obtener query que obtiene todos los modulos involucrados en la nom035
        /// </summary>
        public static string OBTENER_MODULOS_HERRAMIENTA = @"select 
                                                            herramienta.descModulo as modulo,
                                                            herramienta.desSubModulo as subModulo,
                                                            herramienta.opcion as opcion,
                                                            herramienta.mensajeTool as tooltip,
                                                            ruta.urlVideo as video,
                                                            ruta.mensajeVideo as mensaje,
                                                            ruta.urlPdf as pdf
                                                            from tb_ModulosHerramienta herramienta 
                                                            inner join tb_Rutas ruta on ruta.claveModulo =  herramienta.claveModulo
                                                            and ruta.idRol = @idRol order by orden";


        public static string SESSION_CENTRO_DE_TRABAJO = "CentroDeTrabajoEnSesion";


    }
}
