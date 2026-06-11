using System;
using System.IO;

class Program
{
    // Делегат для операцій над текстом
    delegate string TextOperation(string line);

    // Операція 1: переведення рядка у UPPERCASE
    static string ToUpperCase(string line)
    {
        return line.ToUpper();
    }

    // Операція 2: підрахунок кількості символів у рядку
    static string CountCharacters(string line)
    {
        int count = line.Length;
        return $"Рядок: \"{line}\" | Кількість символів: {count}";
    }

    // Операція 3: підрахунок кількості слів у рядку
    static string CountWords(string line)
    {
        int count = line.Trim() == ""
            ? 0
            : line.Trim().Split(new char[] { ' ', '\t' },
                StringSplitOptions.RemoveEmptyEntries).Length;
        return $"Рядок: \"{line}\" | Кількість слів: {count}";
    }

    // Метод ProcessFile: читає з inputFile, застосовує операцію, дописує в outputFile
    static void ProcessFile(string inputFile, string outputFile, TextOperation operation, string operationName)
    {
        string[] lines = File.ReadAllLines(inputFile);

        using (StreamWriter writer = new StreamWriter(outputFile, append: true))
        {
            writer.WriteLine($"=== Операція: {operationName} ===");

            foreach (string line in lines)
            {
                string result = operation(line);
                writer.WriteLine(result);
            }

            writer.WriteLine();
        }

        Console.WriteLine($"Операція \"{operationName}\" виконана.");
    }

    static void Main()
    {
        string inputFile = "textPD23.txt";
        string outputFile = "resultPD23.txt";

        // Очищаємо результуючий файл перед записом
        File.WriteAllText(outputFile, "");

        // Виклик ProcessFile з трьома різними операціями
        ProcessFile(inputFile, outputFile, ToUpperCase, "Переведення у UPPERCASE");
        ProcessFile(inputFile, outputFile, CountCharacters, "Підрахунок символів");
        ProcessFile(inputFile, outputFile, CountWords, "Підрахунок слів");

        Console.WriteLine($"\nГотово! Результати збережено у файл: {outputFile}");
    }
}