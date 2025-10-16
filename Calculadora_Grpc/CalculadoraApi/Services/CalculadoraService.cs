using CalculadoraApi;
using Grpc.Core;

namespace CalculadoraApi.Services
{
    public class CalculadoraService : Calculadora.CalculadoraBase
    {
        public override Task<OperacionReply> Suma(OperacionRequest request, ServerCallContext context)
        {
            return Task.FromResult(new OperacionReply
            {
                Resultado = request.Numero1 + request.Numero2
            });
        }

        public override Task<OperacionReply> Resta(OperacionRequest request, ServerCallContext context)
        {
            return Task.FromResult(new OperacionReply
            {
                Resultado = request.Numero1 - request.Numero2
            });
        }
    }
}
