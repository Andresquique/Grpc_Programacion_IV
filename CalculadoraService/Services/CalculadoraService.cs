using Calculadora;

using Grpc.Core;

namespace CalculadoraService.Services
{
    public class CalculadoraService : Calculadora.Service
    {
        private readonly ILogger<CalculadoraService> _logger;
        public CalculadoraService(ILogger<CalculadoraService> logger)
        {
            _logger = logger;
        }

        public override Task<SumarReply> Sumar(SumarRequest request, ServerCallContext context)
        {
            return Task.FromResult(new SumarReply
            {
                Resultado = request.Numero1 + request.Numero2
            });
        }
    }
}
