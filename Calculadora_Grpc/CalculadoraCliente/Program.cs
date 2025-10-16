using CalculadoraApi;
using Grpc.Net.Client;

namespace CalculadoraCliente
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            GrpcChannel channel = GrpcChannel.ForAddress("https://localhost:7125");
            var client = new Calculadora.CalculadoraClient(channel);
            Console.Write("Ingrese el primer número: ");
            float numero1 = float.Parse(Console.ReadLine());

            Console.Write("Ingrese el segundo número: ");
            float numero2 = float.Parse(Console.ReadLine());

            var request = new OperacionRequest
            {
                Numero1 = numero1,
                Numero2 = numero2
            };

            Console.Write("Ingrese + para sumar o - para restar ");
            string operacion = Console.ReadLine();

            if (operacion=="+")
            {
                try
                {
                    var response = await client.SumaAsync(request);
                    Console.WriteLine($"\nResultado: {numero1} + {numero2} = {response.Resultado}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al llamar al servicio: {ex.Message}");
                }
            }else if (operacion == "-")
            {
                try
                {
                    var response = await client.RestaAsync(request);
                    Console.WriteLine($"\nResultado: {numero1} - {numero2} = {response.Resultado}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al llamar al servicio: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine("Operacion invalida");
            }

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
