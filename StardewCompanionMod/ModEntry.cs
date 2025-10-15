using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using System.IO;
using Newtonsoft.Json;

namespace StardewCompanionMod
{
    public class ModEntry : Mod
    {
        private int tickCounter = 0;

        public override void Entry(IModHelper helper)
        {
            helper.Events.GameLoop.UpdateTicked += OnUpdateTicked;
        }

        private void OnUpdateTicked(object sender, UpdateTickedEventArgs e)
        {
            tickCounter++;
            if (tickCounter >= 300) // 60 ticks per second × 5 seconds
            {
                tickCounter = 0;
                WritePlayerData();
            }
        }

        private void WritePlayerData()
        {
            if (!Context.IsWorldReady)
                return;

            var player = Game1.player;

            var data = new
            {
                name = player.Name,
                farmName = player.farmName.Value,
                health = player.health,
                stamina = player.stamina,
                location = player.currentLocation?.Name ?? "Unknown",
                money = player.Money,
                time = Game1.timeOfDay,
                skills = new
                {
                    farming = player.farmingLevel.Value,
                    mining = player.miningLevel.Value,
                    fishing = player.fishingLevel.Value,
                    foraging = player.foragingLevel.Value,
                    combat = player.combatLevel.Value
                }
            };

            string json = JsonConvert.SerializeObject(data, Formatting.Indented);
            string path = Path.Combine(Helper.DirectoryPath, "player.json");
            File.WriteAllText(path, json);
        }
    }
}