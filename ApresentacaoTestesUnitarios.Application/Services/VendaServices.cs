using ApresentacaoTestesUnitarios.Domain.Repositories;
using ApresentacaoTestesUnitarios.Domain.Venda;
using ApresentacaoTestesUnitarios.Shared;

namespace ApresentacaoTestesUnitarios.Application.Services
{
    public class VendaServices
    {
        private readonly IClienteRepository _clienteRepository;
        private readonly IProdutoRepository _produtoRepository;

        public VendaServices(IClienteRepository clienteRepository, IProdutoRepository produtoRepository)
        {
            _clienteRepository = clienteRepository;
            _produtoRepository = produtoRepository;
        }

        public DomainNotifications RealizarVenda(int codigoCliente, List<(int CodigoProduto, decimal Quantidade)> listaProdutos)
        {
            var domainNotifications = new DomainNotifications();
            var cliente = _clienteRepository.ObterClientePorId(codigoCliente);
            var venda = new Venda(cliente);

            foreach (var (CodigoProduto, Quantidade) in listaProdutos)
            {
                var produto = _produtoRepository.ObterProdutoPorId(CodigoProduto);
                var vendaProduto = new ProdutoVenda(produto, Quantidade);
                venda.AdicionarProduto(vendaProduto);
            }

            if (venda.TemNotificacao)
            {
                domainNotifications.AdicionarNotificacao(venda.Notificacoes);
                return domainNotifications;
            }

            return domainNotifications;
            // Lógica para processar a venda, como salvar no banco de dados, etc.
        }
    }
}
