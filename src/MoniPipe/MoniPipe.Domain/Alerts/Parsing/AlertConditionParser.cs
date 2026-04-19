using MoniPipe.Domain.Common;
using MoniPipe.Domain.Runs;

namespace MoniPipe.Domain.Alerts.Parsing;

/// <summary>
/// Recursive-descent parser for the alert condition DSL.
/// Grammar: condition := expression ('&amp;&amp;' expression)*;
/// expression := 'runtime' comp duration | 'status' '==' statusLiteral.
/// </summary>
public static class AlertConditionParser
{
    public static Result<AlertConditionNode> Parse(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return Result.Failure<AlertConditionNode>(DomainErrors.AlertCondition.ParseFailed);
        }

        var tokens = Tokenize(input);
        var position = 0;

        var children = new List<AlertConditionNode>();

        var first = ParseExpression(tokens, ref position);
        if (first.IsFailure) return Result.Failure<AlertConditionNode>(first.Error);
        children.Add(first.Value);

        while (position < tokens.Count && tokens[position] == "&&")
        {
            position++;
            var next = ParseExpression(tokens, ref position);
            if (next.IsFailure) return Result.Failure<AlertConditionNode>(next.Error);
            children.Add(next.Value);
        }

        if (position != tokens.Count)
        {
            return Result.Failure<AlertConditionNode>(DomainErrors.AlertCondition.ParseFailed);
        }

        return children.Count == 1 ? children[0] : new AndNode(children);
    }

    private static Result<AlertConditionNode> ParseExpression(IReadOnlyList<string> tokens, ref int pos)
    {
        if (pos >= tokens.Count)
        {
            return Result.Failure<AlertConditionNode>(DomainErrors.AlertCondition.ParseFailed);
        }

        var head = tokens[pos];
        return head switch
        {
            "runtime" => ParseRuntime(tokens, ref pos),
            "status" => ParseStatus(tokens, ref pos),
            _ => Result.Failure<AlertConditionNode>(DomainErrors.AlertCondition.ParseFailed),
        };
    }

    private static Result<AlertConditionNode> ParseRuntime(IReadOnlyList<string> tokens, ref int pos)
    {
        pos++;
        if (pos + 1 >= tokens.Count)
        {
            return Result.Failure<AlertConditionNode>(DomainErrors.AlertCondition.ParseFailed);
        }

        var opToken = tokens[pos++];
        var comparator = opToken switch
        {
            ">" => Comparator.Gt,
            ">=" => Comparator.Ge,
            "<" => Comparator.Lt,
            "<=" => Comparator.Le,
            _ => (Comparator?)null,
        };
        if (comparator is null)
        {
            return Result.Failure<AlertConditionNode>(DomainErrors.AlertCondition.ParseFailed);
        }

        var durationResult = Duration.Parse(tokens[pos++]);
        if (durationResult.IsFailure)
        {
            return Result.Failure<AlertConditionNode>(DomainErrors.AlertCondition.ParseFailed);
        }

        return new RuntimeNode(comparator.Value, durationResult.Value);
    }

    private static Result<AlertConditionNode> ParseStatus(IReadOnlyList<string> tokens, ref int pos)
    {
        pos++;
        if (pos + 1 >= tokens.Count)
        {
            return Result.Failure<AlertConditionNode>(DomainErrors.AlertCondition.ParseFailed);
        }

        if (tokens[pos++] != "==")
        {
            return Result.Failure<AlertConditionNode>(DomainErrors.AlertCondition.ParseFailed);
        }

        var statusToken = tokens[pos++];
        var status = statusToken switch
        {
            "pending" => RunStatus.Pending,
            "running" => RunStatus.Running,
            "success" => RunStatus.Success,
            "failed" => RunStatus.Failed,
            _ => (RunStatus?)null,
        };
        if (status is null)
        {
            return Result.Failure<AlertConditionNode>(DomainErrors.AlertCondition.ParseFailed);
        }

        return new StatusNode(status.Value);
    }

    private static List<string> Tokenize(string input)
    {
        var tokens = new List<string>();
        var i = 0;
        while (i < input.Length)
        {
            var c = input[i];
            if (char.IsWhiteSpace(c)) { i++; continue; }

            if (c == '&' && i + 1 < input.Length && input[i + 1] == '&')
            {
                tokens.Add("&&");
                i += 2;
                continue;
            }

            if (c == '=' && i + 1 < input.Length && input[i + 1] == '=')
            {
                tokens.Add("==");
                i += 2;
                continue;
            }

            if (c == '>' || c == '<')
            {
                if (i + 1 < input.Length && input[i + 1] == '=')
                {
                    tokens.Add(c == '>' ? ">=" : "<=");
                    i += 2;
                }
                else
                {
                    tokens.Add(c.ToString());
                    i++;
                }
                continue;
            }

            var start = i;
            while (i < input.Length && !char.IsWhiteSpace(input[i]) && input[i] is not ('&' or '=' or '>' or '<'))
            {
                i++;
            }
            tokens.Add(input[start..i]);
        }
        return tokens;
    }
}
