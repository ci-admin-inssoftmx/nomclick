using com.inssoftmx.Data;
using com.inssoftmx.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Business
{
    public class BusReporteIndicadores : BusAbstracta
    {
        public List<EntCatAntiguedad> ObtenerCatalogoAntiguedades()
        {
            List<EntCatAntiguedad> LstAntiguedad = new DatReporteIndicadores().GetCatalogoAntiguedades();
            return LstAntiguedad;
        }

        public List<EntCatEdad> ObtenerCatalogoEdades()
        {
            List<EntCatEdad> LstEdad = new DatReporteIndicadores().GetCatalogoEdades();
            return LstEdad;
        }

        public List<EntHistoriaClinicaTipos> ObtenerTotalesTiposHistoriaClinica(string FechaInicio, string FechaFin, string Generos,
            string SubCategoriaAntiguedad, string SubCategoriaEdad, string SubCategoriaEscolaridad, string SubCategoriaEstadoCivil,
            string UnidadNegocio, int IdEmpresa)
        {
            List<EntHistoriaClinicaTipos> LstTiposHistoriaClinica = new DatReporteIndicadores().ObtenerListaTotalesTiposHistoriaClinica(FechaInicio, FechaFin, Generos,
                SubCategoriaAntiguedad, SubCategoriaEdad, SubCategoriaEscolaridad, SubCategoriaEstadoCivil, UnidadNegocio, IdEmpresa);
            return LstTiposHistoriaClinica;
        }

        public List<EntGenero> ObtenerTotalPorGenero(string FechaInicio, string FechaFin, string Generos,
            string SubCategoriaAntiguedad, string SubCategoriaEdad, string SubCategoriaEscolaridad, string SubCategoriaEstadoCivil,
            string UnidadNegocio, int IdEmpresa, string nameStore)
        {
            List<EntGenero> TiposAtencionPorGenero = new DatReporteIndicadores().GetObtenerTotalPorGenero(FechaInicio, FechaFin, Generos,
            SubCategoriaAntiguedad, SubCategoriaEdad, SubCategoriaEscolaridad, SubCategoriaEstadoCivil,
             UnidadNegocio, IdEmpresa, nameStore);
            return TiposAtencionPorGenero;
        }

        public List<EntCatTipoRiesgo> ObtenerTotalesGraficas(string FechaInicio, string FechaFin, string Generos,
            string SubCategoriaAntiguedad, string SubCategoriaEdad, string SubCategoriaEscolaridad, string SubCategoriaEstadoCivil,
            string UnidadNegocio, int IdEmpresa, string nombreSP)
        {
            List<EntCatTipoRiesgo> listTotalesGraficas = new DatReporteIndicadores().ObtenerListaTotalesGraficas(FechaInicio, FechaFin, Generos,
            SubCategoriaAntiguedad, SubCategoriaEdad, SubCategoriaEscolaridad, SubCategoriaEstadoCivil, UnidadNegocio, IdEmpresa, nombreSP);
            return listTotalesGraficas;
        }

        public List<EntReporteIndicadores> ObtenerReporteIndicadoresExcel(string FechaInicio, string FechaFin, string Generos,
            string SubCategoriaAntiguedad, string SubCategoriaEdad, string SubCategoriaEscolaridad, string SubCategoriaEstadoCivil,
            string UnidadNegocio, int IdEmpresa)
        {
            List<EntReporteIndicadores> listaReporteTratamiento = new List<EntReporteIndicadores>();
            dt = new DatReporteIndicadores().ObtenerReporteExcel(FechaInicio, FechaFin, Generos, SubCategoriaAntiguedad, SubCategoriaEdad,
                SubCategoriaEscolaridad, SubCategoriaEstadoCivil, UnidadNegocio, IdEmpresa);

            //DataView vista = new DataView(dt);
            //DataTable dtsindupl = vista.ToTable(true, "IdHistoriaClinica", "Nombre", "Tipo de historia clínica", "Fecha de nacimiento", "Posición actual", "Razón social", "Antigüedad", "Escolaridad", "Estado civil", "Edad",
            //    "Género", "Agentes", "Antecedentes personales", "Grupo sanguíneo", "Tabaquismo", "Índice tabaquico", "Alcoholismo", "Hábito de ejercicio", "Menarca", "Ritmo", "Dismenorrea", "Incapacitante",
            //    "Días", "FUR", "Gestas", "Partos", "Cesáreas", "Abortos", "Método de planificación", "Peso", "Talla", "IMC",
            //    "T.A.", "Sin lentes", "Campo visual", "Corregido", "V. cromática", "Sin lentes1", "Campo visual1", "Corregido1", "V. cromática1",
            //    "Radiografía AP de Tórax", "Rx AP lateral de columna", "Audiometría", "Espirometría", "EKG en reposo",
            //    "Biometría hemática", "Química sanguinea", "Examen general de orina", "Antidoping", "Clínico", "Resultado", "Grado de salud", "Sub-grado de salud", "Resultado (Grado y sobrecarga de estrés)",
            //    "Colesterol", "Referencia colesterol", "Glucosa", "Referencia glucosa", "Tensión arterial sistólica", "Tensión arterial diastólica", "Referencia tensión arterial", "Resultado estilo de vida (Riesgo Bajo-Moderado-Alto)");

            string removeIdHistoria = null;
            DataTable indexs = new DataTable();
            for (int x = 0; x <= dt.Rows.Count - 1; x++)
            {
                string hc = dt.Rows[x]["IdHistoriaClinica"].ToString();

                if (hc != removeIdHistoria)
                {
                    DataRow dr = dt.Rows[x];

                    if (x == 0)
                    {
                        indexs = dt.Clone();
                    }

                    indexs.ImportRow(dr);
                }

                removeIdHistoria = hc;

            }

            listaReporteTratamiento = listaReporteTratamientoFromDT(indexs);

            return listaReporteTratamiento;
        }

        private List<EntReporteIndicadores> listaReporteTratamientoFromDT(DataTable dataTable)
        {

            try
            {
                DataTable dt = dataTable;
                List<EntReporteIndicadores> listaReporteTratamiento = new List<EntReporteIndicadores>();
                foreach (DataRow dr in dt.Rows)
                {
                    EntReporteIndicadores entReporteIndicadores = new EntReporteIndicadores();

                    entReporteIndicadores.idHistoriaClinica = Convert.ToString(dr["IdHistoriaClinica"]);
                    entReporteIndicadores.nombre = Convert.ToString(dr["Nombre"]);
                    entReporteIndicadores.tipoHistoriaclinica = Convert.ToString(dr["Tipo de historia clínica"]);
                    entReporteIndicadores.fechaNacimiento = Convert.ToString(dr["Fecha de nacimiento"]);
                    entReporteIndicadores.posicionactual = Convert.ToString(dr["Posición actual"]);
                    entReporteIndicadores.razonSocial = Convert.ToString(dr["Razón social"]);
                    entReporteIndicadores.antiguedad = Convert.ToString(dr["Antigüedad"]);
                    entReporteIndicadores.escolaridad = Convert.ToString(dr["Escolaridad"]);
                    entReporteIndicadores.estadoCivil = Convert.ToString(dr["Estado civil"]);
                    entReporteIndicadores.edad = Convert.ToString(dr["Edad"]);
                    entReporteIndicadores.genero = Convert.ToString(dr["Género"]);
                    entReporteIndicadores.agentes = Convert.ToString(dr["Agentes"]);
                    entReporteIndicadores.antecedentesPersonales = Convert.ToString(dr["Antecedentes personales"]);
                    entReporteIndicadores.grupoSanguineo = Convert.ToString(dr["Grupo sanguíneo"]);
                    entReporteIndicadores.tabaquismo = Convert.ToString(dr["Tabaquismo"]);
                    entReporteIndicadores.indiceTabaquico = Convert.ToString(dr["Índice tabaquico"]);
                    entReporteIndicadores.alcoholismo = Convert.ToString(dr["Alcoholismo"]);
                    entReporteIndicadores.habitoEjercicio = Convert.ToString(dr["Hábito de ejercicio"]);
                    entReporteIndicadores.menarca = Convert.ToString(dr["Menarca"]);
                    entReporteIndicadores.ritmo = Convert.ToString(dr["Ritmo"]);
                    entReporteIndicadores.dismenorrea = Convert.ToString(dr["Dismenorrea"]);
                    entReporteIndicadores.incapacitante = Convert.ToString(dr["Incapacitante"]);
                    entReporteIndicadores.dias = Convert.ToString(dr["Días"]);
                    entReporteIndicadores.fur = Convert.ToString(dr["FUR"]);
                    entReporteIndicadores.gestas = Convert.ToString(dr["Gestas"]);
                    entReporteIndicadores.partos = Convert.ToString(dr["Partos"]);
                    entReporteIndicadores.cesareas = Convert.ToString(dr["Cesáreas"]);
                    entReporteIndicadores.abortos = Convert.ToString(dr["Abortos"]);
                    entReporteIndicadores.metodoPlanificacion = Convert.ToString(dr["Método de planificación"]);
                    entReporteIndicadores.peso = Convert.ToString(dr["Peso"]);
                    entReporteIndicadores.talla = Convert.ToString(dr["Talla"]);
                    entReporteIndicadores.imc = Convert.ToString(dr["IMC"]);
                    entReporteIndicadores.ta = Convert.ToString(dr["T.A."]);
                    entReporteIndicadores.sinLentes = Convert.ToString(dr["Sin lentes"]);
                    entReporteIndicadores.campoVisual = Convert.ToString(dr["Campo visual"]);
                    entReporteIndicadores.corregido = Convert.ToString(dr["Corregido"]);
                    entReporteIndicadores.vCromatica = Convert.ToString(dr["V. cromática"]);
                    entReporteIndicadores.sinLentes1 = Convert.ToString(dr["Sin lentes1"]);
                    entReporteIndicadores.campoVisual1 = Convert.ToString(dr["Campo visual1"]);
                    entReporteIndicadores.corregido1 = Convert.ToString(dr["Corregido1"]);
                    entReporteIndicadores.vCromatica1 = Convert.ToString(dr["V. cromática1"]);
                    entReporteIndicadores.radiografiaApTorax = Convert.ToString(dr["Radiografía AP de Tórax"]);
                    entReporteIndicadores.rxApLateralColumna = Convert.ToString(dr["Rx AP lateral de columna"]);
                    entReporteIndicadores.audiometria = Convert.ToString(dr["Audiometría"]);
                    entReporteIndicadores.espirometria = Convert.ToString(dr["Espirometría"]);
                    entReporteIndicadores.reposoEKG = Convert.ToString(dr["EKG en reposo"]);
                    entReporteIndicadores.biometriaHematica = Convert.ToString(dr["Biometría hemática"]);
                    entReporteIndicadores.quimicaSanguinea = Convert.ToString(dr["Química sanguinea"]);
                    entReporteIndicadores.examenOrina = Convert.ToString(dr["Examen general de orina"]);
                    entReporteIndicadores.antidoping = Convert.ToString(dr["Antidoping"]);
                    entReporteIndicadores.clinico = Convert.ToString(dr["Clínico"]);
                    entReporteIndicadores.resultado = Convert.ToString(dr["Resultado"]);
                    entReporteIndicadores.gradoSalud = Convert.ToString(dr["Grado de salud"]);
                    entReporteIndicadores.subgradoSalud = Convert.ToString(dr["Sub-grado de salud"]);
                    entReporteIndicadores.resultadoEstres = Convert.ToString(dr["Resultado (Grado y sobrecarga de estrés)"]);
                    entReporteIndicadores.colesterol = Convert.ToString(dr["Colesterol"]);
                    entReporteIndicadores.referenciaColesterol = Convert.ToString(dr["Referencia colesterol"]);
                    entReporteIndicadores.glucosa = Convert.ToString(dr["Glucosa"]);
                    entReporteIndicadores.referenciaColesterol = Convert.ToString(dr["Referencia glucosa"]);
                    entReporteIndicadores.tensionArterialSistolica = Convert.ToString(dr["Tensión arterial sistólica"]);
                    entReporteIndicadores.tensionAterialDiastolica = Convert.ToString(dr["Tensión arterial diastólica"]);
                    entReporteIndicadores.referenciaTA = Convert.ToString(dr["Referencia tensión arterial"]);
                    entReporteIndicadores.estiloVidaRiesgo = Convert.ToString(dr["Resultado estilo de vida (Riesgo Bajo-Moderado-Alto)"]);
                    listaReporteTratamiento.Add(entReporteIndicadores);
                }
                return listaReporteTratamiento;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(ex.Message);
            }
        }

        private string ObtenerSubtitulosReporte(int NoColumnas)
        {
            string Encabezados = string.Empty;
            Encabezados += "<tr>";

            for (int i = 0; i < NoColumnas - 1; i++)
            {
                if ((i < 17) || (i >= 28 && i <= 31) || (i >= 36 && i <= 39) || (i >= 49 && i <= 61))
                    Encabezados += "<td></td>";
                switch (i)
                {
                    case 17:
                        Encabezados += "<td colspan='11'>Gineco-Obstétricos</td>";
                        break;
                    case 32:
                        Encabezados += "<td colspan='4'>Ojo derecho</td>";
                        break;
                    case 40:
                        Encabezados += "<td colspan='5'>Gabinete</td>";
                        break;
                    case 45:
                        Encabezados += "<td colspan='4'>Laboratorio</td>";
                        break;
                }
            }

            Encabezados += "</tr>";

            return Encabezados;
        }

        private string ObtenerEncabezadosReporte(DataTable Tabla)
        {
            string Encabezados = string.Empty;
            Encabezados += "<tr style='background: #ff1717; color: #fafafa'>";
            foreach (DataColumn columna in Tabla.Columns)
            {
                Encabezados += "<th style='padding: 8px 85px; font-weight: bold'>" + columna.ColumnName + "</th>";
            }
            Encabezados += "</tr>";

            return Encabezados;
        }

        private string ObtenerInformacionReporte(DataTable Tabla)
        {
            string Registros = string.Empty;

            for (int fila = 0; fila <= Tabla.Rows.Count - 1; fila++)
            {
                if (fila % 2 == 0)
                {
                    Registros += "<tr>";
                }
                else
                {
                    Registros += "<tr style='background: #f9f9f9'>";
                }

                for (int columna = 0; columna <= Tabla.Columns.Count - 1; columna++)
                {
                    Registros += "<td style='padding: 8px 14px;'>" + Tabla.Rows[fila][columna].ToString() + "</td>";
                }
                Registros += "</tr>";
            }


            return Registros;
        }
    }
}
