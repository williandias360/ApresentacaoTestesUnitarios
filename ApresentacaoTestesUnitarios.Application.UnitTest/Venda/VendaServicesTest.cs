using ApresentacaoTestesUnitarios.Application.Services;
using ApresentacaoTestesUnitarios.Domain.Repositories;
using Moq;

namespace ApresentacaoTestesUnitarios.Application.UnitTest;

[TestClass]
public class VendaServicesTest
{
    private readonly Mock<IProdutoRepository> _produtoRepository;
    private readonly Mock<IClienteRepository> _clienteRepository;
    private readonly VendaServices _vendaServices;
    public VendaServicesTest()
    {
        _produtoRepository = new Mock<IProdutoRepository>();
        _clienteRepository = new Mock<IClienteRepository>();
        _vendaServices = new VendaServices(_clienteRepository.Object, _produtoRepository.Object);
    }

    [TestMethod]
    public void DeveGerarNotificacaoQuandoProdutoNaoForEncontradoPeloId()
    {
        // Arrange
        _clienteRepository.Setup(x => x.ObterClientePorId(It.IsAny<int>()))
            .Returns(new Domain.Cliente.Cliente { Id = 1, Nome = "Cliente A", Bloqueado = false, Documento = "11111111111" });

        _produtoRepository.Setup(x => x.ObterProdutoPorId(It.IsAny<int>()))
            .Returns((Domain.Estoque.Produto)null);

        var listaProdutos = new List<(int CodigoProduto, decimal Quantidade)>
        {
            (1, 10)
        };

        // Act
        var venda = _vendaServices.RealizarVenda(1, listaProdutos);

        // Assert
        Assert.IsTrue(venda.TemNotificacao);
        Assert.AreEqual(venda.Notificacoes.Count, 1);
    }

    [TestMethod]
    public void DeveGerarNotificacaoQuandoProdutoDaVendaTiverSaldoZeroOuNegativo()
    {
        // Arrange
        _clienteRepository.Setup(x => x.ObterClientePorId(It.IsAny<int>()))
            .Returns(new Domain.Cliente.Cliente { Id = 1, Nome = "Cliente A", Bloqueado = false, Documento = "1123" });

        _produtoRepository.Setup(x => x.ObterProdutoPorId(It.IsAny<int>()))
            .Returns(new Domain.Estoque.Produto { Codigo = 1, Nome = "Produto A", Preco = 10.0m, Quantidade = 0 });

        var listaProdutos = new List<(int CodigoProduto, decimal Quantidade)>
        {
            (1, 10)
        };

        // Act
        var venda = _vendaServices.RealizarVenda(1, listaProdutos);

        // Assert
        Assert.IsTrue(venda.TemNotificacao);
    }

    [TestMethod]

    public void DeveGerarNotificacaoQuandoPrecoProdutoForMenorOuIgualAZero()
    {
        // Arrange
        _clienteRepository.Setup(x => x.ObterClientePorId(It.IsAny<int>()))
            .Returns(new Domain.Cliente.Cliente { Id = 1, Nome = "Cliente A", Bloqueado = false, Documento = "1123" });

        _produtoRepository.Setup(x => x.ObterProdutoPorId(It.IsAny<int>()))
            .Returns(new Domain.Estoque.Produto { Codigo = 1, Nome = "Produto A", Preco = 0.0m, Quantidade = 10 });

        var listaProdutos = new List<(int CodigoProduto, decimal Quantidade)>
        {
            (1, 10)
        };

        // Act
        var venda = _vendaServices.RealizarVenda(1, listaProdutos);

        // Assert
        Assert.IsTrue(venda.TemNotificacao);
    }

    [TestMethod]
    public void DeveGerarNotificacaoQuandoQuantidadeEmEstoqueForMenorQueQuantidadeVendida()
    {
        // Arrange
        _clienteRepository.Setup(x => x.ObterClientePorId(It.IsAny<int>()))
            .Returns(new Domain.Cliente.Cliente { Id = 1, Nome = "Cliente A", Bloqueado = false, Documento = "1123" });

        _produtoRepository.Setup(x => x.ObterProdutoPorId(It.IsAny<int>()))
            .Returns(new Domain.Estoque.Produto { Codigo = 1, Nome = "Produto A", Preco = 10.0m, Quantidade = 5 });

        var listaProdutos = new List<(int CodigoProduto, decimal Quantidade)>
        {
            (1, 10)
        };

        // Act
        var venda = _vendaServices.RealizarVenda(1, listaProdutos);

        // Assert
        Assert.IsTrue(venda.TemNotificacao);
    }

