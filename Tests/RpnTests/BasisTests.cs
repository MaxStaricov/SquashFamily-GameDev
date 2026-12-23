using System.Collections.Generic;
using Xunit;

public class BasisTests
{
[Fact]
    public void Expression_TwoPlusThree()
    {
        // Вход: ["2", "+", "3"]
        // Путь: 
        //   "2" → int.TryParse=true → postfix.Add("2")
        //   "+" → operators.Contains=true → stack.Push("+")
        //   "3" → int.TryParse=true → postfix.Add("3")
        //   финальный while → stack.Pop()="+" → postfix.Add("+")
        
        var result = RPN.TransferArithmeticPrefixToPostfix(
            new List<string> { "2", "+", "3" });
        
        Assert.Equal(new List<string> { "2", "3", "+" }, result);
    }

    [Fact]
    public void Expression_OnePlusTwo()
    {
        // Вход: ["(", "1", "+", "2", ")"]
        // Путь:
        //   "(" → element=="(" → stack.Push("(")
        //   "1" → int.TryParse=true → postfix.Add("1")
        //   "+" → operators.Contains=true → stack.Push("+")
        //   "2" → int.TryParse=true → postfix.Add("2")
        //   ")" → element==")" → while pop до "(" → foundLeftParenthesis=true
        //   финальный while → стек пуст
        
        var result = RPN.TransferArithmeticPrefixToPostfix(
            new List<string> { "(", "1", "+", "2", ")" });
        
        Assert.Equal(new List<string> { "1", "2", "+" }, result);
    }
}