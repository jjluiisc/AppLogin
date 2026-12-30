using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using AndroidX.AppCompat.App;
using AndroidX.AppCompat.Widget;
using AppLogin.Models;
using AppLogin.Services;
using AppLogin.ViewModel;
using Google.Android.Material.FloatingActionButton;
using Google.Android.Material.Snackbar;
using System;
using System.Threading.Tasks;

namespace AppLogin
{
    [Activity(Label = "@string/app_name", Theme = "@style/AppTheme.NoActionBar", MainLauncher = true)]
    public class MainActivity : AppCompatActivity
    {
        private LoginViewModel _viewModel;
        private SessionService _session;
        private Android.Widget.EditText _txtUsuario;
        private Android.Widget.EditText _txtPassword;
        private Android.Widget.Button _btnLogin;
        private long _ultimoClickVersion;
        private Configuracion _config;

        private Android.Widget.TextView _lblSincronizacion;
        private Android.Widget.TextView _lblCompania;
        private Android.Widget.TextView _lblTerminal;
        private Android.Widget.TextView _lblVersion;
        private Android.Widget.TextView _lblLiberacion;

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            Xamarin.Essentials.Platform.Init(this, savedInstanceState);

            _session = new SessionService(this);

            if (_session.HaySesionActiva())
            {
                Intent bienvenida = new Intent(this, typeof(BienbenidaActivity));
                bienvenida.PutExtra("Nombre", _session.ObtenerNombre());
                StartActivity(bienvenida);
                Finish();
                return;
            }

            SetContentView(Resource.Layout.activity_main);

            Toolbar toolbar = FindViewById<Toolbar>(Resource.Id.toolbar);
            SetSupportActionBar(toolbar);

            FloatingActionButton fab = FindViewById<FloatingActionButton>(Resource.Id.fab);
            fab.Click += FabOnClick;

            _lblSincronizacion = FindViewById<Android.Widget.TextView>(Resource.Id.lblSincronizacion);
            _lblCompania = FindViewById<Android.Widget.TextView>(Resource.Id.lblCompania);
            _lblTerminal = FindViewById<Android.Widget.TextView>(Resource.Id.lblTerminal);
            _lblVersion = FindViewById<Android.Widget.TextView>(Resource.Id.lblVersion);
            _lblLiberacion = FindViewById<Android.Widget.TextView>(Resource.Id.lblLiberacion);

            Obtener();
            _viewModel = new LoginViewModel(_config.BaseUrl);

            _txtUsuario = FindViewById<Android.Widget.EditText>(Resource.Id.txtUsuario);
            _txtPassword = FindViewById<Android.Widget.EditText>(Resource.Id.txtPassword);
            _btnLogin = FindViewById<Android.Widget.Button>(Resource.Id.btnLogin);

            _viewModel.PropertyChanged += ViewModel_PropertyChanged;
            _btnLogin.Click += BtnLogin_Click;
            _lblVersion.Click += LblVersion_Click;
        }

        private void ViewModel_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            RunOnUiThread(() =>
            {
                _btnLogin.Enabled = !_viewModel.Ocupado;

                if (e.PropertyName == nameof(LoginViewModel.Mensaje) &&
                    !string.IsNullOrWhiteSpace(_viewModel.Mensaje))
                {
                    Android.Widget.Toast.MakeText(this, _viewModel.Mensaje, Android.Widget.ToastLength.Long).Show();
                }
            });
        }
        private async void BtnLogin_Click(object sender, EventArgs e)
        {
            // 1. Leer lo que escribio el usuario
            string usuarioCapturado = _txtUsuario.Text;
            string passwordCapturado = _txtPassword.Text;

            // 2. Pasarlo al ViewModel
            _viewModel.Usuario = usuarioCapturado;
            _viewModel.Password = passwordCapturado;

            // 3. Si ya hay un login en curso, no repetirlo
            if (_viewModel.Ocupado)
            {
                Android.Widget.Toast.MakeText(
                    this,
                    "Espere, el login ya se esta procesando.",
                    Android.Widget.ToastLength.Short).Show();
                return;
            }

            // 4. Pedirle al ViewModel que haga el login
            await _viewModel.LoginAsync();

            if (_viewModel.LoginExitoso)
            {
                _session.GuardarSesion(_viewModel.Nombre);

                Intent intent = new Intent(this, typeof(BienbenidaActivity));
                intent.PutExtra("Nombre", _viewModel.Nombre);
                StartActivity(intent);
                Finish();
            }
        }

        public override bool OnCreateOptionsMenu(IMenu menu)
        {
            MenuInflater.Inflate(Resource.Menu.menu_main, menu);
            return true;
        }

        public override bool OnOptionsItemSelected(IMenuItem item)
        {
            int id = item.ItemId;
            if (id == Resource.Id.action_settings)
            {
                return true;
            }

            return base.OnOptionsItemSelected(item);
        }

        private void FabOnClick(object sender, EventArgs eventArgs)
        {
            View view = (View) sender;
            Snackbar.Make(view, "Replace with your own action", Snackbar.LengthLong)
                .SetAction("Action", (View.IOnClickListener)null).Show();
        }

        public override void OnRequestPermissionsResult(int requestCode, string[] permissions, [GeneratedEnum] Android.Content.PM.Permission[] grantResults)
        {
            Xamarin.Essentials.Platform.OnRequestPermissionsResult(requestCode, permissions, grantResults);

            base.OnRequestPermissionsResult(requestCode, permissions, grantResults);
        }

        public void Obtener()
        {
            Configuracion config = BdApplication.Database.ObtenerPorId(1);

            if (config == null)
            {
                config = new Configuracion
                {
                    Id = 1,
                    BaseUrl = "http://192.168.0.202:5269",
                    Compania = "02",
                    Terminal = "terminal 1",
                    Version = "0.1.0",
                    Liberacion = "2021-10-31",
                    Sincronizacion = "2026-11-14 20:18:12"
                };

                BdApplication.Database.Guardar(config);
                config = BdApplication.Database.ObtenerPorId(1);
            }

            _config = config;
            MostrarConfiguracion(config);
        }

        private void MostrarConfiguracion(Configuracion config)
        {
            if (config == null)
                return;

            _lblSincronizacion.Text = config.Sincronizacion;
            _lblCompania.Text = config.Compania;
            _lblTerminal.Text = config.Terminal;
            _lblVersion.Text = config.Version;
            _lblLiberacion.Text = config.Liberacion;
        }

        protected override void OnResume()
        {
            base.OnResume();

            if (_viewModel != null && _lblVersion != null)
            {
                Obtener();
                if (_config != null)
                {
                    _viewModel.ActualizarBaseUrl(_config.BaseUrl);
                }
            }
        }

        private void LblVersion_Click(object sender, EventArgs e)
        {
            long ahora = DateTime.Now.Ticks / TimeSpan.TicksPerMillisecond;

            if (ahora - _ultimoClickVersion <= 400)
            {
                StartActivity(typeof(ConfiguracionActivity));
            }

            _ultimoClickVersion = ahora;
        }
    }
}
