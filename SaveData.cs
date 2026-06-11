using System;
using System.Collections.Generic;

namespace RtaQuest.Save
{
    [Serializable]
    public class SaveData
    {
        public int version = 1;
        public PlayerProfile profile = new PlayerProfile();
        public List<string> completedLevels = new List<string>();
        public List<string> unlockedWisdomCards = new List<string>();
    }

    [Serializable]
    public class PlayerProfile
    {
        public string playerId;
        public string displayName = "Seeker";
        public string language = "en";
        public string currentMandalaId = "mandala_01";
        public string currentLevelId = "m1_l1_first_flame";
        public bool completedOnboarding;
    }
}
