using com.inssoftmx.Business;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services;

namespace ADHAdmin
{
    /// <summary>
    /// Descripción breve de ServiceHistoriaClinica
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    [System.Web.Script.Services.ScriptService]
    public class ServiceHistoriaClinica : System.Web.Services.WebService
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        #region LLenado de tablas dinamicas
        /// <summary>
        /// Obtiene la informacion de los agentes de exposición
        /// </summary>
        /// <returns>html con los agentes de exposición</returns>
        [WebMethod(EnableSession = true)]
        public string HistoriaLaboralExposicionAgentes()
        {

            string contenido = string.Empty;
            List<EntCatAgentesExposicion> lstCatAgentes = new BusAgentesExposicion().LlenarTablaAgentesCat();
            int countRegistroSi = 0;
            int countRegistroNo = 0;
            //Genero el Html 
            for (int i = 0; i < lstCatAgentes.Count; i++)
            {
                contenido += " <div class='spaceForm col-12 subTitle'> ";
                contenido += "   <p> " + lstCatAgentes[i].DesCatAgente + " </p> ";
                contenido += " </div> ";
                contenido += "  <div class='tabla-overflow d-flex col-12 col-lg-9 col-xl-10 p-0 m-xl-auto justify-content-center'>";
                contenido += "    <div class='col-auto p-0 tabla-overflow-title'>";
                contenido += "      <div class='d-flex align-items-center justify-content-center text-center col-12 table-title colorWhite'> Agente </div> ";
                //Obtengo Agentes
                List<EntCatAgentesExposicionDet> lstCatAgentesDet = new BusAgentesExposicion().LlenarTablaAgentes(lstCatAgentes[i].IdCatAgente);

                for (int x = 0; x < lstCatAgentesDet.Count; x++)
                {
                    contenido += " <div class='table-text-b1 col-12 table-text d-flex align-items-center'> " + lstCatAgentesDet[x].DesCatAgenteDet + " </div> ";
                }
                contenido += "   </div>";
                //Obtengo si
                contenido += "    <div class='col-auto p-0'>";
                contenido += "      <div class='d-flex align-items-center justify-content-center text-center col-12 table-title colorWhite'>";
                contenido += "             Sí";
                contenido += "         </div> ";
                for (int x = 0; x < lstCatAgentesDet.Count; x++)
                {
                    string nombreSi = lstCatAgentesDet[x].DesCatAgenteDet.Replace(" ", "").Replace("Á", "A").Replace("É", "E").Replace("Í", "I").Replace("Ó", "O").Replace("Ú", "U").Replace("á", "a").Replace("é", "e").Replace("í", "i").Replace("ó", "o").Replace("ú", "u");
                    contenido += "<div class='col-12 table-text d-flex justify-content-center align-items-center'> ";
                    contenido += @"   <input id='" + nombreSi + "Si' name='" + nombreSi + "' type='radio' value='1'  onclick='limpiaAsignaExposicionSi(" + countRegistroSi + ");' />";
                    contenido += "</div> ";
                    countRegistroSi = countRegistroSi + 1;
                }
                contenido += "   </div>";

                //Obtengo no
                contenido += "    <div class='col-auto p-0'>";
                contenido += "      <div class='d-flex align-items-center justify-content-center text-center col-12 table-title colorWhite'>";
                contenido += "             No";
                contenido += "         </div> ";
                for (int x = 0; x < lstCatAgentesDet.Count; x++)
                {
                    string nombreNo = lstCatAgentesDet[x].DesCatAgenteDet.Replace(" ", "").Replace("Á", "A").Replace("É", "E").Replace("Í", "I").Replace("Ó", "O").Replace("Ú", "U").Replace("á", "a").Replace("é", "e").Replace("í", "i").Replace("ó", "o").Replace("ú", "u");

                    contenido += "<div class='col-12 table-text d-flex justify-content-center align-items-center'> ";
                    contenido += "   <input id='" + nombreNo + "No' name='" + nombreNo + "' type='radio' value='0'  onclick='limpiaAsignaExposicionNo(" + countRegistroNo + ");' />";
                    contenido += "</div> ";
                    countRegistroNo = countRegistroNo + 1;
                }
                contenido += "   </div>";

                //Obtengo tiempo exposición
                contenido += "    <div class='col-5 p-0'>";
                contenido += "      <div class='d-flex align-items-center justify-content-center text-center col-12 table-title colorWhite'>";
                contenido += "              Tiempo de exposición";
                contenido += "         </div> ";
                for (int x = 0; x < lstCatAgentesDet.Count; x++)
                {
                    string nombreTiempo = lstCatAgentesDet[x].DesCatAgenteDet.Replace(" ", "").Replace("Á", "A").Replace("É", "E").Replace("Í", "I").Replace("Ó", "O").Replace("Ú", "U").Replace("á", "a").Replace("é", "e").Replace("í", "i").Replace("ó", "o").Replace("ú", "u");

                    contenido += " <div class='d-flex justify-content-center'>";
                    contenido += "  <div class='col-6 table-text d-flex justify-content-center align-items-center'> ";
                    contenido += "    <input id='" + nombreTiempo + "Anios' class='col-md-8 col-lg-6 form-control campos_importantes'  maxlength='50' placeholder='años'>";
                    contenido += "  </div>";
                    contenido += "  <div class='col-6 table-text d-flex justify-content-center align-items-center'>";
                    contenido += "   <input id='" + nombreTiempo + "Hora' class='col-md-8 col-lg-6 form-control campos_importantes'  maxlength='50' placeholder='hrs'>";
                    contenido += "  </div> ";
                    contenido += "</div> ";
                }
                contenido += "   </div>";

                //Obtengo Uso EPP
                contenido += "    <div class='col-auto p-0'>";
                contenido += "      <div class='d-flex align-items-center justify-content-center text-center col-12 table-title colorWhite'>";
                contenido += "             Uso EPP";
                contenido += "         </div> ";
                for (int x = 0; x < lstCatAgentesDet.Count; x++)
                {
                    string nombreEpp = lstCatAgentesDet[x].DesCatAgenteDet.Replace(" ", "").Replace("Á", "A").Replace("É", "E").Replace("Í", "I").Replace("Ó", "O").Replace("Ú", "U").Replace("á", "a").Replace("é", "e").Replace("í", "i").Replace("ó", "o").Replace("ú", "u");

                    contenido += "<div class='col-12 table-text d-flex justify-content-center align-items-center'> ";
                    contenido += "   <input id='" + nombreEpp + "Epp' name='" + nombreEpp + "Epp' type='checkbox' > ";
                    contenido += "</div> ";
                }
                contenido += "   </div>";


                //Obtengo Vigilancia médica
                contenido += "    <div class='col-auto p-0'>";
                contenido += "      <div class='d-flex align-items-center justify-content-center text-center col-12 table-title colorWhite'>";
                contenido += "             Vigilancia Médica";
                contenido += "         </div> ";
                for (int x = 0; x < lstCatAgentesDet.Count; x++)
                {
                    string nombreVigilancia = lstCatAgentesDet[x].DesCatAgenteDet.Replace(" ", "").Replace("Á", "A").Replace("É", "E").Replace("Í", "I").Replace("Ó", "O").Replace("Ú", "U").Replace("á", "a").Replace("é", "e").Replace("í", "i").Replace("ó", "o").Replace("ú", "u");

                    contenido += "<div class='col-12 table-text d-flex justify-content-center align-items-center'> ";
                    contenido += "   <input id='" + nombreVigilancia + "VigMe' name='" + nombreVigilancia + "VigMe' type='checkbox'> ";
                    contenido += "</div> ";
                }
                contenido += "   </div>";
                contenido += " </div>";
            }

            contenido += @" <div class='col - 12 spaceForm subTitle'>
                              <p> Actividades extralaborales </p>      
                            </div>
                            <div class='d-flex col-12 col-lg-9 col-xl-10 p-0 m-xl-auto'>
                               <div class='form-group col-12 col-md-8 col-lg-4'>
                                 <input class='form-control campos_importantes' maxlength='100' id='IdActividadesExtralaborales' />
                               </div>
                            </div>";

            return contenido;
        }

        /// <summary>
        /// Obtiene la informacion de antecedentes familiares
        /// </summary>
        /// <returns>html con los antecedentes familiares</returns>
        [WebMethod(EnableSession = true)]
        public string HistoriaFamiliarAntecedentes()
        {
            string informacion = string.Empty;
            List<EntCatAntecedentesFamiliares> lstCatAgentesDet = new BusAntecedentesFamiliares().ListaAntecedentesFamiliares();


            informacion += "  <div class='contorno_formulario p-0 col-12'>";
            informacion += " <div class='tabla-overflow d-flex col-12 col-lg-9 col-xl-11 p-0 m-xl-auto'>";
            //Antecedente
            informacion += "  <div class='col-auto p-0 tabla-overflow-title'>";
            informacion += " <div class='d-flex align-items-center justify-content-center text-center col-12 table-title colorWhite'> Antecedente </div> ";
            for (int i = 0; i < lstCatAgentesDet.Count; i++)
            {
                informacion += "  <div class='table-text-b1 col-12 table-text d-flex align-items-center'> " + lstCatAgentesDet[i].DescCaAntecedentesFamiliares + "  </div>";

            }
            informacion += " </div>";

            //Abuelos
            informacion += "  <div class='col-auto col-md-1 p-0'>";
            informacion += " <div class='d-flex align-items-center justify-content-center text-center col-12 table-title colorWhite'> Abuelos </div> ";
            for (int i = 0; i < lstCatAgentesDet.Count; i++)
            {
                string nombreAbuelo = lstCatAgentesDet[i].DescCaAntecedentesFamiliares.Replace("/", "").Replace(" ", "").Replace("Á", "A").Replace("É", "E").Replace("Í", "I").Replace("Ó", "O").Replace("Ú", "U").Replace("á", "a").Replace("é", "e").Replace("í", "i").Replace("ó", "o").Replace("ú", "u");

                informacion += "  <div class='table-text-b1 col-12 table-text d-flex align-items-center'> ";
                informacion += "<input id='" + nombreAbuelo + "Abuelo' type='checkbox' name='" + nombreAbuelo + "Abuelo'> ";
                informacion += "</div>";
            }
            informacion += "</div>";

            //Padres
            informacion += "  <div class='col-auto col-md-1 p-0'>";
            informacion += " <div class='d-flex align-items-center justify-content-center text-center col-12 table-title colorWhite'> Padres </div> ";
            for (int i = 0; i < lstCatAgentesDet.Count; i++)
            {
                string nombrePadres = lstCatAgentesDet[i].DescCaAntecedentesFamiliares.Replace("/", "").Replace(" ", "").Replace("Á", "A").Replace("É", "E").Replace("Í", "I").Replace("Ó", "O").Replace("Ú", "U").Replace("á", "a").Replace("é", "e").Replace("í", "i").Replace("ó", "o").Replace("ú", "u");

                informacion += "  <div class='table-text-b1 col-12 table-text d-flex align-items-center'> ";
                informacion += "<input id='" + nombrePadres + "Padre' type='checkbox' name='" + nombrePadres + "Padre'> ";
                informacion += "</div>";
            }
            informacion += "</div>";

            //Hermanos
            informacion += "  <div class='col-auto col-md-1 p-0'>";
            informacion += " <div class='d-flex align-items-center justify-content-center text-center col-12 table-title colorWhite'> Hermanos </div> ";
            for (int i = 0; i < lstCatAgentesDet.Count; i++)
            {
                string nombreHermanos = lstCatAgentesDet[i].DescCaAntecedentesFamiliares.Replace("/", "").Replace(" ", "").Replace("Á", "A").Replace("É", "E").Replace("Í", "I").Replace("Ó", "O").Replace("Ú", "U").Replace("á", "a").Replace("é", "e").Replace("í", "i").Replace("ó", "o").Replace("ú", "u");

                informacion += "  <div class='table-text-b1 col-12 table-text d-flex align-items-center'> ";
                informacion += "<input id='" + nombreHermanos + "Hermano' type='checkbox' name='" + nombreHermanos + "Hermano'> ";
                informacion += "</div>";
            }
            informacion += "</div>";

            //Hijos
            informacion += "  <div class='col-auto col-md-1 p-0'>";
            informacion += " <div class='d-flex align-items-center justify-content-center text-center col-12 table-title colorWhite'> Hijo </div> ";
            for (int i = 0; i < lstCatAgentesDet.Count; i++)
            {
                string nombreHijos = lstCatAgentesDet[i].DescCaAntecedentesFamiliares.Replace("/", "").Replace(" ", "").Replace("Á", "A").Replace("É", "E").Replace("Í", "I").Replace("Ó", "O").Replace("Ú", "U").Replace("á", "a").Replace("é", "e").Replace("í", "i").Replace("ó", "o").Replace("ú", "u");

                informacion += "  <div class='table-text-b1 col-12 table-text d-flex align-items-center'> ";
                informacion += "<input id='" + nombreHijos + "Hijo' type='checkbox' name='" + nombreHijos + "Hijo'> ";
                informacion += "</div>";
            }
            informacion += "</div>";

            //Otros
            informacion += "  <div class='col-3 p-0'>";
            informacion += " <div class='d-flex align-items-center justify-content-center text-center col-12 table-title colorWhite'>   Otros<br>(especificar) </div> ";
            for (int i = 0; i < lstCatAgentesDet.Count; i++)
            {
                string nombreOtros = lstCatAgentesDet[i].DescCaAntecedentesFamiliares.Replace("/", "").Replace(" ", "").Replace("Á", "A").Replace("É", "E").Replace("Í", "I").Replace("Ó", "O").Replace("Ú", "U").Replace("á", "a").Replace("é", "e").Replace("í", "i").Replace("ó", "o").Replace("ú", "u");

                informacion += "  <div class='col-12 table-text d-flex justify-content-center align-items-center'> ";
                informacion += "<input class='form-control col-md-10' id='" + nombreOtros + "Otros' type='text' maxlength='500' name='" + nombreOtros + "Otros'> ";
                informacion += "</div>";
            }
            informacion += "</div>";

            //Comentarios
            informacion += "   <div class='col-3 p-0'>";
            informacion += " <div class='d-flex align-items-center justify-content-center text-center col-12 table-title colorWhite'>  Comentarios </div> ";
            for (int i = 0; i < lstCatAgentesDet.Count; i++)
            {
                string nombreComentario = lstCatAgentesDet[i].DescCaAntecedentesFamiliares.Replace("/", "").Replace(" ", "").Replace("Á", "A").Replace("É", "E").Replace("Í", "I").Replace("Ó", "O").Replace("Ú", "U").Replace("á", "a").Replace("é", "e").Replace("í", "i").Replace("ó", "o").Replace("ú", "u");

                informacion += "  <div class='col-12 table-text d-flex justify-content-center align-items-center'> ";
                informacion += "<input class='form-control col-md-10' id='" + nombreComentario + "Comentario' type='text' maxlength='500' name='" + nombreComentario + "Comentario'> ";
                informacion += "</div>";
            }
            informacion += "</div>";


            informacion += "</div>";
            informacion += " </div>";

            return informacion;
        }

