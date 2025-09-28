// See https://aka.ms/new-console-template for more information

Console.WriteLine("Write the firt number: ");
if (!Int32.TryParse(Console.ReadLine(), out var FirstNumber))
{
    Console.WriteLine("Not a number");
    return;
}

Console.WriteLine("Write the second number: ");

if (!Int32.TryParse(Console.ReadLine(), out var SecondtNumber))
{
    Console.WriteLine("Not a number");
    return;
}

Console.WriteLine("Write a mathematical symbol< for example &, | or ^");

var symbol = Console.ReadLine();
if (symbol.Length != 1 || symbol.Length > 1)
{
    Console.WriteLine("Wrong sing");
    return;
}

int result = 0;

switch(symbol[0])
{
    case '&':
        result = FirstNumber * SecondtNumber;
        break;

    case '|':
        result = FirstNumber + SecondtNumber;
        break;

    case '^':
        result = FirstNumber ^ SecondtNumber;
        break;
}

Console.WriteLine("Result of {0} {1} {2} = {3}", FirstNumber, symbol, SecondtNumber, result);
Console.WriteLine("Result is in binary: {0}", Convert.ToString(result, 2));
Console.WriteLine("Result is in hexademical: {0}", Convert.ToString(result, 16));