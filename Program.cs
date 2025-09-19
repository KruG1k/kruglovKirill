//1 задание
Console.WriteLine("Задание 1");
string s_2 = Console.ReadLine();
Console.WriteLine($"Двочиное число: {s_2}");
byte b_2 = Convert.ToByte(s_2, 2);
Console.WriteLine($"Двочиное число: {b_2}");

//2 задание
Console.WriteLine("Задание 2");
Console.WriteLine($"Двочиное число:"); 
int a_2 = Convert.ToInt32(Console.ReadLine());
string s_3 = Convert.ToString(a_2, 2);
Console.WriteLine($"Двоичное число: {s_3}");