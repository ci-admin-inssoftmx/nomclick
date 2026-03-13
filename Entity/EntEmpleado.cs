using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntEmpleado
    {
        #region Miembros

        public int IdEmpleado { get; set; }
        public EntEmpresas Empresa { get; set; }

        public string noColaborador;

        public string apellidoPaterno;

        public string apellidoMaterno;

        public string nombres;

        public int idGenero;

        public int idEmpresa;

        private List<EntCatNom035> catNom035List;

        private List<EntCentroDeTrabajo> entCentroDeTrabajoList;

        private string resultadoGuia;

        private string estatusGuia;

        private int idEnvio;

        public string area { get; set; }
        public List<EntNivel> nivelesAsignados { get; set; }
        public string descNivelArea { get; set; }
        public string descNivelSegmento { get; set; }
        public string descNivelPuesto { get; set; }

        public string usuario { get; set; }

        public EntGuiaReferencia guia { get; set; }

        public EntEvaluacion evaluacion { get; set; }

        public EntEnvioEvaluacion envio { get; set; }
        public int IdEmpresa
        {
            get { return idEmpresa; }
            set { idEmpresa = value; }
        }


        public string DesGenero { get; set; }

        public string fechaNacimiento;

        public int Edad { get; set; }

        public string CURP { get; set; }

        public string RFC { get; set; }

        public EntCatEstadoCivil EstadoCivil { get; set; }

        public string LugarNacimiento { get; set; }

        public EntCatNacionalidades Nacionalidades { get; set; }

        public EntCatEscolaridades Escolaridad { get; set; }

        public byte[] Fotografia { get; set; }

        public string FotografiaStr { get; set; }

        public string FotografiaString { get; set; }

        public string Calle { get; set; }

        public string Numero { get; set; }

        public EntCodigosPostales CodigoPostal { get; set; }

        public string TelefonoParticular { get; set; }

        public string TelefonoOficina { get; set; }

        public string ExtOficina { get; set; }

        public string Celular { get; set; }

        public string email;

        public string edadEmpleado;

        public string fechaAltaEmpresa;

        public string fechaBajaEmpresa;

        public string fechaAltaPrograma;

        public string fechaBajaPrograma;

        public int idCentroDeTrabajo { get; set; }


        public EntNivelesEmpresa NivelesEmpresa { get; set; }

        public EntCatNivelesEmpresa NivelEmpresa { get; set; }

        public EntCatLugaresTrabajo LugarDeTrabajo { get; set; }

        public int IdServicioMedico { get; set; }

        public string DescServiciomedico { get; set; }

        public EntCatReligiones Religion { get; set; }

        public int TipoColaborador { get; set; }

        public int Estatus { get; set; }

        public string CedulaProfesional { get; set; }

        public string descEstatus;

        public string descGenero;

        public string descTipoColaborador;

        public EntCatAreaDeSalud AreadeSalud  { get; set; }
        public EntCatDivision Division { get; set; }
        public EntCatTerritorio Territorio { get; set; }
        public EntCatEstatalBinomio EstatalBinomio { get; set; }
        public EntCatRegionPlanta RegionPlanta { get; set; }
        public EntCatUnidadNegocio UnidadNegocio { get; set; }
        public EntCatNivelPuesto NivelPuesto { get; set; }

        public EntRiesgoEmpleado Riesgo { get; set; }

        public string tipoMovimiento { get; set; }

        public string descTipoTrabajador { set; get; }

        public string descTipoPuestoNom { set; get; }

        public string descTipoContratacionNom { set; get; }

        public string descTipoPersonalNom { set; get; }
        public string tipoJornadaTrabajoNom { set; get; }
        public string rotacionTurnoNom { set; get; }
        public string tiempoPuestoActualNom { set; get; }
        public string experienciaLboralNom { set; get; }
        #endregion

        #region Propiedades
        public string NoColaborador
        {
            get { return noColaborador; }
            set
            {
                //if (string.IsNullOrEmpty(value))
                //    throw new ApplicationException("El número de empleado es obligatorio");
                noColaborador = value;
            }
        }

        public string ApellidoPaterno
        {
            get { return apellidoPaterno; }
            set
            {
                //if (string.IsNullOrEmpty(value))
                //    throw new ApplicationException("El apellido paterno es obligatorio");
                apellidoPaterno = value;
            }
        }

        public string ApellidoMaterno
        {
            get { return apellidoMaterno; }
            set
            {
                apellidoMaterno = value;
            }
        }

        public string Nombres
        {
            get { return nombres; }
            set
            {
                //if (string.IsNullOrEmpty(value))
                //    throw new ApplicationException("El nombre es obligatorio");
                nombres = value;
            }
        }

        public int IdGenero
        {
            get { return idGenero; }
            set
            {
                if (value == -1)
                    throw new ApplicationException("El género es obligatorio");
                idGenero = value;
            }
        }

        public string FechaNacimiento
        {
            get
            {
                //if (!string.IsNullOrEmpty(fechaNacimiento))
                //{
                //    return Convert.ToDateTime(fechaNacimiento).ToString("dd/MM/yyyy");
                //}
                //else
                //{
                //    return string.Empty;
                //}
                return fechaNacimiento;
            }
            set
            {
                DateTime FechaValida;
                if (string.IsNullOrEmpty(value))
                    throw new ApplicationException("La fecha de nacimiento es obligatoria");
                if (!DateTime.TryParse(value, out FechaValida))
                    throw new ApplicationException("El formato de fecha es incorrecto");
                if (Convert.ToDateTime(value).Date > DateTime.Now.Date)
                    throw new ApplicationException("La fecha de nacimiento no puede ser posterior a la fecha actual");
                fechaNacimiento = Convert.ToDateTime(value).ToString("yyyy-MM-dd");
            }
        }

        public string Email
        {
            get { return email; }
            set
            { email = value; }
        }

        public string EdadEmpleado
        {
            get
            {
                if (FechaNacimiento != null && FechaNacimiento != "")
                {
                    edadEmpleado = (DateTime.Today.AddTicks(-Convert.ToDateTime(FechaNacimiento).Ticks).Year - 1).ToString();
                    return edadEmpleado;
                }
                return "";

            }
        }

        public string FechaBajaEmpresa
        {
            get
            {
                if (!string.IsNullOrEmpty(fechaBajaEmpresa))
                {
                    return Convert.ToDateTime(fechaBajaEmpresa).ToString("dd/MM/yyyy");
                }
                else
                {
                    return string.Empty;
                }
            }
            set { fechaBajaEmpresa = value; }
        }

        public string FechaAltaEmpresa
        {
            get
            {
                if (!string.IsNullOrEmpty(fechaAltaEmpresa))
                {
                    return Convert.ToDateTime(fechaAltaEmpresa).ToString("dd/MM/yyyy");
                }
                else
                {
                    return string.Empty;
                }
            }
            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new ApplicationException("La fecha de alta de la empresa es obligatoria");
                if (Convert.ToDateTime(value).Date > DateTime.Now.Date)
                    throw new ApplicationException("La fecha de alta de la empresa no puede ser posterior a la fecha actual");
                fechaAltaEmpresa = Convert.ToDateTime(value).ToString("yyyy/MM/dd");
            }
        }

        public string FechaAltaPrograma
        {
            get
            {
                if (!string.IsNullOrEmpty(fechaAltaPrograma))
                {
                    return Convert.ToDateTime(fechaAltaPrograma).ToString("dd/MM/yyyy");
                }
                else
                {
                    return string.Empty;
                }
            }
            set
            {
                fechaAltaPrograma = Convert.ToDateTime(value).ToString("yyyy/MM/dd");
            }
        }

        public string FechaBajaPrograma
        {
            get
            {
                if (!string.IsNullOrEmpty(fechaBajaEmpresa))
                {
                    return Convert.ToDateTime(fechaBajaEmpresa).ToString("dd/MM/yyyy");
                }
                else
                {
                    return string.Empty;
                }
            }
            set { fechaBajaPrograma = value; }
        }

        public string DescEstatus
        {
            get
            {
                descEstatus = (Estatus == 1 ? "ACTIVO" : "INACTIVO");
                return descEstatus;
            }
        }

        public string DescGenero
        {
            get
            {
                descGenero = (IdGenero == 1 ? "MASCULINO" : "FEMENINO");
                return descGenero;
            }
        }

        public string DescTipoColaborador
        {
            get
            {
                descTipoColaborador = (TipoColaborador == 1 ? "MASCULINO" : "FEMENINO");
                return descTipoColaborador;
            }

        }
        #endregion

        //CAMPOS NOTA EVLOCUCION MEDICA

        private string antiguedadEmpresa;

        public string AntiguedadEmpresa
        {
            get
            {
                DateTime FechaActual = DateTime.Now;
                if (FechaAltaEmpresa != null && FechaAltaEmpresa != "")
                {
                    antiguedadEmpresa = DiferenciaFechas(FechaActual, Convert.ToDateTime(FechaAltaEmpresa));
                    return antiguedadEmpresa;
                }

                return "";

            }
        }

        public string nombreCompletoEmpleado;

        public string NombreCompletoEmpleado
        {
            get
            {
                string NombreCompleto = string.Format(" {0} {1} {2} ", Nombres, ApellidoPaterno, ApellidoMaterno);
                nombreCompletoEmpleado = NombreCompleto;
                return nombreCompletoEmpleado;
            }
        }

        private string fechaDeAtencionEmpleado;

        public string FechaDeAtencionEmpleado
        {
            get
            {
                fechaDeAtencionEmpleado = DateTime.Now.ToString("dd/MM/yyyy");
                return fechaDeAtencionEmpleado;
            }
        }

        private string DiferenciaFechas(DateTime FechaActualParam, DateTime FechaAltaEmpresaParam)
        {
            int Anios;
            int Meses;
            int Dias;
            string AntiguedaEmpresaFunc = string.Empty;

            Anios = (FechaActualParam.Year - FechaAltaEmpresaParam.Year);
            Meses = (FechaActualParam.Month - FechaAltaEmpresaParam.Month);
            Dias = (FechaActualParam.Day - FechaAltaEmpresaParam.Day);

            if (Meses < 0)
            {
                Anios -= 1;
                Meses += 12;
            }

            if (Dias < 0)
            {
                Meses -= 1;
                Dias = DateTime.DaysInMonth(FechaActualParam.Year, FechaActualParam.Month);
            }

            if (Anios > 0)
            {
                AntiguedaEmpresaFunc = Anios.ToString() + " Años " + Meses.ToString() + " Meses " + Dias.ToString() + " Dias ";

            }
            else if (Anios == 0)
            {
                AntiguedaEmpresaFunc = Meses.ToString() + " Meses " + Dias.ToString() + " Dias ";
            }
            else if (Meses == 0)
            {
                AntiguedaEmpresaFunc = Dias.ToString() + " Dias ";
            }

            return AntiguedaEmpresaFunc;
        }

        public string NombreCompleto
        {
            get
            {
                return string.Format("{0} {1} {2}", this.Nombres, this.ApellidoPaterno, this.ApellidoMaterno);
            }
            set
            {
                NombreCompleto = Nombres + ApellidoPaterno + ApellidoMaterno;
            }
        }

        public string NombreCompletoMedico
        {
            get
            {
                return string.Format("{0} {1} {2}", this.Nombres, this.ApellidoPaterno, this.ApellidoMaterno);
            }
        }

        public List<EntCatNom035> CatNom035List
        {
            get
            {
                return catNom035List;
            }

            set
            {
                catNom035List = value;
            }
        }

        public List<EntCentroDeTrabajo> EntCentroDeTrabajoList
        {
            get
            {
                return entCentroDeTrabajoList;
            }

            set
            {
                entCentroDeTrabajoList = value;
            }
        }

        public string ResultadoGuia
        {
            get
            {
                return resultadoGuia;
            }

            set
            {
                resultadoGuia = value;
            }
        }

        public string EstatusGuia
        {
            get
            {
                return estatusGuia;
            }

            set
            {
                estatusGuia = value;
            }
        }

        public int IdEnvio
        {
            get
            {
                return idEnvio;
            }

            set
            {
                idEnvio = value;
            }
        }


}
}
