using ApresentacaoTestesUnitarios.Domain.Calculadora;

namespace ApresentacaoTestesUnitarios.Domain.UnitTest;

[TestClass]
public class CalculadoraSomaTests
{
    [TestMethod]
    public void DeveRetornarResultadoDaSomaCorreto()
    {
        // Arrange
        var calculadoraSoma = new CalculadoraSoma();
        int a = 5;
        int b = 10;
        int resultadoEsperado = 15;
        // Act
        int resultadoObtido = calculadoraSoma.Somar(a, b);
        // Assert
        Assert.AreEqual(resultadoEsperado, resultadoObtido);
    }

    [TestMethod]
    public void DeveRetornarResultadoDaSomaDecimalCorreto()
    {
        // Arrange
        var calculadoraSoma = new CalculadoraSoma();
        decimal a = 5.5m;
        decimal b = 10.3m;
        decimal resultadoEsperado = 15.8m;
        // Act
        decimal resultadoObtido = calculadoraSoma.Somar(a, b);
        // Assert
        Assert.AreEqual(resultadoEsperado, resultadoObtido);
    }

    // Identidade com zero (int)
    [DataTestMethod]
    [DataRow(0, 0, 0)]
    [DataRow(0, 7, 7)]
    [DataRow(7, 0, 7)]
    [DataRow (7, 7, 14)]
    [DataRow(0, -3, -3)]
    [DataRow(-3, 0, -3)]
    [DataRow(-3, -3, -6)]
    public void DeveSomarComZeroCorretamente_Int(int a, int b, int esperado)
    {
        var calculadoraSoma = new CalculadoraSoma();
        var obtido = calculadoraSoma.Somar(a, b);
        Assert.AreEqual(esperado, obtido);
    }

    // Identidade com zero (decimal)
    [DataTestMethod]
    [DataRow(0.0, 0.0, 0.0)]
    [DataRow(0.0, 7.25, 7.25)]
    [DataRow(7.25, 0.0, 7.25)]
    [DataRow(7.25, 7.25, 14.5)]
    [DataRow(0.0, -3.5, -3.5)]
    [DataRow(-3.5, 0.0, -3.5)]
    [DataRow(-3.5, -3.5, -7.0)]
    public void DeveSomarComZeroCorretamente_Decimal(double aDouble, double bDouble, double esperadoDouble)
    {
        var calculadoraSoma = new CalculadoraSoma();
        decimal a = (decimal)aDouble;
        decimal b = (decimal)bDouble;
        decimal esperado = (decimal)esperadoDouble;
        var obtido = calculadoraSoma.Somar(a, b);
        Assert.AreEqual(esperado, obtido);
    }

    // Números negativos (int)
    [DataTestMethod]
    [DataRow(-5, -10, -15)]
    [DataRow(-5, 10, 5)]
    [DataRow(5, -10, -5)]
    [DataRow(-1, 1, 0)]
    public void DeveSomarNegativosEPositivos_Int(int a, int b, int esperado)
    {
        var calculadoraSoma = new CalculadoraSoma();
        var obtido = calculadoraSoma.Somar(a, b);
        Assert.AreEqual(esperado, obtido);
    }

    // Números negativos (decimal)
    [DataTestMethod]
    [DataRow(-5.5, -10.3, -15.8)]
    [DataRow(-5.5, 10.3, 4.8)]
    [DataRow(5.5, -10.3, -4.8)]
    [DataRow(-1.0, 1.0, 0.0)]
    public void DeveSomarNegativosEPositivos_Decimal(double aDouble, double bDouble, double esperadoDouble)
    {
        var calculadoraSoma = new CalculadoraSoma();
        decimal a = (decimal)aDouble;
        decimal b = (decimal)bDouble;
        decimal esperado = (decimal)esperadoDouble;

        var obtido = calculadoraSoma.Somar(a, b);
        Assert.AreEqual(esperado, obtido);
    }

    // Comutatividade (int e decimal)
    [DataTestMethod]
    [DataRow(5, 10)]
    [DataRow(-7, 3)]
    [DataRow(0, 9)]
    public void DeveSerComutativo_Int(int a, int b)
    {
        var calculadoraSoma = new CalculadoraSoma();
        var ab = calculadoraSoma.Somar(a, b);
        var ba = calculadoraSoma.Somar(b, a);
        Assert.AreEqual(ab, ba);
    }

