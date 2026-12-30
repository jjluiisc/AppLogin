using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using AppLogin.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AppLogin
{
    [Activity(Label = "ConfiguracionActivity")]
    public class ConfiguracionActivity : Activity
    {
        private Configuracion _config;
        private EditText _txtBaseUrl;
        private EditText _txtCompania;
        private EditText _txtTerminal;
        private EditText _txtVersion;
        private EditText _txtLiberacion;
        private EditText _txtSincronizacion;
        private Button _btnGuardar;
        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            // Create your application here

            SetContentView(Resource.Layout.activity_configuracion);

            _txtBaseUrl = FindViewById<EditText>(Resource.Id.txtBaseUrl);
            _txtCompania = FindViewById<EditText>(Resource.Id.txtCompania);
            _txtTerminal = FindViewById<EditText>(Resource.Id.txtTerminal);
            _txtVersion = FindViewById<EditText>(Resource.Id.txtVersion);
            _txtLiberacion = FindViewById<EditText>(Resource.Id.txtLiberacion);
            _txtSincronizacion = FindViewById<EditText>(Resource.Id.txtSincronizacion);
            _btnGuardar = FindViewById<Button>(Resource.Id.btnGuardar);

            CargarConfiguracion();
            _btnGuardar.Click += BtnGuardar_Click;
        }

        ///
        private void CargarConfiguracion()
        {
            _config = BdApplication.Database.ObtenerPorId(1);

            if (_config == null)
            {
                Toast.MakeText(this, "No hay configuracion guardada.", ToastLength.Long).Show();
                Finish();
                return;
            }

            _txtBaseUrl.Text = _config.BaseUrl;
            _txtCompania.Text = _config.Compania;
            _txtTerminal.Text = _config.Terminal;
            _txtVersion.Text = _config.Version;
            _txtLiberacion.Text = _config.Liberacion;
            _txtSincronizacion.Text = _config.Sincronizacion;
        }

        private void BtnGuardar_Click(object sender, System.EventArgs e)
        {
            string nuevaUrl = _txtBaseUrl.Text?.Trim();

            if (string.IsNullOrWhiteSpace(nuevaUrl))
            {
                Toast.MakeText(this, "La BaseUrl es obligatoria.", ToastLength.Long).Show();
                return;
            }

            _config.BaseUrl = nuevaUrl;
            BdApplication.Database.Guardar(_config);

            Toast.MakeText(this, "BaseUrl actualizada.", ToastLength.Short).Show();
            Finish();
        }
        ///
    }
}