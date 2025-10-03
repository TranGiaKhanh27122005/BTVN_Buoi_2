// Author: Trần Gia Khánh

using System;

public class Bài_6
{
    public static void Main(string[] args)
    {
        // Bài 6 (if)
        Console.WriteLine("Đây là chương trình hỗ trợ tính tiền điện hàng tháng cho các hộ gia đình.\nNhập số điện tiêu thụ tháng này (đơn vị kWh): ");
        double elec = Convert.ToDouble(Console.ReadLine());
        double price;
        if (0 <= elec < 100) price = 1500 * elec;
        else if (100 <= elec < 200) price = 2000 * (elec - 100) + 150000;
        else if (elec >= 200) price = 2500 * (elec - 200) + 350000;
        else price = -1;

        if (price >= 0) Console.WriteLine($@"Số tiền bạn phải trả tháng này là: {price} đồng");
        else Console.WriteLine("Số điện đã nhập không hợp lệ");
    }
}