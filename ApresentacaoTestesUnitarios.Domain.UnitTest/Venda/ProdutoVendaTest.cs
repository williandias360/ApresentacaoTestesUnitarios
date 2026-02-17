using ApresentacaoTestesUnitarios.Domain.Estoque;
using ApresentacaoTestesUnitarios.Domain.Venda;
using Bogus;

namespace ApresentacaoTestesUnitarios.Domain.UnitTest;

[TestClass]
public class ProdutoVendaTest
{
    private readonly Faker _faker;
    public ProdutoVendaTest()
    {
        _faker = new Faker();
    }

    [TestMethod]
    public void DeveGerarNotificacaoQuandoQuantidadeProdutoDaVendaForMenorIgualZero()
    {
        // Arrange
        var produto = new Produto { Codigo = 1, Nome = _faker.Commerce.ProductName(), Preco = 10.0m, Quantidade = 100.0m };
        var produtoVenda = new ProdutoVenda(produto, _faker.Random.Decimal(-20, 0));

        // Assert
        Assert.IsTrue(produtoVenda.TemNotificacao);
        Assert.IsTrue(produtoVenda.Notificacoes.Any(mensagem => mensagem == "A quantidade deve ser maior que zero."));
    }

    [TestMethod]
    public void DeveGerarNotificacaoQuandoPrecoUnitarioProdutoDaVendaForMenorIgualZero()
    {
        // Arrange
        var produto = new Produto { Codigo = 1, Nome = "Produto A", Preco = _faker.Random.Decimal(-100, 0), Quantidade = 100.0m };
        var produtoVenda = new ProdutoVenda(produto, 10);
        // Assert
        Assert.IsTrue(produtoVenda.TemNotificacao);
        Assert.IsTrue(produtoVenda.Notificacoes.Any(mensagem => mensagem == "O preço do produto deve ser maior que zero."));
    }

    [TestMethod]
    public void DeveGerarNotificacaoQuandoQuantidadeEmEstoqueForInsuficienteParaVenda()
    {
        // Arrange
        var produto = new Produto { Codigo = 1, Nome = "Produto A", Preco = 10.0m, Quantidade = 5.0m };
        var produtoVenda = new ProdutoVenda(produto, 10);
        // Assert
        Assert.IsTrue(produtoVenda.TemNotificacao);
        Assert.IsTrue(produtoVenda.Notificacoes.Any(mensagem => mensagem == "A quantidade em estoque é insuficiente para a venda."));
    }
}
