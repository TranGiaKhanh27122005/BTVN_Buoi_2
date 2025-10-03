// Author: Trần Gia Khánh

using System;

public class Bài_4
{
    public static void Main(string[] args)
    {
        // Bài 4 (switch)
        Console.WriteLine("Hệ thống kiểm tra độ tuổi tham gia nghĩa vụ quân sự\n nhập độ tuổi của bạn: ");
        int age = Convert.ToInt32(Console.ReadLine());
        string result = age switch
        {
            >= 0 and < 18 => "Chưa đủ tuổi tham gia NVQS",
            >= 18 and < 27 => "Đủ tuổi tham gia NVQS",
            >= 27 => "Quá tuổi tham gia NVQS",
        };
        Console.WriteLine(result);
    }
}