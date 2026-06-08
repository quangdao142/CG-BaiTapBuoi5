Console.WriteLine("Bài 1: Hồ sơ cá nhân");
Console.Write("Nhap ten cua ban: ");
string name = Console.ReadLine();
Console.Write("Nhap tuoi cua ban: ");
string age = Console.ReadLine();
Console.Write("Nhap dia chi cua ban: ");
string address = Console.ReadLine();
Console.WriteLine($"Toi ten la {name}, toi {age} tuoi, toi song o {address}.\n");

Console.WriteLine("Bài 2: Máy tính siêu cơ bản");
Console.Write("Nhap so nguyen a: ");
string a = Console.ReadLine();
Console.Write("Nhap so nguyen b: ");
string b = Console.ReadLine();
Console.WriteLine("Tong cua a va b la: " + (int.Parse(a) + int.Parse(b)));
Console.WriteLine("Hieu cua a va b la: " + (int.Parse(a) - int.Parse(b)));
Console.WriteLine("Tich cua a va b la: " + (int.Parse(a) * int.Parse(b)));
if (b == "0")
{
    Console.WriteLine("Khong the chia cho 0.");
}
else
{
    Console.WriteLine("Thuong cua a va b la: " + (float.Parse(a) / float.Parse(b)));
}

Console.WriteLine("\nBài 3: Chuyển đổi nhiệt độ");
Console.Write("Nhap nhiet do C: ");
string celsius = Console.ReadLine();
Console.WriteLine("Nhiet do F: " + (float.Parse(celsius) * 1.8f + 32f) + "\n");

Console.WriteLine("Bài 4: Đổi tiền tệ");
Console.Write("Nhap so tien USD: ");
float usd = float.Parse(Console.ReadLine());
Console.WriteLine("So tien VND: " + (long)(usd * 25400) + "\n");

Console.WriteLine("Bài 5: Chu vi và diện tích");
Console.Write("Nhap ban kinh hinh tron: ");
string radius = Console.ReadLine();
const double pi = 3.14159;
Console.WriteLine("Chu vi hinh tron: " + (2 * pi * double.Parse(radius)));
Console.WriteLine("Dien tich hinh tron: " + (pi * double.Parse(radius) * double.Parse(radius)) + "\n");

Console.WriteLine("Bài 6: Kiểm tra chẵn lẻ");
Console.Write("Nhap so nguyen: ");
string number = Console.ReadLine();
if (int.Parse(number) % 2 == 0)
{
    Console.WriteLine("So " + number + " la so chan.");
}
else
{
    Console.WriteLine("So " + number + " la so le.");
}

Console.WriteLine("Bài 7: Điều kiện bầu cử");
Console.Write("Nhap nam sinh cua ban: ");
string birthYear = Console.ReadLine();
long year = long.Parse(birthYear);
int yearOld = (int)(2026 - year);
if (yearOld >= 18)
{
    Console.WriteLine("Ban du dieu kien de bau cu.");
}
else
{
    Console.WriteLine("Ban chua du dieu kien de bau cu.");
}

Console.WriteLine("\nBài 8: Số lớn nhất");
Console.Write("Nhap so nguyen a: ");
a = Console.ReadLine();
Console.Write("Nhap so nguyen b: ");
b = Console.ReadLine();
if (int.Parse(a) > int.Parse(b))
{
    Console.WriteLine("So a lon hon so b");
}
else if (int.Parse(a) < int.Parse(b))
{
    Console.WriteLine("So b lon hon so a");
}
else
{
    Console.WriteLine("Hai so bang nhau.");
}

Console.WriteLine("\nBài 9: Kiểm tra số âm dương");
Console.Write("Nhap so thuc: ");
string soThuc = Console.ReadLine();
double numberDouble = double.Parse(soThuc);
if (numberDouble > 0)
{
    Console.WriteLine("So " + numberDouble + " la so duong.");
}
else if (numberDouble < 0)
{
    Console.WriteLine("So " + numberDouble + " la so am.");
}
else
{
    Console.WriteLine("So " + numberDouble + " la so khong.");
}

Console.WriteLine("\nBài 10: Mật khẩu đăng nhập");
const string correctPassword = "admin123";
Console.Write("Nhap mat khau: ");
string inputPassword = Console.ReadLine();
if (inputPassword == correctPassword)
{
    Console.WriteLine("Dang nhap thanh cong.");
}
else
{
    Console.WriteLine("Mat khau sai.");
}

Console.WriteLine("\nBài 11: Xếp loại học lực");
Console.Write("Nhap diem trung binh: ");
string averageScore = Console.ReadLine();
float score = float.Parse(averageScore);
if (score < 0 || score > 10)
{
    Console.WriteLine("Diem trung binh khong hop le.");
}
else if (score >= 8)
{
    Console.WriteLine("Xep loai: Gioi");
}
else if (score >= 6.5)
{
    Console.WriteLine("Xep loai: Kha");
}
else if (score >= 5.0)
{
    Console.WriteLine("Xep loai: Trung binh");
}
else
{
    Console.WriteLine("Xep loai: Yeu");
}

Console.WriteLine("\nBài 12: Tính tiền điện bậc thang");
Console.Write("Nhap so kWh dien tieu thu: ");
long kWh = long.Parse(Console.ReadLine());
long giaTien = 0;
if (kWh <= 50)
{
    giaTien = 1600;
}
else if (kWh > 50 && kWh <= 100)
{
    giaTien = 2000;
}
else if (kWh > 100)
{
    giaTien = 2500;
}
Console.WriteLine("So tien dien phai tra: " + (kWh * giaTien) + " VND");

