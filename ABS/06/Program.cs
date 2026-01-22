using static System.Console;
using System.Collections.Generic;
using System.Linq;
using System;
using System.Reflection.Metadata;
using System.Numerics;

long[] NAB = ReadLine()!.Split().Select(long.Parse).ToArray();

List<long> AB_list = [];

for (long i = 0; i < NAB[0]+1; i++)
{
    long num = i;
    long total = 0;
    while (num > 0)
    {
        total += num % 10;
        num /= 10;
    }
    if (NAB[1] <= total && total <= NAB[2])
    {
        AB_list.Add(i);
    }
}

WriteLine(AB_list.Sum());