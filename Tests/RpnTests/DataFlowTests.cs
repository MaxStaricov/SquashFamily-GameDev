using System.Collections.Generic;
using Xunit;

public class DataFlowTests
{
    [Fact]
    public void StackValue_FlowsToPostfix_WhenClosingParenthesis()
    {
        // DEF: stack.Push("+") при обработке "+"
        // USE: stack.Pop() → top = "+" → postfix.Add("+") при обработке ")"
        // Проверяем, что значение из стека дошло до postfix
        var result = RPN.TransferArithmeticPrefixToPostfix(
            new List<string> { "(", "1", "+", "2", ")" });
        
        Assert.Contains("+", result);
        Assert.DoesNotContain("(", result);
    }

    [Fact]
    public void MultipleStackValues_FlowToPostfix_InCorrectOrder()
    // DEF: stack.Push("+"), затем stack.Push("*")
    // USE: Pop возвращает "*" первым (LIFO), затем "+"
    {
        var result = RPN.TransferArithmeticPrefixToPostfix(
            new List<string> { "1", "+", "2", "*", "3" });
        
        int starIndex = result.IndexOf("*");
        int plusIndex = result.IndexOf("+");
        Assert.True(starIndex < plusIndex, 
            "Значения из стека должны идти в обратном порядке (LIFO)");
    }

}