using System;
using System.IO;

// Клас-видавець повідомлень
class MessagePublisher
{
    // Event для повідомлення про відправку меседжа
    public event EventHandler<string> MessageSent;

    // Метод Send викликає event
    public void Send(string message)
    {
        MessageSent?.Invoke(this, message);
    }
}

// Клас-підписник, який логує повідомлення у файл
class FileLogger
{
    private readonly string _logFile;

    public FileLogger(string logFile)
    {
        _logFile = logFile;
    }

    // Підписка на event
    public void Subscribe(MessagePublisher publisher)
    {
        publisher.MessageSent += OnMessageSent;
    }

    // Обробник події: записує повідомлення у файл
    private void OnMessageSent(object sender, string message)
    {
        string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        string entry = $"[{timestamp}] {message}";

        File.AppendAllText(_logFile, entry + Environment.NewLine);

        Console.WriteLine($"Залоговано: {entry}");
    }
}

class Program
{
    static void Main()
    {
        string logFile = "logPD23.txt";

        MessagePublisher publisher = new MessagePublisher();
        FileLogger logger = new FileLogger(logFile);

        // Підписуємо FileLogger на event видавця
        logger.Subscribe(publisher);

        Console.WriteLine("Введіть 4 повідомлення (по одному після Enter):\n");

        for (int i = 1; i <= 4; i++)
        {
            Console.Write($"Повідомлення {i}: ");
            string input = Console.ReadLine();

            // Викликаємо Send — event спрацьовує → FileLogger логує
            publisher.Send(input);
            Console.WriteLine();
        }

        Console.WriteLine($"\nГотово! Лог збережено у файл: {logFile}");
    }
}