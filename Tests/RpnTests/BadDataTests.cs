using System.Collections.Generic;
using Xunit;

public class BadDataTests
{
    //Недостаток данных
    [Fact]
    public void BadData_EmptyInput_ReturnsEmpty()
    {
        var result = RPN.TransferArithmeticPrefixToPostfix(new List<string>());
        Assert.Empty(result);
    }

    // Избыток данных
    [Fact]
    public void BadData_LargeInput_ProcessedCorrectly()
    {
        var input = new List<string>();
        for (int i = 0; i < 1000; i++)
        {
            input.Add(i.ToString());
            if (i < 999) input.Add("+");
        }

        var result = RPN.TransferArithmeticPrefixToPostfix(input);
        Assert.Equal(1999, result.Count);
    }

    // Неверный вид данных
    [Theory]
    [InlineData("abc")]     
    [InlineData("$")]         
    [InlineData("@")]        
    [InlineData("1.5")]       
    [InlineData("1,5")]       
    [InlineData("true")]      
    public void BadData_InvalidToken_ReturnsEmpty(string invalidToken)
    {
        var result = RPN.TransferArithmeticPrefixToPostfix(
            new List<string> { "1", "+", invalidToken });
        Assert.Empty(result);
    }

    
}