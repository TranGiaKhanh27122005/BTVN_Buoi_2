// Author: Trần Gia Khánh

using System;

public class Bài_2
{
    public static void Main(string[] args)
    {
        // Bài 2 (switch)

        Console.WriteLine("Chào mừng đến với phần mềm tính thuế.\nHãy nhập số tiền lương của bạn (đơn vị đồng): ");
        double salary = Convert.ToDouble(Console.ReadLine());
        double tax = salary switch
        {
            >= 0 and < 5000000 => 0,
            >= 5000000 and < 10000000 => salary / 10,
            >= 10000000 => salary / 5,
            < 0 => -1
        };
        if (tax == -1) Console.Error.WriteLine("Mức lương nhập không hợp lệ.");
        else Console.WriteLine($@"Mức thuế cần trả: {tax} đồng");
    }
}