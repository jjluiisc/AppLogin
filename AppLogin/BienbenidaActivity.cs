using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using AppLogin.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AppLogin
{
    [Activity(Label = "BienbenidaActivity")]
    public class BienbenidaActivity : Activity
    {
        private SessionService _session;
        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            SetContentView(Resource.Layout.activity_bienvenida);

            _session = new SessionService(this);

            string nombre = Intent.GetStringExtra("Nombre");
            if (string.IsNullOrWhiteSpace(nombre))
            {
                nombre = _session.ObtenerNombre();
            }

            if (!_session.HaySesionActiva())
            {
                StartActivity(new Intent(this, typeof(MainActivity)));
                Finish();
                return;
            }            

            TextView lblNombre = FindViewById<TextView>(Resource.Id.lblNombre);
            lblNombre.Text = nombre;

            Button btnSalir = FindViewById<Button>(Resource.Id.btnSalir);
            btnSalir.Click += BtnSalir_Click;
        }

        private void BtnSalir_Click(object sender, System.EventArgs e)
        {
            _session.CerrarSesion();

            Intent intent = new Intent(this, typeof(MainActivity));
            intent.SetFlags(ActivityFlags.ClearTop | ActivityFlags.NewTask | ActivityFlags.ClearTask);
            StartActivity(intent);
            Finish();
        }
    }
}