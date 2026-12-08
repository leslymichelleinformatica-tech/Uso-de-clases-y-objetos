namespace TiendaEscolar
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            
            {
                // registrar los tres productos

                Producto producto1 = RegistrarProducto(1);
                Producto producto2 = RegistrarProducto(2);
                Producto producto3 = RegistrarProducto(3);

                // mostrar productos 

                Console.WriteLine("~~~~ PRODUCTOS REGISTRADOS ~~~~");

                producto1.MostrarInformacion();
                producto2.MostrarInformacion();
                producto3.MostrarInformacion();

                // realizar ventas

                Console.WriteLine("~~~~ VENTAS ~~~~");

                VenderProducto(producto1);
                VenderProducto(producto2);
                VenderProducto(producto3);

                // reabastecer productos

                Console.WriteLine("~~~~ REABASTECIMIENTO ~~~~");

                ReabastecerProducto(producto1);
                ReabastecerProducto(producto2);
                ReabastecerProducto(producto3);

                // mostrar inventario actualizado

                Console.WriteLine("~~~~ INVENTARIO ACTUALIZADO ~~~~");

                producto1.MostrarInformacion();
                producto2.MostrarInformacion();
                producto3.MostrarInformacion();
                Console.ReadKey();
            }

            // metodo para registrar productos

            static Producto RegistrarProducto(int numero)
            {
                Console.WriteLine("~~~~ REGISTRAR PRODUCTO " + numero + " ~~~~");

                // solicitar codigo

                Console.Write("Ingrese el codigo: ");
                string codigo = Console.ReadLine();

                while (string.IsNullOrWhiteSpace(codigo))
                {
                    Console.WriteLine("El codigo no puede estar vacio");
                    Console.Write("Ingrese nuevamente el codigo: ");
                    codigo = Console.ReadLine();
                }

                // solicitar nombre

                Console.Write("Ingrese el nombre: ");
                string nombre = Console.ReadLine();

                while (string.IsNullOrWhiteSpace(nombre))
                {
                    Console.WriteLine("El nombre no puede estar vacio");
                    Console.Write("Ingrese nuevamente el nombre: ");
                    nombre = Console.ReadLine();
                }

                // solicitar precio

                decimal precio;

                Console.Write("Ingrese el precio: ");

                while (true)
                {
                    string entradaPrecio = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(entradaPrecio))
                    {
                        Console.WriteLine("El precio no puede estar vacio");
                    }
                    else if (!decimal.TryParse(entradaPrecio, out precio))
                    {
                        Console.WriteLine("Debe ingresar un precio valido");
                    }
                    else if (precio <= 0)
                    {
                        Console.WriteLine("El precio debe ser mayor que cero");
                    }
                    else
                    {
                        break;
                    }

                    Console.Write("Ingrese nuevamente el precio: ");
                }

                // solicitar cantidad existente

                int existencia;

                Console.Write("Ingrese la existencia:");

                while (!int.TryParse(Console.ReadLine(), out existencia) || existencia < 0)
                {
                    Console.WriteLine("La  existencia no puede estar vacia ni ser negativa");
                    Console.Write("Ingrese nuevamente la existencia: ");
                }

                // crear objeto

                return new Producto(codigo, nombre, precio, existencia);
            }

            // metodo para solicitar cantidades

            static int SolicitarCantidad(string mensaje)
            {
                int cantidad;

                Console.Write(mensaje);

                while (!int.TryParse(Console.ReadLine(), out cantidad) || cantidad <= 0)
                {
                    Console.WriteLine("Ingrese una cantidad mayor que cero");
                    Console.Write(mensaje);
                }

                return cantidad;
            }

            // metodo para vender productos

            static void VenderProducto(Producto producto)
            {
                Console.WriteLine("Producto: " + producto.Nombre);

                int cantidad = SolicitarCantidad("Cuantas unidades desea vender? ");

                while (cantidad > producto.Existencia)
                {
                    Console.WriteLine("No hay suficientes unidades disponibles");
                    Console.WriteLine("Existencia actual: " + producto.Existencia);

                    cantidad = SolicitarCantidad("Ingrese otra cantidad: ");
                }

                producto.Vender(cantidad);
            }

            // metodo para reabastecer productos

            static void ReabastecerProducto(Producto producto)
            {
                Console.WriteLine("Producto: " + producto.Nombre);

                int cantidad = SolicitarCantidad("Cuantas unidades desea agregar? ");

                producto.Reabastecer(cantidad);
            }
        }
    }
}
    