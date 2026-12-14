using System;

Lesson1.Math _clsmatch = new Lesson1.Math();


var array = new int [int.Parse(Console.ReadLine())];
for(int i = 0; i < array.Length; i++)
{
    array[i] = int.Parse(Console.ReadLine());
}
Console.WriteLine("///");
foreach (int i in array)
{
    Console.WriteLine(i);
    Console.WriteLine(_clsmatch.factorial(i));
}
Console.WriteLine("///");


Console.WriteLine(_clsmatch.Max(array));

Console.WriteLine(_clsmatch.down(array));

Console.WriteLine(_clsmatch.mult(array));