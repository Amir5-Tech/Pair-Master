#nullable enable
using CardMatch.Core.Enums;
using UnityEngine;

namespace CardMatch.Core.SO
{
    [CreateAssetMenu(fileName = "GameConfig", menuName = "CardMatch/Game Config", order = 0)]
    public class GameConfig : ScriptableObject
    {
        [Header("Difficulty Settings")]
        [SerializeField] private DifficultySettings easySettings = new();
        [SerializeField] private DifficultySettings mediumSettings = new();
        [SerializeField] private DifficultySettings hardSettings = new();

        [Header("Animation")]
        [SerializeField] private float flipDuration = 0.3f;
        [SerializeField] private float matchDelay = 0.5f;

        [Header("Scoring")]
        [SerializeField] private int baseMatchScore = 100;
        [SerializeField] private int comboMultiplier = 50;

        public float FlipDuration => flipDuration;
        public float MatchDelay => matchDelay;
        public int BaseMatchScore => baseMatchScore;
        public int ComboMultiplier => comboMultiplier; 

        public DifficultySettings GetSettings(Difficulty difficulty)
        {
            return difficulty switch
            {
                Difficulty.Easy => easySettings,
                Difficulty.Medium => mediumSettings,
                Difficulty.Hard => hardSettings,
                _ => easySettings
            };
        }
    }
}