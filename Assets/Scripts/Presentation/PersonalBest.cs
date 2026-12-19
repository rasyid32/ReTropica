using System;
using UnityEngine;

namespace ReTropica.Presentation
{
    internal readonly struct BestResults
    {
        public readonly float Time;
        public readonly int Restorations, Difficulty, Sessions;

        public BestResults(float time, int restorations, int difficulty, int sessions)
        {
            Time = time;
            Restorations = restorations;
            Difficulty = difficulty;
            Sessions = sessions;
        }
    }

    [Flags]
    internal enum NewRecord { None = 0, Time = 1, Restorations = 2, Difficulty = 4 }

    internal static class PersonalBest
    {
        private const string Key = "ReTropica.Best.";

        public static BestResults Read(string prefix = Key) => new(
            PlayerPrefs.GetFloat(prefix + "ActiveSeconds"), PlayerPrefs.GetInt(prefix + "Restorations"),
            PlayerPrefs.GetInt(prefix + "Difficulty"), PlayerPrefs.GetInt(prefix + "Sessions"));

        public static NewRecord Record(float activeSeconds, int restorations, int difficulty, string prefix = Key)
        {
            var old = Read(prefix);
            var achieved = NewRecord.None;
            if (activeSeconds > old.Time)
            {
                PlayerPrefs.SetFloat(prefix + "ActiveSeconds", activeSeconds);
                achieved |= NewRecord.Time;
            }
            if (old.Sessions == 0 || restorations > old.Restorations)
            {
                PlayerPrefs.SetInt(prefix + "Restorations", restorations);
                achieved |= NewRecord.Restorations;
            }
            if (difficulty > old.Difficulty)
            {
                PlayerPrefs.SetInt(prefix + "Difficulty", difficulty);
                achieved |= NewRecord.Difficulty;
            }
            PlayerPrefs.SetInt(prefix + "Sessions", old.Sessions + 1);
            PlayerPrefs.Save();
            return achieved;
        }

        public static string Clock(double seconds)
        {
            var time = TimeSpan.FromSeconds(seconds);
            return $"{(int)time.TotalMinutes:00}:{time.Seconds:00}";
        }
    }
}
