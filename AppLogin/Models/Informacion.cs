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
    public class Informacion
    {
        public int IdInformacion { get; set; }
        public string Version { get; set; }
        public DateTime FechaLiberacion { get; set; }
        public string Estatus { get; set; }
        public string Observaciones { get; set; }
        public bool EsActivo { get; set; }
    }
}