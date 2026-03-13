using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.inssoftmx.Utils
{
    public class JsonTo
    {
        /// <summary>
        /// Convierte un string con formato json a un diccionario.
        /// </summary>
        /// <typeparam name="K">Tipo de objeto para la clave.</typeparam>
        /// <typeparam name="V">Tipo de onjeto para el valor.</typeparam>
        /// <param name="json">Cadena con estructura json.</param>
        /// <returns>Diccionario.</returns>
        public static Dictionary<K, V> diccionario<K, V>(string json)
        {
            return JsonConvert.DeserializeObject<Dictionary<K, V>>(json);
        }

        /// <summary>
        /// Convierte un string con formato json a una entidad.
        /// </summary>
        /// <typeparam name="E">Tipo de entidad.</typeparam>
        /// <param name="json">Cadena con estructura json.</param>
        /// <returns>Entidad.</returns>
        public static E entidad<E>(string json)
        {
            return JsonConvert.DeserializeObject<E>(json);
        }

        /// <summary>
        /// Convierte un string con formato json a un objeto dinamico.
        /// </summary>
        /// <param name="json">Cadena con estructura json.</param>
        /// <returns>Objeto dinamico.</returns>
        public static dynamic objecto(string json)
        {
            return JObject.Parse(json);
        } 
    }
}
