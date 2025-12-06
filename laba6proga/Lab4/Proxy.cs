using System;
using System.Collections.Generic;

namespace GameLab.Lab4
{
    public class PlayerProfile
    {
        public string Name { get; }
        public int Score { get; set; }

        public PlayerProfile(string name, int score)
        {
            Name = name;
            Score = score;
        }
    }

    public interface IPlayerProfileRepository
    {
        PlayerProfile GetProfile(string playerName);
        void UpdateHighScore(string playerName, int newScore);
    }
    public class PlayerProfileDBRepository : IPlayerProfileRepository
    {
        public PlayerProfile GetProfile(string playerName)
        {
            Console.WriteLine($"[DB] Reading profile for {playerName}");
            // Имитация обращения к базе данных
            return new PlayerProfile(playerName, 0);
        }

        public void UpdateHighScore(string playerName, int newScore)
        {
            Console.WriteLine($"[DB] Updating {playerName} score to {newScore}");
            // Имитация обновления в базе данных
        }
    }
    public class PlayerProfileCacheRepository : IPlayerProfileRepository
    {
        private readonly IPlayerProfileRepository _database;
        private readonly Dictionary<string, PlayerProfile> _cache;

        public PlayerProfileCacheRepository()
        {
            _database = new PlayerProfileDBRepository();
            _cache = new Dictionary<string, PlayerProfile>();
        }

        public PlayerProfile GetProfile(string playerName)
        {
            if (_cache.ContainsKey(playerName))
            {
                Console.WriteLine($"[Cache] Reading from cache: {playerName}");
                return _cache[playerName];
            }

            var profile = _database.GetProfile(playerName);
            _cache[playerName] = profile;
            Console.WriteLine($"[Cache] Added to cache: {playerName}");

            return profile;
        }

        public void UpdateHighScore(string playerName, int newScore)
        {
            // Write-through политика
            _database.UpdateHighScore(playerName, newScore);

            if (_cache.ContainsKey(playerName))
            {
                _cache[playerName].Score = newScore;
                Console.WriteLine($"[Cache] Updated in cache: {playerName} -> {newScore}");
            }
        }
    }
}