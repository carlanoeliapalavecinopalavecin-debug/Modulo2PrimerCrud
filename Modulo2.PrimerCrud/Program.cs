using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Modulo2.PrimerCrud
{
    // ------------------------------
    // Modelo de datos: representa la tabla "Productos"
    // ------------------------------
    public class Producto
    {
        public int Id { get; set; }          // Clave primaria, se genera automáticamente
        public string Nombre { get; set; } = string.Empty;
        public decimal Precio { get; set; }
    }

    // ------------------------------
    // Contexto: conexión y configuración de la base de datos
    // ------------------------------
    public class AppDbContext : DbContext
    {
        // Representa la tabla en la base de datos
        public DbSet<Producto> Productos { get; set; }

        // Configuración de la conexión a SQLite
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=BaseCrud.db");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== CRUD con .NET 8 + SQLite ===");

            // Creamos la instancia de conexión
            using var db = new AppDbContext();
            // Crea la base y la tabla si no existen
            db.Database.EnsureCreated();

            // ------------------------------
            // 1. OPERACIÓN: CREAR
            // ------------------------------
            var nuevoProducto = new Producto { Nombre = "Cuaderno", Precio = 1250.50m };
            db.Productos.Add(nuevoProducto);
            db.SaveChanges(); // Guarda en la base
            Console.WriteLine($"Creado: ID={nuevoProducto.Id} | {nuevoProducto.Nombre} | ${nuevoProducto.Precio:F2}");

            // ------------------------------
            // 2. OPERACIÓN: LEER / LISTAR
            // ------------------------------
            var listaProductos = db.Productos.ToList();
            Console.WriteLine("\n--- Lista de productos ---");
            foreach (var p in listaProductos)
            {
                Console.WriteLine($"ID: {p.Id} | {p.Nombre} | ${p.Precio:F2}");
            }

            // ------------------------------
            // 3. OPERACIÓN: ACTUALIZAR
            // ------------------------------
            var productoModificar = db.Productos.Find(nuevoProducto.Id);
            if (productoModificar != null)
            {
                productoModificar.Precio = 1400.00m;
                db.SaveChanges(); // Guarda el cambio
                Console.WriteLine($"\nPrecio actualizado: ${productoModificar.Precio:F2}");
            }

            // ------------------------------
            // 4. OPERACIÓN: ELIMINAR
            // ------------------------------
            if (productoModificar != null)
            {
                db.Productos.Remove(productoModificar);
                db.SaveChanges(); // Elimina de la base
                Console.WriteLine("\nProducto eliminado correctamente");
            }

            Console.WriteLine("\nPresiona cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}