    [DataTestMethod]
    [DataRow(5.5, 10.3)]
    [DataRow(-7.0, 3.25)]
    [DataRow(0.0, 9.75)]
    public void DeveSerComutativo_Decimal(double aDouble, double bDouble)
    {
        var calculadoraSoma = new CalculadoraSoma();
        decimal a = (decimal)aDouble;
        decimal b = (decimal)bDouble;

        var ab = calculadoraSoma.Somar(a, b);
        var ba = calculadoraSoma.Somar(b, a);
        Assert.AreEqual(ab, ba);
    }

    // Associatividade (int e decimal)
    [DataTestMethod]
    [DataRow(1, 2, 3)]
    [DataRow(-1, 2, -3)]
    [DataRow(0, 0, 5)]
    public void DeveSerAssociativo_Int(int a, int b, int c)
    {
        var calculadoraSoma = new CalculadoraSoma();
        var esquerda = calculadoraSoma.Somar(calculadoraSoma.Somar(a, b), c);
        var direita = calculadoraSoma.Somar(a, calculadoraSoma.Somar(b, c));
        Assert.AreEqual(esquerda, direita);
    }

    [DataTestMethod]
    [DataRow(1.1, 2.2, 3.3)]
    [DataRow(-1.5, 2.0, -3.5)]
    [DataRow(0.0, 0.0, 5.0)]
    public void DeveSerAssociativo_Decimal(double aDouble, double bDouble, double cDouble)
    {
        var calculadoraSoma = new CalculadoraSoma();
        decimal a = (decimal)aDouble;
        decimal b = (decimal)bDouble;
        decimal c = (decimal)cDouble;

        var esquerda = calculadoraSoma.Somar(calculadoraSoma.Somar(a, b), c);
        var direita = calculadoraSoma.Somar(a, calculadoraSoma.Somar(b, c));
        Assert.AreEqual(esquerda, direita);
    }

    // Precisão de decimais com muitas casas
    [TestMethod]
    public void DeveManterPrecisaoDecimal()
    {
        var calculadoraSoma = new CalculadoraSoma();
        decimal a = 0.123456789m;
        decimal b = 0.876543211m;
        decimal esperado = 1.000000000m;

        var obtido = calculadoraSoma.Somar(a, b);
        Assert.AreEqual(esperado, obtido);
    }

    // Limites do tipo int (sem checked: overflow faz wrap-around)
    [TestMethod]
    public void DeveSomarNoLimiteSemOverflow_Int()
    {
        var calculadoraSoma = new CalculadoraSoma();
        var obtidoMax = calculadoraSoma.Somar(int.MaxValue, 0);
        var obtidoMin = calculadoraSoma.Somar(int.MinValue, 0);
        Assert.AreEqual(int.MaxValue, obtidoMax);
        Assert.AreEqual(int.MinValue, obtidoMin);
    }

    // Observação: em C#, a soma de int com overflow sem 'checked' faz wrap-around.
    // Este teste valida o comportamento atual (sem exceção).
    [TestMethod]
    public void DeveFazerWrapAroundEmOverflow_Int()
    {
        var calculadoraSoma = new CalculadoraSoma();

        // int.MaxValue + 1 == int.MinValue em contexto unchecked
        var wrap = calculadoraSoma.Somar(int.MaxValue, 1);
        Assert.AreEqual(int.MinValue, wrap);

        // int.MinValue + (-1) == int.MaxValue
        var wrap2 = calculadoraSoma.Somar(int.MinValue, -1);
        Assert.AreEqual(int.MaxValue, wrap2);
    }

    // Limites do tipo decimal: exceder o máximo lança OverflowException
    [TestMethod]
    public void DeveLancarOverflowException_QuandoExcederLimite_Decimal()
    {
        var calculadoraSoma = new CalculadoraSoma();
        Assert.ThrowsException<OverflowException>(() => calculadoraSoma.Somar(decimal.MaxValue, 1m));
    }

    // Combinações com escalas diferentes em decimal
    [TestMethod]
    public void DeveSomarDecimaisComEscalasDiferentes()
    {
        var calculadoraSoma = new CalculadoraSoma();
        decimal a = 1000m;
        decimal b = 0.0001m;
        decimal esperado = 1000.0001m;

        var obtido = calculadoraSoma.Somar(a, b);
        Assert.AreEqual(esperado, obtido);
    }
}
