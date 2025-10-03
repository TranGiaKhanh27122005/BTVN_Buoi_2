// Author: Trần Gia Khánh

using System;

public class Bài_5
{
    public static void Main(string[] args)
    {
        // Bài 5 (if)
        Console.WriteLine("Chương trình lọc số đặc biệt cho hệ thống bảo mật");
        int num = Convert.ToInt32(Console.ReadLine());
        int count;
        for (int i = 1; i <= sqrt(num); i++) if (num % i == 0) count++; // Better time complexity
        string result;
        if (count == 1) result = "Bảo mật thành công";
        else result = "Bảo mật không thành công";
        Console.WriteLine(result);
    }
}