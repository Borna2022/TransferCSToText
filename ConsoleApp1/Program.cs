using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        // مسیر فولدر مورد نظر
        string folderPath = @"D:\NewPCS\LAB\PCS Lab\PCSLaboratory -7.14404.0712";

        // مسیر فایل خروجی
        string outputFile = @"D:\NewPCS\LAB\PCS Lab\PCSLaboratory -7.14404.0712\AllCodes.txt";

        // اگر فایل خروجی از قبل وجود داشت، پاکش کن
        if (File.Exists(outputFile))
        {
            File.Delete(outputFile);
        }

        // گرفتن همه فایل‌های .cs از فولدر (و زیر فولدرها)
        string[] csFiles = Directory.GetFiles(folderPath, "*.cs", SearchOption.AllDirectories);

        using (StreamWriter writer = new StreamWriter(outputFile, true))
        {
            foreach (string file in csFiles)
            {
                string fileName = Path.GetFileName(file);

                writer.WriteLine("=======================================");
                writer.WriteLine($"{fileName} --> codes");
                writer.WriteLine("=======================================");
                writer.WriteLine();

                // خواندن محتوای فایل و نوشتن در فایل خروجی
                string content = File.ReadAllText(file);
                writer.WriteLine(content);
                writer.WriteLine();
            }
        }

        Console.WriteLine("تمام فایل‌های .cs درون فایل متنی ذخیره شدند!");
    }
}
