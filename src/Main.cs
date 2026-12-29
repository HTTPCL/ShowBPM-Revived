using UnityModManagerNet;
using UnityEngine;

namespace ShowBPMRevived
{
    public static class Main
    {
        public static UnityModManager.ModEntry ModEntry { get; private set; }
        public static Settings Settings { get; private set; }
        public static BpmHud Hud { get; private set; }

        public static bool Load(UnityModManager.ModEntry modEntry)
        {
            ModEntry = modEntry;
            Settings = UnityModManager.ModSettings.Load<Settings>(modEntry);

            modEntry.OnToggle = OnToggle;
            modEntry.OnGUI = OnGUI;
            modEntry.OnSaveGUI = OnSaveGUI;

            return true;
        }

        private static bool OnToggle(UnityModManager.ModEntry modEntry, bool value)
        {
            if (value)
            {
                if (Hud == null)
                {
                    var go = new GameObject("ShowBPMRevivedHud");
                    Object.DontDestroyOnLoad(go);
                    Hud = go.AddComponent<BpmHud>();
                }
            }
            else if (Hud != null)
            {
                Object.Destroy(Hud.gameObject);
                Hud = null;
            }

            return true;
        }

        private static void OnGUI(UnityModManager.ModEntry modEntry)
        {
            Settings.Draw(modEntry);
        }

        private static void OnSaveGUI(UnityModManager.ModEntry modEntry)
        {
            Settings.Save(modEntry);
        }
    }
}
