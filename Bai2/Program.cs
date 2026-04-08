// See https://aka.ms/new-console-template for more information

Console.WriteLine("Nhap so tien: ");
decimal usd = decimal.Parse(Console.ReadLine());
//Tỷ giá: 1 USD = 25.300 VND (cứng)
Console.WriteLine($"So tien USD:  + {usd:N0}");

decimal vnd = usd * 25300;
Console.WriteLine($"So tien VND:  + {vnd:N0}");

//Phí chuyển khoản = 0.5% số tiền VND sau khi quy đổi
decimal phi = (decimal)(0.5 / 100) * vnd;
Console.WriteLine($"Phi chuyen khoan:  + {phi:N0}");

decimal tong = phi + vnd;
Console.WriteLine($"Tong tien phai tra:  + {tong:N0}");