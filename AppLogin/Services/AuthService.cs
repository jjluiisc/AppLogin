using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using AppLogin.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;

namespace AppLogin.Services
{
    public class AuthService
    {
        ///
        private readonly HttpClient _httpClient;
        private string _baseUrl;


        // En emulador Android, localhost de la PC es 10.0.2.2
        // _baseUrl = "http://192.168.0.202:5269";
        // _baseUrl = "http://10.0.2.2:5269";


        public AuthService(string baseUrl)
        {
            _baseUrl = baseUrl;
            _httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(30)
            };
        }

        public async Task<Respuesta<Usuario>> LoginAsync(LoginRequest login)
        {
            try
            {
                // Si la configuracion cambio, usa la URL nueva
                Configuracion config = BdApplication.Database.ObtenerPorId(1);
                if (config != null && !string.IsNullOrWhiteSpace(config.BaseUrl))
                {
                    _baseUrl = config.BaseUrl;
                }

                string json = JsonConvert.SerializeObject(login);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await _httpClient.PostAsync(_baseUrl+"/api/Usuarios/Login", content);
                string body = await response.Content.ReadAsStringAsync();

                Respuesta<Usuario> resultado = JsonConvert.DeserializeObject<Respuesta<Usuario>>(body);
                if (resultado != null)
                    return resultado;

                return Respuesta<Usuario>.Error((int)response.StatusCode, "No se pudo interpretar la respuesta del login.");
            }
            catch (Exception ex)
            {
                return Respuesta<Usuario>.Error(500, "Error al conectar con el servicio de login.", ex.Message);
            }
        }

        /*public async Task<Respuesta<Informacion>> ObtenerInformacionAsync(string estatus = "ACTIVO")
        {
            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync($"/api/Informacion/{estatus}");
                string body = await response.Content.ReadAsStringAsync();

                Respuesta<Informacion> resultado = JsonConvert.DeserializeObject<Respuesta<Informacion>>(body);
                if (resultado != null)
                    return resultado;

                return Respuesta<Informacion>.Error((int)response.StatusCode, "No se pudo interpretar la información.");
            }
            catch (Exception ex)
            {
                return Respuesta<Informacion>.Error(500, "Error al consultar la información.", ex.Message);
            }
        }*/
    
    ///
    }
}