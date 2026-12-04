using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace PAW_Proyecto2_MauricioSolorzanoBarrantes.Servicio
{
    public class ServicioApi
    {
        private static readonly HttpClient cliente = new HttpClient();

        public ServicioApi()
        {
            // Configurar la dirección base de la API desde el archivo de configuración
            if (cliente.BaseAddress == null)
            {
                // Obtener la dirección de la API desde el archivo de configuración
                string direccionApi = ConfigurationManager.AppSettings["ApiUrl"];
                // Validar que la dirección de la API no esté vacía
                if (string.IsNullOrWhiteSpace(direccionApi))
                {
                    // Lanzar una excepción si la dirección de la API no está configurada
                    throw new Exception("No se ha configurado la dirección de la API.");
                }
                // Establecer la dirección base del cliente HTTP
                cliente.BaseAddress = new Uri(direccionApi);
            }
        }

        // Consultar información (GET)
        public async Task<T> ObtenerAsync<T>(string endpoint, string token = null)
        {
            return await EnviarAsync<T>(HttpMethod.Get, endpoint, null, token);
        }

        // Registrar información (POST)
        public async Task<T> RegistrarAsync<T>(string endpoint, object datos, string token = null)
        {
            return await EnviarAsync<T>(HttpMethod.Post, endpoint, datos, token);
        }

        // Actualizar información (PUT)
        public async Task<T> ActualizarAsync<T>(string endpoint, object datos, string token = null)
        {
            return await EnviarAsync<T>(HttpMethod.Put, endpoint, datos, token);
        }

        // Eliminar o desactivar información (DELETE)
        public async Task<T> EliminarAsync<T>(string endpoint, string token = null)
        {
            return await EnviarAsync<T>(HttpMethod.Delete, endpoint, null, token);
        }

        // Método encargado de realizar las solicitudes HTTP a la API
        private async Task<T> EnviarAsync<T>(
            HttpMethod metodo,
            string endpoint,
            object datos,
            string token)
        {
            using (var solicitud = new HttpRequestMessage(metodo, endpoint))
            {
                // Agregar el token JWT cuando sea necesario
                if (!string.IsNullOrWhiteSpace(token))
                {
                    solicitud.Headers.Authorization =
                        new AuthenticationHeaderValue("Bearer", token);
                }

                // Convertir los datos a JSON
                if (datos != null)
                {
                    string json = JsonConvert.SerializeObject(datos);

                    solicitud.Content = new StringContent(
                        json,
                        Encoding.UTF8,
                        "application/json"
                    );
                }

                using (var respuesta = await cliente.SendAsync(solicitud))
                {
                    string contenido = await respuesta.Content.ReadAsStringAsync();

                    // Comprobar si la solicitud fue exitosa
                    if (!respuesta.IsSuccessStatusCode)
                    {
                        throw new Exception(
                            "Error en la API: " +
                            (int)respuesta.StatusCode + " - " +
                            contenido
                        );
                    }

                    // Si la API no devuelve contenido
                    if (string.IsNullOrWhiteSpace(contenido))
                    {
                        return default(T);
                    }

                    // Convertir la respuesta JSON al tipo solicitado
                    return JsonConvert.DeserializeObject<T>(contenido);
                }
            }
        }
    }
}