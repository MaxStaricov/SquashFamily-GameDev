// using System.Collections.Generic;
// using Xunit;

// public class RpnTransferTests
// {
//     // =========================================================
//     // 1. Структурное базисное тестирование
//     //    Цель: пройти каждую ветку кода хотя бы один раз
//     // =========================================================

//     [Fact]
//     public void SingleNumber_PassesThrough()
//     {
//         // Ветка: else → int.TryParse == true
//         var result = RPN.TransferArithmeticPrefixToPostfix(new List<string> { "42" });
//         Assert.Equal(new List<string> { "42" }, result);
//     }

//     [Fact]
//     public void SimpleBinaryOperator_PushedToPostfix()
//     {
//         // Ветка: operators.Contains == true, стек пустой
//         var result = RPN.TransferArithmeticPrefixToPostfix(
//             new List<string> { "2", "+", "3" });
//         Assert.Equal(new List<string> { "2", "3", "+" }, result);
//     }

//     [Fact]
//     public void OpenParenthesis_PushedToStack()
//     {
//         // Ветка: element == "("
//         var result = RPN.TransferArithmeticPrefixToPostfix(
//             new List<string> { "(", "5", ")" });
//         Assert.Equal(new List<string> { "5" }, result);
//     }

//     [Fact]
//     public void CloseParenthesis_PopsUntilOpen()
//     {
//         // Ветка: element == ")" с найденной "("
//         var result = RPN.TransferArithmeticPrefixToPostfix(
//             new List<string> { "(", "1", "+", "2", ")" });
//         Assert.Equal(new List<string> { "1", "2", "+" }, result);
//     }

//     [Fact]
//     public void UnmatchedCloseParenthesis_ReturnsEmpty()
//     // Ветка: foundLeftParenthesis == false → return empty
//     {
//         var result = RPN.TransferArithmeticPrefixToPostfix(
//             new List<string> { "1", ")" });
//         Assert.Empty(result);
//     }

//     [Fact]
//     public void UnmatchedOpenParenthesis_ReturnsEmpty()
//     // Ветка: финальный while находит "(" в стеке → return empty
//     {
//         var result = RPN.TransferArithmeticPrefixToPostfix(
//             new List<string> { "(", "1" });
//         Assert.Empty(result);
//     }

//     [Fact]
//     public void InvalidToken_ReturnsEmpty()
//     // Ветка: else → int.TryParse == false → return empty
//     {
//         var result = RPN.TransferArithmeticPrefixToPostfix(
//             new List<string> { "abc" });
//         Assert.Empty(result);
//     }

//     // =========================================================
//     // 2. Тестирование потоков данных
//     //    Как значение записывается, читается и изменяется?
//     // =========================================================

//     [Fact]
//     public void OperatorStaysOnStack_UntilLowerPriorityArrives()
//     // Поток: "+" записан в стек → читается при появлении "*" → остаётся, т.к. приоритет ниже
//     {
//         var result = RPN.TransferArithmeticPrefixToPostfix(
//             new List<string> { "1", "+", "2", "*", "3" });
//         Assert.Equal(new List<string> { "1", "2", "3", "*", "+" }, result);
//     }

//     [Fact]
//     public void OperatorPoppedFromStack_WhenSamePriorityArrives()
//     // Поток: "+" записан → при появлении второго "+" первый выталкивается (<=)
//     {
//         var result = RPN.TransferArithmeticPrefixToPostfix(
//             new List<string> { "1", "+", "2", "+", "3" });
//         Assert.Equal(new List<string> { "1", "2", "+", "3", "+" }, result);
//     }

//     [Fact]
//     public void ParenthesisBlocksPopping()
//     // Поток: "(" в стеке блокирует выталкивание операторов внутри скобок
//     {
//         var result = RPN.TransferArithmeticPrefixToPostfix(
//             new List<string> { "1", "*", "(", "2", "+", "3", ")" });
//         Assert.Equal(new List<string> { "1", "2", "3", "+", "*" }, result);
//     }

//     // =========================================================
//     // 3. Разбиение на классы эквивалентности
//     //    Какие входы обрабатываются одним правилом?
//     // =========================================================

//     [Theory]
//     [InlineData("+")]
//     [InlineData("-")]
//     [InlineData("*")]
//     [InlineData("/")]
//     [InlineData("%")]
//     public void AnyOperator_ProcessedBySameRule(string op)
//     // Класс: все операторы — одна ветка кода
//     {
//         var result = RPN.TransferArithmeticPrefixToPostfix(
//             new List<string> { "1", op, "2" });
//         Assert.Equal(new List<string> { "1", "2", op }, result);
//     }

