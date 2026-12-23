using System.Collections.Generic;
using Xunit;

public class EquivalenceClassTests
{
    // Целые числ
    [Theory]
    [InlineData("0")]
    [InlineData("1")]
    [InlineData("42")]
    [InlineData("999")]
    public void AnyInteger_GoesDirectlyToPostfix(string number)
    {
        var result = RPN.TransferArithmeticPrefixToPostfix(
            new List<string> { number });
        
        Assert.Equal(new List<string> { number }, result);
    }

    // Операторы низкого приоритета (+, -)
    [Theory]
    [InlineData("+")]
    [InlineData("-")]
    public void LowPriorityOperator_PopsSameOrHigherPriority(string op)
    {
        // Оба оператора имеют приоритет 1, поведение идентично
        var result = RPN.TransferArithmeticPrefixToPostfix(
            new List<string> { "1", op, "2" });
        
        Assert.Equal(new List<string> { "1", "2", op }, result);
    }

    // Операторы высокого приоритета (*, /, %)
    [Theory]
    [InlineData("*")]
    [InlineData("/")]
    [InlineData("%")]
    public void HighPriorityOperator_PopsAnyOperator(string op)
    {
        // Все три оператора имеют приоритет 2, поведение идентично
        var result = RPN.TransferArithmeticPrefixToPostfix(
            new List<string> { "1", "+", "2", op, "3" });
        
        // "+" остаётся в стеке, т.к. у него приоритет ниже
        Assert.Equal(new List<string> { "1", "2", "3", op, "+" }, result);
    }

    // Открывающая скобка
    [Fact]
    public void OpenParenthesis_AlwaysPushedToStack()
    {
        var result = RPN.TransferArithmeticPrefixToPostfix(
            new List<string> { "(", "5" });
        
        // "(" не попадает в postfix, остаётся в стеке
        Assert.DoesNotContain("(", result);
    }

    // Закрывающая скобка
    [Fact]
    public void CloseParenthesis_PopsUntilOpenParenthesis()
    {
        var result = RPN.TransferArithmeticPrefixToPostfix(
            new List<string> { "(", "1", "+", "2", ")" });
        
        // Всё в стеке схлопвнулось, "(" исчезла
        Assert.Equal(new List<string> { "1", "2", "+" }, result);
        Assert.DoesNotContain("(", result);
        Assert.DoesNotContain(")", result);
    }

    // Некорректные токены
    [Theory]
    [InlineData("abc")]     // буквы
    [InlineData("$")]       // спецсимвол
    [InlineData("1.5")]     // дробное число
    public void AnyInvalidToken_ReturnsEmptyList(string invalidToken)
    {
        // Все некорректные токены — отказ
        var result = RPN.TransferArithmeticPrefixToPostfix(
            new List<string> { invalidToken });
        
        Assert.Empty(result);
    }
}