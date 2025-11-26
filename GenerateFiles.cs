using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

public class TestFileGenerator
{
    private static readonly Random rnd = new();

    private static string RandomWord(int minLen = 5, int maxLen = 15)
    {
        int length = rnd.Next(minLen, maxLen + 1);
        const string letters = "abcdefghijklmnopqrstuvwxyz";
        StringBuilder sb = new(length);
        for (int i = 0; i < length; i++)
            sb.Append(letters[rnd.Next(letters.Length)]);
        return sb.ToString();
    }

    public static void GenerateTestFile(string filename, int totalElements)
    {
        string projectRoot = Directory.GetParent(Directory.GetCurrentDirectory())!.Parent!.Parent!.FullName;
        string inputFile = Path.Combine(projectRoot, filename);

        int numAdd = totalElements;
        int numCheckExisting = Math.Max(1, totalElements / 10);
        int numCheckNonExisting = Math.Max(1, totalElements / 2);
        int numRemove = Math.Max(1, totalElements / 20);

        List<string> addedElements = new();

        Console.WriteLine($"Генерація тестового файлу: {filename}");
        Console.WriteLine($"Елементів для додавання: {numAdd}");
        Console.WriteLine($"Перевірок існуючих: {numCheckExisting}");
        Console.WriteLine($"Перевірок неіснуючих: {numCheckNonExisting}");
        Console.WriteLine($"Вилучень: {numRemove}");

        using StreamWriter f = new StreamWriter(inputFile);

        // Додавання елементів
        for (int i = 0; i < numAdd; i++)
        {
            string word = RandomWord();
            f.WriteLine($"+ {word}");
            addedElements.Add(word);

            if ((i + 1) % 10000 == 0)
                Console.WriteLine($"  Додано: {i + 1}/{numAdd}");
        }

        // Перевірка існуючих
        int existingCount = Math.Min(numCheckExisting, addedElements.Count);
        HashSet<int> usedIndices = new();
        while (usedIndices.Count < existingCount)
        {
            usedIndices.Add(rnd.Next(addedElements.Count));
        }

        foreach (int idx in usedIndices)
        {
            f.WriteLine($"? {addedElements[idx]}");
        }

        // Перевірка неіснуючих
        for (int i = 0; i < numCheckNonExisting; i++)
        {
            string word = $"test{i:0000000000}xxx";
            f.WriteLine($"? {word}");

            if ((i + 1) % 10000 == 0)
                Console.WriteLine($"  Перевірок неіснуючих: {i + 1}/{numCheckNonExisting}");
        }

        // Видалення елементів
        int removeCount = Math.Min(numRemove, addedElements.Count);
        HashSet<int> removeIndices = new();
        while (removeIndices.Count < removeCount)
        {
            removeIndices.Add(rnd.Next(addedElements.Count));
        }

        List<string> removedElements = new();

        foreach (int idx in removeIndices)
        {
            string word = addedElements[idx];
            f.WriteLine($"- {word}");
            removedElements.Add(word);
        }

        // Перевірка видалених
        foreach (string word in removedElements)
        {
            f.WriteLine($"? {word}");
        }
        f.WriteLine("#");

        int totalOps =
            numAdd +
            numCheckExisting +
            numCheckNonExisting +
            numRemove +
            removedElements.Count;

        Console.WriteLine($"Всього операцій: {totalOps}");
    }

    //public static void Main(string[] args)
    //{
    //    Console.Write("Введіть кількість елементів для додавання: ");
    //    if (int.TryParse(Console.ReadLine(), out int n) && n > 0)
    //    {
    //        GenerateTestFile("input.txt", n);
    //    }
    //    else
    //    {
    //        Console.WriteLine("Кількість має бути більше 0");
    //    }
    //}
}
