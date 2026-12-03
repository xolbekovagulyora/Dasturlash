using System;
					
public class Program
{
	public static void Main()
	{
		int[,] matritsa = new int[5, 5] {
 { 1, 2, 3, 4, 4 },
 { 5, 6, 7, 8, 3 },
 { 9, 10, 11, 12, 13 },
 { 13, 14, 15, 16, 17 },
 { 13, 14, 15, 16, 12 },		
};
int diagonalYigindi = 0;
for (int i = 0; i < 5; i++)
{
 diagonalYigindi += matritsa[i, i];
}
Console.WriteLine($"Diagonal yig'indisi: {diagonalYigindi}");
		Console.WriteLine($"oʻrtacha qiymat: {diagonalYigindi}:5");
	}
}