    [TestMethod]
    public void DeveGerarNotificacaoQuandoQuantidadeVendidaForMenorOuIgualAZero()
    {
        // Arrange
        _clienteRepository.Setup(x => x.ObterClientePorId(It.IsAny<int>()))
            .Returns(new Domain.Cliente.Cliente { Id = 1, Nome = "Cliente A", Bloqueado = false, Documento = "1123" });

        _produtoRepository.Setup(x => x.ObterProdutoPorId(It.IsAny<int>()))
            .Returns(new Domain.Estoque.Produto { Codigo = 1, Nome = "Produto A", Preco = 10.0m, Quantidade = 10 });

        var listaProdutos = new List<(int CodigoProduto, decimal Quantidade)>
        {
            (1, 0)
        };

        // Act
        var venda = _vendaServices.RealizarVenda(1, listaProdutos);

        // Assert
        Assert.IsTrue(venda.TemNotificacao);
    }

    [TestMethod]
    public void DeveGerarNotificacaoQuandoClienteNaoForEncontradoPeloId()
    {
        // Arrange
        _clienteRepository.Setup(x => x.ObterClientePorId(It.IsAny<int>()))
            .Returns((Domain.Cliente.Cliente)null);

        _produtoRepository.Setup(x => x.ObterProdutoPorId(It.IsAny<int>()))
            .Returns(new Domain.Estoque.Produto { Codigo = 1, Nome = "Produto A", Preco = 10.0m, Quantidade = 10 });

        var listaProdutos = new List<(int CodigoProduto, decimal Quantidade)>
        {
            (1, 10)
        };

        // Act
        var venda = _vendaServices.RealizarVenda(1, listaProdutos);
        // Assert
        Assert.IsTrue(venda.TemNotificacao);
    }

    [TestMethod]
    public void DeveGerarNotificacaoQuandoClientInformadoNaoTiverDocumento()
    {
        // Arrange
        _clienteRepository.Setup(x => x.ObterClientePorId(It.IsAny<int>()))
            .Returns(new Domain.Cliente.Cliente { Id = 1, Nome = "Cliente A", Bloqueado = false, Documento = "" });

        _produtoRepository.Setup(x => x.ObterProdutoPorId(It.IsAny<int>()))
            .Returns(new Domain.Estoque.Produto { Codigo = 1, Nome = "Produto A", Preco = 10.0m, Quantidade = 10 });

        var listaProdutos = new List<(int CodigoProduto, decimal Quantidade)>
            {
            (1, 10)
        };

        // Act

        var venda = _vendaServices.RealizarVenda(1, listaProdutos);

        // Assert
        Assert.IsTrue(venda.TemNotificacao);
    }

    [TestMethod]
    public void DeveGerarNotificacaoQuandoClientInformadoTiverDocumentoInvalido()
    {
        // Arrange
        _clienteRepository.Setup(x => x.ObterClientePorId(It.IsAny<int>()))
            .Returns(new Domain.Cliente.Cliente { Id = 1, Nome = "Cliente A", Bloqueado = false, Documento = "123" });

        _produtoRepository.Setup(x => x.ObterProdutoPorId(It.IsAny<int>()))
            .Returns(new Domain.Estoque.Produto { Codigo = 1, Nome = "Produto A", Preco = 10.0m, Quantidade = 10 });

        var listaProdutos = new List<(int CodigoProduto, decimal Quantidade)>
        {
            (1, 10)
        };

        // Act
        var venda = _vendaServices.RealizarVenda(1, listaProdutos);

        // Assert
        Assert.IsTrue(venda.TemNotificacao);
    }

    [TestMethod]
    public void DeveRealizarVendaComSucesso()
    {
        // Arrange
        _clienteRepository.Setup(x => x.ObterClientePorId(It.IsAny<int>()))
            .Returns(new Domain.Cliente.Cliente { Id = 1, Nome = "Cliente A", Bloqueado = false, Documento = "11111111111" });
       
        _produtoRepository.Setup(x => x.ObterProdutoPorId(It.IsAny<int>()))
            .Returns(new Domain.Estoque.Produto { Codigo = 1, Nome = "Produto A", Preco = 10.0m, Quantidade = 10 });
        
        var listaProdutos = new List<(int CodigoProduto, decimal Quantidade)>
        {
            (1, 5)
        };
        
        // Act
        var venda = _vendaServices.RealizarVenda(1, listaProdutos);
        
        // Assert
        Assert.IsFalse(venda.TemNotificacao);
    }
}
