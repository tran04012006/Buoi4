// See https://aka.ms/new-console-template for more information

Console.WriteLine("Nhap chieu dai cua hinh chu nhat 1: ");
double dai1 = double.Parse(Console.ReadLine());
Console.WriteLine("Nhap chieu rong cua hinh chu nhat 1: ");
double rong1 = double.Parse(Console.ReadLine());
double dienTich1 = dai1 * rong1;
double chuVi1 = 2 * (dai1 + rong1);

Console.WriteLine("Nhap chieu dai cua hinh chu nhat 2: ");
double dai2 = double.Parse(Console.ReadLine());
Console.WriteLine("Nhap chieu rong cua hinh chu nhat 2: ");
double rong2 = double.Parse(Console.ReadLine());
double dienTich2= dai2 * rong2;
double chuVi2 = 2 * (dai2 + rong2);

Console.WriteLine("Hinh chu nhat 1: ");
Console.WriteLine("Dien tich: " + dienTich1 + " m^2");
Console.WriteLine("Chu vi: " + chuVi1 + " m");
Console.WriteLine();

Console.WriteLine("Hinh chu nhat 2: ");
Console.WriteLine("Dien tich: " + dienTich2 + " m^2");
Console.WriteLine("Chu vi: " + chuVi2 + " m");
Console.WriteLine();

if (dienTich1 > dienTich2)
{
    Console.WriteLine("Ket luan: hinh chu nhat 1 co dien tich lon hon");
}
else
{
    Console.WriteLine("Ket luan: hinh chu nhat 2 co dien tich lon hon");
}