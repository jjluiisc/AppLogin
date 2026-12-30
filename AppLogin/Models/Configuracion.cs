
using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AppLogin.Models
{
    public class Configuracion
    {
        [PrimaryKey]
        public int Id { get; set; }

        public string BaseUrl { get; set; }
        public string Compania { get; set; }
        public string Terminal { get; set; }
        public string Version { get; set; }
        public string Liberacion { get; set; }
        public string Sincronizacion { get; set; }
    }
}