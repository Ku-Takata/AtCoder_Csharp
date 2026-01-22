using static System.Console;
using System.Collections.Generic;
using System.Linq;
using System;

long A = long.Parse(ReadLine()!);
long B = long.Parse(ReadLine()!);
long C = long.Parse(ReadLine()!);
long X = long.Parse(ReadLine()!);

long cnt = 0;

for (long i = 0; i < A+1; i++)
{
    for (long j = 0; j < B+1; j++)
    {
        for (long k = 0; k < C+1; k++)
        {
            if (500*i + 100*j + 50*k == X)
            {
                cnt += 1;
            }
        }
    }
}

WriteLine(cnt);