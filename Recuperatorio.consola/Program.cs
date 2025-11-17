namespace Recuperatorio.consola
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] dias = { "Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado", "Domingo" };

            // Datos semanales
            int totalMedicionesSemana = 0;
            double[] promediosPorDia = new double[7];

            Console.WriteLine("=== REGISTRO DE TEMPERATURAS SEMANAL ===\n");

            for (int d = 0; d < 7; d++)
            {
                Console.WriteLine($"\n--- Día {d + 1}: {dias[d]} ---");

                List<double> temperaturas = new List<double>();
                int numeroMedicion = 1;

                string continuar;

                do
                {
                    double tempIngresada;

                    // Validación de temperatura
                    while (true)
                    {
                        Console.Write($"Ingrese temperatura #{numeroMedicion} en °C: ");

                        if (double.TryParse(Console.ReadLine(), out tempIngresada))
                        {
                            if (tempIngresada >= -30 && tempIngresada <= 50)
                            {
                                break; // válida
                            }
                            else
                            {
                                Console.WriteLine("ERROR: La temperatura debe estar entre -30°C y 50°C.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("ERROR: Debe ingresar un número válido.");
                        }
                    }

                    // Guardar temperatura
                    temperaturas.Add(tempIngresada);

                    // Conversión
                    double fahrenheit = tempIngresada * 1.8 + 32;
                    double kelvin = tempIngresada + 273.15;

                    // Mostrar datos por medición
                    Console.WriteLine($"Medición #{numeroMedicion}:");
                    Console.WriteLine($"  Celsius: {tempIngresada}°C");
                    Console.WriteLine($"  Fahrenheit: {fahrenheit:F2}°F");
                    Console.WriteLine($"  Kelvin: {kelvin:F2}K\n");

                    numeroMedicion++;

                    // Preguntar si desea continuar
                    Console.Write("¿Desea ingresar otra temperatura? (S/N): ");
                    continuar = Console.ReadLine().ToUpper();

                } while (continuar == "S");

                // Cálculos diarios
                int cant = temperaturas.Count;
                totalMedicionesSemana += cant;

                double max = double.MinValue;
                double min = double.MaxValue;
                double suma = 0;

                foreach (double t in temperaturas)
                {
                    if (t > max) max = t;
                    if (t < min) min = t;
                    suma += t;
                }

                double promedioDia = suma / cant;
                promediosPorDia[d] = promedioDia;

                // Mostrar datos diarios
                Console.WriteLine($"\n--- Resumen del día {dias[d]} ---");
                Console.WriteLine($"Cantidad de mediciones: {cant}");
                Console.WriteLine($"Temperatura máxima: {max}°C");
                Console.WriteLine($"Temperatura mínima: {min}°C");
                Console.WriteLine($"Promedio del día: {promedioDia:F2}°C");
            }

            // Resumen semanal
            Console.WriteLine("\n=== RESUMEN SEMANAL ===");

            double sumaProm = 0;
            for (int i = 0; i < 7; i++)
            {
                sumaProm += promediosPorDia[i];
            }
            double promedioSemanal = sumaProm / 7;

            // Día con mayor y menor promedio
            int diaMayor = 0;
            int diaMenor = 0;

            for (int i = 1; i < 7; i++)
            {
                if (promediosPorDia[i] > promediosPorDia[diaMayor])
                    diaMayor = i;

                if (promediosPorDia[i] < promediosPorDia[diaMenor])
                    diaMenor = i;
            }

            Console.WriteLine($"Total de mediciones: {totalMedicionesSemana}");
            Console.WriteLine($"Promedio semanal: {promedioSemanal:F2}°C");
            Console.WriteLine($"Día con mayor temperatura promedio: {dias[diaMayor]} ({promediosPorDia[diaMayor]:F2}°C)");
            Console.WriteLine($"Día con menor temperatura promedio: {dias[diaMenor]} ({promediosPorDia[diaMenor]:F2}°C)");

            Console.WriteLine("\nFin del programa.");
        
    











}
    }
}
