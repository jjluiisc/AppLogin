using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using AppLogin.Models;
using AppLogin.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace AppLogin.ViewModel
{
    public class LoginViewModel : INotifyPropertyChanged
    {
        private AuthService _authService;

        private string _usuario;
        private string _password;
        private string _mensaje;
        private string _nombre;
        private bool _ocupado;
        private bool _loginExitoso;

        public event PropertyChangedEventHandler PropertyChanged;

        public LoginViewModel(string baseUrl)
        {
            _authService = new AuthService(baseUrl);
        }

        public void ActualizarBaseUrl(string baseUrl)
        {
            _authService = new AuthService(baseUrl);
        }

        public bool Ocupado
        {
            get => _ocupado;
            set
            {
                _ocupado = value;
                OnPropertyChanged();
            }
        }

        public string Usuario
        {
            get => _usuario;
            set { _usuario = value; OnPropertyChanged(); }
        }

        public string Password
        {
            get => _password;
            set { _password = value; OnPropertyChanged(); }
        }

        public string Mensaje
        {
            get => _mensaje;
            set { _mensaje = value; OnPropertyChanged(); }
        }

        public string Nombre
        {
            get => _nombre;
            set { _nombre = value; OnPropertyChanged(); }
        }

        public bool LoginExitoso
        {
            get => _loginExitoso;
            set { _loginExitoso = value; OnPropertyChanged(); }
        }


        public async Task LoginAsync()
        {
            LoginExitoso = false;

            if (string.IsNullOrWhiteSpace(Usuario) || string.IsNullOrWhiteSpace(Password))
            {
                Mensaje = "Usuario y Password son obligatorios.";
                return;
            }

            Ocupado = true;

            Respuesta<Usuario> respuesta = await _authService.LoginAsync(new LoginRequest
            {
                Usuario = Usuario,
                Password = Password
            });

            Ocupado = false;
            Mensaje = respuesta?.Mensaje ?? "No hubo respuesta del servicio.";

            if (respuesta?.Exito == true && respuesta.Resultado != null)
            {
                Nombre = respuesta.Resultado.Nombre;
                LoginExitoso = true;
            }
        }

        private void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}