var line = Console.ReadLine().Split();

int A = int.Parse(line[0]);
int B = int.Parse(line[2]);
string op = line[1];

if (op == "+")
{
    Console.WriteLine(A+B);
}
else if (op == "-")
{
    Console.WriteLine(A-B);
}
else if (op == "*")
{
    Console.WriteLine(A*B);
}
else if (op == "/")
{
    if (B != 0)
    {
        Console.WriteLine(A/B);
    }
    else
    {
        Console.WriteLine("error");
    }
}
else if (op == "?")
{
    Console.WriteLine("error");
}
else if (op == "=")
{
    Console.WriteLine("error");
}
else if (op == "!")
{
    Console.WriteLine("error");
}