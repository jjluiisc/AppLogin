using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using AppLogin.Dao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;

namespace AppLogin
{
    [Application]
    public class BdApplication : Application
    {
        private static ZorroDatabaseHelper _database;

        public static ZorroDatabaseHelper Database =>
            _database ??= new ZorroDatabaseHelper(
                Path.Combine(
                    System.Environment.GetFolderPath(System.Environment.SpecialFolder.LocalApplicationData),
                    "Zorro.db3"));

        public BdApplication(IntPtr handle, JniHandleOwnership transfer): base(handle, transfer)
        {
        }

        public override void OnCreate()
        {
            base.OnCreate();

            // Fuerza la creación de la base al arrancar la app
            var db = Database;
        }
    }
}