        /// <summary>
        /// Obtiene la informacion de signois y sintomas
        /// </summary>
        /// <returns>html con los signos y sintomas</returns>
        [WebMethod(EnableSession = true)]
        public string SignosSintomasEnfermedad()
        {
            string informacion = string.Empty;
            int count = 1;
            List<EntCatSignosySintomas> ListaLLena = new BusSignosySintomas().ListadeSignos();

            for (int i = 0; i < ListaLLena.Count; i++)
            {
                string nombresintoma = ListaLLena[i].DescCatAparatosSistemas.Replace("/", "").Replace(" ", "").Replace("Á", "A").Replace("É", "E").Replace("Í", "I").Replace("Ó", "O").Replace("Ú", "U").Replace("á", "a").Replace("é", "e").Replace("í", "i").Replace("ó", "o").Replace("ú", "u");


                informacion += " <div class='spaceForm col-12 col-md-3 box'>";
                informacion += "   <div class='col-12 subTitle'>  <p>" + ListaLLena[i].DescCatAparatosSistemas + "</p> </div>";
                informacion += "  <div>";
                informacion += "  <div class='col-12 form-group'>";
                informacion += "   <label>Signo o síntoma:</label>";
                informacion += "   <input id='" + nombresintoma + "SignoSintoma' class='form-control campos_importantes' maxlength='500' type='text'>";
                informacion += "  </div>";
                informacion += "   <div class='col-12 form-group'>";
                informacion += "   <label>Tiempo de evolución:</label>";
                informacion += "  <input id='" + nombresintoma + "TiempoEvolucion' class='form-control campos_importantes' maxlength='500' type='text'>";
                informacion += "  </div> ";
                informacion += "   <div class='col-12 form-group'>";
                informacion += "  <label>Observaciones:</label>";
                informacion += "  <textarea id='" + nombresintoma + "ObservacionesSignoSintoma' class='form-control campos_importantes' maxlength='500'></textarea>";
                informacion += "   </div>";
                informacion += " </div>";
                informacion += " </div>";

                if (count == 3)
                {
                    informacion += "<div class='col-12'></div>";
                    count = 0;
                }
                count++;
            }


            return informacion;
        }

        /// <summary>
        /// Obtiene la informacion de exploración fisica
        /// </summary>
        /// <returns>html con la exploración física</returns>
        [WebMethod(EnableSession = true)]
        public string ExploracionFisica()
        {
            string informacion = string.Empty;
            int count = 1;
            List<EntCatExploracionFisicas> ListaLLena = new BusExploracionFisica().ListaFisico();
            for (int i = 0; i < ListaLLena.Count; i++)
            {
                string nombreFisicoA = ListaLLena[i].DescCatExploracionFisica.Replace("/", "").Replace(" ", "").Replace("Á", "A").Replace("É", "E").Replace("Í", "I").Replace("Ó", "O").Replace("Ú", "U").Replace("á", "a").Replace("é", "e").Replace("í", "i").Replace("ó", "o").Replace("ú", "u");


                informacion += "<div class='spaceForm col-12 col-md-3 box'>";
                informacion += " <div class='col-12 subTitle'><p> " + ListaLLena[i].DescCatExploracionFisica + " </p> </div>";
                informacion += "  <div>";
                informacion += "    <div class='col-12 form-group'>";
                informacion += "      <label>Hallazgos:</label>";
                informacion += "      <input id='" + nombreFisicoA + "Hallazgos' class='form-control campos_importantes' maxlength='500' type='text'>";
                informacion += "    </div>";
                informacion += "    <div class='col-12 form-group'>";
                informacion += "     <label>Observaciones:</label>";
                informacion += "     <textarea id='" + nombreFisicoA + "ObservacionesFisico' class='form-control campos_importantes' maxlength='500'></textarea>";
                informacion += "    </div>";
                informacion += "  </div>";
                informacion += "</div>";

                if (count == 3)
                {
                    informacion += "<div class='col-12'></div>";
                    count = 0;
                }
                count++;
            }

            List<EntCatExploracionFisicaOjos> ListaOjos = new BusExploracionFisica().ListaFisicoOjos();

            for (int i = 0; i < ListaOjos.Count; i++)
            {
                string nombreOjos = ListaOjos[i].DescCatExploracionFisicaOjos.Replace("/", "").Replace(" ", "").Replace("Á", "A").Replace("É", "E").Replace("Í", "I").Replace("Ó", "O").Replace("Ú", "U").Replace("á", "a").Replace("é", "e").Replace("í", "i").Replace("ó", "o").Replace("ú", "u");

                informacion += "<div class='spaceForm col-12 col-md-5 box'>";
                informacion += "    <div class='col-12 subTitle'>";
                informacion += "      <p>" + ListaOjos[i].DescCatExploracionFisicaOjos + "</p>";
                informacion += "    </div>";
                informacion += "    <div class='d-flex flex-wrap'>";
                informacion += "      <div class='col-6 form-group'>";
                informacion += "         <label>Sin lentes:</label>";
                informacion += "         <input  id='" + nombreOjos + "SinLentes' class='form-control campos_importantes' maxlength='500' type='text'>";
                informacion += "      </div>";
                informacion += "      <div class='col-6 form-group'>";
                informacion += "         <label>Campo visual:</label>";
                informacion += "         <input  id='" + nombreOjos + "CampoVisual' class='form-control campos_importantes' maxlength='500' type='text'>";
                informacion += "      </div>";
                informacion += "      <div class='col-6 form-group'>";
                informacion += "        <label>Corregido:</label>";
                informacion += "        <input  id='" + nombreOjos + "Correguido' class='form-control campos_importantes' maxlength='500' type='text'>";
                informacion += "      </div>";
                informacion += "      <div class='col-6 form-group'>";
                informacion += "         <label>V.cromática:</label>";
                informacion += "         <input  id='" + nombreOjos + "VCromatica' class='form-control campos_importantes' maxlength='500' type='text'>";
                informacion += "      </div>";
                informacion += "    </div>";
                informacion += "</div> ";
            }
            return informacion;
        }

        #endregion

        #region LLenado Catalogos
        [WebMethod(EnableSession = true)]
        public List<EntCaracteristicasCompatibilidadHistoriaClinica> LlenarDdlCompatibilidad()
        {
            return new BusConclucionesHistoriaClinica().ListaCaracteristicas();

        }

        [WebMethod(EnableSession = true)]
        public List<EntCatTabaquismoAnosHabito> LlenarDdlTabaquismo()
        {
            return new BusAntecedentesPersonalesNoPatologicos().lstCatTabaquismoAnos();

        }

        [WebMethod(EnableSession = true)]
        public List<EntCatTabaquismoExfumador> LlenarDdlExfumador()
        {
            return new BusAntecedentesPersonalesNoPatologicos().lstCatTabaquismoEx();

        }

        [WebMethod(EnableSession = true)]
        public List<EntCatEstadoCivil> LlenarDdlEstadoCivil()
        {
            return new BusCatEstadoCivil().ObtenerEntCatEstadoCivil();

        }

        [WebMethod(EnableSession = true)]
        public List<EntCatEscolaridades> LlenarDdlEscolaridad()
        {
            return new BusCatEscolaridades().ObtenerCatEscolaridades();

        }
        [WebMethod(EnableSession = true)]
        public List<EntCatGradoSalud> LlenarDdlGradoSalud()
        {
            return new BusConclucionesHistoriaClinica().ListaGradoSalud();


        }

        [WebMethod(EnableSession = true)]
        public List<EntCatGradoSalud> LlenarDdlSubGrupoSalud()
        {
            return new BusConclucionesHistoriaClinica().ListaSubGradoSalud();


        }

        [WebMethod(EnableSession = true)]
        public List<EntCatGradoSaludPordiagnostico> LlenarDdlResultadoClinico()
        {
            return new BusConclucionesHistoriaClinica().ListaGradoSaludDiag();

        }

        [WebMethod(EnableSession = true)]
        public List<EntCatResultadosCompatibilidadHistoriaClinica> LlenarDdlResultados()
        {
            return new BusConclucionesHistoriaClinica().ListaResultado();
        }

        #endregion


