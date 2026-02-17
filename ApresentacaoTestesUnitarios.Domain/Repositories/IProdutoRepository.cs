using ApresentacaoTestesUnitarios.Domain.Estoque;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApresentacaoTestesUnitarios.Domain.Repositories
{
    public interface IProdutoRepository
    {
        Produto ObterProdutoPorId(int id);
    }
}