//     [Theory]
//     [InlineData("0")]
//     [InlineData("1")]
//     [InlineData("42")]
//     [InlineData("999")]
//     public void AnyInteger_ProcessedBySameRule(string number)
//     // Класс: все целые числа — одна ветка (int.TryParse)
//     {
//         var result = RPN.TransferArithmeticPrefixToPostfix(
//             new List<string> { number });
//         Assert.Equal(new List<string> { number }, result);
//     }

//     // =========================================================
//     // 4. Анализ граничных значений
//     //    Где меняется правило обработки?
//     // =========================================================

//     [Fact]
//     public void Boundary_EmptyInput()
//     // Граница: минимальный вход (0 элементов)
//     {
//         var result = RPN.TransferArithmeticPrefixToPostfix(new List<string>());
//         Assert.Empty(result);
//     }

//     [Fact]
//     public void Boundary_SingleOperator()
//     // Граница: минимальный некорректный вход
//     {
//         var result = RPN.TransferArithmeticPrefixToPostfix(
//             new List<string> { "+" });
//         // Формально алгоритм не проверяет количество операндов — оператор попадёт в результат
//         Assert.Equal(new List<string> { "+" }, result);
//     }

//     [Fact]
//     public void Boundary_NegativeNumber()
//     // Граница: отрицательное число — отдельный класс, но важно проверить
//     {
//         // int.TryParse("-5") == true, значит это число, а не оператор "-"
//         var result = RPN.TransferArithmeticPrefixToPostfix(
//             new List<string> { "-5" });
//         Assert.Equal(new List<string> { "-5" }, result);
//     }

//     // =========================================================
//     // 5. Составные границы
//     //    Граница зависит от нескольких величин
//     // =========================================================

//     [Fact]
//     public void CompositeBoundary_SamePriority_LeftAssociativity()
//     // Приоритет одинаковый (1 == 1), условие <= должно вытолкнуть левый оператор
//     // Если бы было <, получилась бы правая ассоциативность — ошибка
//     {
//         var result = RPN.TransferArithmeticPrefixToPostfix(
//             new List<string> { "8", "-", "4", "-", "2" });
//         // Правильно: (8-4)-2 = 2 → "8 4 - 2 -"
//         // При ошибке: 8-(4-2) = 6 → "8 4 2 - -"
//         Assert.Equal(new List<string> { "8", "4", "-", "2", "-" }, result);
//     }

//     [Fact]
//     public void CompositeBoundary_HigherPriority_MultipliedFirst()
//     // Приоритет * (2) выше + (1) — умножение должно выполниться первым
//     {
//         var result = RPN.TransferArithmeticPrefixToPostfix(
//             new List<string> { "2", "+", "3", "*", "4" });
//         Assert.Equal(new List<string> { "2", "3", "4", "*", "+" }, result);
//     }

//     [Fact]
//     public void CompositeBoundary_ParenthesesOverridePriority()
//     // Скобки меняют порядок: (2+3)*4 вместо 2+3*4
//     {
//         var result = RPN.TransferArithmeticPrefixToPostfix(
//             new List<string> { "(", "2", "+", "3", ")", "*", "4" });
//         Assert.Equal(new List<string> { "2", "3", "+", "4", "*" }, result);
//     }

//     [Fact]
//     public void CompositeBoundary_NestedParentheses()
//     // Составная граница: вложенные скобки + приоритеты
//     {
//         var result = RPN.TransferArithmeticPrefixToPostfix(
//             new List<string> { "(", "1", "+", "(", "2", "*", "3", ")", ")" });
//         Assert.Equal(new List<string> { "1", "2", "3", "*", "+" }, result);
//     }

//     // =========================================================
//     // 6. Предугадывание ошибок
//     //    Какую ошибку мог допустить разработчик?
//     // =========================================================

//     [Fact]
//     public void DeveloperMightUse_LessInsteadOfLessOrEqual()
//     // Гипотеза: в условии priority[element] < priority[stack.Peek()]
//     // вместо <= — это сломает левую ассоциативность
//     {
//         var result = RPN.TransferArithmeticPrefixToPostfix(
//             new List<string> { "10", "/", "2", "/", "2" });
//         // Правильно: (10/2)/2 = 2.5 → "10 2 / 2 /"
//         // При ошибке: 10/(2/2) = 10 → "10 2 2 / /"
//         Assert.Equal(new List<string> { "10", "2", "/", "2", "/" }, result);
//     }

//     [Fact]
//     public void DeveloperMightForgetToExcludeOpenParenthesisFromOutput()
//     // Гипотеза: при ")" "(" попадает в выходной список
//     {
//         var result = RPN.TransferArithmeticPrefixToPostfix(
//             new List<string> { "(", "1", "+", "2", ")" });
//         Assert.DoesNotContain("(", result);
//         Assert.DoesNotContain(")", result);
//     }

