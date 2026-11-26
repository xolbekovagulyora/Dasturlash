using System;
					
public class Program
{
	public static void Main()
	{
		int[] ballar = { 85, 92, 78, 95, 89, 58, };
Console.WriteLine("oʻsish tartibida");
		Array.Sort(ballar);
foreach (int b in ballar)
{
    Console.WriteLine(b);
}
	Console.WriteLine("kamayish tartibida");	Array.Reverse(ballar);
foreach (int b in ballar)
{
    Console.WriteLine(b);
}
}}
