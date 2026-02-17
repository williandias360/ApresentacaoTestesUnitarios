using ApresentacaoTestesUnitarios.Shared;
using FluentValidation;

namespace ApresentacaoTestesUnitarios.Domain.Venda
{
    public class Venda : DomainNotifications
    {
        private readonly VendaValidation _validation = new();
        private readonly List<ProdutoVenda> _produtos = [];

        public Venda(Cliente.Cliente clienteVenda)
        {
            ClienteVenda = clienteVenda;
            var validate = _validation.Validate(this);
            validate.Errors.ForEach(e => AdicionarNotificacao(e.ErrorMessage));
        }

        public Cliente.Cliente ClienteVenda { get; private set; }
        public DateTime Data { get; private set; } = DateTime.Now;
        public IReadOnlyCollection<ProdutoVenda> Produtos => _produtos.AsReadOnly();

        public void AdicionarProduto(ProdutoVenda produtoVenda)
        {
            if (produtoVenda.TemNotificacao == true)
            {
                produtoVenda?.Notificacoes.ToList().ForEach(AdicionarNotificacao);
                return;
            }

            _produtos.Add(produtoVenda);
        }
    }

    internal class VendaValidation : AbstractValidator<Venda>
    {
        public VendaValidation()
        {
            RuleFor(v => v.ClienteVenda).NotNull().WithMessage("O cliente da venda é obrigatório.")
                .DependentRules(() =>
                {
                    RuleFor(v => v.ClienteVenda.Documento).NotEmpty().WithMessage("O documento do cliente é obrigatório.");
                    RuleFor(v => v.ClienteVenda.Bloqueado).Equal(false).WithMessage("O cliente está bloqueado para realizar vendas.");
                    RuleFor(v => v.ClienteVenda.Documento).Must(d => d.Length == 11 || d.Length == 14)
                    .WithMessage("O documento do cliente deve conter entre 11 caracteres caso CPF ou 14 caracteres caso CNPJ.");
                });
            RuleForEach(v => v.Produtos).SetValidator(new ProdutoVendaValidation());
        }
    }
}
