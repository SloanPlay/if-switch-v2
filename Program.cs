using System;

class Program
{
    static void Main()
    {
        int opcion;

        do
        {
            Console.Clear();
            Console.WriteLine("===== MENÚ DE EJERCICIOS =====");
            Console.WriteLine("1. Control de acceso por edad");
            Console.WriteLine("2. Sistema de calificaciones escolares");
            Console.WriteLine("3. Verificador de números pares e impares");
            Console.WriteLine("4. Simulador de cajero automático");
            Console.WriteLine("5. Clasificador de temperatura ambiental");
            Console.WriteLine("6. Selector de días de la semana");
            Console.WriteLine("7. Calculadora básica");
            Console.WriteLine("8. Conversor de tipo de usuario");
            Console.WriteLine("9. Dispensador automático de bebidas");
            Console.WriteLine("10. Identificador de estaciones del año");
            Console.WriteLine("0. Salir");
            Console.Write("\nSeleccione una opción: ");

            opcion = int.Parse(Console.ReadLine());

            Console.Clear();

            switch (opcion)
            {
                case 1:
                    Console.Write("Ingrese su edad: ");
                    int edad = int.Parse(Console.ReadLine());

                    if (edad >= 18)
                        Console.WriteLine("Acceso permitido. Bienvenido al establecimiento.");
                    else
                        Console.WriteLine("Acceso denegado. Debe ser mayor de edad.");
                    break;

                case 2:
                    Console.Write("Ingrese la calificación del estudiante: ");
                    double calificacion = double.Parse(Console.ReadLine());

                    if (calificacion >= 60)
                        Console.WriteLine("Estado: Aprobado");
                    else
                        Console.WriteLine("Estado: Reprobado");
                    break;

                case 3:
                    Console.Write("Ingrese un número entero: ");
                    int numero = int.Parse(Console.ReadLine());

                    if (numero % 2 == 0)
                        Console.WriteLine("Número Par");
                    else
                        Console.WriteLine("Número Impar");
                    break;

                case 4:
                    double saldo = 10000;

                    Console.WriteLine($"Saldo disponible: {saldo:C}");
                    Console.Write("Ingrese el monto a retirar: ");
                    double retiro = double.Parse(Console.ReadLine());

                    if (saldo >= retiro)
                    {
                        saldo -= retiro;
                        Console.WriteLine("Transacción autorizada.");
                        Console.WriteLine($"Nuevo saldo: {saldo:C}");
                    }
                    else
                    {
                        Console.WriteLine("Fondos Insuficientes.");
                    }
                    break;

                case 5:
                    Console.Write("Ingrese la temperatura en grados Celsius: ");
                    double temperatura = double.Parse(Console.ReadLine());

                    if (temperatura < 15)
                        Console.WriteLine("Clima Frío");
                    else if (temperatura <= 28)
                        Console.WriteLine("Clima Templado");
                    else
                        Console.WriteLine("Clima Cálido");
                    break;

                case 6:
                    Console.Write("Ingrese un número del 1 al 7: ");
                    int dia = int.Parse(Console.ReadLine());

                    switch (dia)
                    {
                        case 1:
                            Console.WriteLine("Lunes");
                            break;
                        case 2:
                            Console.WriteLine("Martes");
                            break;
                        case 3:
                            Console.WriteLine("Miércoles");
                            break;
                        case 4:
                            Console.WriteLine("Jueves");
                            break;
                        case 5:
                            Console.WriteLine("Viernes");
                            break;
                        case 6:
                            Console.WriteLine("Sábado");
                            break;
                        case 7:
                            Console.WriteLine("Domingo");
                            break;
                        default:
                            Console.WriteLine("Día inválido");
                            break;
                    }
                    break;

                case 7:
                    Console.Write("Ingrese el primer número: ");
                    double num1 = double.Parse(Console.ReadLine());

                    Console.Write("Ingrese el segundo número: ");
                    double num2 = double.Parse(Console.ReadLine());

                    Console.Write("Ingrese la operación (+, -, *, /): ");
                    string operacion = Console.ReadLine();

                    switch (operacion)
                    {
                        case "+":
                            Console.WriteLine($"Resultado: {num1 + num2}");
                            break;
                        case "-":
                            Console.WriteLine($"Resultado: {num1 - num2}");
                            break;
                        case "*":
                            Console.WriteLine($"Resultado: {num1 * num2}");
                            break;
                        case "/":
                            if (num2 != 0)
                                Console.WriteLine($"Resultado: {num1 / num2}");
                            else
                                Console.WriteLine("No se puede dividir entre cero.");
                            break;
                        default:
                            Console.WriteLine("Operación inválida.");
                            break;
                    }
                    break;

                case 8:
                    Console.Write("Ingrese la letra del rol (D, E, A, L): ");
                    string rol = Console.ReadLine().ToUpper();

                    switch (rol)
                    {
                        case "D":
                            Console.WriteLine("Rol: Administrador");
                            Console.WriteLine("Permisos: acceso total al sistema.");
                            break;
                        case "E":
                            Console.WriteLine("Rol: Editor");
                            Console.WriteLine("Permisos: puede crear, modificar y revisar contenido.");
                            break;
                        case "A":
                            Console.WriteLine("Rol: Autor");
                            Console.WriteLine("Permisos: puede crear y publicar su propio contenido.");
                            break;
                        case "L":
                            Console.WriteLine("Rol: Lector");
                            Console.WriteLine("Permisos: solo puede visualizar contenido.");
                            break;
                        default:
                            Console.WriteLine("Rol: Invitado");
                            Console.WriteLine("Permisos: acceso limitado.");
                            break;
                    }
                    break;

                case 9:
                    Console.WriteLine("===== DISPENSADOR DE BEBIDAS =====");
                    Console.WriteLine("1. Café");
                    Console.WriteLine("2. Té");
                    Console.WriteLine("3. Chocolate");
                    Console.WriteLine("4. Capuchino");
                    Console.Write("Seleccione una bebida: ");

                    int bebida = int.Parse(Console.ReadLine());

                    switch (bebida)
                    {
                        case 1:
                            Console.WriteLine("Café - Precio: RD$50");
                            break;
                        case 2:
                            Console.WriteLine("Té - Precio: RD$40");
                            break;
                        case 3:
                            Console.WriteLine("Chocolate - Precio: RD$60");
                            break;
                        case 4:
                            Console.WriteLine("Capuchino - Precio: RD$75");
                            break;
                        default:
                            Console.WriteLine("Opción no disponible.");
                            break;
                    }
                    break;

                case 10:
                    Console.Write("Ingrese el nombre del mes: ");
                    string mes = Console.ReadLine().ToLower();

                    switch (mes)
                    {
                        case "diciembre":
                        case "enero":
                        case "febrero":
                            Console.WriteLine("Estación: Invierno");
                            break;

                        case "marzo":
                        case "abril":
                        case "mayo":
                            Console.WriteLine("Estación: Primavera");
                            break;

                        case "junio":
                        case "julio":
                        case "agosto":
                            Console.WriteLine("Estación: Verano");
                            break;

                        case "septiembre":
                        case "octubre":
                        case "noviembre":
                            Console.WriteLine("Estación: Otoño");
                            break;

                        default:
                            Console.WriteLine("Mes inválido.");
                            break;
                    }
                    break;

                case 0:
                    Console.WriteLine("Saliendo del programa...");
                    break;

                default:
                    Console.WriteLine("Opción inválida.");
                    break;
            }

            if (opcion != 0)
            {
                Console.WriteLine("\nPresione una tecla para continuar...");
                Console.ReadKey();
            }

        } while (opcion != 0);
    }
}