        /// <summary>
        /// servicio que elimina la session del colaborador cargado
        /// </summary>
        /// <returns>Regres al entidad del colaborador vacia</returns>
        [WebMethod(EnableSession = true)]
        public EntEmpleado limpiaFichaIdentificacionColaborador()
        {
            EntEmpleado usuario = new EntEmpleado();

            Session.Remove("ListaColaborador");
            usuario.IdEmpleado = 0;
            Session["ListaColaborador"] = null;
            return usuario;
        }


        /// <summary>
        /// Servicio para obtener la información del staf(Medico,nutriologo,entrenador, administrador ,etc)
        /// </summary>
        /// <returns>Entidad del staff</returns>
        [WebMethod(EnableSession = true)]
        public EntAccesoUsuarios getInfoGeneralStaff()
        {
            EntAccesoUsuarios EntMedico = new EntAccesoUsuarios();
            if (Session["UsuarioEmpleado"] != null)
            {
                EntMedico = (EntAccesoUsuarios)Session["UsuarioEmpleado"];
            }
            else
            {
                EntMedico.Empleado.IdEmpleado = 0;
            }
            return EntMedico;
        }


        /// <summary>
        /// Servicio que registra la historia clinica de un colaborador
        /// </summary>
        /// <param name="fichaIdentificacion">Arreglo de string que contiene la informacion de ficha de identificación</param>
        /// <param name="historialLaboralPreguntas"></param>
        /// <param name="historialLaboralActividad"></param>
        /// <param name="historialLaboralExposicion"></param>
        /// <param name="historiaFamiliarAntecedentes"></param>
        /// <param name="historiaPersonalAntecedentes"></param>
        /// <param name="historiaPersonalDatosClinicos"></param>
        /// <param name="historiaPersonalGinecoObstetrico"></param>
        /// <param name="incapacidadesRiesgo"></param>
        /// <param name="incapacidadesEnfermedad"></param>
        /// <param name="signosSintoma"></param>
        /// <param name="ExploracionFisica"></param>
        /// <param name="ExploracionFisicaCuerpos"></param>
        /// <param name="ExploracionFisicaOjos"></param>
        /// <param name="Auxiliares"></param>
        /// <param name="Conclusiones"></param>
        /// <param name="idHistoria">Contiene el Id de historia clinica 0= nuevo ingreso , diferente a 0 ya existe la historia</param>
        /// <returns>Regresa el id asignado en la historia clínica</returns>
        [WebMethod(EnableSession = true)]

