using static System.Console;
using System.Collections.Generic;
using System.Linq;
using System;
using System.ComponentModel.DataAnnotations;

long N = long.Parse(ReadLine()!);
long[] A = ReadLine()!.Split().Select(long.Parse).ToArray();

List<long> cnt_list = [];

foreach (var a in A)
{
    long num = a;
    long cnt = 0;

    while (num % 2 == 0)
    {
        num /= 2;
        cnt ++;
    }
    cnt_list.Add(cnt);
}

WriteLine(cnt_list.Min());