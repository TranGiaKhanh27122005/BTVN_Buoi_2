// Author: Trần Gia Khánh

using System;

public class Bài_8
{
    public static void Main(string[] args)
    {
        // Bài 8 (if)
        Console.WriteLine("Chào mừng tới ứng dụng tính tiền taxi cho khách hàng.\nVui lòng nhập quãng đường đã đi (đơn vị km):  ");
        double distance = Convert.ToDouble(Console.ReadLine());
        double price;
        if (distance <= 1) price = 10000 * distance;
        else if (1 < distance <= 5) price = 8000 * (distance - 1) + 10000;
        else if (distance > 5) price = 6000 * (distance - 5) + 42000;
        Console.WriteLine($@"Số tiền khách trả: {price} đồng");
    }
}