        public int ingresaHistoriaClinica(string[] fichaIdentificacion, string[] historialLaboralPreguntas, object[] historialLaboralActividad, object[] historialLaboralExposicion, object[] historiaFamiliarAntecedentes, object[] historiaPersonalAntecedentes,
            string[] historiaPersonalDatosClinicos, string[] historiaPersonalGinecoObstetrico, object[] incapacidadesRiesgo, object[] incapacidadesEnfermedad, object[] signosSintoma, object[] ExploracionFisica, object[] ExploracionFisicaCuerpos, object[] ExploracionFisicaOjos, object[] Auxiliares, string[] Conclusiones, int idHistoria, int idTerminaHistoria)
        {
            int idHistoriaClinica = 0;
            int regresoIdEmpleado = 0;
            int LineasAfectadas = 0;
            string txtFechaRealizacion = fichaIdentificacion[1];
            EntEmpleado entEmpleadoHistoria = (EntEmpleado)Session["ListaColaborador"];
            regresoIdEmpleado = int.Parse(entEmpleadoHistoria.IdEmpleado.ToString());
            int ExisteRegistro = (idHistoria == 0) ? new BusHitoriaClinica().DatosFechaHistoria(regresoIdEmpleado, txtFechaRealizacion) : 0;
            if (ExisteRegistro == 0)
            {

                //Ficha de identificación
                #region fichaIdentificacion

                EntHistoriaClinica Historia = new EntHistoriaClinica();
                Historia.IdEmpleado = regresoIdEmpleado.ToString();
                Historia.FechaHistoriaClinica = Convert.ToDateTime(txtFechaRealizacion);
                Historia.TipoHistoriaClinica = new EntHistoriaClinicaTipos();
                Historia.TipoHistoriaClinica.idTipoHistoriaClinica = Convert.ToInt32(fichaIdentificacion[0]);
                Historia.IdTerminaHistoria = idTerminaHistoria;
                EntAccesoUsuarios EntMedico = (EntAccesoUsuarios)Session["UsuarioEmpleado"];

                Historia.Staff = new EntEmpleado();
                Historia.Staff.IdEmpleado = EntMedico.Empleado.IdEmpleado;
                //Inserta tb_HistoriaClinica regresa el id de historia clinica
                idHistoriaClinica = (idHistoria == 0) ? new BusHitoriaClinica().InsertarHistoriaClinica(Historia) : new BusHitoriaClinica().updateHistoriaClinica(Historia, idHistoria);
                #endregion

                //Historia laboral
                #region historialLaboralPreguntas

                List<EntRespuestasPreguntasHistoriaClinica> listaRespuesta1 = new List<EntRespuestasPreguntasHistoriaClinica>();
                EntRespuestasPreguntasHistoriaClinica entRespuesta1 = new EntRespuestasPreguntasHistoriaClinica();
                entRespuesta1.PreguntaSeccion = new EntPreguntasSeccionHistoriaClinica();
                entRespuesta1.PreguntaSeccion.IdPreguntaSeccion = 1;
                entRespuesta1.DetalleRespuesta = historialLaboralPreguntas[0].ToString();
                listaRespuesta1.Add(entRespuesta1);
                //Inserta respuesta ¿Edad de inicio de actividad laboral (Formal o informalmente)?
                LineasAfectadas = (idHistoria == 0) ? new BusAntecedentesLaborales().InsertarRespuestasHistoriaClinica(listaRespuesta1, idHistoriaClinica) : new BusAntecedentesLaborales().UpdateRespuestasHistoriaClinica(listaRespuesta1, idHistoria); ;

                List<EntRespuestasPreguntasHistoriaClinica> listaRespuesta2 = new List<EntRespuestasPreguntasHistoriaClinica>();
                EntRespuestasPreguntasHistoriaClinica entRespuesta2 = new EntRespuestasPreguntasHistoriaClinica();
                entRespuesta2.PreguntaSeccion = new EntPreguntasSeccionHistoriaClinica();
                entRespuesta2.PreguntaSeccion.IdPreguntaSeccion = 2;
                entRespuesta2.DetalleRespuesta = historialLaboralPreguntas[1].ToString();
                listaRespuesta2.Add(entRespuesta2);
                //Inserta respuesta Actividades Extralaborales
                LineasAfectadas = (idHistoria == 0) ? new BusAntecedentesLaborales().InsertarRespuestasHistoriaClinica(listaRespuesta2, idHistoriaClinica) : new BusAntecedentesLaborales().UpdateRespuestasHistoriaClinica(listaRespuesta2, idHistoria); ;


                #endregion

                #region historialLaboralActividad

                List<EntAntecedentesLaborales> listaActividadLaboral = new List<EntAntecedentesLaborales>();
                for (int i = 0; i < historialLaboralActividad.Length; i++)
                {
                    var objAntecedente = (object[])historialLaboralActividad[i];
                    if (!string.IsNullOrEmpty(objAntecedente.ToList()[0].ToString()) && !string.IsNullOrEmpty(objAntecedente.ToList()[1].ToString()) && !string.IsNullOrEmpty(objAntecedente.ToList()[2].ToString()) && !string.IsNullOrEmpty(objAntecedente.ToList()[3].ToString()))
                    {
                        EntAntecedentesLaborales antecedentes = new EntAntecedentesLaborales();
                        antecedentes.EmpresaAntecedenteLaboral = objAntecedente.ToList()[0].ToString();
                        antecedentes.PuestoEmpresaAntecedenteLaboral = objAntecedente.ToList()[1].ToString();
                        antecedentes.DuracionPustoAntecedenteLaboral = objAntecedente.ToList()[2].ToString();
                        antecedentes.AntecedenteRTEP = objAntecedente.ToList()[3].ToString();
                        antecedentes.IdEmpleado = regresoIdEmpleado;
                        listaActividadLaboral.Add(antecedentes);
                    }
                }
                //Inserta historial de actividades laborares
                LineasAfectadas = (listaActividadLaboral.Count != 0) ? new BusAntecedentesLaborales().InsertarAntecedentesLaborales(listaActividadLaboral, regresoIdEmpleado) : new BusAntecedentesLaborales().InsertarAntecedentesLaboralesSinInfo(regresoIdEmpleado);


                #endregion

                #region historialLaboralExposicion
                //Agente exposición
                List<EntAgentesExposicion> listaAgenteTrabajo = new List<EntAgentesExposicion>();
                List<EntCatAgentesExposicionDet> listaAgente = new BusAgentesExposicion().LlenarTablaAgentesTrabajo();//obtiene todos los agentes

                for (int i = 0; i < historialLaboralExposicion.Length; i++)
                {
                    var objExposicion = (object[])historialLaboralExposicion[i];
                    EntAgentesExposicion entAgenteTrabajo = new EntAgentesExposicion();
                    entAgenteTrabajo.CatAgenteDetalle = new EntCatAgentesExposicionDet();
                    entAgenteTrabajo.CatAgenteDetalle.IdCatAgenteDet = Convert.ToInt32(listaAgente[i].IdCatAgenteDet);
                    entAgenteTrabajo.ExposicionAgente = (objExposicion.ToList()[0].ToString() == "0") ? false : true;
                    entAgenteTrabajo.TiempoExposicionAgente = objExposicion.ToList()[1].ToString() + "-" + objExposicion.ToList()[2].ToString();
                    entAgenteTrabajo.UsoEpp = Convert.ToBoolean(objExposicion.ToList()[3].ToString());
                    entAgenteTrabajo.VigilanciaMedica = Convert.ToBoolean(objExposicion.ToList()[4].ToString());
                    entAgenteTrabajo.IdEmpleado = regresoIdEmpleado;
                    entAgenteTrabajo.Fecha = Convert.ToDateTime(txtFechaRealizacion);
                    entAgenteTrabajo.IdHistoriaClinica = (idHistoria == 0) ? idHistoriaClinica : idHistoria;
                    listaAgenteTrabajo.Add(entAgenteTrabajo);
                }

                //Inserta Exposición de agentes en el trabajo
                LineasAfectadas = (idHistoria == 0) ? new BusAgentesExposicion().InsertarAntecedentesExposicion(listaAgenteTrabajo) : new BusAgentesExposicion().UpdateAntecedentesExposicion(listaAgenteTrabajo);

                #endregion

                //Historia Familiar
                #region historiaFamiliarAntecedentes
                List<EntAntecedentesFamiliares> listaAntecedenteFamiliar = new List<EntAntecedentesFamiliares>();
                List<EntCatAntecedentesFamiliares> listaCatAntecedenteFamiliar = new BusAntecedentesFamiliares().ListaAntecedentesFamiliares();//obtiene lista de los antecedentes

                for (int i = 0; i < historiaFamiliarAntecedentes.Length; i++)
                {
                    var objFamiliar = (object[])historiaFamiliarAntecedentes[i];
                    EntAntecedentesFamiliares entAntecedenteFamiliar = new EntAntecedentesFamiliares();
                    entAntecedenteFamiliar.CatAntecedentesFamiliares = new EntCatAntecedentesFamiliares();
                    entAntecedenteFamiliar.CatAntecedentesFamiliares.IdCatAntecedentesFamiliares = Convert.ToInt32(listaCatAntecedenteFamiliar[i].IdCatAntecedentesFamiliares);
                    entAntecedenteFamiliar.Abuelos = Convert.ToBoolean(objFamiliar.ToList()[0].ToString());
                    entAntecedenteFamiliar.Padres = Convert.ToBoolean(objFamiliar.ToList()[1].ToString());
                    entAntecedenteFamiliar.Hermanos = Convert.ToBoolean(objFamiliar.ToList()[2].ToString());
                    entAntecedenteFamiliar.Hijos = Convert.ToBoolean(objFamiliar.ToList()[3].ToString());
                    entAntecedenteFamiliar.Otros = objFamiliar.ToList()[4].ToString();
                    entAntecedenteFamiliar.Comentarios = objFamiliar.ToList()[5].ToString();
                    entAntecedenteFamiliar.IdEmpleado = regresoIdEmpleado;


                    listaAntecedenteFamiliar.Add(entAntecedenteFamiliar);
                }
                //Inserta antecedentes familiares
                LineasAfectadas = new BusAntecedentesFamiliares().InsertarAntecedentesFamiliares(listaAntecedenteFamiliar, EntMedico.Empleado.IdEmpleado);

                #endregion

                //Historia personal
                #region historiaPersonalAntecedentes
                //antecedentes personales
                List<EntAntecedentesPersonalesPatologicos> listaAntecedentesPersonales = new List<EntAntecedentesPersonalesPatologicos>();
                List<EntCatAntecedentesPersonalesPatologicos> listaCatAntecedentesPersonales = new BusCatAntecedentesPersonalesPatologicos().ObtenerListaTablaPersonal(); //obtengo lista de antecedentes personales derecho

                int CountPersonal = 0;
                for (int i = 0; i < listaCatAntecedentesPersonales.Count; i++)
                {
                    var objPersonal = (object[])historiaPersonalAntecedentes[i];
                    EntAntecedentesPersonalesPatologicos entAntecentePersonales = new EntAntecedentesPersonalesPatologicos();
                    entAntecentePersonales.IdEmpleado = regresoIdEmpleado;
                    entAntecentePersonales.CatAntecedentesPersonalesPatologicos = new EntCatAntecedentesPersonalesPatologicos();
                    entAntecentePersonales.CatAntecedentesPersonalesPatologicos.IdCatAntecedentesPersonalesPatologicos = listaCatAntecedentesPersonales[i].IdCatAntecedentesPersonalesPatologicos;
                    entAntecentePersonales.PadecioAntecedentesPersonalesPatologicos = Convert.ToInt32(objPersonal.ToList()[0].ToString());
                    entAntecentePersonales.Comentarios = objPersonal.ToList()[1].ToString();
                    listaAntecedentesPersonales.Add(entAntecentePersonales);
                    CountPersonal = CountPersonal + 1;
                }

                List<EntCatAntecedentesPersonalesPatologicos> listaCatAntecedentesPersonalesOtros = new BusCatAntecedentesPersonalesPatologicos().ObtenerListaTablaPersonalMayor7();//obtengo lista de antecedentes personales izquierdo

                for (int i = 0; i < listaCatAntecedentesPersonalesOtros.Count; i++)
                {

                    var objPersonal = (object[])historiaPersonalAntecedentes[CountPersonal];
                    EntAntecedentesPersonalesPatologicos entAntecentePersonales = new EntAntecedentesPersonalesPatologicos();
                    entAntecentePersonales.IdEmpleado = regresoIdEmpleado;
                    entAntecentePersonales.CatAntecedentesPersonalesPatologicos = new EntCatAntecedentesPersonalesPatologicos();
                    entAntecentePersonales.CatAntecedentesPersonalesPatologicos.IdCatAntecedentesPersonalesPatologicos = listaCatAntecedentesPersonalesOtros[i].IdCatAntecedentesPersonalesPatologicos;
                    entAntecentePersonales.PadecioAntecedentesPersonalesPatologicos = Convert.ToInt32(objPersonal.ToList()[0].ToString());
                    entAntecentePersonales.Comentarios = objPersonal.ToList()[1].ToString();
                    listaAntecedentesPersonales.Add(entAntecentePersonales);
                    CountPersonal = CountPersonal + 1;
                }

                //Inserta Lista de antrecedentes personales
                LineasAfectadas = new BusCatAntecedentesPersonalesPatologicos().InsertarAntecedentesPatologicosMenor6(listaAntecedentesPersonales);

                #endregion

                #region historiaPersonalDatosClinicos
                //Datos clinicos 

                //Tipo de Sangre
                EntAntecedentesPersonalesNoPatologicos entAntecedentesSangre = new EntAntecedentesPersonalesNoPatologicos();
                entAntecedentesSangre.GrupoSanguineo = historiaPersonalDatosClinicos[0];
                entAntecedentesSangre.Transfusiones = Convert.ToInt32(historiaPersonalDatosClinicos[1]);
                entAntecedentesSangre.IdEmpleado = regresoIdEmpleado;
                entAntecedentesSangre.Fecha = Convert.ToDateTime(txtFechaRealizacion);

                LineasAfectadas = (idHistoria == 0) ? new BusAntecedentesPersonalesNoPatologicos().InserTipoSanguineo(entAntecedentesSangre) : new BusAntecedentesPersonalesNoPatologicos().updateTipoSanguineo(entAntecedentesSangre);


                //lesiones deportivas se cambio por  tomas algun medicamento
                EntLesionesDeportivas entMedicamentos = new EntLesionesDeportivas();
                entMedicamentos.PadeceLesion = int.Parse(historiaPersonalDatosClinicos[2]);
                entMedicamentos.DescripcionLesion = historiaPersonalDatosClinicos[3];
                entMedicamentos.Secuelas = "";
                entMedicamentos.IdEmpleado = regresoIdEmpleado;
                entMedicamentos.Fecha = Convert.ToDateTime(txtFechaRealizacion);

                LineasAfectadas = (idHistoria == 0) ? new BusLesionesDeportivas().InsertLesionDeportiva(entMedicamentos) : new BusLesionesDeportivas().updateLesionDeportiva1(entMedicamentos); ;

                //Tabaquismo
                EntTabaquismo entTabaquismo = new EntTabaquismo();
                entTabaquismo.Fuma = Convert.ToInt32(historiaPersonalDatosClinicos[4]);
                entTabaquismo.NumeroCigarrosDia = (historiaPersonalDatosClinicos[5] == "") ? 0 : Convert.ToInt32(historiaPersonalDatosClinicos[5]);
                entTabaquismo.AniosHabito = (historiaPersonalDatosClinicos[5] == "") ? 0 : Convert.ToDecimal(historiaPersonalDatosClinicos[6]);
                entTabaquismo.IndiceTabaquico = (historiaPersonalDatosClinicos[7] == "") ? 0 : Convert.ToDecimal(historiaPersonalDatosClinicos[7]);
                entTabaquismo.CatTabaquismoExfumador = new EntCatTabaquismoExfumador();
                entTabaquismo.CatTabaquismoExfumador.IdCatTabaquismoExfumador = Convert.ToInt32(historiaPersonalDatosClinicos[8]);
                entTabaquismo.IdEmpleado = regresoIdEmpleado;
                entTabaquismo.Fecha = Convert.ToDateTime(txtFechaRealizacion);

                LineasAfectadas = (idHistoria == 0) ? new BusAntecedentesPersonalesNoPatologicos().InsertTabaquismo(entTabaquismo) : new BusAntecedentesPersonalesNoPatologicos().updateTabaquismo(entTabaquismo);


                //Alcoholismo
                EntAlcoholismo entAlcohol = new EntAlcoholismo();
                entAlcohol.ConsumeBebidasAlcoholicas = Convert.ToInt32(historiaPersonalDatosClinicos[9]);
                entAlcohol.Frecuencia = historiaPersonalDatosClinicos[10];
                entAlcohol.IdEmpleado = regresoIdEmpleado;
                entAlcohol.Fecha = Convert.ToDateTime(txtFechaRealizacion);

                LineasAfectadas = (idHistoria == 0) ? new BusAntecedentesPersonalesNoPatologicos().InsertAlcoholismo(entAlcohol) : new BusAntecedentesPersonalesNoPatologicos().updateAlcoholismo(entAlcohol);


                //DrogasFarmacos
                EntDrogasFarmacos entDrogas = new EntDrogasFarmacos();
                entDrogas.ConsumaDrogasFarmacos = Convert.ToInt32(historiaPersonalDatosClinicos[11]);
                entDrogas.TipoDrogasFarmacos = historiaPersonalDatosClinicos[12];
                entDrogas.TiempoDrogasFarmacos = historiaPersonalDatosClinicos[13];
                entDrogas.IdEmpleado = regresoIdEmpleado;
                entDrogas.Fecha = Convert.ToDateTime(txtFechaRealizacion);

                LineasAfectadas = (idHistoria == 0) ? new BusAntecedentesPersonalesNoPatologicos().InsertDrogas(entDrogas) : new BusAntecedentesPersonalesNoPatologicos().updateDrogas(entDrogas); ;

                //HabitosEjercios
                EntHabitosEjercicio entEjercicio = new EntHabitosEjercicio();
                entEjercicio.RealizaEjercicio = Convert.ToInt32(historiaPersonalDatosClinicos[20]);
                entEjercicio.Cual = historiaPersonalDatosClinicos[21];
                entEjercicio.Frecuencia = historiaPersonalDatosClinicos[22];
                entEjercicio.IdEmpleado = regresoIdEmpleado;
                entEjercicio.Fecha = Convert.ToDateTime(txtFechaRealizacion);

                LineasAfectadas = (idHistoria == 0) ? new BusAntecedentesPersonalesNoPatologicos().insertEjercicios(entEjercicio) : new BusAntecedentesPersonalesNoPatologicos().updateEjercicios(entEjercicio);

                //lesiones musco -esqueleticas
                EntCatLesionesMusculoEsqueleticas entCatLesiones = new EntCatLesionesMusculoEsqueleticas();
                entCatLesiones.Deporte = Convert.ToBoolean(historiaPersonalDatosClinicos[15].ToString());
                entCatLesiones.Hogar = Convert.ToBoolean(historiaPersonalDatosClinicos[16].ToString());
                entCatLesiones.Trabajo = Convert.ToBoolean(historiaPersonalDatosClinicos[17].ToString());
                entCatLesiones.Viapublica = Convert.ToBoolean(historiaPersonalDatosClinicos[18].ToString());
                entCatLesiones.IdEmpleado = regresoIdEmpleado;
                entCatLesiones.Fecha = Convert.ToDateTime(txtFechaRealizacion);

                LineasAfectadas = (idHistoria == 0) ? new BusAntecedentesPersonalesNoPatologicos().InsertCatLesiones(entCatLesiones) : new BusAntecedentesPersonalesNoPatologicos().updateCatLesiones(entCatLesiones);


                EntLesionesMusculoEsqueleticas entDetalleLesiones = new EntLesionesMusculoEsqueleticas();
                entDetalleLesiones.PadeceLesiones = Convert.ToInt32(historiaPersonalDatosClinicos[14]);
                entDetalleLesiones.TipoLesiones = new EntCatLesionesMusculoEsqueleticas();
                entDetalleLesiones.Observaciones = historiaPersonalDatosClinicos[23];
                entDetalleLesiones.Secuelas = historiaPersonalDatosClinicos[19];
                entDetalleLesiones.IdEmpleado = regresoIdEmpleado;
                entDetalleLesiones.Fecha = Convert.ToDateTime(txtFechaRealizacion);

                LineasAfectadas = (idHistoria == 0) ? new BusAntecedentesPersonalesNoPatologicos().InsertLesiones(entDetalleLesiones) : new BusAntecedentesPersonalesNoPatologicos().updateLesiones(entDetalleLesiones);


                #endregion

                #region historiaPersonalGinecoObstetrico
                //Gineobstreticos
                EntAntecedentesGinecoObstetricos entGineobstreticos = new EntAntecedentesGinecoObstetricos();
                entGineobstreticos.Menarquia = historiaPersonalGinecoObstetrico[0];
                entGineobstreticos.Ritmo = historiaPersonalGinecoObstetrico[1];
                entGineobstreticos.Dismenorrea = historiaPersonalGinecoObstetrico[2];
                entGineobstreticos.Incapacitante = historiaPersonalGinecoObstetrico[3];
                entGineobstreticos.Dias = historiaPersonalGinecoObstetrico[4];
                entGineobstreticos.FUR = historiaPersonalGinecoObstetrico[5];
                entGineobstreticos.Gestas = historiaPersonalGinecoObstetrico[6];
                entGineobstreticos.Partos = historiaPersonalGinecoObstetrico[7];
                entGineobstreticos.Cesareas = historiaPersonalGinecoObstetrico[8];
                entGineobstreticos.Abortos = historiaPersonalGinecoObstetrico[9];
                entGineobstreticos.Observaciones = historiaPersonalGinecoObstetrico[10];
                entGineobstreticos.IdEmpleado = regresoIdEmpleado;
                entGineobstreticos.Fecha = Convert.ToDateTime(txtFechaRealizacion);

                //Inserta Gineobstreticos
                LineasAfectadas = (idHistoria == 0) ? new BusAntecedentesPersonalesNoPatologicos().InsertGine(entGineobstreticos) : new BusAntecedentesPersonalesNoPatologicos().UpdateGine(entGineobstreticos);

                #endregion

                //Incapacidades
                #region Incapacidades - Riesgo trabajo - enfermedad general
                List<EntIncapacidades> listaIncapacidades = new List<EntIncapacidades>();
                List<EntCatIncapacidades> listaCatIncapacidades = new BusIncapacidades().lstBusCatIncapacidades();//obtengo la lista del catalogo 1.-Riesgo de trabajo - 2.-Enfermedad general

                for (int i = 0; i < incapacidadesRiesgo.Length; i++)
                {
                    var objRiesgo = (object[])incapacidadesRiesgo[i];

                    EntIncapacidades Incapacidades = new EntIncapacidades();
                    Incapacidades.CatIncapacidad = new EntCatIncapacidades();
                    Incapacidades.CatIncapacidad.IdCatIncapacidad = listaCatIncapacidades[0].IdCatIncapacidad;
                    Incapacidades.PadeceIncapacidad = int.Parse(objRiesgo.ToList()[0].ToString());
                    Incapacidades.IdEmpleado = regresoIdEmpleado;
                    Incapacidades.Fecha = Convert.ToDateTime(txtFechaRealizacion);
                    listaIncapacidades.Add(Incapacidades);
                }

                for (int i = 0; i < incapacidadesEnfermedad.Length; i++)
                {
                    var objEnfermedad = (object[])incapacidadesEnfermedad[i];
                    EntIncapacidades Incapacidades = new EntIncapacidades();
                    Incapacidades.CatIncapacidad = new EntCatIncapacidades();
                    Incapacidades.CatIncapacidad.IdCatIncapacidad = listaCatIncapacidades[1].IdCatIncapacidad;
                    Incapacidades.PadeceIncapacidad = int.Parse(objEnfermedad.ToList()[0].ToString());
                    Incapacidades.IdEmpleado = regresoIdEmpleado;
                    Incapacidades.Fecha = Convert.ToDateTime(txtFechaRealizacion);
                    listaIncapacidades.Add(Incapacidades);
                }

                //Inserta lista de incapacidades
                new BusIncapacidades().DeleteIncapcidadesPorFecha(regresoIdEmpleado, txtFechaRealizacion);
                LineasAfectadas = new BusIncapacidades().InsertIncapacidades(listaIncapacidades);


                //llena lista Riesgo trabajo 
                List<EntIncapacidades> listaIncapacidadesBusqueda = new BusIncapacidades().BusqudaIncapacidad(regresoIdEmpleado, txtFechaRealizacion, "1,2");
                List<EntIncapacidadDetalle> listaIncapacidadesDetalle = new List<EntIncapacidadDetalle>();
                int countIncapacidad = 0;
                for (int i = 0; i < incapacidadesRiesgo.Length; i++)
                {
                    var objRiesgo = (object[])incapacidadesRiesgo[i];
                    EntIncapacidadDetalle Inca = new EntIncapacidadDetalle();
                    Inca.Incapacidad = new EntIncapacidades();
                    Inca.Incapacidad.IdIncapacidad = (listaIncapacidadesBusqueda[countIncapacidad].IdIncapacidad = false ? 0 : listaIncapacidadesBusqueda[countIncapacidad].IdIncapacidad);
                    Inca.Diagnostico = objRiesgo.ToList()[1].ToString();
                    Inca.IPP_IPT_Invalidez = objRiesgo.ToList()[2].ToString();
                    Inca.Año = objRiesgo.ToList()[3].ToString();
                    Inca.Duracion = objRiesgo.ToList()[4].ToString();
                    Inca.DescEvolucion = objRiesgo.ToList()[5].ToString();
                    listaIncapacidadesDetalle.Add(Inca);
                    countIncapacidad = countIncapacidad + 1;
                }


                for (int i = 0; i < incapacidadesEnfermedad.Length; i++)
                {
                    var objEnfermedad = (object[])incapacidadesEnfermedad[i];
                    EntIncapacidadDetalle Inca = new EntIncapacidadDetalle();
                    Inca.Incapacidad = new EntIncapacidades();
                    Inca.Incapacidad.IdIncapacidad = (listaIncapacidadesBusqueda[countIncapacidad].IdIncapacidad = false ? 0 : listaIncapacidadesBusqueda[countIncapacidad].IdIncapacidad);
                    Inca.Diagnostico = objEnfermedad.ToList()[1].ToString();
                    Inca.IPP_IPT_Invalidez = objEnfermedad.ToList()[2].ToString();
                    Inca.Año = objEnfermedad.ToList()[3].ToString();
                    Inca.Duracion = objEnfermedad.ToList()[4].ToString();
                    Inca.DescEvolucion = objEnfermedad.ToList()[5].ToString();
                    listaIncapacidadesDetalle.Add(Inca);
                    countIncapacidad = countIncapacidad + 1;
                }

                //Inserta Lista detalle de incapacidades
                LineasAfectadas = new BusIncapacidades().InsertIncapacidadesDetalle(listaIncapacidadesDetalle);

                #endregion

                //signos y sintomas
                #region Signos y Sintomas - Enfermedad general
                List<EntAparatosSintomas> listaSintomas = new List<EntAparatosSintomas>();
                List<EntCatSignosySintomas> ListaLLena = new BusSignosySintomas().ListadeSignos();//obtengo la lista de los signos y sintomas

                for (int i = 0; i < ListaLLena.Count; i++)
                {
                    var objSintomas = (object[])signosSintoma[i];

                    EntAparatosSintomas Sintomas = new EntAparatosSintomas();

                    Sintomas.CatAparatoSistema = new EntCatSignosySintomas();
                    Sintomas.CatAparatoSistema.idCatAparatosSistemas = ListaLLena[i].idCatAparatosSistemas;
                    Sintomas.SignoSintoma = objSintomas.ToList()[0].ToString();
                    Sintomas.TiempoEvolucion = objSintomas.ToList()[1].ToString();
                    Sintomas.Observaciones = objSintomas.ToList()[2].ToString();
                    Sintomas.IdEmpleado = regresoIdEmpleado;
                    Sintomas.Fecha = Convert.ToDateTime(txtFechaRealizacion);

                    listaSintomas.Add(Sintomas);
                }


                LineasAfectadas = (idHistoria == 0) ? new BusSignosySintomas().InsertSintomas(listaSintomas) : new BusSignosySintomas().UpdateSintomas(listaSintomas);
                #endregion

                //exploracion fisica
                #region Exploracion Fisica - Exploración  ExploracionFisica
                // Somatometría
                var objSomatometria = (object[])ExploracionFisica[0];

                EntExploracionFisicaA entFisicaA = new EntExploracionFisicaA();
                entFisicaA.Peso = (objSomatometria.ToList()[0].ToString() == string.Empty ? 0 : Convert.ToDecimal(objSomatometria.ToList()[0].ToString()));
                entFisicaA.Talla = (objSomatometria.ToList()[1].ToString() == string.Empty ? 0 : Convert.ToDecimal(objSomatometria.ToList()[1].ToString()));
                entFisicaA.IMC = objSomatometria.ToList()[2].ToString();
                entFisicaA.TA = objSomatometria.ToList()[3].ToString();
                entFisicaA.FC = objSomatometria.ToList()[4].ToString();
                entFisicaA.FR = objSomatometria.ToList()[5].ToString();
                entFisicaA.Temperatura = objSomatometria.ToList()[6].ToString();
                entFisicaA.Sao2 = objSomatometria.ToList()[7].ToString();
                entFisicaA.EvaluacionIshihara = objSomatometria.ToList()[8].ToString();
                entFisicaA.IdEmpleado = regresoIdEmpleado;
                entFisicaA.Fecha = Convert.ToDateTime(txtFechaRealizacion);


                LineasAfectadas = (idHistoria == 0) ? new BusExploracionFisica().InsertExploracionA(entFisicaA) : new BusExploracionFisica().UpdatetExploracionA(entFisicaA);

                //Evaluacion fisica
                List<EntExploracionFisicaB> listatFisicoB = new List<EntExploracionFisicaB>();
                List<EntCatExploracionFisicas> listatFisica = new BusExploracionFisica().ListaFisico();//obtiene la lista 
                for (int i = 0; i < listatFisica.Count; i++)
                {
                    var objCuerpo = (object[])ExploracionFisicaCuerpos[i];

                    EntExploracionFisicaB FisicaB = new EntExploracionFisicaB();

                    FisicaB.ExplaracionB = new EntCatExploracionFisicas();
                    FisicaB.ExplaracionB.IdCatExploracionFisica = listatFisica[i].IdCatExploracionFisica;
                    FisicaB.Hallazgos = objCuerpo.ToList()[0].ToString();
                    FisicaB.Observaciones = objCuerpo.ToList()[1].ToString();

                    FisicaB.IdEmpleado = regresoIdEmpleado;
                    FisicaB.Fecha = Convert.ToDateTime(txtFechaRealizacion);
                    listatFisicoB.Add(FisicaB);
                }
                LineasAfectadas = (idHistoria == 0) ? new BusExploracionFisica().InsertExploracionB(listatFisicoB) : new BusExploracionFisica().UpdateExploracionB(listatFisicoB);

                //evaluación ojos
                List<EntExploracionFisicaOjos> listaOjos = new List<EntExploracionFisicaOjos>();
                List<EntCatExploracionFisicaOjos> listaCatOjos = new BusExploracionFisica().ListaFisicoOjos();//lista de ojos
                for (int i = 0; i < listaCatOjos.Count; i++)
                {
                    var objOjos = (object[])ExploracionFisicaOjos[i];

                    EntExploracionFisicaOjos Ojos = new EntExploracionFisicaOjos();

                    Ojos.ExploracionOjos = new EntCatExploracionFisicaOjos();
                    Ojos.ExploracionOjos.IdCatExploracionFisicaOjos = listaCatOjos[i].IdCatExploracionFisicaOjos;
                    Ojos.SinLentes = objOjos.ToList()[0].ToString();
                    Ojos.Corregido = objOjos.ToList()[1].ToString();
                    Ojos.CampoVisual = objOjos.ToList()[2].ToString();
                    Ojos.Vcromatica = objOjos.ToList()[3].ToString();
                    Ojos.IdEmpleado = regresoIdEmpleado;
                    Ojos.Fecha = Convert.ToDateTime(txtFechaRealizacion);

                    listaOjos.Add(Ojos);
                }

                LineasAfectadas = (idHistoria == 0) ? new BusExploracionFisica().InsertEmpOjos(listaOjos) : new BusExploracionFisica().UpdateEmpOjos(listaOjos);

                #endregion

                //Auxiliares Diagnosticos
                #region Auxiliares Diagnosticos - Gabinete - Laboratorio

                List<EntAuxiliaresDiagnosticos> lstAuxiliares = new List<EntAuxiliaresDiagnosticos>();
                List<EntCatAuxiliaresDiagnosticos> listaAux = new BusAuxiliaresDiagnosticos().listaAux();//obtengo lista de auxiliares diagnostico

                var objGabinete = (object[])Auxiliares[0];
                //Gabinete
                EntAuxiliaresDiagnosticos auxiliares = new EntAuxiliaresDiagnosticos();
                auxiliares.AuxDiagnostico = new EntCatAuxiliaresDiagnosticos();
                auxiliares.AuxDiagnostico.IdCatAuxDiagnostico = listaAux[0].IdCatAuxDiagnostico;
                auxiliares.Normal = objGabinete.ToList()[0].ToString();
                auxiliares.Hallazgos = objGabinete.ToList()[1].ToString();
                auxiliares.IdEmpleado = regresoIdEmpleado;
                auxiliares.Fecha = Convert.ToDateTime(txtFechaRealizacion);
                lstAuxiliares.Add(auxiliares);

                EntAuxiliaresDiagnosticos auxiliares1 = new EntAuxiliaresDiagnosticos();
                auxiliares1.AuxDiagnostico = new EntCatAuxiliaresDiagnosticos();
                auxiliares1.AuxDiagnostico.IdCatAuxDiagnostico = listaAux[1].IdCatAuxDiagnostico;
                auxiliares1.Normal = objGabinete.ToList()[2].ToString();
                auxiliares1.Hallazgos = objGabinete.ToList()[3].ToString();
                auxiliares1.IdEmpleado = regresoIdEmpleado;
                auxiliares1.Fecha = Convert.ToDateTime(txtFechaRealizacion);
                lstAuxiliares.Add(auxiliares1);

                EntAuxiliaresDiagnosticos auxiliares2 = new EntAuxiliaresDiagnosticos();
                auxiliares2.AuxDiagnostico = new EntCatAuxiliaresDiagnosticos();
                auxiliares2.AuxDiagnostico.IdCatAuxDiagnostico = listaAux[2].IdCatAuxDiagnostico;
                auxiliares2.Normal = objGabinete.ToList()[4].ToString();
                auxiliares2.Hallazgos = objGabinete.ToList()[5].ToString();
                auxiliares2.IdEmpleado = regresoIdEmpleado;
                auxiliares2.Fecha = Convert.ToDateTime(txtFechaRealizacion);
                lstAuxiliares.Add(auxiliares2);

                EntAuxiliaresDiagnosticos auxiliares3 = new EntAuxiliaresDiagnosticos();
                auxiliares3.AuxDiagnostico = new EntCatAuxiliaresDiagnosticos();
                auxiliares3.AuxDiagnostico.IdCatAuxDiagnostico = listaAux[3].IdCatAuxDiagnostico;
                auxiliares3.Normal = objGabinete.ToList()[6].ToString();
                auxiliares3.Hallazgos = objGabinete.ToList()[7].ToString();
                auxiliares3.IdEmpleado = regresoIdEmpleado;
                auxiliares3.Fecha = Convert.ToDateTime(txtFechaRealizacion);
                lstAuxiliares.Add(auxiliares3);

                EntAuxiliaresDiagnosticos auxiliares4 = new EntAuxiliaresDiagnosticos();
                auxiliares4.AuxDiagnostico = new EntCatAuxiliaresDiagnosticos();
                auxiliares4.AuxDiagnostico.IdCatAuxDiagnostico = listaAux[4].IdCatAuxDiagnostico;
                auxiliares4.Normal = objGabinete.ToList()[8].ToString();
                auxiliares4.Hallazgos = objGabinete.ToList()[9].ToString();
                auxiliares4.IdEmpleado = regresoIdEmpleado;
                auxiliares4.Fecha = Convert.ToDateTime(txtFechaRealizacion);
                lstAuxiliares.Add(auxiliares4);


                var objLaboratorio = (object[])Auxiliares[1];
                //Laboratorio
                EntAuxiliaresDiagnosticos auxiliares5 = new EntAuxiliaresDiagnosticos();
                auxiliares5.AuxDiagnostico = new EntCatAuxiliaresDiagnosticos();
                auxiliares5.AuxDiagnostico.IdCatAuxDiagnostico = listaAux[5].IdCatAuxDiagnostico;
                auxiliares5.Normal = objLaboratorio.ToList()[0].ToString();
                auxiliares5.Hallazgos = objLaboratorio.ToList()[1].ToString();
                auxiliares5.IdEmpleado = regresoIdEmpleado;
                auxiliares5.Fecha = Convert.ToDateTime(txtFechaRealizacion);
                lstAuxiliares.Add(auxiliares5);

                EntAuxiliaresDiagnosticos auxiliares6 = new EntAuxiliaresDiagnosticos();
                auxiliares6.AuxDiagnostico = new EntCatAuxiliaresDiagnosticos();
                auxiliares6.AuxDiagnostico.IdCatAuxDiagnostico = listaAux[6].IdCatAuxDiagnostico;
                auxiliares6.Normal = objLaboratorio.ToList()[2].ToString();
                auxiliares6.Hallazgos = objLaboratorio.ToList()[3].ToString();
                auxiliares6.IdEmpleado = regresoIdEmpleado;
                auxiliares6.Fecha = Convert.ToDateTime(txtFechaRealizacion);
                lstAuxiliares.Add(auxiliares6);

                EntAuxiliaresDiagnosticos auxiliares7 = new EntAuxiliaresDiagnosticos();
                auxiliares7.AuxDiagnostico = new EntCatAuxiliaresDiagnosticos();
                auxiliares7.AuxDiagnostico.IdCatAuxDiagnostico = listaAux[7].IdCatAuxDiagnostico;
                auxiliares7.Normal = objLaboratorio.ToList()[4].ToString();
                auxiliares7.Hallazgos = objLaboratorio.ToList()[5].ToString();
                auxiliares7.IdEmpleado = regresoIdEmpleado;
                auxiliares7.Fecha = Convert.ToDateTime(txtFechaRealizacion);
                lstAuxiliares.Add(auxiliares7);

                EntAuxiliaresDiagnosticos auxiliares8 = new EntAuxiliaresDiagnosticos();
                auxiliares8.AuxDiagnostico = new EntCatAuxiliaresDiagnosticos();
                auxiliares8.AuxDiagnostico.IdCatAuxDiagnostico = listaAux[8].IdCatAuxDiagnostico;
                auxiliares8.Normal = objLaboratorio.ToList()[6].ToString();
                auxiliares8.Hallazgos = objLaboratorio.ToList()[7].ToString();
                auxiliares8.IdEmpleado = regresoIdEmpleado;
                auxiliares8.Fecha = Convert.ToDateTime(txtFechaRealizacion);
                lstAuxiliares.Add(auxiliares8);

                //EntAuxiliaresDiagnosticos auxiliares9 = new EntAuxiliaresDiagnosticos();
                //auxiliares9.AuxDiagnostico = new EntCatAuxiliaresDiagnosticos();
                //auxiliares9.AuxDiagnostico.IdCatAuxDiagnostico = listaAux[9].IdCatAuxDiagnostico;
                //auxiliares9.Normal = objLaboratorio.ToList()[7].ToString();
                //auxiliares9.Hallazgos = objLaboratorio.ToList()[7].ToString();
                //auxiliares9.IdEmpleado = regresoIdEmpleado;
                //auxiliares9.Fecha = Convert.ToDateTime(txtFechaRealizacion);
                //lstAuxiliares.Add(auxiliares9);

                LineasAfectadas = (idHistoria == 0) ? new BusAuxiliaresDiagnosticos().InsertAuxiliares(lstAuxiliares) : new BusAuxiliaresDiagnosticos().UpdateAuxiliares(lstAuxiliares);

                //List<EntAuxiliaresDiagnosticoArchivo> ObjArchivo = new List<EntAuxiliaresDiagnosticoArchivo>();

                //string objArchivosGabinetes = AuxiliaresArchivo[0];//primera posición gabinete
                //if (objArchivosGabinetes != "")
                //{
                //    try
                //    {
                //        string[] splitArchivoGabinete = objArchivosGabinetes.Split(',');
                //        for (int i = 0; i < splitArchivoGabinete.Length; i++)
                //        {
                //            EntAuxiliaresDiagnosticoArchivo entArchivo = new EntAuxiliaresDiagnosticoArchivo();
                //            string[] adjuntoAuxiliar = splitArchivoGabinete[i].Split('|');
                //            entArchivo.Archivo = Convert.FromBase64String(adjuntoAuxiliar[0]);
                //            entArchivo.NombreArchivo = adjuntoAuxiliar[1].Split('.')[0];
                //            entArchivo.ExtensionArchivo = adjuntoAuxiliar[1].Split('.')[1];
                //            entArchivo.IdTipoAuxiliares = 1;
                //            entArchivo.IdHistoriaClinica = idHistoriaClinica;
                //            entArchivo.Estatus = 1;
                //            ObjArchivo.Add(entArchivo);
                //        }
                //    }
                //    catch (Exception ex)
                //    {
                //        log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                //    }
                //}


                //string objArchivosLaboratorio = AuxiliaresArchivo[1];//segunda posición gabinete
                //if (objArchivosLaboratorio != "")
                //{
                //    try
                //    {
                //        string[] splitArchivoLaboratorio = objArchivosLaboratorio.Split(',');

                //        for (int i = 0; i < splitArchivoLaboratorio.Length; i++)
                //        {
                //            EntAuxiliaresDiagnosticoArchivo entArchivo = new EntAuxiliaresDiagnosticoArchivo();
                //            string[] adjuntoAuxiliar = splitArchivoLaboratorio[i].Split('|');
                //            entArchivo.Archivo = Convert.FromBase64String(adjuntoAuxiliar[0]);
                //            entArchivo.NombreArchivo = adjuntoAuxiliar[1].Split('.')[0];
                //            entArchivo.ExtensionArchivo = adjuntoAuxiliar[1].Split('.')[1];
                //            entArchivo.IdTipoAuxiliares = 2;
                //            entArchivo.IdHistoriaClinica = idHistoriaClinica;
                //            entArchivo.Estatus = 1;
                //            ObjArchivo.Add(entArchivo);
                //        }
                //    }
                //    catch (Exception ex)
                //    {
                //        log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                //    }
                //}
                //string objArchivoPdf = AuxiliaresArchivo[2];//archivo  historia PDF
                //if (objArchivoPdf != "")
                //{
                //    try
                //    {

                //        EntAuxiliaresDiagnosticoArchivo entArchivo = new EntAuxiliaresDiagnosticoArchivo();
                //        objArchivoPdf = objArchivoPdf.Replace(",", "");
                //        string[] adjuntoAuxiliar = objArchivoPdf.Split('|');
                //        entArchivo.Archivo = Convert.FromBase64String(adjuntoAuxiliar[0]);
                //        entArchivo.NombreArchivo = adjuntoAuxiliar[1].Split('.')[0];
                //        entArchivo.ExtensionArchivo = adjuntoAuxiliar[1].Split('.')[1];
                //        entArchivo.IdTipoAuxiliares = 3;
                //        entArchivo.IdHistoriaClinica = idHistoriaClinica;
                //        entArchivo.Estatus = 1;
                //        ObjArchivo.Add(entArchivo);
                //    }
                //    catch (Exception ex)
                //    {
                //        log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                //    }
                //}

                //En lugar de eliminar todos los archivos y volver a cargarlo, se elimininan los archivos pero excluyebdo aquellos que se recieben en Auxiliares[2].
                LineasAfectadas = new BusAuxiliaresDiagnosticos().deleteArchivos(idHistoriaClinica, Auxiliares[2].ToString());

                #endregion

                //Conclusiones   
                #region Concluciones
                EntConclusionesHistoriaClinica Concluciones = new EntConclusionesHistoriaClinica();
                Concluciones.ConclusionEtimologico = Conclusiones[0];
                Concluciones.ConclusionClinico = Conclusiones[1];
                Concluciones.ConclusionNosologico = Conclusiones[2];
                Concluciones.ConclusionOtros = Conclusiones[3];
                Concluciones.ResultadosCompatibilidadHistoriaClinica = new EntCatResultadosCompatibilidadHistoriaClinica();
                Concluciones.ResultadosCompatibilidadHistoriaClinica.IdCatResultadosCompatibilidadHistoriaClinica = Convert.ToInt32(Conclusiones[4]);
                Concluciones.CaracteristicasCompatibilidad = new EntCaracteristicasCompatibilidadHistoriaClinica();
                Concluciones.CaracteristicasCompatibilidad.IdCatCaracteristicasCompatibilidadHistoriaClinica = Convert.ToInt32(Conclusiones[5]);
                Concluciones.GradoSalud = new EntCatGradoSalud();
                Concluciones.GradoSalud.IdCatGradoSalud = Convert.ToInt32(Conclusiones[6]);
                Concluciones.GradoSaludPorDiagnostico = new EntCatGradoSaludPordiagnostico();
                Concluciones.GradoSaludPorDiagnostico.IdCatGradoSaludPorDiagnostico = Convert.ToInt32(Conclusiones[7]);
                Concluciones.PronosticoVida = Conclusiones[8];
                Concluciones.PronosticoFuncion = Conclusiones[9];
                Concluciones.PronosticoTrabajo = Conclusiones[10];
                Concluciones.IdEmpleado = regresoIdEmpleado;
                Concluciones.EntregaResultados1 = Conclusiones[12];
                Concluciones.EntregaResultados2 = Conclusiones[13];
                Concluciones.EntregaResultados3 = Conclusiones[14];
                Concluciones.EntregaResultados4 = Conclusiones[15];
                Concluciones.EntregaResultados5 = Conclusiones[16];
                Concluciones.Fecha = Convert.ToDateTime(txtFechaRealizacion);
                Concluciones.Comentario = Conclusiones[11];
                Concluciones.IdHistoriaClinica = (idHistoria == 0) ? idHistoriaClinica : idHistoria;
                //Isnerta conclusiones de historia
                LineasAfectadas = (idHistoria == 0) ? new BusConclucionesHistoriaClinica().InsertConclucion(Concluciones) : new BusConclucionesHistoriaClinica().UpdateConclucion(Concluciones);

                #endregion

                return (idHistoria == 0) ? idHistoriaClinica : idHistoria;
            }
            else
            {
                return idHistoria;
            }
        }

