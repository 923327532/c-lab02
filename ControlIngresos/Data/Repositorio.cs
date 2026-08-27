using System;
using System.Collections.Generic;
using System.Linq;
using ControlIngresos.Models;

namespace ControlIngresos.Data
{
    // Repositorio estático en memoria. Centraliza los datos de la app
    // para que todas las ventanas trabajen sobre la misma "fuente de datos".
    // Se puede reemplazar por Entity Framework + SQL Server sin tocar las vistas.
    public static class Repositorio
    {
        public static List<Usuario> Usuarios { get; } = new()
        {
            new Usuario { NombreUsuario = "admin", Password = "admin123" },
            new Usuario { NombreUsuario = "operador", Password = "1234" }
        };

        public static List<Conductor> Conductores { get; } = new();
        public static List<Transportista> Transportistas { get; } = new();
        public static List<Camion> Camiones { get; } = new();
        public static List<Producto> Productos { get; } = new();
        public static List<Ingreso> Ingresos { get; } = new();
        public static List<Salida> Salidas { get; } = new();

        private static int _idConductor = 1;
        private static int _idTransportista = 1;
        private static int _idCamion = 1;
        private static int _idProducto = 1;
        private static int _idIngreso = 1;
        private static int _idSalida = 1;

        static Repositorio()
        {
            SembrarDatos();
        }

        private static void SembrarDatos()
        {
            Transportistas.Add(new Transportista { Id = _idTransportista++, RazonSocial = "Transportes Andinos SAC", Ruc = "20501234567", Contacto = "01-4567890" });
            Transportistas.Add(new Transportista { Id = _idTransportista++, RazonSocial = "Transportes Norte EIRL", Ruc = "20456789123", Contacto = "01-9876543" });

            Camiones.Add(new Camion { Id = _idCamion++, Placa = "ABC-123", Marca = "Volvo", CapacidadTn = 30 });
            Camiones.Add(new Camion { Id = _idCamion++, Placa = "XYZ-789", Marca = "Scania", CapacidadTn = 25 });

            Productos.Add(new Producto { Id = _idProducto++, NombreProducto = "Arena Gruesa", UnidadMedida = "TN" });
            Productos.Add(new Producto { Id = _idProducto++, NombreProducto = "Piedra Chancada", UnidadMedida = "TN" });
            Productos.Add(new Producto { Id = _idProducto++, NombreProducto = "Cemento", UnidadMedida = "TN" });

            Conductores.Add(new Conductor { Id = _idConductor++, NombreConductor = "Carlos Ramirez", Licencia = "Q12345678", Transporte = "Transportes Andinos SAC" });
            Conductores.Add(new Conductor { Id = _idConductor++, NombreConductor = "Luis Torres", Licencia = "Q87654321", Transporte = "Transportes Norte EIRL" });

            Ingresos.Add(new Ingreso
            {
                Id = _idIngreso++,
                TipoDocumento = "Guia de Remision",
                NumeroDocumento = "GR-0001",
                Placa = "ABC-123",
                Turno = "Dia",
                NombreConductor = "Carlos Ramirez",
                NombreCliente = "Constructora Lima SAC",
                FechaHora = DateTime.Now.AddDays(-1),
                PesoIngreso = 28500,
                Producto = "Arena Gruesa",
                Transporte = "Transportes Andinos SAC"
            });
        }

        public static bool ValidarUsuario(string usuario, string password)
        {
            return Usuarios.Any(u =>
                u.NombreUsuario.Equals(usuario, StringComparison.OrdinalIgnoreCase) &&
                u.Password == password);
        }

        public static int SiguienteIdConductor() => _idConductor++;
        public static int SiguienteIdTransportista() => _idTransportista++;
        public static int SiguienteIdCamion() => _idCamion++;
        public static int SiguienteIdProducto() => _idProducto++;
        public static int SiguienteIdIngreso() => _idIngreso++;
        public static int SiguienteIdSalida() => _idSalida++;
    }
}
