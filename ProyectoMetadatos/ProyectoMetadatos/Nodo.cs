using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMetadatos
{
   public sealed class Nodo<T>
    {
        //Atributos
        public T Nombre { get; set; }
        public T Ruta{ get; set; }
        public T Formato { get; set; }
        public T Fecha { get; set; }
        public Nodo<T> Next { get; set; }


        //metodo constructor para asignarle valor y decirle cual va a ser el valor del nodo siguiente

        public Nodo(T nombre, T ruta, T formato, T fecha)
        {
            Nombre = nombre;
            Ruta = ruta;
            Formato = formato;
            Fecha = fecha;
            Next = null;

        }
        }
    }