        [WebMethod(EnableSession = true)]
        public int ingresaArchivo(string fragmento, string esUltimoFragmento, int idHistoriaClinica, int idTipoAuxiliar)
        {
            EntAuxiliaresDiagnosticoArchivo entArchivo = new EntAuxiliaresDiagnosticoArchivo();
            int lineasAfectadas = 0;
            int delete = 0;
            string archivo = "";

            if (esUltimoFragmento != "True")
            {
                int lineafectada = new BusAuxiliaresDiagnosticos().insertChunk(fragmento, idHistoriaClinica, idTipoAuxiliar);
            }
            else
            {
                try
                {
                    List<String> listChunked = new BusAuxiliaresDiagnosticos().getChunked(idHistoriaClinica, idTipoAuxiliar);

                    foreach (string chunk in listChunked)
                    {
                        archivo += chunk;
                    }
                    archivo += fragmento;

                    string[] adjuntoAuxiliar = archivo.Split('|');
                    entArchivo.Archivo = Convert.FromBase64String(adjuntoAuxiliar[0]);
                    entArchivo.NombreArchivo = adjuntoAuxiliar[1].Split('.')[0];
                    entArchivo.ExtensionArchivo = adjuntoAuxiliar[1].Split('.')[1];
                    entArchivo.IdTipoAuxiliares = idTipoAuxiliar;
                    entArchivo.IdHistoriaClinica = idHistoriaClinica;
                    entArchivo.Estatus = 1;
                    lineasAfectadas = new BusAuxiliaresDiagnosticos().insertArchivo(entArchivo);
                    delete = new BusAuxiliaresDiagnosticos().deleteChunkedArchivos(idHistoriaClinica, idTipoAuxiliar);

                }
                catch (Exception ex)
                {
                    log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                }
            }
            return lineasAfectadas;
        }
        /// <summary>
        /// Servicio que obtiene las historias clinicas del colaborador consultado
        /// </summary>
        /// <returns>Regresa una lista de entidades con la información de cada historia</returns>
        [WebMethod(EnableSession = true)]
        public List<EntHistoriaClinica> llenaTablaHistoriaColaborador()
        {
            EntEmpleado entEmpleadoHistoria = (EntEmpleado)Session["ListaColaborador"];
            int IdEmpleado = int.Parse(entEmpleadoHistoria.IdEmpleado.ToString());
            List<EntHistoriaClinica> LstHistoriaClinica = new BusHitoriaClinica().ConsultaHIstoria(IdEmpleado);
            return LstHistoriaClinica;
        }

