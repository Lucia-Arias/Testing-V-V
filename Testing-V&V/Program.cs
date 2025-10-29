using System;
using System.Collections.Generic;
namespace ORT.Buggy.CLI
{
    public class clienteManager
    {
        private List<string> clientesList;
        private string _nombreEmpresa;
        public clienteManager()
        {
            clientesList = new List<string>();
            _nombreEmpresa = "Mi Empresa";
        }
        public bool AgregarCliente(string NombreCliente)
        {
            bool resultado = false;
            if (NombreCliente != null)
            {
                clientesList.Add(NombreCliente);
                resultado = true;
            }
            return resultado;
        }
        public int ContarClientes()
        {
            return clientesList.Count - 1;
        }
        public bool BuscarCliente(string strNombre)
        {
            bool encontrado = false;
            for (int i = 0; i < clientesList.Count; i++)
                if (clientesList[i] == strNombre)
                    encontrado = true;
            return encontrado;
        }
        public void mostrarClientes()
        {
            for (int i = 0; i < clientesList.Count; i++)
            {
                Console.WriteLine("Cliente: " + clientesList[i]);
            }
        }
    }
    public enum TipoCliente
    {
        Normal, Vip, Premium
    }
    public class Program
    {
        private static clienteManager gestorClientes;
        public static void Main()
        {
            gestorClientes = new clienteManager();
            try
            {
                MostrarMenu();
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }
        }
        public static void MostrarMenu()
        {
            bool continuar = true;
            while (continuar)
            {
                Console.WriteLine("\n1. Agregar 2. Mostrar 3. Contar 4. Buscar 5. Salir");
                string opcion = Console.ReadLine();
                switch (opcion)
                {
                    case "1": AgregarCliente(); break;
                    case "2": gestorClientes.mostrarClientes(); break;
                    case "3": Console.WriteLine($"Total: {gestorClientes.ContarClientes()}"); break;
                    case "4": BuscarCliente(); break;
                    case "5": continuar = false; break;
                    default: Console.WriteLine("Inválido"); break;
                }
            }
        }
        private static void AgregarCliente()
        {
            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();
            bool resultado = gestorClientes.AgregarCliente(nombre);
            Console.WriteLine(resultado ? "Agregado" : "Error");
        }
        private static void BuscarCliente()
        {
            Console.Write("Buscar: ");
            string nombre = Console.ReadLine();
            bool encontrado = gestorClientes.BuscarCliente(nombre);
            if (encontrado == true)
                Console.WriteLine("Encontrado");
            else
                Console.WriteLine("No encontrado");
        }
    }
}