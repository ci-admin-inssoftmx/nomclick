using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntEmpresas
    {
        private string claveGiro;
        private int idGrupo;
        private string valor;
        private string licencias;
        private string tipoPlan;
        private string licenciasEnUso;
        private string telefono;
        public bool esEnSesion {get;set;}
        public int licenciasAsignadas { get; set; }
        public int eslicenciBajoDemanda { get; set; }

        public int IdEmpresa { get; set; }

        //public string DescEmpresa { get; set; }
        public string descEmpresa;

        public string DescEmpresa
        {
            get { return descEmpresa; }
            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new ApplicationException("El nombre de la empresa es obligatorio");
                descEmpresa = value;
            }
        }

        //public int IdEmpresaPadre { get; set; }

        public int idEmpresaPadre;

        public int IdEmpresaPadre
        {
            get { return idEmpresaPadre; }
            set
            {
                if (value == 0)
                    throw new ApplicationException("Es necesario seleccionar una empresa");
                idEmpresaPadre = value;
            }
        }


        public string Calle { get; set; }
        public string NumeroExterior { get; set; }
        public string NumeroInterior { get; set; }
        public EntCodigosPostales CodigoPostal { get; set; }

        ////public string RFC { get; set; }
        public string rfc;

        public string RFC
        {
            get { return rfc; }
            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new ApplicationException("El RFC de la empresa es obligatorio");
                rfc = value;
            }
        }

        //public string RazonSocial { get; set; }
        private string razonSocial;

        public string RazonSocial
        {
            get { return razonSocial; }
            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new ApplicationException("La razón social de la empresa es obligatorio");
                razonSocial = value;
            }
        }

        //public string RepresentanteLegal { get; set; }
        private string representanteLegal;

        public string RepresentanteLegal
        {
            get { return representanteLegal; }
            set
            {
                if (string.IsNullOrEmpty(value))
                    throw new ApplicationException("El representante legal de la empresa es obligatorio");
                representanteLegal = value;
            }
        }


        public int Estatus { get; set; }
        public byte[] Logo { get; set; }

        public string logoStr
        {
            get; set;
        }
        public string AvisoPrivacidad { get; set; }

        public EntEmpresas Empresa { get; set; }

        public string DescSubEmpresa { get; set; }

        public string descEstatus;

        public string DescEstatus
        {
            get
            {
                descEstatus = (Estatus == 1 ? "Activo" : "Inactivo");
                return descEstatus;
            }
        }

        public string ClaveGiro
        {
            get
            {
                return claveGiro;
            }

            set
            {
                claveGiro = value;
            }
        }

        public int IdGrupo
        {
            get
            {
                return idGrupo;
            }

            set
            {
                idGrupo = value;
            }
        }

        public string Valor
        {
            get
            {
                return valor;
            }

            set
            {
                valor = value;
            }
        }

        public string Licencias
        {
            get
            {
                return licencias;
            }

            set
            {
                licencias = value;
            }
        }

        public string TipoPlan
        {
            get
            {
                return tipoPlan;
            }

            set
            {
                tipoPlan = value;
            }
        }

        public string LicenciasEnUso
        {
            get
            {
                return licenciasEnUso;
            }

            set
            {
                licenciasEnUso = value;
            }
        }

        public string Telefono
        {
            get
            {
                return telefono;
            }

            set
            {
                telefono = value;
            }
        }
    }
}
