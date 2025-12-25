using System;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

class Program
{
    enum ReportItem
    {
        Characters = 1,
        Words,
        Sentences,
        QuestionSentences,
        ExclamationSentences
    }

    static async Task Main()
    {
        Console.WriteLine("Введіть текст для аналізу:");
        string inputText = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(inputText))
        {
            Console.WriteLine("Текст не може бути порожнім.");
            return;
        }

        Console.WriteLine("Оберіть, яку інформацію включити до звіту (введіть номери через кому):");
        Console.WriteLine("1 - Кількість символів");
        Console.WriteLine("2 - Кількість слів");
        Console.WriteLine("3 - Кількість речень");
        Console.WriteLine("4 - Кількість питальних речень");
        Console.WriteLine("5 - Кількість окличних речень");
        Console.Write("Ваш вибір: ");
        string? selectionInput = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(selectionInput))
        {
            Console.WriteLine("Нічого не вибрано. Завершення.");
            return;
        }

        var selections = selectionInput.Split(',', StringSplitOptions.RemoveEmptyEntries);

        var selectedItems = new System.Collections.Generic.HashSet<ReportItem>();
        foreach (var sel in selections)
        {
            if (int.TryParse(sel.Trim(), out int val) && Enum.IsDefined(typeof(ReportItem), val))
            {
                selectedItems.Add((ReportItem)val);
            }
            else
            {
                Console.WriteLine($"Ігноруємо невірне значення: '{sel}'");
            }
        }

        if (selectedItems.Count == 0)
        {
            Console.WriteLine("Не вибрано жодної валідної опції. Завершення.");
            return;
        }

        Console.WriteLine("Аналіз тексту...");

        var report = await Task.Run(() => AnalyzeText(inputText, selectedItems));

        Console.WriteLine("\nЗвіт:\n" + report);
    }

    static string AnalyzeText(string text, System.Collections.Generic.HashSet<ReportItem> selectedItems)
    {
        int charCount = text.Length;
        int wordCount = Regex.Matches(text, @"\b\w+\b").Count;
        string[] sentences = Regex.Split(text, @"(?<=[\.!\?])\s+");
        int sentenceCount = sentences.Length;
        int questionCount = 0;
        int exclamationCount = 0;

        foreach (var s in sentences)
        {
            string trimmed = s.Trim();
            if (trimmed.EndsWith("?")) questionCount++;
            else if (trimmed.EndsWith("!")) exclamationCount++;
        }

        System.Text.StringBuilder sb = new System.Text.StringBuilder();

        if (selectedItems.Contains(ReportItem.Characters))
            sb.AppendLine($"Кількість символів: {charCount}");

        if (selectedItems.Contains(ReportItem.Words))
            sb.AppendLine($"Кількість слів: {wordCount}");

        if (selectedItems.Contains(ReportItem.Sentences))
            sb.AppendLine($"Кількість речень: {sentenceCount}");

        if (selectedItems.Contains(ReportItem.QuestionSentences))
            sb.AppendLine($"Кількість питальних речень: {questionCount}");

        if (selectedItems.Contains(ReportItem.ExclamationSentences))
            sb.AppendLine($"Кількість окличних речень: {exclamationCount}");

        return sb.ToString();
    }
}