        /// <summary>
        /// Servicio que obtiene toda la información de la historia clinica por Id de historia
        /// </summary>
        /// <param name="idHistoria">Id de Historia clínica</param>
        /// <returns>Regresa una lista de objetos de la consulta por id de historia </returns>
        [WebMethod(EnableSession = true)]
        public List<object> ObtenerHistoriaPorId(int idHistoria)
        {
            List<object> objeto = new List<object>();
            int IdEmpleado = 0;
            string Fecha = string.Empty;

            #region Historia -Ficha de identificación
     
            EntHistoriaClinica LstHistoria = new BusHitoriaClinica().LstConsultaHistorit(idHistoria);
            IdEmpleado = int.Parse(LstHistoria.IdEmpleado);
            Fecha = LstHistoria.FechaHistoriaClinica.ToShortDateString();
            LstHistoria.FechaString = Fecha;
            objeto.Add(LstHistoria);
            #endregion

            #region  Historia laboral -actividad laboral 

            List<EntRespuestasPreguntasHistoriaClinica> PreguntasHistoriaClinica = new BusRespuestasPreguntasHistoriaClinica().GetRespuestasPreguntasHistoriaClinica(idHistoria);
            objeto.Add(PreguntasHistoriaClinica);
            List<EntAntecedentesLaborales> lstLaborales = new BusAntecedentesLaborales().lstAntecedentesLaboralesMof(IdEmpleado);
            objeto.Add(lstLaborales);
            //Historia laboral -Exposición de agentes
            List<EntAgentesExposicion> lstExposicon = new BusAgentesExposicion().lstExposicion(idHistoria);
            objeto.Add(lstExposicon);

            #endregion

            #region Historia Familiar -Antecedes familiar
            List<EntAntecedentesFamiliares> lstFam = new BusAntecedentesFamiliares().lstAntecedentes(IdEmpleado);
            objeto.Add(lstFam);
            #endregion

            #region Historia personal - antecedentes personales
            List<EntAntecedentesPersonalesPatologicos> lstAntece = new BusCatAntecedentesPersonalesPatologicos().lstAntecednetesPa(IdEmpleado);
            objeto.Add(lstAntece);

            //Historia personal -Datos clinicos
            EntAntecedentesPersonalesNoPatologicos entNoPatologicos = new BusAntecedentesPersonalesNoPatologicos().EntNoPatologicos(IdEmpleado, Fecha);
            objeto.Add(entNoPatologicos);
            //lesiones deportivas se cambio por  tomas algun medicamento  
            EntLesionesDeportivas EntLesionDeportiva = new BusLesionesDeportivas().EntLesionesDeportivas(IdEmpleado, Fecha);
            objeto.Add(EntLesionDeportiva);
            //Tabaquismo
            EntTabaquismo EntTabaco = new BusAntecedentesPersonalesNoPatologicos().EntTabaco(IdEmpleado, Fecha);
            objeto.Add(EntTabaco);
            //Alcoholismo
            EntAlcoholismo Alcoholismo = new BusAntecedentesPersonalesNoPatologicos().EntAlcoholismo(IdEmpleado, Fecha);
            objeto.Add(Alcoholismo);
            // Drogas
            EntDrogasFarmacos Drogas = new BusAntecedentesPersonalesNoPatologicos().EntDatosDrogas(IdEmpleado, Fecha);
            objeto.Add(Drogas);

            //Lesiones
            EntLesionesMusculoEsqueleticas Lesiones = new BusAntecedentesPersonalesNoPatologicos().EntLesionesMusculo(IdEmpleado, Fecha);
            objeto.Add(Lesiones);
            //LesionesEsq
            EntCatLesionesMusculoEsqueleticas Esqueleticas = new BusAntecedentesPersonalesNoPatologicos().EntEsqueleticas(IdEmpleado, Fecha);
            objeto.Add(Esqueleticas);
            //Ejercicios
            EntHabitosEjercicio Ejerciocios = new BusAntecedentesPersonalesNoPatologicos().EntEjercicios(IdEmpleado, Fecha);
            objeto.Add(Ejerciocios);
            //Gineco
            EntAntecedentesGinecoObstetricos Gineco = new BusAntecedentesPersonalesNoPatologicos().EntGinecoObstetricos(IdEmpleado, Fecha);
            objeto.Add(Gineco);

            #endregion

            #region Incapacidades -Riesgo de trabajo -Enfermedad general  
            List<EntIncapacidades> LstIncap1 = new BusIncapacidades().BusqudaIncapacidad(IdEmpleado, Fecha, "1");
            objeto.Add(LstIncap1);
            List<EntIncapacidadDetalle> lstDetalle1 = new BusIncapacidades().BusqudaIncapacidadDetalle(IdEmpleado, Fecha, "1");
            objeto.Add(lstDetalle1);

            List<EntIncapacidades> LstIncap2 = new BusIncapacidades().BusqudaIncapacidad(IdEmpleado, Fecha, "2");
            objeto.Add(LstIncap2);
            List<EntIncapacidadDetalle> lstDetalle2 = new BusIncapacidades().BusqudaIncapacidadDetalle(IdEmpleado, Fecha, "2");
            objeto.Add(lstDetalle2);


            #endregion

            #region signos y sintomas  -Enfermedad general  
            //Aparatos Sintomas
            List<EntAparatosSintomas> listaAparatos = new BusSignosySintomas().LstdeSignos(IdEmpleado, Fecha);
            objeto.Add(listaAparatos);
            #endregion

            #region Exploracion Fisica - Exploración

            //samatometria
            EntExploracionFisicaA ExplacionA = new BusExploracionFisica().ListaFisicoA(IdEmpleado, Fecha);
            objeto.Add(ExplacionA);

            //cuerpo
            List<EntExploracionFisicaB> lstExplacionB = new BusExploracionFisica().ListaFisicoB(IdEmpleado, Fecha);
            objeto.Add(lstExplacionB);

            //ojos
            List<EntExploracionFisicaOjos> lstExplacionOjos = new BusExploracionFisica().ListaFisicoOjos(IdEmpleado, Fecha);
            objeto.Add(lstExplacionOjos);

            #endregion

            #region Auxiliares Diagnosticos - Gabinete - Laboratorio

            List<EntAuxiliaresDiagnosticos> lstAuxiliaresDiagnostico = new BusAuxiliaresDiagnosticos().lstEntAux(IdEmpleado, Fecha);
            objeto.Add(lstAuxiliaresDiagnostico);



            #endregion

            #region Datos Conclusiones
            //Conclusiones
            EntConclusionesHistoriaClinica EntConcluciones = new BusConclucionesHistoriaClinica().Concluciones(idHistoria);
            objeto.Add(EntConcluciones);

            #endregion
            #region Archivos

            List<EntAuxiliaresDiagnosticoArchivo> listaArchivos = new BusAuxiliaresDiagnosticos().getArchivosHistoria(idHistoria);
            objeto.Add(listaArchivos);

            #endregion
            List<EntHistoriaClinica> lstMedico = new BusHitoriaClinica().ConsultaMedico(idHistoria);
            objeto.Add(lstMedico);

            return objeto;
        }


