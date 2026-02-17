using ApresentacaoTestesUnitarios.Domain.Cliente;
using ApresentacaoTestesUnitarios.Domain.Repositories;

namespace ApresentacaoTestesUnitarios.Infrastructure.Data.Queries
{
    public class ClienteRepository : IClienteRepository
    {
        public Cliente ObterClientePorId(int id)
        {
            //Simula uma classe concreta que acessa o banco de dados e retorna um cliente
            var sql = @"Select * From clientes where Id = @Id";
            return new Cliente
            {
                Id = id,
                Nome = "Cliente " + id,
                Documento = "1234567890",
                Bloqueado = false
            };
        }
    }
}
