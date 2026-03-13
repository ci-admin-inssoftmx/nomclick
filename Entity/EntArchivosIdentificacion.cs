using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Entity
{
    public class EntArchivosIdentificacion
    {
        private int idArchivoIdentificacion;
        private int idEnvio;
        private int idGuia;
        private string nombreArchivo;
        private string extension;
        private byte[] binario;

        public int IdArchivoIdentificacion
        {
            get
            {
                return idArchivoIdentificacion;
            }

            set
            {
                idArchivoIdentificacion = value;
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

        public int IdGuia
        {
            get
            {
                return idGuia;
            }

            set
            {
                idGuia = value;
            }
        }

        public string NombreArchivo
        {
            get
            {
                return nombreArchivo;
            }

            set
            {
                nombreArchivo = value;
            }
        }

        public string Extension
        {
            get
            {
                return extension;
            }

            set
            {
                extension = value;
            }
        }

        public byte[] Binario
        {
            get
            {
                return binario;
            }

            set
            {
                binario = value;
            }
        }
    }
}