        /// <summary>
        /// Servicio que valida si existe una historia clínica pendiente o si se dio de alta una historia clínica el día de hoy
        /// </summary>
        /// <returns>lista de entidad de historia clínica</returns>
        [WebMethod(EnableSession = true)]
        public List<EntHistoriaClinica> validaHistoriaTerminada()
        {
            EntEmpleado entEmpleadoHistoria = (EntEmpleado)Session["ListaColaborador"];
            int IdEmpleado = int.Parse(entEmpleadoHistoria.IdEmpleado.ToString());
            List<EntHistoriaClinica> LstHistoriaClinica = new BusHitoriaClinica().ConsultaHIstoriaTerminada(IdEmpleado, DateTime.Now.ToString("dd/MM/yyyy"));

            return LstHistoriaClinica;
        }


        /// <summary>
        /// Servicio que obtiene toda la información de la historia clinica precargada de un colaborador
        /// </summary>    
        /// <returns>Regresa una lista de objetos de la consulta por id de historia </returns>
        [WebMethod(EnableSession = true)]
        public List<object> ObtenerUltimaHistoriaEmpleado()
        {
            List<object> objeto = new List<object>();
            int IdEmpleado = 0;
            string Fecha = string.Empty;

            List<EntHistoriaClinica> listaHistoriaClinica = llenaTablaHistoriaColaborador();
            if (listaHistoriaClinica.Count != 0)
            {
                int idHistoria = listaHistoriaClinica[0].IdHistoriaClinica;

                #region Historia -Ficha de identificación

                EntHistoriaClinica LstHistoria = new BusHitoriaClinica().LstConsultaHistorit(idHistoria);
                IdEmpleado = int.Parse(LstHistoria.IdEmpleado);
                Fecha = LstHistoria.FechaHistoriaClinica.ToShortDateString();
                LstHistoria.FechaString = Fecha;
                objeto.Add(LstHistoria);
                #endregion

                #region  Historia laboral -actividad laboral 

                List<EntRespuestasPreguntasHistoriaClinica> PreguntasHistoriaClinica = new BusRespuestasPreguntasHistoriaClinica().GetRespuestasPreguntasHistoriaClinica(idHistoria);
                objeto.Add(PreguntasHistoriaClinica);
                List<EntAntecedentesLaborales> lstLaborales = new BusAntecedentesLaborales().lstAntecedentesLaboralesMof(IdEmpleado);
                objeto.Add(lstLaborales);
                //Historia laboral -Exposición de agentes
                List<EntAgentesExposicion> lstExposicon = new BusAgentesExposicion().lstExposicion(idHistoria);
                objeto.Add(lstExposicon);

                #endregion

                #region Historia Familiar -Antecedes familiar
                List<EntAntecedentesFamiliares> lstFam = new BusAntecedentesFamiliares().lstAntecedentes(IdEmpleado);
                objeto.Add(lstFam);
                #endregion

                #region Historia personal - antecedentes personales
                List<EntAntecedentesPersonalesPatologicos> lstAntece = new BusCatAntecedentesPersonalesPatologicos().lstAntecednetesPa(IdEmpleado);
                objeto.Add(lstAntece);

                //Historia personal -Datos clinicos
                EntAntecedentesPersonalesNoPatologicos entNoPatologicos = new BusAntecedentesPersonalesNoPatologicos().EntNoPatologicos(IdEmpleado, Fecha);
                objeto.Add(entNoPatologicos);
                //lesiones deportivas se cambio por  tomas algun medicamento  
                EntLesionesDeportivas EntLesionDeportiva = new BusLesionesDeportivas().EntLesionesDeportivas(IdEmpleado, Fecha);
                objeto.Add(EntLesionDeportiva);
                //Tabaquismo
                EntTabaquismo EntTabaco = new BusAntecedentesPersonalesNoPatologicos().EntTabaco(IdEmpleado, Fecha);
                objeto.Add(EntTabaco);
                //Alcoholismo
                EntAlcoholismo Alcoholismo = new BusAntecedentesPersonalesNoPatologicos().EntAlcoholismo(IdEmpleado, Fecha);
                objeto.Add(Alcoholismo);
                // Drogas
                EntDrogasFarmacos Drogas = new BusAntecedentesPersonalesNoPatologicos().EntDatosDrogas(IdEmpleado, Fecha);
                objeto.Add(Drogas);

                //Lesiones
                EntLesionesMusculoEsqueleticas Lesiones = new BusAntecedentesPersonalesNoPatologicos().EntLesionesMusculo(IdEmpleado, Fecha);
                objeto.Add(Lesiones);
                //LesionesEsq
                EntCatLesionesMusculoEsqueleticas Esqueleticas = new BusAntecedentesPersonalesNoPatologicos().EntEsqueleticas(IdEmpleado, Fecha);
                objeto.Add(Esqueleticas);
                //Ejercicios
                EntHabitosEjercicio Ejerciocios = new BusAntecedentesPersonalesNoPatologicos().EntEjercicios(IdEmpleado, Fecha);
                objeto.Add(Ejerciocios);
                //Gineco
                EntAntecedentesGinecoObstetricos Gineco = new BusAntecedentesPersonalesNoPatologicos().EntGinecoObstetricos(IdEmpleado, Fecha);
                objeto.Add(Gineco);

                #endregion

                #region Incapacidades -Riesgo de trabajo -Enfermedad general  
                List<EntIncapacidades> LstIncap1 = new BusIncapacidades().BusqudaIncapacidad(IdEmpleado, Fecha, "1");
                objeto.Add(LstIncap1);
                List<EntIncapacidadDetalle> lstDetalle1 = new BusIncapacidades().BusqudaIncapacidadDetalle(IdEmpleado, Fecha, "1");
                objeto.Add(lstDetalle1);

                List<EntIncapacidades> LstIncap2 = new BusIncapacidades().BusqudaIncapacidad(IdEmpleado, Fecha, "2");
                objeto.Add(LstIncap2);
                List<EntIncapacidadDetalle> lstDetalle2 = new BusIncapacidades().BusqudaIncapacidadDetalle(IdEmpleado, Fecha, "2");
                objeto.Add(lstDetalle2);


                #endregion

                #region signos y sintomas  -Enfermedad general  
                //Aparatos Sintomas
                List<EntAparatosSintomas> listaAparatos = new BusSignosySintomas().LstdeSignos(IdEmpleado, Fecha);
                objeto.Add(listaAparatos);
                #endregion

                #region Exploracion Fisica - Exploración

                //samatometria
                EntExploracionFisicaA ExplacionA = new BusExploracionFisica().ListaFisicoA(IdEmpleado, Fecha);
                objeto.Add(ExplacionA);

                //cuerpo
                List<EntExploracionFisicaB> lstExplacionB = new BusExploracionFisica().ListaFisicoB(IdEmpleado, Fecha);
                objeto.Add(lstExplacionB);

                //ojos
                List<EntExploracionFisicaOjos> lstExplacionOjos = new BusExploracionFisica().ListaFisicoOjos(IdEmpleado, Fecha);
                objeto.Add(lstExplacionOjos);

                #endregion
            }
            else {
                EntEmpleado entEmpleadoHistoria = (EntEmpleado)Session["ListaColaborador"];
                int IdEmpleadoLlenado = int.Parse(entEmpleadoHistoria.IdEmpleado.ToString());
                EntPreLlenado entPreLlenado = new BusPonderacionEmpleado().PreLlenadoInformacion(IdEmpleadoLlenado);
                objeto.Add(entPreLlenado);
            }


            return objeto;
        }

