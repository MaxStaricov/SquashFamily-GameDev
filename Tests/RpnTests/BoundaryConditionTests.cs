using System.Collections.Generic;
using Xunit;

public class BoundaryConditionTests
{

    [Fact]
    public void Boundary_EmptyInput_ReturnsEmpty()
    // 0 элементов
    {
        var result = RPN.TransferArithmeticPrefixToPostfix(new List<string>());
        Assert.Empty(result);
    }

    [Fact]
    public void Boundary_SingleElement_ReturnsSame()
    // 1 элемент
    {
        var result = RPN.TransferArithmeticPrefixToPostfix(
            new List<string> { "42" });
        Assert.Equal(new List<string> { "42" }, result);
    }

    [Fact]
    public void Boundary_TwoElements_ProcessedNormally()
    // 2 элемента
    {
        var result = RPN.TransferArithmeticPrefixToPostfix(
            new List<string> { "1", "+" });
        Assert.Equal(new List<string> { "1", "+" }, result);
    }

}