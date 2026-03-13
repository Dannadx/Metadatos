using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoMetadatos
{
    public class ListaE<T>
    {
        //le digo cual es el primero y cual es el ultimo
        public Nodo<T> cabeza { get; set; }
        public Nodo<T> medio { get; set; }
        public Nodo<T> ultimo { get; set; }

        //atributo entero para contar cuantos nodos hay



        //metodo para crear nodos
        public void InsertarALACabeza(T nombre, T ruta, T formato, T fecha)//value va a recibir los valores para crear los nodos
        {
            //crear un nuevo nodo (se crea en la memoria RAM)
            //guarda variable y le va a definir su tipo de dato
            var newNodo = new Nodo<T>(nombre, ruta, formato, fecha); //creamos un nuevo objeto
            //hacer que el nuevo nodo apunte al que antes era el primeero
            newNodo.Next = cabeza;
            cabeza = newNodo;

            if (ultimo == null)
                //usamos llave cuando hay más de una instrucción, si solamente es una no es necesario.
                // {
                //     ultimo = cabeza;
                // }
                ultimo = cabeza;



        }

        //metodo para insertar al final
        public void InsertarAlFinal(T nombre, T ruta, T formato, T fecha)
        {
            var newNodo = new Nodo<T>(nombre, ruta, formato, fecha);
            if (cabeza == null)
            {
                cabeza = newNodo;
                ultimo = newNodo;
                return;
            }

            Nodo<T> actual = cabeza;

            while (actual.Next != null)
            {
                actual = actual.Next;
            }

            actual.Next = newNodo;
            actual = newNodo;
        }
        //Método para insertar en el medio
        public void InsertarEnMedio(T nombre, T ruta, T formato, T fecha)
        {
            //creamos objeto con los valores
            var newNodo = new Nodo<T>(nombre, ruta, formato, fecha);

            if (cabeza == null)
            {
                cabeza = newNodo;
                return;
            }
            Nodo<T> actual = cabeza;
            newNodo.Next = actual.Next;
            actual.Next = newNodo;
        }
        //metodod para mostrar en la listbox
        public void Mostrar(ListBox lista)
        {
            lista.Items.Clear();
            Nodo<T> actual = cabeza;

            while (actual != null)
            {
                lista.Items.Add(actual.Nombre + " " + actual.Ruta + " " + actual.Formato + " " + actual.Fecha);
                actual = actual.Next;
            }

        }
        public void Eliminar(T nombre)
        {
            // si la lista está vacía
            if (cabeza == null)
                return;

            // si el nodo a eliminar es el primero
            if (cabeza.Nombre.Equals(nombre))
            {
                cabeza = cabeza.Next;
                return;
            }

            Nodo<T> actual = cabeza;

            // buscar el nodo anterior al que se quiere eliminar
            while (actual.Next != null && !actual.Next.Nombre.Equals(nombre))
            {
                actual = actual.Next;
            }

            // si lo encontró lo elimina
            if (actual.Next != null)
            {
                actual.Next = actual.Next.Next;
            }
        }
        //metodo para buscar
        public Nodo<T> Buscar(string nombre)
        {
            Nodo<T> actual = cabeza;

            while (actual != null)
            {
                if (actual.Nombre.Equals(nombre))
                {
                    return actual;
                }

                actual = actual.Next;
            }

            return null;
        }
    }
}
