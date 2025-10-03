// Author: Trần Gia Khánh

using System;

public class Bài_10
{
    public static void Main(string[] args)
    {
        // Bài 10 (switch)
        Console.WriteLine("Hệ thống đặt vé máy bay online\nChọn loại vé:\n1. Economy\n2. Business\n3. First Class\n");
        int choice = Convert.ToInt32(Console.ReadLine());
        string detail = choice switch
        {
            1 => "Ghế thường",
            2 => "Ghế rộng",
            3 => "Ghế sang trọng"
        };
        Console.WriteLine($@"Chi tiết ghế: {detail}");
    }
}