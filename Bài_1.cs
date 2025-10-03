// Author: Trần Gia Khánh

using System;

public class Bài_1
{
    public static void Main(string[] args)
    {
        // Bài 1 (switch)

        Console.WriteLine("Chào mừng đến với ứng dụng cảnh báo thời tiết.\nVui lòng nhập nhiệt độ hiện tại (đơn vị °C): ");
        double temp = Convert.ToDouble(Console.ReadLine());
        string condition = temp switch
        {
            > 0 => "Trời ấm",
            < 0 => "Trời lạnh, có thể có băng giá",
            0 => "Trời rất lạnh, đúng 0°C"
        };

        Console.WriteLine(condition);
    }
}