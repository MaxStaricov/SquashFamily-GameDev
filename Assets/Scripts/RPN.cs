using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using UnityEngine;
using Unity.VisualScripting;

public static class RPN
{
    private const string Operators = "+-*%/";
    private static readonly Dictionary<string, int> Priority = new Dictionary<string, int> {
        { "%", 2 }, { "/", 2 }, { "*", 2 },
        { "+", 1 }, { "-", 1 }, { "(", 0 }
    };

    public static List<string> GetElementsFromString(string input)
    {
        string trimmedInput = input.Trim();
        string operators = "+-*/%";
        List<string> elements = new List<string>();
        StringBuilder currentToken = new StringBuilder();
        string lastElement = null;
        bool pendingCloseParenthesis = false;

        for (int i = 0; i < trimmedInput.Length; i++)
        {
            char symbol = trimmedInput[i];

            if (char.IsWhiteSpace(symbol))
            {
                continue;
            }

            if (symbol == '-' && (lastElement == null || operators.Contains(lastElement)))
            {
                elements.Add("(");
                elements.Add("0");
                elements.Add("-");
                lastElement = "-";
                pendingCloseParenthesis = true;
            }
            else if (operators.Contains(symbol))
            {
                if (currentToken.Length > 0)
                {
                    elements.Add(currentToken.ToString());
                    if (pendingCloseParenthesis)
                    {
                        elements.Add(")");
                        pendingCloseParenthesis = false;
                    }
                    currentToken.Clear();
                }
                elements.Add(symbol.ToString());
                lastElement = symbol.ToString();
            }
            else
            {
                currentToken.Append(symbol);
                lastElement = currentToken.ToString();
            }
        }

        if (currentToken.Length > 0)
        {
            elements.Add(currentToken.ToString());
        }

        if (pendingCloseParenthesis)
        {
            elements.Add(")");
        }

        return elements;
    }

    private static bool IsOperator(string element)
    {
        return Operators.Contains(element);
    }

    private static bool IsNumber(string element)
    {
        return int.TryParse(element, out _);
    }

    private static void PopOperatorsByPriority(string currentOperator, Stack<string> stack, List<string> postfix)
    {
        while (stack.Count > 0 && stack.Peek() != "(" &&
            Priority[currentOperator] <= Priority[stack.Peek()])
        {
            postfix.Add(stack.Pop());
        }
        stack.Push(currentOperator);
    }

    private static bool HandleClosingParenthesis(Stack<string> stack, List<string> postfix)
    {
        while (stack.Count > 0)
        {
            string top = stack.Pop();
            if (top == "(")
                return true;
            postfix.Add(top);
        }
        return false;
    }

    private static bool DrainRemainingOperators(Stack<string> stack, List<string> postfix)
    {
        while (stack.Count > 0)
        {
            string op = stack.Pop();
            if (op == "(")
                return false;
            postfix.Add(op);
        }
        return true;
    }

    public static List<string> TransferArithmeticPrefixToPostfix(List<string> elements)
    {
        var postfix = new List<string>();
        var stack = new Stack<string>();

        foreach (var element in elements)
        {
            if (IsOperator(element))
            {
                PopOperatorsByPriority(element, stack, postfix);
            }
            else if (element == "(")
            {
                stack.Push(element);
            }
            else if (element == ")")
            {
                if (!HandleClosingParenthesis(stack, postfix))
                    return new List<string>();
            }
            else if (IsNumber(element))
            {
                postfix.Add(element);
            }
            else
            {
                return new List<string>();
            }
        }

        if (!DrainRemainingOperators(stack, postfix))
            return new List<string>();

        return postfix;
    }

    public static int CalculationPostfix(List<string> postfix)
    {
        Stack<int> stack = new Stack<int>();
        string operators = "+-*/%";

        foreach (string element in postfix)
        {
            if (operators.Contains(element))
            {
                if (stack.Count < 2)
                {
                    return int.MaxValue;
                }

                int first = stack.Pop();
                int second = stack.Pop();
                if ((element == "/" || element == "%") && first == 0)
                {
                    return int.MaxValue;
                }

                int result;
                switch (element)
                {
                    case "-":
                        result = second - first;
                        break;
                    case "+":
                        result = second + first;
                        break;
                    case "*":
                        result = second * first;
                        break;
                    case "%":
                        result = second % first;
                        break;
                    case "/":
                        result = second / first;
                        break;
                    default:
                        return int.MaxValue;
                }
                stack.Push(result);
            }
            else
            {
                if (!int.TryParse(element, out int value))
                {
                    return int.MaxValue;
                }
                stack.Push(value);
            }
        }

        if (stack.Count == 0)
        {
            return int.MaxValue;
        }

        if (stack.Count > 1)
        {
            return int.MaxValue;
        }

        return stack.Pop();
    }


    // ������� int.MaxValue � ������ ������
    public static int CalculationArithmetic(String input)
    {
        List<String> tokens = TransferArithmeticPrefixToPostfix(GetElementsFromString(input));
        if (tokens.Count == 0) return int.MaxValue;
        return CalculationPostfix(tokens);
    }
}
    