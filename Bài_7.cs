// Author: Trần Gia Khánh

using System;

public class Bài_7
{
    public static void Main(string[] args)
    {
        // Bài 7 (if)
        Console.WriteLine("Chào mừng đến với hệ thống đặt vé rạp chiếu phim\nHãy chọn loại vé bạn mong muốn:\n1. Standard\n2.Premium\n3. VIP\n");
        int choice = Convert.ToInt32(Console.ReadLine());
        string msg;
        if (choice == 1) msg = "Ghế ngồi thường, không có đồ uống";
        else if (choice == 2) msg = "Ghế ngồi thoải mái, có đồ uống miễn phí";
        else if (choice == 3) msg = "Ghế ngồi hạng sang, có đồ uống và bỏng ngô miễn phí";
        else msg = "Lựa chọn không tồn tại";
        Console.WriteLine($@"Thông tin vé: {msg}");
    }
}