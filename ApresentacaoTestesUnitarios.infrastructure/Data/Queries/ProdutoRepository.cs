using ApresentacaoTestesUnitarios.Domain.Estoque;
using ApresentacaoTestesUnitarios.Domain.Repositories;

namespace ApresentacaoTestesUnitarios.Infrastructure.Data.Queries
{
    public class ProdutoRepository : IProdutoRepository
    {
        public Produto ObterProdutoPorId(int id)
        {
            //Classe concreta que acessa o banco de dados e retorna um produto
            var sql = @"Select * From produtos where Codigo = @Codigo";
            return new Produto
            {
                Codigo = id,
                Nome = "Produto " + id,
                Preco = 10.0m * id,
                Quantidade = 5.0m * id
            };
        }
    }
}
