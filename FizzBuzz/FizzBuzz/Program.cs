/*
Pro čísla dělitelná 3 napiš Fizz.
Pro čísla dělitelná 5 napiš Buzz.
Pro čísla dělitelná 3 i 5 napiš FizzBuzz.
Pro ostatní čísla vypiš dané číslo
*/

for (int i = 1; i <= 100; i++)
{
    if (i % 5 == 0 && i % 3 == 0) { Console.WriteLine("FizzBuzz"); }

    else if (i % 3 == 0) { Console.WriteLine("Fizz"); }

    else if (i % 5 == 0) { Console.WriteLine("Buzz"); }

    else { Console.WriteLine(i); }
}
