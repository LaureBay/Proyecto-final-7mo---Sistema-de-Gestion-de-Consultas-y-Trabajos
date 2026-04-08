using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_de_gestion_de_consultas_y_trabajos.modelos
{
    internal class sistema
    {
        private int id;
        private string titulo;
        private string descripcion;
        private string tipobd;
        private string lenguaje;
        private string ubicacion;
        private bool activo;

        public sistema() { }

        public sistema(string tit, string desc, string tbd, string leng, string ubi, bool act)
        {
            Titulo = tit;
            Descripcion = desc;
            TipoBd = tbd;
            Lenguaje = leng;
            Ubicacion = ubi;
            Activo = act;
        }

        public int Id
        {
            get => id;
            set => id = value;
        }

        public string Titulo
        {
            get => titulo;
            set => titulo = value;
        }

        public string Descripcion
        {
            get => descripcion;
            set => descripcion = value;
        }

        public string TipoBd
        {
            get => tipobd;
            set => tipobd = value;
        }

        public string Lenguaje
        {
            get => lenguaje;
            set => lenguaje = value;
        }

        public string Ubicacion
        {
            get => ubicacion;
            set => ubicacion = value;
        }

        public bool Activo
        {
            get => activo;
            set => activo = value;
        }
    }
}
