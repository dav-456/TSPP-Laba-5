
using System;
using System.Collections.Generic;

namespace DesignPatterns
{
    // Зміни до лаби 5 
    // Тест Пул Ріквесту
    // 1. SINGLETON (Менеджер логування)
    public sealed class Logger
    {
        private static Logger _inst;
        private static readonly object _lock = new();
        private Logger() { }
        public static Logger Instance { get { lock (_lock) return _inst ??= new Logger(); } }
        public void Log(string msg) => Console.WriteLine($"[LOG] [{DateTime.Now:HH:mm:ss}]: {msg}");
    }

    // 2. ADAPTER (Конвертер текстових форматів)
    public interface ITextProcessor { void ReadData(string file); }

    public class TxtReader { public void OpenTxt(string f) => Console.WriteLine($"TXT: {f}"); }
    public class JsonReader { public void ParseJson(string f) => Console.WriteLine($"JSON: {f}"); }
    public class XmlReader { public void LoadXml(string f) => Console.WriteLine($"XML: {f}"); }

    public class TextFormatAdapter(string ext) : ITextProcessor
    {
        private readonly string _ext = ext.ToLower();
        public void ReadData(string file)
        {
            if (_ext == "txt") new TxtReader().OpenTxt(file);
            else if (_ext == "json") new JsonReader().ParseJson(file);
            else if (_ext == "xml") new XmlReader().LoadXml(file);
            else Console.WriteLine("Формат не підтримується.");
        }
    }

    // 3. OBSERVER (Сповіщення в чаті)
    public interface IChatUser { string Name { get; } void Update(string chat, string msg); }
    public class ChatUser(string name) : IChatUser
    {
        public string Name { get; } = name;
        public void Update(string chat, string msg) => Console.WriteLine($"  -> [{Name}] у '{chat}': {msg}");
    }

    public class ChatRoom(string name)
    {
        private readonly List<IChatUser> _users = [];
        public void Subscribe(IChatUser u) { _users.Add(u); Logger.Instance.Log($"{u.Name} підписався"); }
        public void PostMessage(string msg)
        {
            Logger.Instance.Log($"Чат {name}: \"{msg}\"");
            _users.ForEach(u => u.Update(name, msg));
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("=== SINGLETON ===");
            Logger.Instance.Log("Запуск системи.\n");

            Console.WriteLine("=== ADAPTER ===");
            new TextFormatAdapter("json").ReadData("config.json");
            new TextFormatAdapter("xml").ReadData("data.xml");

            Console.WriteLine("\n=== OBSERVER ===");
            var chat = new ChatRoom("Dev-Чат");
            chat.Subscribe(new ChatUser("Дмитро"));
            chat.Subscribe(new ChatUser("Олександер"));

            Console.WriteLine("\n--- Нове повідомлення ---");
            chat.PostMessage("Доброго дня дякую за виявлення цікавості");
        }
    }
}
