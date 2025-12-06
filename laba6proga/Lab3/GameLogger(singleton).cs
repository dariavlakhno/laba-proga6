using System;

namespace GameLab.Lab3
{
    public sealed class GameLogger
    {
        private static GameLogger _instance;
        private static readonly object _lock = new object();

        private GameLogger() { }

        public static GameLogger Instance
        {
            get
            {
                lock (_lock)
                {
                    return _instance ?? (_instance = new GameLogger());
                }
            }
        }

        public void Log(string message)
        {
            Console.WriteLine($"[LOG] {DateTime.Now}: {message}");
        }
    }
}