        /// <summary>
        /// Metodo que recibe los archivos y parametros en HTTPContext
        /// </summary>
        /// <returns></returns>
        [WebMethod(EnableSession = true)]
        public int ingresaArchivosHC()
        {
            int idHistoriaClinica = Convert.ToInt32(HttpContext.Current.Request.Params["idHistoriaClinica"] ?? "0");
            int idTipoAuxiliar = Convert.ToInt32(HttpContext.Current.Request.Params["idTipoAuxiliar"] ?? "0");
            
            int lineasAfectadas = 0;
            int numArchivos = HttpContext.Current.Request.Files.Count;
            if (numArchivos > 0)
            {
                try
                {
                    for (int i = 0; i < numArchivos; i++)
                    {
                        EntAuxiliaresDiagnosticoArchivo entArchivo = new EntAuxiliaresDiagnosticoArchivo();

                        string sNombreArchivo = HttpContext.Current.Request.Files[i].FileName;
                        using (var lectorBinario = new BinaryReader(HttpContext.Current.Request.Files[i].InputStream))
                        { entArchivo.Archivo = lectorBinario.ReadBytes(HttpContext.Current.Request.Files[i].ContentLength); }
                        entArchivo.NombreArchivo = sNombreArchivo.Replace(Path.GetExtension(sNombreArchivo),"");
                        entArchivo.ExtensionArchivo = Path.GetExtension(sNombreArchivo).Replace(".","");
                        entArchivo.IdTipoAuxiliares = idTipoAuxiliar;
                        entArchivo.IdHistoriaClinica = idHistoriaClinica;
                        entArchivo.Estatus = 1;
                        lineasAfectadas += new BusAuxiliaresDiagnosticos().insertArchivo(entArchivo);
                        //delete = new BusAuxiliaresDiagnosticos().deleteChunkedArchivos(idHistoriaClinica, idTipoAuxiliar);//Ya no se requiere eliinar fragmentos (el archivo se recibe completo).
                    }
                }
                catch (Exception ex)
                {
                    log.Error("Ha ocurrido una exepcion: " + ex.StackTrace);
                }
            }
            return lineasAfectadas;
        }

        /// <summary>
        /// Metodo que consulta configuraciones generales de historia clinica
        /// </summary>
        /// <returns></returns>
        [WebMethod(EnableSession =true)]
        public string ConfiguracionesGenerales()
        {
            DataTable dt = new DataTable();
            List<Dictionary<string,string>> listaConfiguracion = new List<Dictionary<string, string>>();
            if (Session["ListaColaborador"] != null)
            {
                BusHitoriaClinica bh = new BusHitoriaClinica();
                listaConfiguracion = bh.ConfiguracionesGenerales();
            }
            JavaScriptSerializer seralizador = new JavaScriptSerializer();
            return seralizador.Serialize(new { Respuesta = listaConfiguracion });
        }
    }
}