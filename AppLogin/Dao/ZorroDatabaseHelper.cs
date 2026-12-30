using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using AppLogin.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppLogin.Dao
{
    public class ZorroDatabaseHelper
    {
        private readonly SQLiteConnection _db;

        public ZorroDatabaseHelper(string dbPath)
        {
            _db = new SQLiteConnection(dbPath);
            _db.CreateTable<Configuracion>();
        }

        public List<Configuracion> ObtenerTodas()
        {
            return _db.Table<Configuracion>().ToList();
        }

        public Configuracion ObtenerPorId(int id)
        {
            return _db.Table<Configuracion>().Where(t => t.Id == id).FirstOrDefault();
        }

        public int Guardar(Configuracion configuracion)
        {
            return _db.InsertOrReplace(configuracion);
        }

        public int Eliminar(Configuracion configuracion)
        {
            return _db.Delete(configuracion);
        }
    }
}