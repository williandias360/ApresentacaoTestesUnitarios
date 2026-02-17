using ApresentacaoTestesUnitarios.Domain.Estoque;
using ApresentacaoTestesUnitarios.Shared;
using FluentValidation;

namespace ApresentacaoTestesUnitarios.Domain.Venda
{
    public class ProdutoVenda : DomainNotifications
    {
        private readonly ProdutoVendaValidation _validation = new();
        public ProdutoVenda(Produto produto, decimal quantidade)
        {
            Produto = produto;
            Quantidade = quantidade;
            var validate = _validation.Validate(this);
            validate.Errors.ForEach(e => AdicionarNotificacao(e.ErrorMessage));
        }

        public Produto Produto { get; private set; }
        public decimal Quantidade { get; private set; }
        public decimal PrecoUnitario => Produto?.Preco ?? 0m;
        public decimal Total => Quantidade * PrecoUnitario;
    }

    internal class ProdutoVendaValidation : AbstractValidator<ProdutoVenda>
    {
        public ProdutoVendaValidation()
        {
            RuleFor(pv => pv.Produto)
                .NotNull().WithMessage("O produto é obrigatório.")
                .DependentRules(() =>
                {
                    RuleFor(pv => pv.Produto.Quantidade).GreaterThan(0).WithMessage("A quantidade do produto em estoque deve ser maior que zero.");
                    RuleFor(pv => pv.Produto.Preco).GreaterThan(0).WithMessage("O preço do produto deve ser maior que zero.");
                    RuleFor(pv => pv.Produto.Quantidade).GreaterThanOrEqualTo(pv => pv.Quantidade).WithMessage("A quantidade em estoque é insuficiente para a venda.");
                });
            RuleFor(pv => pv.Quantidade).GreaterThan(0).WithMessage("A quantidade deve ser maior que zero.");
        }
    }
}
