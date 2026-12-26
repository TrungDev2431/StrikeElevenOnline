using System;
using System.IO;
using UnityEngine;

namespace StrikeEleven.Core
{
    [Serializable]
    public class LocalCareerProfileData
    {
        public int MatchesPlayed;
        public int Wins;
        public int Losses;
        public int Draws;
        public int GoalsFor;
        public int GoalsAgainst;
        public bool AudioMuted;
        public bool UseWasdControls;
    }

    public static class LocalCareerProfile
    {
        private static string FilePath => Path.Combine(Application.persistentDataPath, "strike_eleven_profile.json");

        public static void RecordMatchResult(LocalCareerProfileData data, int homeScore, int awayScore)
        {
            if (data == null) return;
            data.MatchesPlayed++;
            data.GoalsFor += Mathf.Max(0, homeScore);
            data.GoalsAgainst += Mathf.Max(0, awayScore);

            if (homeScore > awayScore) data.Wins++;
            else if (homeScore < awayScore) data.Losses++;
            else data.Draws++;
        }

        public static string Serialize(LocalCareerProfileData data)
        {
            return JsonUtility.ToJson(data ?? new LocalCareerProfileData(), prettyPrint: true);
        }

        public static LocalCareerProfileData Deserialize(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) return new LocalCareerProfileData();
            return JsonUtility.FromJson<LocalCareerProfileData>(json) ?? new LocalCareerProfileData();
        }

        public static LocalCareerProfileData Load()
        {
            try
            {
                if (!File.Exists(FilePath)) return new LocalCareerProfileData();
                return Deserialize(File.ReadAllText(FilePath));
            }
            catch
            {
                return new LocalCareerProfileData();
            }
        }

        public static void Save(LocalCareerProfileData data)
        {
            try
            {
                File.WriteAllText(FilePath, Serialize(data));
            }
            catch
            {
                // Ignored on read-only/sandboxed paths
            }
        }
    }
}
