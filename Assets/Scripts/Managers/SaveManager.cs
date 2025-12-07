using CardMatch.Core;
using CardMatch.Models;
using Interfaces;
using Newtonsoft.Json;
using UnityEngine;

namespace CardMatch.Managers
{
    public class SaveManager: ISaveManager
    {
        public void SaveProgress(PlayerProgress progress)
        {
            string json = JsonConvert.SerializeObject(progress, Formatting.Indented);
            PlayerPrefs.SetString(Constants.SAVE_KEY_PROGRESS, json);
            PlayerPrefs.Save();
        }

        public PlayerProgress LoadProgress()
        {
            if (!PlayerPrefs.HasKey(Constants.SAVE_KEY_PROGRESS))
            {
                return null;
            }

            string json = PlayerPrefs.GetString(Constants.SAVE_KEY_PROGRESS);
            return JsonConvert.DeserializeObject<PlayerProgress>(json);
        }

        public void DeleteProgress()
        {
            PlayerPrefs.DeleteKey(Constants.SAVE_KEY_PROGRESS);
            PlayerPrefs.Save();
        }
    }
}