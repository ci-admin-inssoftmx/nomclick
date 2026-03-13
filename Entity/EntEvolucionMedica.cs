using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntEvolucionMedica
    {
        public int IdEvolucionMedica { get; set; }

        public EntEmpleado Empleado { get; set; }

        public int EdadEmpleado { get; set; }

        public string AntiguedadEmpresa { get; set; }

        public string AntiguedadPuesto { get; set; }

        public EntCatLugaresTrabajo UnidadOperativaEmpleado { get; set; }

        public EntCatNivelesEmpresa PuestoEmpleado { get; set; }

        private string impresionDiagnostica;

        public string ImpresionDiagnostica
        {
            get { return impresionDiagnostica; }
            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new ApplicationException("Impresión diagnóstica no puede estar vacía");
                impresionDiagnostica = value;
            }
        }


        public DateTime FechaAtencion { get; set; }

        public EntCatTipoAtencionMedica AtencionMedica { get; set; }

        public EntEmpleado Medico { get; set; }

        public string Subjetivo { get; set; }

        public string Objetivo { get; set; }

        public string Evaluacion { get; set; }

        public string PlanEvolucion { get; set; }
        
        public DateTime ProximaConsulta { get; set; }
        public string Archivo { get; set; }

        public byte[] archivoPdf { get; set; }

        private string fechaAtencionMedica;

        public int Incapacidad { get; set; }

        public string FechaAtencionMedica
        {
            get
            {
                fechaAtencionMedica = FechaAtencion.ToString("yyyy/MM/dd");
                return fechaAtencionMedica;
            }

        }

        private string fechaProximaConsultaMedica;

        public string FechaProximaConsultaMedica
        {
            get
            {
                fechaProximaConsultaMedica = ProximaConsulta.ToString("yyyy-MM-dd hh:mm:ss.mmm");
                return fechaProximaConsultaMedica;
            }

        }

        public string Observaciones { get; set; }

        public string fechaStr { get; set; }

        public string fechaStrProximaConsulta { get; set; }

        public EntGrupoEnfermedades entGrupoEnfermedades;

        public EntTipoConsulta entTipoConsulta;

        public string Extension { get; set; }

        public string NombreArchivo { get; set; }
    }
}
