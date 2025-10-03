// Author: Trần Gia Khánh

using System;

public class Bài_9
{
    public static void Main(string[] args)
    {
        // Bài 9 (if)
        Console.WriteLine("Chào mừng đến với trò chơi học chữ cái.\nHãy nhập vào đây một con chữ: ");
        char letter = Console.ReadLine();
        string result;
        letter.ToLower();
        if (letter == 'a' || letter == 'e' || letter == 'i' || letter == 'o' || letter == 'u') result = "là một nguyên âm";
        else result = "là một phụ âm";
        Console.WriteLine($@"Chữ {letter} {result}");
    }
}