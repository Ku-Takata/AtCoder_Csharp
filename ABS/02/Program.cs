using static System.Console;

var ab = ReadLine()!.Split();
int a = int.Parse(ab[0]);
int b = int.Parse(ab[1]);

if (a*b % 2 == 0)
{
    WriteLine("Even");
}
else
{
    WriteLine("Odd");
}