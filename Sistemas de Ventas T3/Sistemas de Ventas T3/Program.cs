using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistemas_de_Ventas_T3
{
        class Producto
        {
            public string nomProduct { get; set; } 
            public int cantidad { get; set; }
            public decimal precioUnit { get; set; }

            public decimal subtotal
            {
                get { return cantidad * precioUnit; }
            }
        }

        class SistemaVentas
        {

            private Producto[] productos = new Producto[5];
            private int totalRegistrados = 0;
            private const int MAX_PRODUCTOS = 5; 

            public void IngresarProducto()
            {
                Console.Write("Cantidad de productos a registrar: ");
                int cantidadRegistrar = int.Parse(Console.ReadLine());


                for (int i = 0; i < cantidadRegistrar; i++)
                {
                    if (this.totalRegistrados >= MAX_PRODUCTOS) 
                    {
                        Console.WriteLine("Ya se alcanzó el límite de productos.");
                        break;
                    }

                    Producto nuevoProducto = new Producto();

                    Console.WriteLine($"\nProducto {this.totalRegistrados + 1}: ");
                    Console.Write("Nombre del Producto: ");
                    nuevoProducto.nomProduct = Console.ReadLine();

                    Console.Write($"Ingresar precio unitario: ");
                    nuevoProducto.precioUnit = decimal.Parse(Console.ReadLine());

                    Console.Write("Cantidad a llevar: ");
                    nuevoProducto.cantidad = int.Parse(Console.ReadLine());

                    productos[this.totalRegistrados] = nuevoProducto;
                    Console.WriteLine("Producto registrado.");
                    this.totalRegistrados++;
                }
            }
            public void MostrarInfo()
            {
                int TotalProduct = 0;
                decimal PrecioTotal = 0;
                if (this.totalRegistrados == 0) 
                {
                    Console.WriteLine("\nNo hay productos registrados.");
                    return;
                }
                Console.WriteLine("--- RESUMEN DE REGISTRO ---");
                for (int i = 0; i < this.totalRegistrados; i++)
                {
                    Producto p = productos[i];
                    Console.WriteLine($"\n1. Nombre del producto: {p.nomProduct}" +
                                      $"\n2. Cantidad de productos: {p.cantidad}" +
                                      $"\n3. Precio venta: {p.subtotal}");
                    PrecioTotal += p.subtotal;
                    TotalProduct += p.cantidad;
                }
                Console.WriteLine($"\nCantidad de productos vendido: {TotalProduct}");
                Console.WriteLine($"Pago Final: {PrecioTotal}");
            }
            public void BuscarProducto()
            {
                Console.WriteLine("Ingrese el nombre del producto a buscar");
                string nombre = Console.ReadLine().Trim();
                bool encontrado = false;
                for (int i = 0; i < this.totalRegistrados; i++) 
                {
                    Producto p = productos[i];
                    if (p.nomProduct.Trim().ToLower() == nombre.ToLower())
                    {
                        Console.WriteLine($"Producto Encontrado");
                        encontrado = true;
                        break;
                    }
                }

                if (!encontrado)
                {
                    Console.WriteLine("Producto no encontrado!!");
                }
            }
            public void ModificarPrecio()
            {
                if (this.totalRegistrados == 0)
                {
                    Console.WriteLine("\n[INFO] No hay productos registrados para modificar.");
                    return;
                }
                Console.WriteLine("\nIngrese el nombre del producto cuyo precio desea modificar: ");
                string nombre = Console.ReadLine().Trim();
                for (int i = 0; i < this.totalRegistrados; i++) 
                {
                    Producto p = productos[i];
                    if (p.nomProduct.Trim().ToLower() == nombre.ToLower())
                    {
                        Console.WriteLine($"\nPrecio Actual: {p.precioUnit}");
                        Console.Write("Ingrese el nuevo Precio Unitario: ");
                        p.precioUnit = decimal.Parse(Console.ReadLine());
                        Console.WriteLine($"Precio Venta actualizado: {p.precioUnit} ");
                        return;
                    }
                }
                Console.WriteLine("Producto no encontrado!!");
            }


        }

        class Program
        {
            static void Main(string[] args)
            {
                SistemaVentas venta = new SistemaVentas();
                int opcion;
                //Producto[] lista = null;
                do
                {
                    Console.WriteLine("\n--- MENÚ DE OPCIONES DE REGISTRO ---");
                    Console.WriteLine("\n1.Registro del producto" +
                                      "\n2.Mostrar Resumen" +
                                      "\n3.Buscar Producto por nombre" +
                                      "\n4.Modificar Precio" +
                                      "\n5.Salir del programa");
                    Console.WriteLine("Ingrese una opcion: ");
                    opcion = int.Parse(Console.ReadLine());

                    switch (opcion)
                    {
                        case 1: venta.IngresarProducto(); break;
                        case 2: venta.MostrarInfo(); break;
                        case 3: venta.BuscarProducto(); break;
                        case 4: venta.ModificarPrecio(); break;
                        case 5:
                            Console.WriteLine("Gracias por su compra!!!");
                            Console.WriteLine("Saliendo del programa...!!!"); break;
                        default:
                            Console.WriteLine("Opción no válida..."); break;
                    }
                } while (opcion != 5);
            }
        }
    }

