using static System.Console;
using System.Collections.Generic;
using System.Linq;
using System;

int[] S = ReadLine()!.Select(c => c - '0').ToArray();

int total = S.Sum();

WriteLine(total);