//     [Fact]
//     public void DeveloperMightForgetToCheckUnmatchedOpenAtEnd()
//     // Гипотеза: финальный while не проверяет "(" в стеке
//     {
//         var result = RPN.TransferArithmeticPrefixToPostfix(
//             new List<string> { "1", "+", "(" });
//         // Если проверки нет — результат будет "1 + (", что некорректно
//         Assert.Empty(result);
//     }

//     // =========================================================
//     // 7. Классы некорректных данных
//     //    Какие входы программа должна отклонить?
//     // =========================================================

//     [Theory]
//     [InlineData("abc")]      // буквы
//     [InlineData("$")]        // спецсимвол
//     [InlineData("1.5")]      // дробное число (int.TryParse вернёт false)
//     public void InvalidTokens_ReturnsEmpty(string invalidToken)
//     // Класс: всё, что не оператор и не целое число
//     {
//         var result = RPN.TransferArithmeticPrefixToPostfix(
//             new List<string> { "1", "+", invalidToken });
//         Assert.Empty(result);
//     }

//     [Fact]
//     public void UnbalancedOpenParenthesis_ReturnsEmpty()
//     // Класс: скобки без пары
//     {
//         var result = RPN.TransferArithmeticPrefixToPostfix(
//             new List<string> { "1", "+", "(", "2" });
//         Assert.Empty(result);
//     }

//     [Fact]
//     public void UnbalancedCloseParenthesis_ReturnsEmpty()
//     {
//         var result = RPN.TransferArithmeticPrefixToPostfix(
//             new List<string> { "1", "+", "2", ")" });
//         Assert.Empty(result);
//     }

//     [Fact]
//     public void ReversedParentheses_ReturnsEmpty()
//     // Класс: ")(" — закрытие до открытия
//     {
//         var result = RPN.TransferArithmeticPrefixToPostfix(
//             new List<string> { ")", "(" });
//         Assert.Empty(result);
//     }

//     // =========================================================
//     // 8. Классы корректных данных
//     //    Минимальная / обычная / максимальная конфигурация
//     // =========================================================

//     [Fact]
//     public void MinimalValid_SingleNumber()
//     // Минимальная конфигурация
//     {
//         var result = RPN.TransferArithmeticPrefixToPostfix(
//             new List<string> { "7" });
//         Assert.Equal(new List<string> { "7" }, result);
//     }

//     [Fact]
//     public void TypicalValid_SimpleExpression()
//     // Обычная конфигурация
//     {
//         var result = RPN.TransferArithmeticPrefixToPostfix(
//             new List<string> { "3", "+", "4", "*", "2" });
//         Assert.Equal(new List<string> { "3", "4", "2", "*", "+" }, result);
//     }

//     [Fact]
//     public void MaximalValid_ComplexExpression()
//     // Максимальная конфигурация: много операторов, скобок, приоритетов
//     {
//         var input = new List<string>
//         {
//             "(", "1", "+", "2", ")", "*",
//             "(", "3", "-", "4", ")", "/", "5", "%", "6"
//         };
//         var result = RPN.TransferArithmeticPrefixToPostfix(input);
//         Assert.Equal(new List<string>
//         {
//             "1", "2", "+", "3", "4", "-", "*", "5", "/", "6", "%"
//         }, result);
//     }

//     // =========================================================
//     // 9. Удобство ручной проверки
//     //    Простые примеры, результат легко посчитать в уме
//     // =========================================================

//     [Fact]
//     public void ManuallyVerifiable_TwoPlusThree()
//     // 2 + 3 → "2 3 +" — легко проверить в уме
//     {
//         var result = RPN.TransferArithmeticPrefixToPostfix(
//             new List<string> { "2", "+", "3" });
//         Assert.Equal(new List<string> { "2", "3", "+" }, result);
//     }

//     [Fact]
//     public void ManuallyVerifiable_SchoolExample()
//     // Классический учебный пример: (1 + 2) * 3
//     // В уме: сначала 1+2=3, потом 3*3=9 → постфикс "1 2 + 3 *"
//     {
//         var result = RPN.TransferArithmeticPrefixToPostfix(
//             new List<string> { "(", "1", "+", "2", ")", "*", "3" });
//         Assert.Equal(new List<string> { "1", "2", "+", "3", "*" }, result);
//     }

//     [Fact]
//     public void ManuallyVerifiable_AllSamePriority()
//     // 1 + 2 + 3 + 4 — легко посчитать: (((1+2)+3)+4) = 10
//     // Постфикс: "1 2 + 3 + 4 +"
//     {
//         var result = RPN.TransferArithmeticPrefixToPostfix(
//             new List<string> { "1", "+", "2", "+", "3", "+", "4" });
//         Assert.Equal(new List<string> { "1", "2", "+", "3", "+", "4", "+" }, result);
//     }
// }
