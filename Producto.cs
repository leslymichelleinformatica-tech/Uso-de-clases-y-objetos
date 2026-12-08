using System;
using System.Collections.Generic;
using System.Text;

namespace TiendaEscolar
{
    internal class Producto
    {
        private string nombre;
        private decimal precio;
        private int existencia;
        private string codigo;

            public Producto(string codigo, string nombre, decimal precio, int existencia)
            {
                if (string.IsNullOrWhiteSpace(codigo))
                    throw new ArgumentException("El codigo no puede estar vacio");

                if (string.IsNullOrWhiteSpace(nombre))
                    throw new ArgumentException("El nombre no puede estar vacio");

                if (precio <= 0)
                    throw new ArgumentException("El precio debe ser mayor que cero");

                if (existencia < 0)
                    throw new ArgumentException("La existencia no puede ser negativa");

                this.codigo = codigo;
                this.nombre = nombre;
                this.precio = precio;
                this.existencia = existencia;
            }

            //  propiedades

            public string Codigo
            {
                get { return codigo; }
            }

            public string Nombre
            {
                get { return nombre; }
                set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        nombre = value;
                    else
                        Console.WriteLine("El nombre no puede estar vacio");
                }
            }

            public decimal Precio
            {
                get { return precio; }
                set
                {
                    if (value > 0)
                        precio = value;
                    else
                        Console.WriteLine("El precio debe ser mayor que cero");
                }
            }

            public int Existencia
            {
                get { return existencia; }
                set
                {
                    if (value >= 0)
                    {
                        existencia = value;
                    }
                    else
                    {
                        Console.WriteLine("La existencia no puede ser negativa");
                    }
                }
            }

            //  metodo para vender productos

            public void Vender(int cantidad)
            {
                if (cantidad <= 0)
                {
                    Console.WriteLine("La cantidad debe ser mayor que cero");
                }
                else if (cantidad > existencia)
                {
                    Console.WriteLine("No contamos con esa cantidad");
                }
                else
                {
                    Existencia = existencia - cantidad;
                    Console.WriteLine("Venta realizada correctamente");
                }
            }

            //  metodo para reabastecer

            public void Reabastecer(int cantidad)
            {
                if (cantidad <= 0)
                {
                    Console.WriteLine("La cantidad debe ser mayor que cero");
                }
                else
                {
                    existencia += cantidad;
                    Console.WriteLine("Producto reabastecido correctamente");
                }
            }

            // metodo para mostrar información

            public void MostrarInformacion()
            {
                Console.WriteLine("Codigo: " + Codigo);
                Console.WriteLine("Nombre: " + Nombre);
                Console.WriteLine("Precio: " + Precio);
                Console.WriteLine("Existencia: " + Existencia);
               
            }
        }
    }
