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
    public class Respuesta<T>
    {
        public bool Exito { get; set; }
        public int Codigo { get; set; }
        public string Mensaje { get; set; }
        public string Detalle { get; set; }
        public T Resultado { get; set; }

        public static Respuesta<T> Ok(T resultado, string mensaje = "Operación exitosa.")
        {
            return new Respuesta<T>
            {
                Exito = true,
                Codigo = 200,
                Mensaje = mensaje,
                Detalle = null,
                Resultado = resultado
            };
        }

        public static Respuesta<T> Error(int codigo, string mensaje, string detalle = null)
        {
            return new Respuesta<T>
            {
                Exito = false,
                Codigo = codigo,
                Mensaje = mensaje,
                Detalle = detalle,
                Resultado = default
            };
        }
    }
}