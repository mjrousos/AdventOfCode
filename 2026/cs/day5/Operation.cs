namespace Operations;

abstract class Operation
{
    public abstract int Apply(int input);

    public abstract override string ToString();

    public static bool TryParse(string input, out Operation? operation)
    {
        var operationStr = input.Trim().Trim('[', ']');

        if (string.Equals(operationStr, "oct", StringComparison.OrdinalIgnoreCase))
        {
            operation = new OctalOperation();
            return true;
        }

        if (string.Equals(operationStr, "bksp", StringComparison.OrdinalIgnoreCase))
        {
            operation = new BackOperation();
            return true;
        }

        if (operationStr.StartsWith("*") && int.TryParse(operationStr.Substring(1), out var multValue))
        {
            operation = new MultiplyOperation(multValue);
            return true;
        }

        if (operationStr.StartsWith("/") && int.TryParse(operationStr.Substring(1), out var divValue))
        {
            operation = new DivideOperation(divValue);
            return true;
        }

        if (operationStr.Contains("->") && 
            operationStr.Split("->", 2) is var parts && 
            int.TryParse(parts[0], out var target) && 
            int.TryParse(parts[1], out var value))
        {
            operation = new ReplaceOperation(target, value);
            return true;
        }

        if (int.TryParse(operationStr, out var insertValue))
        {
            operation = new InsertOperation(insertValue);
            return true;
        }

        operation = null;
        return false;
    }
}

class InsertOperation(int Value): Operation
{
    public override int Apply(int input) => (input * 10) + Value;

    public override string ToString() => $"[{Value}]";
}

class MultiplyOperation(int Value): Operation
{
    public override int Apply(int input) => input * Value;

    public override string ToString() => $"[*{Value}]";
}

class DivideOperation(int Value): Operation
{
    public override int Apply(int input) => input / Value;

    public override string ToString() => $"[/{Value}]";
}

class ReplaceOperation(int Target, int Value): Operation
{
    public override int Apply(int input) => int.Parse(input.ToString().Replace(Target.ToString(), Value.ToString()));

    public override string ToString() => $"[{Target}->{Value}]";
}

class OctalOperation(): Operation
{
    public override int Apply(int input) => int.Parse(Convert.ToString(input, 8));

    public override string ToString() => $"[oct]";
}

class BackOperation(): Operation
{
    public override int Apply(int input) => input / 10;

    public override string ToString() => $"[bksp]";
}