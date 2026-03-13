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
    public class BusAuxiliaresDiagnosticos
    {
        public List<EntCatAuxiliaresDiagnosticos> listaAux()
        {
            List<EntCatAuxiliaresDiagnosticos> lista = new DatAuxiliaresDiagnósticos().listaAuxiliares();
            return lista;
        }

        public int InsertAuxiliares(List<EntAuxiliaresDiagnosticos> auxlst)
        {
            try
            {
                int insertaux = new DatAuxiliaresDiagnósticos().InsertarAuxDiag(auxlst);
                return insertaux;
            }
            catch (Exception)
            {

                throw;
            }

        }

        public List<EntAuxiliaresDiagnosticos> lstEntAux(int IdEmpleado, string Fecha)
        {
            List<EntAuxiliaresDiagnosticos> EntAux = new DatAuxiliaresDiagnósticos().lstSelectModLab(IdEmpleado, Fecha);
            return EntAux;
        }
        public int UpdateAuxiliares(List<EntAuxiliaresDiagnosticos> auxlst)
        {
            int insertaux = new DatAuxiliaresDiagnósticos().UpdateAuxDiag(auxlst);
            return insertaux;
        }

        public int updateAuxiliaresArchivo(int idHistoriaClinica, string tipoArchivo)
        {
            int insertaux = new DatAuxiliaresDiagnósticos().updateArchivosAuxiliares(idHistoriaClinica, tipoArchivo);
            return insertaux;
        }


        public int insertAuxiliaresArchivo(List<EntAuxiliaresDiagnosticoArchivo> EntArchivo, int idHistoriaClinica)
        {
            int insertaux = new DatAuxiliaresDiagnósticos().insertaArchivosAuxiliares(EntArchivo, idHistoriaClinica);
            return insertaux;
        }

        public int deleteArchivos(int IdHistoriaClinica)
        {
            int delete = new DatAuxiliaresDiagnósticos().deleteArchivos(IdHistoriaClinica);
            return delete;
        }

        /// <summary>
        /// Sobrecarga del metodo deleteArchivos
        /// </summary>
        /// <param name="IdHistoriaClinica">id de historia clinica que será editada</param>
        /// <param name="idArchivos">id de archivos que NO se van a ELIMINAR deben estar separados por coma</param>
        /// <returns></returns>
        public int deleteArchivos(int IdHistoriaClinica, string idArchivos)
        {
            int delete = new DatAuxiliaresDiagnósticos().deleteArchivos(IdHistoriaClinica, idArchivos);
            return delete;
        }
        public int insertArchivo(EntAuxiliaresDiagnosticoArchivo EntArchivo)
        {
            int insertaux = new DatAuxiliaresDiagnósticos().insertaArchivo(EntArchivo);
            return insertaux;
        }

        public int insertChunk(string fragmento, int idHistoriaClinica, int idTipoAuxiliar)
        {
            int insertaux = new DatAuxiliaresDiagnósticos().insertChunked(fragmento, idHistoriaClinica, idTipoAuxiliar);
            return insertaux;
        }

        public List<String> getChunked(int idHistoriaClinica, int idTipoAuxiliar)
        {
            List<String> listChuked = new DatAuxiliaresDiagnósticos().getChunked(idHistoriaClinica, idTipoAuxiliar);
            return listChuked;
        }

        public int deleteChunkedArchivos(int idHistoriaClinica, int idTipoAuxiliar)
        {
            return new DatAuxiliaresDiagnósticos().deleteChunkedArchivos(idHistoriaClinica, idTipoAuxiliar);
        }


        public List<EntAuxiliaresDiagnosticoArchivo> getArchivosHistoria(int IdHistoriaClinica)
        {
            List<EntAuxiliaresDiagnosticoArchivo> entArchivos = new DatAuxiliaresDiagnósticos().getArchivosAuxiliares(IdHistoriaClinica);
            return entArchivos;
        }
        /// <summary>
        /// Metodo para consultar archivo y sus propiedades
        /// </summary>
        /// <param name="IdHistoria">...</param>
        /// <param name="idArchivo">...</param>
        /// <returns></returns>
        public DataTable ArchivosHistoriaClinica(int IdHistoria, int idArchivo)
        {
            return new DatAuxiliaresDiagnósticos().ArchivosHistoriaClinica(IdHistoria, idArchivo);
        }
    }
}
