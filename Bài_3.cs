// Author: Trần Gia Khánh

using System;

public class Bài_3
{
    public static void Main(string[] args)
    {
        // Bài 3 (switch)

        Console.WriteLine("Đây là chức năng xác định mùa của ứng dụng lịch.\nVui lòng nhập số tháng hiện tại: ");
        int month = Convert.ToInt32(Console.ReadLine());
        string season = month switch
        {
            >= 1 and < 4 => "Xuân",
            >= 4 and < 7 => "Hạ",
            >= 7 and < 10 => "Thu",
            >= 10 and <= 12 => "Đông",
            _ => "Không xác định"
        };
        Console.WriteLine($@"Hiện tại đang là mùa {season}");
    }
}