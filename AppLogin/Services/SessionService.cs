using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AppLogin.Services
{
    public class SessionService
    {
        private const string PrefsName = "AppLoginSesion";
        private const string KeySesionActiva = "SesionActiva";
        private const string KeyNombre = "Nombre";

        private readonly ISharedPreferences _prefs;

        public SessionService(Context context)
        {
            _prefs = context.GetSharedPreferences(PrefsName, FileCreationMode.Private);
        }

        public void GuardarSesion(string nombre)
        {
            ISharedPreferencesEditor editor = _prefs.Edit();
            editor.PutBoolean(KeySesionActiva, true);
            editor.PutString(KeyNombre, nombre ?? string.Empty);
            editor.Apply();
        }

        public bool HaySesionActiva()
        {
            return _prefs.GetBoolean(KeySesionActiva, false)
                && !string.IsNullOrWhiteSpace(ObtenerNombre());
        }

        public string ObtenerNombre()
        {
            return _prefs.GetString(KeyNombre, string.Empty);
        }

        public void CerrarSesion()
        {
            ISharedPreferencesEditor editor = _prefs.Edit();
            editor.Clear();
            editor.Apply();
        }
    }
}