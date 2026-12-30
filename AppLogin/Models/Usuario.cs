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

namespace AppLogin.Models
{
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public string Compania { get; set; }
        public string usuario { get; set; }
        public string Password { get; set; }
        public string Nombre { get; set; }
        public bool EsActivo { get; set; }
    }
}