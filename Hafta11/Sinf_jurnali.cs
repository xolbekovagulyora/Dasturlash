using System;
					
public class Program
{
	public static void Main()
	{
		int[,] baholar = new int[4, 5] {
 { 5, 4, 5, 3, 3 }, // 1-talaba
 { 4, 4, 3, 5, 3 }, // 2-talaba
 { 5, 5, 5, 4, 3 }, // 3-talaba
 { 5, 3, 5, 4, 4 }, // 4-talaba		
};
for (int i = 0; i < 4; i++)
{
 int yigindi = 0;
 for (int j = 0; j < 5; j++)
 {
 yigindi += baholar[i, j];
 }
 double ortacha = (double)yigindi / 5;
 Console.WriteLine($"{i + 1}-talaba o'rtachasi: {ortacha}");
}Console.WriteLine("Hello World");
	}
}
