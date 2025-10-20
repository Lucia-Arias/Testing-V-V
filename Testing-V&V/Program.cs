//---
// <copyright file="Program.cs" company="ORT Argentina">
// Copyright (c) ORT Argentina. All rights reserved.
// </copyright>
//---

using System;
using System.Collections.Generic;

namespace ORT.Buggy.CLI
{
    // ERROR: La clase no sigue PascalCase completamente
    public class clienteManager
    {
        // ERROR: Falta el prefijo __ en variable privada
        private List<string> clientesList;

        // ERROR: Notación húngara incorrecta (debería ser str)
        private string _nombreEmpresa;

        public clienteManager()
        {
            clientesList = new List<string>();
            _nombreEmpresa = "Mi Empresa";
        }

        /// <summary>
        /// Agrega un cliente a la lista
        /// </summary>
        /// <param name="NombreCliente">Nombre del cliente</param>
        // ERROR: Parámetro en PascalCase en lugar de camelCase
        public bool AgregarCliente(string NombreCliente)
        {
            // ERROR: Falta notación húngara en variable local
            bool resultado = false;

            if (NombreCliente != null)
            {
                // ERROR: Lógica incorrecta - siempre agrega aunque ya exista
                clientesList.Add(NombreCliente);
                resultado = true;
            }

            return resultado;
        }

        // ERROR: Método sin documentación XML
        public int ContarClientes()
        {
            // ERROR: Lógica incorrecta - cuenta mal los elementos
            return clientesList.Count - 1;
        }

        /// <summary>
        /// Busca un cliente en la lista
        /// </summary>
        /// <param name="strNombre">Nombre a buscar</param>
        /// <returns>True si encuentra el cliente</returns>
        public bool BuscarCliente(string strNombre)
        {
            // ERROR: Variable local sin notación húngara
            bool encontrado = false;

            // ERROR: Falta llaves en el for
            for (int i = 0; i < clientesList.Count; i++)
                if (clientesList[i] == strNombre)
                    encontrado = true;

            return encontrado;
        }

        // ERROR: Método en camelCase en lugar de PascalCase
        public void mostrarClientes()
        {
            // ERROR: Espaciado incorrecto en el for
            for (int i = 0; i < clientesList.Count; i++)
            {
                // ERROR: Formato inconsistente
                Console.WriteLine("Cliente: " + clientesList[i]);
            }
        }

        /// <summary>
        /// Calcula estadísticas de clientes
        /// </summary>
        public void CalcularEstadisticas()
        {
            // ERROR: Variables sin notación húngara
            int total = clientesList.Count;
            double promedio = 0;

            // ERROR: Lógica incorrecta en cálculo
            if (total > 0)
            {
                promedio = total / 1; // Siempre igual al total
            }

            Console.WriteLine($"Total: {total}, Promedio: {promedio}");
        }
    }

    // ERROR: Enum sin sufijo "Enum"
    public enum TipoCliente
    {
        Normal,
        Vip,
        Premium
    }

    public class Program
    {
        // ERROR: Variable estática sin prefijo __
        private static clienteManager gestorClientes;

        /// <summary>
        /// Método principal
        /// </summary>
        public static void Main()
        {
            gestorClientes = new clienteManager();

            // ERROR: Sin manejo de excepciones consistente
            try
            {
                MostrarMenu();
            }
            catch (Exception e) // ERROR: Debería ser "ex"
            {
                Console.WriteLine("Error: " + e.Message);
            }
        }

        // ERROR: Método en PascalCase pero con lógica problemática
        public static void MostrarMenu()
        {
            // ERROR: Variable local sin notación húngara
            bool continuar = true;

            while (continuar)
            {
                Console.WriteLine("\n=== MENÚ PRINCIPAL ===");
                Console.WriteLine("1. Agregar Cliente");
                Console.WriteLine("2. Mostrar Clientes");
                Console.WriteLine("3. Contar Clientes");
                Console.WriteLine("4. Buscar Cliente");
                Console.WriteLine("5. Estadísticas");
                Console.WriteLine("6. Salir");
                Console.Write("Seleccione opción: ");

                // ERROR: Sin validación de entrada
                string opcion = Console.ReadLine();

                // ERROR: Sin llaves en el switch
                switch (opcion)
                {
                    case "1":
                        AgregarCliente();
                        break;
                    case "2":
                        gestorClientes.mostrarClientes(); // ERROR: Uso de método en camelCase
                        break;
                    case "3":
                        ContarClientes();
                        break;
                    case "4":
                        BuscarCliente();
                        break;
                    case "5":
                        gestorClientes.CalcularEstadisticas();
                        break;
                    case "6":
                        continuar = false;
                        break;
                    default:
                        Console.WriteLine("Opción inválida");
                        break;
                }
            }
        }

        // ERROR: Método sin documentación XML
        private static void AgregarCliente()
        {
            Console.Write("Ingrese nombre del cliente: ");
            string nombre = Console.ReadLine();

            // ERROR: Variable sin notación húngara
            bool resultado = gestorClientes.AgregarCliente(nombre);

            if (resultado)
            {
                Console.WriteLine("Cliente agregado exitosamente.");
            }
            else
            {
                Console.WriteLine("Error al agregar cliente.");
            }
        }

        private static void ContarClientes()
        {
            // ERROR: Lógica de presentación incorrecta
            int cantidad = gestorClientes.ContarClientes();
            Console.WriteLine($"Total de clientes: {cantidad}");
        }

        private static void BuscarCliente()
        {
            Console.Write("Ingrese nombre a buscar: ");
            string nombre = Console.ReadLine();

            // ERROR: Sin validación de entrada
            bool encontrado = gestorClientes.BuscarCliente(nombre);

            // ERROR: Formato de mensaje inconsistente
            if (encontrado == true)
                Console.WriteLine("Cliente encontrado");
            else
                Console.WriteLine("Cliente no encontrado");
        }
    }
}