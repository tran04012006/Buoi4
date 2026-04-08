// See https://aka.ms/new-console-template for more information

using System.Globalization;
Console.WriteLine("Diem toan: ");
double toan = double.Parse(Console.ReadLine());

Console.WriteLine("Diem ly: ");
double ly = double.Parse(Console.ReadLine());

Console.WriteLine("Diem hoa: ");
double hoa = double.Parse(Console.ReadLine());

double score = (toan + ly + hoa) / 3;
/*
Xếp loại theo quy tắc sau:
≥ 8.0 → Giỏi
≥ 6.5 → Khá
≥ 5.0 → Trung bình
< 5.0 → Yếu
*/
Console.Write("Xep loai: ");
if (score >= 8.0)
    Console.WriteLine("Gioi");
if (6.5 <= score && score < 8.0)
    Console.WriteLine("Kha");
if (5.0 <= score && score < 6.5)    
    Console.WriteLine("TB");
if (score < 5.0)
    Console.WriteLine("Yeu");    