Console.WriteLine("\nBài 13: Giải phương trình bậc 1");
Console.Write("Nhap a: ");
double a1 = double.Parse(Console.ReadLine());

Console.Write("Nhap b: ");
double b1 = double.Parse(Console.ReadLine());

if (a1 == 0)
{
    if (b1 == 0)
    {
        Console.WriteLine("Phương trình có vô số nghiệm.");
    }
    else
    {
        Console.WriteLine("Phương trình vô nghiệm.");
    }
}
else
{
    double x = -b1 / a1;
    Console.WriteLine("Nghiệm của phương trình là: " + x);
}

Console.WriteLine("\nBài 14: Chỉ số BMI");
Console.Write("Nhap can nang (kg): ");
string weight = Console.ReadLine();
Console.Write("Nhap chieu cao (m): ");
string height = Console.ReadLine();
float bmi = float.Parse(weight) / (float.Parse(height) * float.Parse(height));
if (bmi < 18.5)
{
    Console.WriteLine("Chi so BMI: " + bmi + " - Gay");
}
else if (bmi >= 18.5 && bmi <= 24.9)
{
    Console.WriteLine("Chi so BMI: " + bmi + " - Binh thuong");
}
else if (bmi > 24.9 && bmi <= 29.9)
{
    Console.WriteLine("Chi so BMI: " + bmi + " - Thua can");
}
else
{
    Console.WriteLine("Chi so BMI: " + bmi + " - Beo phi");
}

Console.WriteLine("\nBài 15: Phân loại độ tuổi");
Console.Write("Nhap tuoi: ");
string ageInput = Console.ReadLine();
int ageInt = int.Parse(ageInput);
if (ageInt >= 0 && ageInt <= 11)
{
    Console.WriteLine("Do tuoi: " + ageInt + " - Tre em");
}
else if (ageInt > 11 && ageInt <= 17)
{
    Console.WriteLine("Do tuoi: " + ageInt + " - Vi thanh nien");
}
else if (ageInt > 17 && ageInt <= 64)
{
    Console.WriteLine("Do tuoi: " + ageInt + " - Nguoi truong thanh");
}
else if (ageInt > 64)
{
    Console.WriteLine("Do tuoi: " + ageInt + " - Nguoi cao tuoi");
}
else
{
    Console.WriteLine("Tuoi khong hop le.");
}

Console.WriteLine("\nBài 16: Đọc số thành chữ");
Console.Write("Nhap so nguyen (1-5): ");
string inputNumber = Console.ReadLine();
switch (inputNumber)
{
    case "1":
        Console.WriteLine("Mot");
        break;
    case "2":
        Console.WriteLine("Hai");
        break;
    case "3":
        Console.WriteLine("Ba");
        break;
    case "4":
        Console.WriteLine("Bon");
        break;
    case "5":
        Console.WriteLine("Nam");
        break;
    default:
        Console.WriteLine("So khong hop le.");
        break;
}

Console.WriteLine("\nBài 17: Số ngày của tháng");
Console.Write("Nhap thang (1-12): ");
string monthInput = Console.ReadLine();
int month = int.Parse(monthInput);
switch (month)
{
    case 1:
    case 3:
    case 5:
    case 7:
    case 8:
    case 10:
    case 12:
        Console.WriteLine("Thang " + month + " co 31 ngay.");
        break;

    case 4:
    case 6:
    case 9:
    case 11:
        Console.WriteLine("Thang " + month + " co 30 ngay.");
        break;

    case 2:
        Console.WriteLine("Thang 2 co 28 ngay.");
        break;

    default:
        Console.WriteLine("Thang khong hop le!");
        break;
}

Console.WriteLine("\nBài 18: Máy tính bỏ túi (Calculator)");
Console.Write("Nhap so a: ");
double a2 = double.Parse(Console.ReadLine());

Console.Write("Nhap so b: ");
double b2 = double.Parse(Console.ReadLine());

Console.Write("Nhap phep toan (+, -, *, /): ");
string phepToan = Console.ReadLine();

switch (phepToan)
{
    case "+":
        Console.WriteLine("Ket qua = " + (a2 + b2));
        break;

    case "-":
        Console.WriteLine("Ket qua = " + (a2 - b2));
        break;

    case "*":
        Console.WriteLine("Ket qua = " + (a2 * b2));
        break;

    case "/":
        if (b2 == 0)
        {
            Console.WriteLine("Khong the chia cho 0");
        }
        else
        {
            Console.WriteLine("Ket qua = " + (a2 / b2));
        }
        break;

    default:
        Console.WriteLine("Phep toan khong hop le!");
        break;
}

Console.WriteLine("\nBài 19: Kiểm tra nguyên âm");
Console.Write("Nhap 1 chu cai: ");
char c = char.Parse(Console.ReadLine());

switch (c)
{
    case 'a':
    case 'e':
    case 'i':
    case 'o':
    case 'u':
    case 'A':
    case 'E':
    case 'I':
    case 'O':
    case 'U':
        Console.WriteLine("Day la nguyen am.");
        break;

    default:
        Console.WriteLine("Day la phu am.");
        break;
}

Console.WriteLine("\nBài 20: Ứng dụng tính cước Taxi");
Console.Write("Nhap so km: ");
double km = double.Parse(Console.ReadLine());

double tien = 0;

if (km <= 1)
{
    tien = km * 15000;
}
else if (km <= 10)
{
    tien = 15000 + (km - 1) * 12000;
}
else
{
    tien = 15000 + 9 * 12000 + (km - 10) * 10000;
}

if (km > 30)
{
    tien = tien * 0.9;
}

Console.WriteLine("Tong tien xe la: " + tien + " dong");