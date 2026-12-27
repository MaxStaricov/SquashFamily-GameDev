using System.Collections.Generic;
using Xunit;

public class GoodDataTests
{
    // Минимальная нормальная конфигурация
    [Fact]
    public void GoodData_MinimalConfiguration_SingleNumber()
    {
        var result = RPN.TransferArithmeticPrefixToPostfix(
            new List<string> { "42" });
        
        Assert.Equal(new List<string> { "42" }, result);
    }
}