using System;

Lesson1.Math _clsmatch = new Lesson1.Math();

int count = int.Parse(Console.ReadLine());
var array = new int [count];
for(int i = 0; i < count; i++)
{
    //Console.WriteLine(count);
    array[i] = int.Parse(Console.ReadLine());
}
Console.WriteLine("///");
foreach (int i in array)
{
    Console.WriteLine(i);
}
Console.WriteLine("///");
//Console.WriteLine(_clsmatch.factorial(5));

Console.WriteLine(_clsmatch.Max(array));

Console.WriteLine(_clsmatch.down(array));

Console.WriteLine(_clsmatch.mult(array));