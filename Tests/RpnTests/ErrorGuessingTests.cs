using System.Collections.Generic;
using Xunit;

public class ErrorGuessingTests
{
    [Fact]
    public void ErrorGuessing_LessInsteadOfLessOrEqual()
    {
        // Неправильная ассоциативность
        // Правильно: (10-4)-2 = 4  → "10 4 - 2 -"
        // При ошибке: 10-(4-2) = 8 → "10 4 2 - -"
        
        var result = RPN.TransferArithmeticPrefixToPostfix(
            new List<string> { "10", "-", "4", "-", "2" });
        
        Assert.Equal(new List<string> { "10", "4", "-", "2", "-" }, result);
    }
}