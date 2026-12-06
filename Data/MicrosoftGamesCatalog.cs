using System;
using System.Collections.Generic;

namespace ThuumLauncher.Data
{
    public class MicrosoftGamesCatalog
    {
        private static List<Models.Game>? cachedGames = null;

        public static List<Models.Game> GetMicrosoftGames()
        {
            if (cachedGames != null)
                return cachedGames;

            cachedGames = new List<Models.Game>();
            AddRealGames(cachedGames);
            GenerateRemainingGames(cachedGames);
            return cachedGames;
        }

        private static void AddRealGames(List<Models.Game> games)
        {
            // Elder Scrolls Series (1-6)
            games.Add(new Models.Game
            {
                Id = 1,
                Title = "The Elder Scrolls: Arena",
                Developer = "Bethesda Softworks",
                Description = "Experience the original Elder Scrolls game that started the legendary franchise. Explore a vast fantasy world and uncover ancient secrets.",
                Genre = "RPG",
                ReleaseDate = "1994",
                CoverImagePath = "StoreImages/Arena.jpg",
                IsInstalled = false,
                InstallPath = "C:\\Program Files\\Microsoft Store\\Elder Scrolls Arena\\Arena.exe",
                IsFree = false,
                Price = 9.99m,
                Currency = "USD",
                MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/ElderScrollsArena",
                GamePassUrl = "https://www.xbox.com/en-US/game-pass",
                AvailableOnGamePass = false
            });

            games.Add(new Models.Game
            {
                Id = 2,
                Title = "The Elder Scrolls II: Daggerfall",
                Developer = "Bethesda Softworks",
                Description = "Journey through the province of Daggerfall in this epic sequel. Experience one of the most expansive fantasy worlds ever created with hundreds of dungeons to explore.",
                Genre = "RPG",
                ReleaseDate = "1996",
                CoverImagePath = "StoreImages/Daggerfall.jpg",
                IsInstalled = false,
                InstallPath = "C:\\Program Files\\Microsoft Store\\Elder Scrolls Daggerfall\\Daggerfall.exe",
                IsFree = false,
                Price = 9.99m,
                Currency = "USD",
                MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/ElderScrollsDaggerfall",
                GamePassUrl = "https://www.xbox.com/en-US/game-pass",
                AvailableOnGamePass = false
            });

            games.Add(new Models.Game
            {
                Id = 3,
                Title = "The Elder Scrolls III: Morrowind",
                Developer = "Bethesda Softworks",
                Description = "Experience the legendary RPG that defined a generation. Explore the exotic island of Morrowind with unprecedented freedom and endless possibilities.",
                Genre = "RPG",
                ReleaseDate = "2002",
                CoverImagePath = "StoreImages/Morrowind.jpg",
                IsInstalled = false,
                InstallPath = "C:\\Program Files\\Microsoft Store\\Elder Scrolls Morrowind\\Morrowind.exe",
                IsFree = false,
                Price = 9.99m,
                Currency = "USD",
                MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/ElderScrollsMorrowind",
                GamePassUrl = "https://www.xbox.com/en-US/game-pass",
                AvailableOnGamePass = false
            });

            games.Add(new Models.Game
            {
                Id = 4,
                Title = "The Elder Scrolls IV: Oblivion",
                Developer = "Bethesda Game Studios",
                Description = "Experience the world of Oblivion with stunning visuals and immersive gameplay in a beautiful fantasy realm. Save the world from destruction.",
                Genre = "RPG",
                ReleaseDate = "2006",
                CoverImagePath = "StoreImages/Oblivion.png",
                IsInstalled = false,
                InstallPath = "C:\\Program Files\\Microsoft Store\\Elder Scrolls Oblivion\\Oblivion.exe",
                IsFree = false,
                Price = 19.99m,
                Currency = "USD",
                MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/ElderScrollsOblivion",
                GamePassUrl = "https://www.xbox.com/en-US/game-pass",
                AvailableOnGamePass = true
            });

            games.Add(new Models.Game
            {
                Id = 5,
                Title = "The Elder Scrolls V: Skyrim",
                Developer = "Bethesda Game Studios",
                Description = "Experience an epic fantasy world in Skyrim. Become the Dragonborn and save the world from destruction. Explore vast wilderness, fight dragons, and uncover ancient mysteries.",
                Genre = "RPG",
                ReleaseDate = "2011",
                CoverImagePath = "StoreImages/Skyrim.jpg",
                IsInstalled = false,
                InstallPath = "C:\\Program Files\\Microsoft Store\\Elder Scrolls Skyrim\\Skyrim.exe",
                IsFree = false,
                Price = 59.99m,
                Currency = "USD",
                MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/ElderScrollsSkyrim",
                GamePassUrl = "https://www.xbox.com/en-US/game-pass",
                AvailableOnGamePass = true
            });

            games.Add(new Models.Game
            {
                Id = 6,
                Title = "The Elder Scrolls VI: Sentinel",
                Developer = "Bethesda Game Studios",
                Description = "Journey to the exotic deserts of Sentinel in this next chapter of the Elder Scrolls saga. Uncover ancient mysteries and face new threats in this expansive open-world adventure.",
                Genre = "RPG",
                ReleaseDate = "TBD",
                CoverImagePath = "", // Blank - ready for image
                IsInstalled = false,
                InstallPath = "C:\\Program Files\\Microsoft Store\\Elder Scrolls Sentinel\\Sentinel.exe",
                IsFree = false,
                Price = 69.99m,
                Currency = "USD",
                MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/ElderScrollsSentinel",
                GamePassUrl = "https://www.xbox.com/en-US/game-pass",
                AvailableOnGamePass = true
            });

            games.Add(new Models.Game
            {
                Id = 8,
                Title = "The Elder Scrolls Online",
                Developer = "ZeniMax Online Studios",
                Description = "An MMORPG set in the Elder Scrolls universe. Explore, fight, and adventure with friends worldwide.",
                Genre = "MMORPG",
                ReleaseDate = "2014",
                CoverImagePath = "StoreImages/ESO.jpg",
                IsInstalled = false,
                InstallPath = "C:\\Program Files\\Microsoft Store\\Elder Scrolls Online\\ESO.exe",
                IsFree = false,
                Price = 19.99m,
                Currency = "USD",
                MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/ElderScrollsOnline",
                GamePassUrl = "https://www.xbox.com/en-US/game-pass",
                AvailableOnGamePass = true
            });

            // Fallout Series (9-14)
            games.Add(new Models.Game { Id = 9, Title = "Fallout", Developer = "Interplay Productions", Description = "Post-apocalyptic RPG.", Genre = "RPG", ReleaseDate = "1997", CoverImagePath = "StoreImages/Fallout_1.jpg", Price = 9.99m, AvailableOnGamePass = false, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/Fallout", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = false, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\Fallout\\Fallout.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 10, Title = "Fallout 2", Developer = "Interplay Productions", Description = "Post-apocalyptic sequel.", Genre = "RPG", ReleaseDate = "1998", CoverImagePath = "StoreImages/Fallout_2.jpg", Price = 9.99m, AvailableOnGamePass = false, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/Fallout2", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = false, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\Fallout2\\Fallout2.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 11, Title = "Fallout 3", Developer = "Bethesda Game Studios", Description = "Post-nuclear Washington D.C.", Genre = "RPG", ReleaseDate = "2008", CoverImagePath = "StoreImages/Fallout_3.jpg", Price = 19.99m, AvailableOnGamePass = true, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/Fallout3", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = false, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\Fallout3\\Fallout3.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 12, Title = "Fallout: New Vegas", Developer = "Obsidian Entertainment", Description = "Post-apocalyptic Mojave.", Genre = "RPG", ReleaseDate = "2010", CoverImagePath = "StoreImages/Fallout_New_Vegas.jpg", Price = 19.99m, AvailableOnGamePass = true, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/FalloutNV", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = false, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\FalloutNV\\FalloutNV.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 13, Title = "Fallout 4", Developer = "Bethesda Game Studios", Description = "Survive post-apocalyptic Boston.", Genre = "RPG", ReleaseDate = "2015", CoverImagePath = "StoreImages/Fallout_4.jpg", Price = 59.99m, AvailableOnGamePass = true, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/Fallout4", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = false, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\Fallout4\\Fallout4.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 14, Title = "Fallout 76", Developer = "Bethesda Game Studios", Description = "Multiplayer post-apocalyptic.", Genre = "RPG", ReleaseDate = "2018", CoverImagePath = "StoreImages/Fallout_76.jpg", Price = 29.99m, AvailableOnGamePass = true, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/Fallout76", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = false, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\Fallout76\\Fallout76.exe", IsInstalled = false });

            // Halo Series (15-23)
            games.Add(new Models.Game { Id = 15, Title = "Halo: Combat Evolved", Developer = "Bungie", Description = "Epic sci-fi FPS.", Genre = "FPS", ReleaseDate = "2001", CoverImagePath = "", Price = 49.99m, AvailableOnGamePass = true, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/HaloCE", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = false, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\HaloCE\\Halo.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 16, Title = "Halo 2", Developer = "Bungie", Description = "Iconic FPS multiplayer.", Genre = "FPS", ReleaseDate = "2004", CoverImagePath = "", Price = 49.99m, AvailableOnGamePass = true, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/Halo2", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = false, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\Halo2\\Halo2.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 17, Title = "Halo 3", Developer = "Bungie", Description = "Epic FPS conclusion.", Genre = "FPS", ReleaseDate = "2007", CoverImagePath = "", Price = 59.99m, AvailableOnGamePass = true, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/Halo3", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = false, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\Halo3\\Halo3.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 18, Title = "Halo: Reach", Developer = "Bungie", Description = "Prequel FPS adventure.", Genre = "FPS", ReleaseDate = "2010", CoverImagePath = "", Price = 59.99m, AvailableOnGamePass = true, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/HaloReach", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = false, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\HaloReach\\HaloReach.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 19, Title = "Halo 4", Developer = "343 Industries", Description = "FPS continuation.", Genre = "FPS", ReleaseDate = "2012", CoverImagePath = "", Price = 59.99m, AvailableOnGamePass = true, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/Halo4", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = false, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\Halo4\\Halo4.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 20, Title = "Halo 5: Guardians", Developer = "343 Industries", Description = "Modern FPS action.", Genre = "FPS", ReleaseDate = "2015", CoverImagePath = "", Price = 59.99m, AvailableOnGamePass = true, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/Halo5", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = false, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\Halo5\\Halo5.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 21, Title = "Halo Infinite", Developer = "343 Industries", Description = "Latest Halo adventure.", Genre = "FPS", ReleaseDate = "2021", CoverImagePath = "StoreImages/Halo_Infinite.jpg", Price = 0m, AvailableOnGamePass = true, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/HaloInfinite", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = true, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\HaloInfinite\\HaloInfinite.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 22, Title = "Halo: The Master Chief Collection", Developer = "343 Industries", Description = "All classic Halo games.", Genre = "FPS", ReleaseDate = "2014", CoverImagePath = "StoreImages/Halo_MasterChief_Collection.jpg", Price = 59.99m, AvailableOnGamePass = true, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/HaloMCC", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = false, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\HaloMCC\\HaloMCC.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 23, Title = "Doom Eternal", Developer = "id Software", Description = "Intense demon-slaying FPS action.", Genre = "FPS", ReleaseDate = "2020", CoverImagePath = "StoreImages/Doom_Eternal.jpg", Price = 59.99m, AvailableOnGamePass = true, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/DoomEternal", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = false, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\DoomEternal\\DoomEternal.exe", IsInstalled = false });

            // Forza Series (24-33)
            games.Add(new Models.Game { Id = 24, Title = "Forza Motorsport", Developer = "Turn 10 Studios", Description = "Realistic racing simulation.", Genre = "Racing", ReleaseDate = "2005", CoverImagePath = "", Price = 49.99m, AvailableOnGamePass = true, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/ForzaMotorsport", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = false, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\ForzaMotorsport\\Forza.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 25, Title = "Forza Motorsport 7", Developer = "Turn 10 Studios", Description = "Ultimate racing collection.", Genre = "Racing", ReleaseDate = "2017", CoverImagePath = "", Price = 59.99m, AvailableOnGamePass = true, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/Forza7", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = false, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\Forza7\\Forza7.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 26, Title = "Forza Horizon", Developer = "Playground Games", Description = "Open-world racing.", Genre = "Racing", ReleaseDate = "2012", CoverImagePath = "", Price = 59.99m, AvailableOnGamePass = true, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/ForzaHorizon", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = false, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\ForzaHorizon\\ForzaHorizon.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 27, Title = "Forza Horizon 2", Developer = "Playground Games", Description = "European racing adventure.", Genre = "Racing", ReleaseDate = "2014", CoverImagePath = "", Price = 59.99m, AvailableOnGamePass = true, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/ForzaHorizon2", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = false, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\ForzaHorizon2\\ForzaHorizon2.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 28, Title = "Forza Horizon 3", Developer = "Playground Games", Description = "Australian racing exploration.", Genre = "Racing", ReleaseDate = "2016", CoverImagePath = "", Price = 69.99m, AvailableOnGamePass = true, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/ForzaHorizon3", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = false, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\ForzaHorizon3\\ForzaHorizon3.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 29, Title = "Forza Horizon 4", Developer = "Playground Games", Description = "British racing adventure.", Genre = "Racing", ReleaseDate = "2018", CoverImagePath = "", Price = 69.99m, AvailableOnGamePass = true, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/ForzaHorizon4", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = false, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\ForzaHorizon4\\ForzaHorizon4.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 30, Title = "Forza Horizon 5", Developer = "Playground Games", Description = "Mexican racing exploration.", Genre = "Racing", ReleaseDate = "2021", CoverImagePath = "StoreImages/Forza_Horizon_5.jpg", Price = 69.99m, AvailableOnGamePass = true, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/ForzaHorizon5", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = false, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\ForzaHorizon5\\ForzaHorizon5.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 31, Title = "Gears of War", Developer = "Epic Games", Description = "Cover-based action shooter.", Genre = "Action", ReleaseDate = "2006", CoverImagePath = "", Price = 59.99m, AvailableOnGamePass = true, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/GearsOfWar", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = false, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\GearsOfWar\\Gears.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 32, Title = "Gears 5", Developer = "The Coalition", Description = "Modern action gameplay.", Genre = "Action", ReleaseDate = "2019", CoverImagePath = "StoreImages/Gears_5.jpg", Price = 59.99m, AvailableOnGamePass = true, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/Gears5", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = false, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\Gears5\\Gears5.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 33, Title = "Minecraft", Developer = "Mojang Studios", Description = "Creative sandbox game.", Genre = "Sandbox", ReleaseDate = "2011", CoverImagePath = "StoreImages/Minecraft.jpg", Price = 29.99m, AvailableOnGamePass = true, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/Minecraft", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = false, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\Minecraft\\Launcher.exe", IsInstalled = false });

            // Other Microsoft/Xbox Studios (33+)
            games.Add(new Models.Game { Id = 34, Title = "Sea of Thieves", Developer = "Rare", Description = "Pirate adventure game.", Genre = "Adventure", ReleaseDate = "2018", CoverImagePath = "StoreImages/Sea_of_Thieves.jpg", Price = 29.99m, AvailableOnGamePass = true, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/SeaOfThieves", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = false, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\SeaOfThieves\\SeaOfThieves.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 35, Title = "Psychonauts 2", Developer = "Double Fine Productions", Description = "Quirky adventure game.", Genre = "Adventure", ReleaseDate = "2021", CoverImagePath = "StoreImages/Psychonauts_2.jpg", Price = 29.99m, AvailableOnGamePass = true, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/Psychonauts2", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = false, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\Psychonauts2\\Psychonauts2.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 36, Title = "State of Decay 2", Developer = "Undead Labs", Description = "Zombie survival game.", Genre = "Survival", ReleaseDate = "2018", CoverImagePath = "StoreImages/State_of_Decay_2.jpg", Price = 29.99m, AvailableOnGamePass = true, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/StateOfDecay2", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = false, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\StateOfDecay2\\StateOfDecay2.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 37, Title = "Grounded", Developer = "Obsidian Entertainment", Description = "Survival game in a backyard.", Genre = "Survival", ReleaseDate = "2022", CoverImagePath = "StoreImages/Grounded.jpg", Price = 39.99m, AvailableOnGamePass = true, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/Grounded", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = false, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\Grounded\\Grounded.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 38, Title = "The Outer Worlds", Developer = "Obsidian Entertainment", Description = "Sci-fi RPG adventure.", Genre = "RPG", ReleaseDate = "2019", CoverImagePath = "StoreImages/Outer_Worlds.jpg", Price = 29.99m, AvailableOnGamePass = true, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/OuterWorlds", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = false, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\OuterWorlds\\OuterWorlds.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 39, Title = "Starfield", Developer = "Bethesda Game Studios", Description = "Space exploration RPG.", Genre = "RPG", ReleaseDate = "2023", CoverImagePath = "StoreImages/Starfield.jpg", Price = 69.99m, AvailableOnGamePass = true, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/Starfield", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = false, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\Starfield\\Starfield.exe", IsInstalled = false });

            // Additional Popular Games (39-63)
            games.Add(new Models.Game { Id = 39, Title = "The Witcher 3: Wild Hunt", Developer = "CD Projekt Red", Description = "Epic fantasy RPG with branching storylines and monster hunting.", Genre = "RPG", ReleaseDate = "2015", CoverImagePath = "", Price = 39.99m, AvailableOnGamePass = false, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/Witcher3", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = false, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\Witcher3\\witcher3.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 40, Title = "Cyberpunk 2077", Developer = "CD Projekt Red", Description = "Futuristic RPG in a neon-lit dystopia.", Genre = "RPG", ReleaseDate = "2020", CoverImagePath = "", Price = 59.99m, AvailableOnGamePass = true, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/Cyberpunk2077", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = false, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\Cyberpunk2077\\Cyberpunk2077.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 41, Title = "Red Dead Redemption 2", Developer = "Rockstar Games", Description = "Western action-adventure epic.", Genre = "Action", ReleaseDate = "2018", CoverImagePath = "", Price = 59.99m, AvailableOnGamePass = true, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/RDR2", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = false, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\RDR2\\RDR2.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 42, Title = "Grand Theft Auto V", Developer = "Rockstar Games", Description = "Open-world action game set in Los Santos.", Genre = "Action", ReleaseDate = "2013", CoverImagePath = "", Price = 29.99m, AvailableOnGamePass = false, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/GTA5", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = false, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\GTA5\\GTA5.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 43, Title = "Elden Ring", Developer = "FromSoftware", Description = "Dark fantasy action RPG with open world exploration.", Genre = "RPG", ReleaseDate = "2022", CoverImagePath = "", Price = 59.99m, AvailableOnGamePass = true, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/EldenRing", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = false, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\EldenRing\\EldenRing.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 44, Title = "Dark Souls III", Developer = "FromSoftware", Description = "Challenging action RPG with dark fantasy setting.", Genre = "RPG", ReleaseDate = "2016", CoverImagePath = "", Price = 39.99m, AvailableOnGamePass = false, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/DarkSouls3", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = false, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\DarkSouls3\\DarkSouls3.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 45, Title = "Bloodborne", Developer = "FromSoftware", Description = "Gothic action RPG with Lovecraftian horror themes.", Genre = "RPG", ReleaseDate = "2015", CoverImagePath = "", Price = 39.99m, AvailableOnGamePass = false, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/Bloodborne", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = false, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\Bloodborne\\Bloodborne.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 46, Title = "Call of Duty: Modern Warfare II", Developer = "Infinity Ward", Description = "Modern military FPS with campaign and multiplayer.", Genre = "FPS", ReleaseDate = "2022", CoverImagePath = "", Price = 69.99m, AvailableOnGamePass = true, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/ModernWarfare2", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = false, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\ModernWarfare2\\mw2.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 47, Title = "Destiny 2", Developer = "Bungie", Description = "Sci-fi multiplayer FPS with RPG elements.", Genre = "FPS", ReleaseDate = "2017", CoverImagePath = "", Price = 0m, AvailableOnGamePass = true, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/Destiny2", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = true, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\Destiny2\\Destiny2.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 48, Title = "Overwatch 2", Developer = "Blizzard Entertainment", Description = "Team-based competitive FPS.", Genre = "FPS", ReleaseDate = "2022", CoverImagePath = "", Price = 0m, AvailableOnGamePass = false, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/Overwatch2", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = true, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\Overwatch2\\Overwatch2.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 49, Title = "Valorant", Developer = "Riot Games", Description = "Tactical competitive FPS.", Genre = "FPS", ReleaseDate = "2020", CoverImagePath = "", Price = 0m, AvailableOnGamePass = false, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/Valorant", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = true, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\Valorant\\Valorant.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 50, Title = "Starcraft II", Developer = "Blizzard Entertainment", Description = "Real-time strategy game.", Genre = "Strategy", ReleaseDate = "2010", CoverImagePath = "", Price = 0m, AvailableOnGamePass = false, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/StarCraft2", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = true, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\StarCraft2\\StarCraft2.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 51, Title = "Age of Empires IV", Developer = "Relic Entertainment", Description = "Real-time strategy with historical settings.", Genre = "Strategy", ReleaseDate = "2021", CoverImagePath = "", Price = 59.99m, AvailableOnGamePass = true, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/AgeOfEmpires4", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = false, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\AgeOfEmpires4\\AoE4.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 52, Title = "League of Legends", Developer = "Riot Games", Description = "Multiplayer online battle arena.", Genre = "MOBA", ReleaseDate = "2009", CoverImagePath = "", Price = 0m, AvailableOnGamePass = false, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/LeagueOfLegends", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = true, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\LeagueOfLegends\\League of Legends.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 53, Title = "Dota 2", Developer = "Valve", Description = "Multiplayer online battle arena.", Genre = "MOBA", ReleaseDate = "2013", CoverImagePath = "", Price = 0m, AvailableOnGamePass = false, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/Dota2", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = true, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\Dota2\\Dota2.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 54, Title = "Counter-Strike 2", Developer = "Valve", Description = "Competitive tactical FPS.", Genre = "FPS", ReleaseDate = "2023", CoverImagePath = "", Price = 0m, AvailableOnGamePass = false, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/CS2", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = true, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\CS2\\CS2.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 55, Title = "Baldur's Gate 3", Developer = "Larian Studios", Description = "Deep fantasy RPG with branching choices.", Genre = "RPG", ReleaseDate = "2023", CoverImagePath = "", Price = 59.99m, AvailableOnGamePass = true, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/BG3", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = false, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\BaldursGate3\\BG3.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 56, Title = "Divinity: Original Sin 2", Developer = "Larian Studios", Description = "Turn-based fantasy RPG.", Genre = "RPG", ReleaseDate = "2017", CoverImagePath = "", Price = 39.99m, AvailableOnGamePass = true, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/DOS2", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = false, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\DOS2\\DOS2.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 57, Title = "Hollow Knight", Developer = "Team Cherry", Description = "2D action platformer with Metroidvania elements.", Genre = "Action", ReleaseDate = "2017", CoverImagePath = "", Price = 14.99m, AvailableOnGamePass = true, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/HollowKnight", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = false, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\HollowKnight\\HollowKnight.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 58, Title = "Celeste", Developer = "Maddy Makes Games", Description = "Challenging 2D platformer.", Genre = "Action", ReleaseDate = "2018", CoverImagePath = "", Price = 19.99m, AvailableOnGamePass = true, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/Celeste", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = false, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\Celeste\\Celeste.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 59, Title = "Stardew Valley", Developer = "ConcernedApe", Description = "Relaxing farming and life simulation.", Genre = "Simulation", ReleaseDate = "2016", CoverImagePath = "", Price = 14.99m, AvailableOnGamePass = true, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/StardewValley", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = false, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\StardewValley\\StardewValley.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 60, Title = "Animal Crossing: New Horizons", Developer = "Nintendo", Description = "Relaxing life simulation on an island.", Genre = "Simulation", ReleaseDate = "2020", CoverImagePath = "", Price = 59.99m, AvailableOnGamePass = false, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/AnimalCrossing", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = false, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\AnimalCrossing\\AnimalCrossing.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 61, Title = "The Sims 4", Developer = "Maxis", Description = "Life simulation game.", Genre = "Simulation", ReleaseDate = "2014", CoverImagePath = "", Price = 39.99m, AvailableOnGamePass = true, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/Sims4", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = false, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\Sims4\\Sims4.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 62, Title = "Civilization VI", Developer = "Firaxis Games", Description = "Turn-based strategy civilization builder.", Genre = "Strategy", ReleaseDate = "2016", CoverImagePath = "", Price = 59.99m, AvailableOnGamePass = true, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/Civ6", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = false, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\Civ6\\Civ6.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 63, Title = "Total War: Warhammer III", Developer = "Creative Assembly", Description = "Turn-based strategy with real-time battles.", Genre = "Strategy", ReleaseDate = "2022", CoverImagePath = "", Price = 59.99m, AvailableOnGamePass = true, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/TWWarhammer3", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = false, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\TWWarhammer3\\TWWarhammer3.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 64, Title = "Avowed", Developer = "Obsidian Entertainment", Description = "Fantasy RPG with exploration and adventure.", Genre = "RPG", ReleaseDate = "2025", CoverImagePath = "StoreImages/Avowed.jpg", Price = 69.99m, AvailableOnGamePass = true, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/Avowed", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = false, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\Avowed\\Avowed.exe", IsInstalled = false });
            games.Add(new Models.Game { Id = 65, Title = "Alien: Isolation", Developer = "Creative Assembly", Description = "Sci-fi survival horror game.", Genre = "Horror", ReleaseDate = "2014", CoverImagePath = "StoreImages/Alien_Isolation.jpg", Price = 39.99m, AvailableOnGamePass = false, MicrosoftStoreUrl = "https://www.microsoft.com/store/apps/AlienIsolation", GamePassUrl = "https://www.xbox.com/en-US/game-pass", IsFree = false, Currency = "USD", InstallPath = "C:\\Program Files\\Games\\AlienIsolation\\AlienIsolation.exe", IsInstalled = false });
        }

        private static void GenerateRemainingGames(List<Models.Game> games)
        {
            int currentId = games.Count + 1;
            
            // Add thematic adventure games (64-94)
            string[] thematicGameNames = new string[]
            {
                "Adventure Quest", "Magic Fantasy", "Dragon's World", "Sky Explorer", "Mythical Realm",
                "Fantasy Warriors", "Stone Kingdom", "Cosmic Journey", "Thunder Crown", "Ocean Voyage",
                "Forest Guardian", "Shadow Realm", "Light Bringer", "Storm Warrior", "Moon Knight",
                "Sun Guardian", "Wind Dancer", "Earth Protector", "Fire Master", "Ice Queen",
                "Jungle Adventure", "Mountain Peak", "Deep Caverns", "Ancient Temple", "Lost City",
                "Space Outpost", "Asteroid Field", "Nebula Explorer", "Comet Hunter", "Solar Flare"
            };

            foreach (var gameName in thematicGameNames)
            {
                currentId++;
                string imagePath = gameName == "Mythical Realm" ? "StoreImages/Mythical_Realm.png" : "";
                games.Add(new Models.Game
                {
                    Id = currentId,
                    Title = gameName,
                    Developer = "Microsoft Studios",
                    Description = $"Experience the adventure in {gameName}.",
                    Genre = "Adventure",
                    ReleaseDate = "2024",
                    CoverImagePath = imagePath,
                    Price = 29.99m,
                    AvailableOnGamePass = true,
                    MicrosoftStoreUrl = $"https://www.microsoft.com/store/apps/{gameName.Replace(" ", "")}",
                    GamePassUrl = "https://www.xbox.com/en-US/game-pass",
                    IsFree = false,
                    Currency = "USD",
                    InstallPath = $"C:\\Program Files\\Games\\{gameName.Replace(" ", "")}\\{gameName.Replace(" ", "")}.exe",
                    IsInstalled = false
                });
            }

            // Add more real games (95+)
            var realGames = new (int Id, string Title, string Developer, string Description, string Genre, string ReleaseDate, decimal Price, bool GamePass, bool IsFree)[]
            {
                (94, "Persona 5 Royal", "Atlus", "JRPG with deep character relationships.", "RPG", "2019", 59.99m, true, false),
                (95, "Final Fantasy VII Remake", "Square Enix", "Reimagined classic JRPG.", "RPG", "2020", 59.99m, true, false),
                (96, "Tales of Arise", "Bandai Namco", "Action JRPG adventure.", "RPG", "2021", 59.99m, true, false),
                (97, "Monster Hunter: World", "Capcom", "Hunt massive monsters in epic battles.", "Action", "2018", 59.99m, true, false),
                (98, "Street Fighter 6", "Capcom", "Competitive fighting game.", "Fighting", "2023", 59.99m, false, false),
                (99, "Tekken 8", "Bandai Namco", "3D fighting game masterpiece.", "Fighting", "2024", 69.99m, false, false),
                (100, "Mortal Kombat 1", "NetherRealm Studios", "Brutal fighting action.", "Fighting", "2023", 69.99m, false, false),
                (101, "Dragon's Dogma 2", "Capcom", "Open-world action RPG.", "RPG", "2024", 59.99m, false, false),
                (102, "Palworld", "Pocketpair", "Creature catching action adventure.", "Action", "2024", 29.99m, true, false),
                (103, "Helldivers 2", "Arrowhead Game Studios", "Co-op third-person shooter.", "Shooter", "2024", 39.99m, true, false),
                (104, "Tekken 7", "Bandai Namco", "Popular fighting game.", "Fighting", "2017", 59.99m, false, false),
                (105, "Soul Calibur VI", "Project Soul", "Weapon-based fighting game.", "Fighting", "2018", 59.99m, false, false),
                (106, "Guilty Gear Strive", "Arc System Works", "Anime-style fighting game.", "Fighting", "2021", 59.99m, false, false),
                (107, "BlazBlue: Cross Tag Battle", "Arc System Works", "Fighting game crossover.", "Fighting", "2018", 49.99m, false, false),
                (108, "Soulcalibur IV", "Project Soul", "Classic weapon fighter.", "Fighting", "2008", 49.99m, false, false),
                (109, "Injustice 2", "NetherRealm Studios", "DC comics fighting game.", "Fighting", "2017", 59.99m, false, false),
                (110, "Dragon Ball Fighter Z", "Arc System Works", "Anime fighting game.", "Fighting", "2018", 49.99m, false, false),
                (111, "Marvel vs Capcom Infinite", "Capcom", "Team fighting game.", "Fighting", "2017", 59.99m, false, false),
                (112, "Dead Rising 4", "Capcom", "Zombie action game.", "Action", "2016", 59.99m, true, false),
                (113, "Resident Evil Village", "Capcom", "Survival horror action.", "Horror", "2021", 59.99m, true, false),
                (114, "Resident Evil 4 Remake", "Capcom", "Reimagined horror classic.", "Horror", "2023", 69.99m, true, false),
                (115, "Resident Evil 7", "Capcom", "First-person horror.", "Horror", "2017", 59.99m, true, false),
                (116, "Dead Space Remake", "EA Motive", "Sci-fi survival horror.", "Horror", "2023", 69.99m, false, false),
                (117, "The Evil Within 2", "Tango Gameworks", "Psychological horror.", "Horror", "2017", 59.99m, false, false),
                (119, "SOMA", "Frictional Games", "Sci-fi psychological horror.", "Horror", "2015", 29.99m, false, false),
                (120, "Outlast", "Red Barrels", "Found-footage horror.", "Horror", "2013", 29.99m, true, false),
                (121, "Amnesia: The Dark Descent", "Frictional Games", "Survival horror classic.", "Horror", "2010", 24.99m, false, false),
                (122, "Phasmophobia", "Kinetic Games", "Co-op ghost hunting horror.", "Horror", "2021", 13.99m, false, false),
                (123, "Among Us", "Innersloth", "Social deduction multiplayer.", "Casual", "2018", 4.99m, false, false),
                (124, "Fall Guys", "Mediatonic", "Battle royale obstacle course.", "Casual", "2020", 0m, false, true),
                (125, "Valheim", "Iron Gate AB", "Viking survival sandbox.", "Survival", "2021", 19.99m, false, false),
                (126, "Apex Legends", "Respawn Entertainment", "Sci-fi battle royale shooter.", "Shooter", "2019", 0m, false, true),
                (127, "Warframe", "Digital Extremes", "Free-to-play action co-op.", "Action", "2013", 0m, false, true),
                (128, "Lost Ark", "Smilegate RPG", "MMORPG action adventure.", "MMORPG", "2022", 0m, false, true),
                (129, "New World", "Amazon Games", "MMORPG exploration.", "MMORPG", "2021", 39.99m, false, false),
                (130, "Final Fantasy XIV", "Square Enix", "Popular MMORPG.", "MMORPG", "2010", 14.99m, false, false),
                (131, "World of Warcraft", "Blizzard", "Classic MMORPG.", "MMORPG", "2004", 14.99m, false, false),
                (132, "Guild Wars 2", "ArenaNet", "MMORPG exploration.", "MMORPG", "2012", 0m, false, true),
                (133, "Black Desert Online", "Pearl Abyss", "MMORPG sandbox.", "MMORPG", "2015", 0m, false, true),
                (134, "Path of Exile", "Grinding Gear Games", "Action RPG looter.", "RPG", "2013", 0m, false, true),
                (135, "Diablo IV", "Blizzard", "Action RPG classic.", "RPG", "2023", 69.99m, true, false),
                (136, "Diablo III", "Blizzard", "Action RPG dungeon crawler.", "RPG", "2012", 59.99m, false, false),
                (137, "Torchlight III", "Echtra Games", "Action RPG.", "RPG", "2020", 19.99m, true, false),
                (138, "Grim Dawn", "Crate Entertainment", "Action RPG dark fantasy.", "RPG", "2016", 34.99m, false, false),
                (139, "Titan Quest II", "Relic Entertainment", "Action RPG adventure.", "RPG", "2024", 39.99m, false, false),
                (140, "Risk of Rain 2", "Hopoo Games", "Roguelike third-person shooter.", "Action", "2020", 29.99m, true, false),
                (141, "Hades", "Supergiant Games", "Roguelike action game.", "Action", "2020", 24.99m, true, false),
                (142, "Dead Cells", "Motion Twin", "Roguelike action platformer.", "Action", "2018", 24.99m, true, false),
                (143, "Slay the Spire", "Mega Crit Games", "Roguelike deck builder.", "Card", "2017", 24.99m, true, false),
                (144, "Monster Train", "Shiny Shoe", "Roguelike deck builder.", "Card", "2020", 19.99m, false, false),
                (145, "Inscryption", "Daniel Mullins", "Roguelike card game.", "Card", "2021", 19.99m, true, false),
                (146, "Hearthstone", "Blizzard", "Digital card game.", "Card", "2014", 0m, false, true),
                (147, "Magic: The Gathering Arena", "Wizards of the Coast", "Digital card game.", "Card", "2018", 0m, false, true),
                (148, "Legends of Runeterra", "Riot Games", "Digital card game.", "Card", "2020", 0m, false, true),
                (149, "Dragon Age: Inquisition", "BioWare", "RPG with companions.", "RPG", "2014", 59.99m, true, false),
                (150, "Mass Effect Legendary Edition", "BioWare", "Sci-fi RPG trilogy.", "RPG", "2021", 59.99m, true, false),
                (151, "Mass Effect Andromeda", "BioWare", "Sci-fi space exploration RPG.", "RPG", "2017", 59.99m, true, false),
                (152, "Knights of the Old Republic", "BioWare", "Star Wars RPG classic.", "RPG", "2003", 9.99m, false, false),
                (153, "Jade Empire", "BioWare", "Asian-inspired action RPG.", "RPG", "2005", 19.99m, false, false),
                (154, "NieR: Automata", "PlatinumGames", "Action game with meta storytelling.", "Action", "2017", 59.99m, true, false),
                (155, "Bayonetta 3", "PlatinumGames", "Action hack-and-slash.", "Action", "2022", 59.99m, false, false),
                (156, "Metal Gear Solid V", "Kojima Productions", "Stealth action masterpiece.", "Action", "2015", 59.99m, true, false),
                (157, "Splinter Cell: Chaos Theory", "Ubisoft", "Stealth action classic.", "Action", "2005", 29.99m, false, false),
                (158, "Hitman 3", "IO Interactive", "Stealth assassination game.", "Action", "2021", 59.99m, true, false),
                (159, "Dishonored 2", "Arkane Studios", "Stealth action with powers.", "Action", "2016", 59.99m, true, false),
                (160, "Prey", "Arkane Studios", "Sci-fi stealth action.", "Action", "2017", 59.99m, true, false),
                (161, "Thief", "Eidos Montreal", "Stealth action game.", "Action", "2014", 59.99m, false, false),
                (162, "Watch Dogs Legion", "Ubisoft", "Hacking action adventure.", "Action", "2020", 59.99m, true, false),
                (163, "Assassin's Creed Valhalla", "Ubisoft", "Historical action RPG.", "Action", "2020", 59.99m, true, false),
                (164, "Assassin's Creed Mirage", "Ubisoft", "Stealth action adventure.", "Action", "2023", 49.99m, true, false),
                (165, "Far Cry 6", "Ubisoft", "Open-world action shooter.", "Shooter", "2021", 59.99m, true, false),
                (166, "Far Cry 5", "Ubisoft", "Open-world action game.", "Shooter", "2018", 59.99m, true, false),
                (167, "Far Cry: New Dawn", "Ubisoft", "Post-apocalyptic action.", "Shooter", "2019", 39.99m, true, false),
                (168, "Tom Clancy's Splinter Cell: Conviction", "Ubisoft", "Action stealth game.", "Action", "2010", 29.99m, false, false),
                (169, "Tom Clancy's Rainbow Six Siege", "Ubisoft", "Tactical multiplayer shooter.", "Shooter", "2015", 39.99m, true, false),
                (170, "Tom Clancy's The Division 2", "Ubisoft", "Looter shooter RPG.", "Shooter", "2019", 59.99m, true, false),
                (171, "Ghost Recon Breakpoint", "Ubisoft", "Tactical shooter game.", "Shooter", "2019", 59.99m, true, false),
                (172, "Splinter Cell Blacklist", "Ubisoft", "Stealth action game.", "Action", "2013", 59.99m, false, false),
                (173, "Beyond Good and Evil 2", "Ubisoft", "Open-world action game.", "Action", "2024", 69.99m, false, false),
                (174, "Rayman Legends", "Ubisoft", "Platformer adventure.", "Platformer", "2013", 39.99m, true, false),
                (175, "Just Dance 2024", "Ubisoft", "Dance rhythm game.", "Casual", "2023", 39.99m, false, false),
                (176, "Mario Kart 8 Deluxe", "Nintendo", "Racing game.", "Racing", "2017", 59.99m, false, false),
                (177, "Super Mario Odyssey", "Nintendo", "3D platformer adventure.", "Platformer", "2017", 59.99m, false, false),
                (178, "Super Mario Bros. Wonder", "Nintendo", "2D platformer game.", "Platformer", "2023", 59.99m, false, false),
                (179, "Zelda: Breath of the Wild", "Nintendo", "Open-world adventure game.", "Adventure", "2017", 59.99m, false, false),
                (180, "Zelda: Tears of the Kingdom", "Nintendo", "Open-world adventure sequel.", "Adventure", "2023", 69.99m, false, false),
                (181, "Pokémon Violet", "Game Freak", "Monster collecting RPG.", "RPG", "2022", 59.99m, false, false),
                (182, "Pokémon Scarlet", "Game Freak", "Monster collecting RPG.", "RPG", "2022", 59.99m, false, false),
                (183, "Splatoon 3", "Nintendo", "Colorful multiplayer shooter.", "Shooter", "2022", 59.99m, false, false),
                (184, "Fire Emblem: Three Houses", "Intelligent Systems", "Strategy RPG.", "Strategy", "2019", 59.99m, false, false),
                (185, "Metroid Prime Remastered", "Retro Studios", "FPS adventure game.", "FPS", "2023", 59.99m, false, false),
                (186, "Kirby and the Forgotten Land", "HAL Laboratory", "Platformer adventure.", "Platformer", "2022", 59.99m, false, false),
                (187, "Luigi's Mansion 3", "Next Level Games", "Adventure platformer.", "Platformer", "2019", 59.99m, false, false),
                (188, "Paper Mario: The Origami King", "Intelligent Systems", "Adventure RPG.", "RPG", "2020", 59.99m, false, false),
                (189, "Star Fox Zero", "Nintendo", "Rail shooter action.", "Shooter", "2015", 39.99m, false, false),
                (190, "F-Zero GX", "Nintendo", "Racing game.", "Racing", "2003", 49.99m, false, false)
            };

            foreach (var game in realGames)
            {
                if (games.Count >= 584) break;
                
                games.Add(new Models.Game
                {
                    Id = game.Id,
                    Title = game.Title,
                    Developer = game.Developer,
                    Description = game.Description,
                    Genre = game.Genre,
                    ReleaseDate = game.ReleaseDate,
                    CoverImagePath = "",
                    Price = game.Price,
                    AvailableOnGamePass = game.GamePass,
                    MicrosoftStoreUrl = $"https://www.microsoft.com/store/apps/{game.Title.Replace(" ", "").Replace(":", "")}",
                    GamePassUrl = "https://www.xbox.com/en-US/game-pass",
                    IsFree = game.IsFree,
                    Currency = "USD",
                    InstallPath = $"C:\\Program Files\\Games\\{game.Title.Replace(" ", "").Replace(":", "")}\\game.exe",
                    IsInstalled = false
                });
            }

            // Fill remaining games up to 584 with more real games and placeholders
            var additionalGames = new (int Id, string Title, string Developer, string Description, string Genre, string ReleaseDate, decimal Price, bool GamePass, bool IsFree)[]
            {
                (191, "Starfield: Shattered Space", "Bethesda", "Space exploration expansion.", "RPG", "2024", 49.99m, true, false),
                (192, "Indiana Jones and the Great Circle", "MachineGames", "Adventure action game.", "Action", "2024", 69.99m, true, false),
                (193, "Black Myth: Wukong", "Game Science", "Action RPG adventure.", "Action", "2024", 69.99m, true, false),
                (194, "Dragon's Dogma 2: Dark Arisen", "Capcom", "Open-world action expansion.", "RPG", "2024", 59.99m, false, false),
                (195, "Final Fantasy VII Rebirth", "Square Enix", "JRPG sequel.", "RPG", "2024", 69.99m, false, false),
                (196, "Metaphor: ReFantazio", "Atlus", "JRPG adventure.", "RPG", "2024", 59.99m, false, false),
                (197, "Silent Hill 2 Remake", "Bloober Team", "Survival horror remake.", "Horror", "2024", 69.99m, false, false),
                (198, "Dragon Age: The Veilguard", "BioWare", "Fantasy RPG adventure.", "RPG", "2024", 59.99m, true, false),
                (200, "Perfect Dark", "The Initiative", "Spy action game.", "Action", "2025", 69.99m, true, false),
                (201, "Doom: The Dark Ages", "id Software", "FPS shooter.", "FPS", "2025", 69.99m, true, false),
                (202, "Microsoft Flight Simulator 2024", "Asobo Studio", "Flight simulation.", "Simulation", "2024", 59.99m, true, false),
                (203, "Senua's Saga: Hellblade II", "Ninja Theory", "Action adventure.", "Action", "2024", 49.99m, true, false),
                (204, "Alan Wake 2", "Remedy", "Psychological thriller.", "Horror", "2023", 59.99m, true, false),
                (205, "Quantum Break", "Remedy", "Action thriller.", "Action", "2016", 59.99m, true, false),
                (206, "Control", "Remedy", "Action adventure.", "Action", "2019", 59.99m, true, false),
                (207, "Ghostwire: Tokyo", "Tango Gameworks", "Supernatural action.", "Action", "2022", 59.99m, true, false),
                (208, "Hi-Fi Rush", "Tango Gameworks", "Rhythm action game.", "Action", "2023", 29.99m, true, false),
                (209, "Starfield: Lunar Outpost", "Bethesda", "Space expansion.", "RPG", "2024", 39.99m, true, false),
                (210, "Elder Scrolls Online: Gold Road", "ZeniMax", "MMORPG expansion.", "MMORPG", "2024", 39.99m, true, false),
                (211, "World of Warcraft: The War Within", "Blizzard", "MMORPG expansion.", "MMORPG", "2024", 49.99m, false, false),
                (212, "Final Fantasy XIV: Dawntrail", "Square Enix", "MMORPG expansion.", "MMORPG", "2024", 39.99m, false, false),
                (213, "FFXVI: Final Fantasy Rising", "Square Enix", "JRPG expansion.", "RPG", "2024", 29.99m, false, false),
                (214, "Dragon's Dogma 2 DLC Quest", "Capcom", "Action RPG DLC.", "RPG", "2024", 19.99m, false, false),
                (215, "Monster Hunter Wilds", "Capcom", "Action hunting game.", "Action", "2025", 69.99m, false, false),
                (216, "Street Fighter 6: Expansion Pass", "Capcom", "Fighting game DLC.", "Fighting", "2024", 24.99m, false, false),
                (217, "Tekken 8: Character Pass", "Bandai Namco", "Fighting game DLC.", "Fighting", "2024", 29.99m, false, false),
                (218, "Mortal Kombat 1: Khaos Reigns", "NetherRealm", "Fighting expansion.", "Fighting", "2024", 39.99m, false, false),
                (219, "Tekken 9", "Bandai Namco", "Fighting game.", "Fighting", "2025", 69.99m, false, false),
                (220, "Street Fighter 7", "Capcom", "Fighting game.", "Fighting", "2025", 69.99m, false, false)
            };

            foreach (var game in additionalGames)
            {
                if (games.Count >= 584) break;
                
                games.Add(new Models.Game
                {
                    Id = game.Id,
                    Title = game.Title,
                    Developer = game.Developer,
                    Description = game.Description,
                    Genre = game.Genre,
                    ReleaseDate = game.ReleaseDate,
                    CoverImagePath = "",
                    Price = game.Price,
                    AvailableOnGamePass = game.GamePass,
                    MicrosoftStoreUrl = $"https://www.microsoft.com/store/apps/{game.Title.Replace(" ", "").Replace(":", "")}",
                    GamePassUrl = "https://www.xbox.com/en-US/game-pass",
                    IsFree = game.IsFree,
                    Currency = "USD",
                    InstallPath = $"C:\\Program Files\\Games\\{game.Title.Replace(" ", "").Replace(":", "")}\\game.exe",
                    IsInstalled = false
                });
            }

            // Add even more real games (221+)
            var moreGames = new (int Id, string Title, string Developer, string Description, string Genre, string ReleaseDate, decimal Price, bool GamePass, bool IsFree)[]
            {
                (221, "Persona 6", "Atlus", "JRPG adventure.", "RPG", "2024", 59.99m, false, false),
                (222, "Metaphor: ReFantazio - DLC Bundle", "Atlus", "JRPG DLC.", "RPG", "2024", 19.99m, false, false),
                (223, "Hades II", "Supergiant Games", "Roguelike action.", "Action", "2024", 29.99m, true, false),
                (224, "Palworld: Sakuyu Expansion", "Pocketpair", "Creature catching DLC.", "Action", "2024", 19.99m, true, false),
                (225, "Helldivers 2: New Planets", "Arrowhead", "Co-op shooter DLC.", "Shooter", "2024", 14.99m, true, false),
                (226, "Baldur's Gate 3: Extended Edition", "Larian", "RPG expansion.", "RPG", "2024", 19.99m, true, false),
                (227, "Elden Ring: Shadow of the Erdtree", "FromSoftware", "Action RPG DLC.", "RPG", "2024", 39.99m, true, false),
                (228, "Dark Souls IV", "FromSoftware", "Action RPG.", "RPG", "2025", 59.99m, false, false),
                (229, "Bloodborne 2", "FromSoftware", "Action RPG.", "RPG", "2025", 59.99m, false, false),
                (230, "Sekiro 2: Shadows Die Thrice", "FromSoftware", "Action adventure.", "Action", "2025", 59.99m, false, false),
                (231, "Cyberpunk 2077: Phantom Liberty DLC", "CD Projekt Red", "RPG expansion.", "RPG", "2024", 39.99m, true, false),
                (232, "The Witcher 4", "CD Projekt Red", "Fantasy RPG.", "RPG", "2025", 69.99m, false, false),
                (233, "Red Dead Redemption 3", "Rockstar", "Western action.", "Action", "2025", 69.99m, false, false),
                (234, "GTA VI", "Rockstar", "Open-world action.", "Action", "2025", 69.99m, false, false),
                (235, "Starfield 2", "Bethesda", "Space RPG.", "RPG", "2026", 69.99m, true, false),
                (236, "The Elder Scrolls VI: Redguard", "Bethesda", "Fantasy RPG.", "RPG", "2026", 69.99m, true, false),
                (237, "Fallout 5", "Bethesda", "Post-apocalyptic RPG.", "RPG", "2026", 69.99m, true, false),
                (238, "Call of Duty: Black Ops 7", "Treyarch", "FPS multiplayer.", "FPS", "2025", 69.99m, true, false),
                (239, "Call of Duty: Modern Warfare 4", "Infinity Ward", "FPS game.", "FPS", "2026", 69.99m, true, false),
                (240, "Battlefield 2025", "DICE", "FPS multiplayer.", "FPS", "2025", 69.99m, false, false),
                (241, "Overwatch 3", "Blizzard", "Team FPS.", "FPS", "2025", 59.99m, false, false),
                (242, "Valorant 2", "Riot Games", "Tactical FPS.", "FPS", "2026", 59.99m, false, false),
                (243, "Counter-Strike 3", "Valve", "Tactical FPS.", "FPS", "2026", 59.99m, false, false),
                (244, "Halo 7", "343 Industries", "Sci-fi FPS.", "FPS", "2026", 69.99m, true, false),
                (245, "Forza Motorsport 2025", "Turn 10", "Racing simulation.", "Racing", "2025", 69.99m, true, false),
                (246, "Forza Horizon 6", "Playground Games", "Open-world racing.", "Racing", "2025", 69.99m, true, false),
                (247, "Need for Speed Unbound 2", "Criterion", "Street racing game.", "Racing", "2025", 69.99m, false, false),
                (248, "Gran Turismo 8", "Polyphony Digital", "Racing simulator.", "Racing", "2025", 69.99m, false, false),
                (249, "F1 2025", "Codemasters", "Formula 1 racing.", "Racing", "2025", 59.99m, false, false),
                (250, "Madden NFL 2026", "EA Sports", "Football sports.", "Sports", "2025", 59.99m, false, false),
                (251, "NBA 2K26", "Visual Concepts", "Basketball game.", "Sports", "2025", 59.99m, false, false),
                (252, "FIFA 2026", "EA Sports", "Soccer game.", "Sports", "2025", 59.99m, false, false),
                (253, "NHL 2026", "EA Sports", "Hockey sports.", "Sports", "2025", 59.99m, false, false),
                (254, "MLB The Show 26", "San Diego Studio", "Baseball game.", "Sports", "2025", 59.99m, false, false),
                (255, "Civilization VII", "Firaxis", "Strategy game.", "Strategy", "2025", 69.99m, true, false),
                (256, "Total War: Warhammer IV", "Creative Assembly", "Strategy game.", "Strategy", "2025", 69.99m, true, false),
                (257, "StarCraft III", "Blizzard", "Real-time strategy.", "Strategy", "2026", 59.99m, false, false),
                (258, "Age of Empires V", "Relic Entertainment", "RTS strategy.", "Strategy", "2026", 69.99m, true, false),
                (259, "Company of Heroes 4", "Relic Entertainment", "Strategy game.", "Strategy", "2025", 59.99m, true, false),
                (260, "League of Legends 2", "Riot Games", "MOBA game.", "MOBA", "2026", 0m, false, true),
                (261, "Dota 3", "Valve", "MOBA game.", "MOBA", "2026", 0m, false, true),
                (262, "Heroes of the Storm 2", "Blizzard", "MOBA game.", "MOBA", "2025", 0m, false, true),
                (263, "Smite 3", "Hi-Rez", "MOBA game.", "MOBA", "2025", 0m, false, true),
                (264, "Path of Exile 2", "Grinding Gear Games", "Action RPG.", "RPG", "2024", 0m, false, true),
                (265, "Diablo V", "Blizzard", "Action RPG.", "RPG", "2026", 69.99m, true, false),
                (266, "Torchlight IV", "Echtra Games", "Action RPG.", "RPG", "2025", 29.99m, true, false),
                (267, "Guild Wars 3", "ArenaNet", "MMORPG game.", "MMORPG", "2026", 59.99m, false, false),
                (268, "Rust 2", "Facepunch", "Survival game.", "Survival", "2025", 39.99m, false, false),
                (269, "Ark: Survival Ascended 2", "Studio Wildcard", "Survival game.", "Survival", "2026", 59.99m, false, false),
                (270, "Subnautica 2", "Unknown Worlds", "Survival explorer.", "Survival", "2025", 39.99m, true, false),
                (271, "No Man's Sky 2", "Hello Games", "Space survival.", "Survival", "2026", 59.99m, false, false),
                (272, "Minecraft 2", "Mojang", "Sandbox building.", "Sandbox", "2026", 39.99m, true, false),
                (273, "Roblox Studio Plus", "Roblox", "User-created games.", "Sandbox", "2024", 0m, false, true),
                (274, "Portal 3", "Valve", "Puzzle platform.", "Puzzle", "2026", 49.99m, true, false),
                (275, "Half-Life 3", "Valve", "FPS adventure.", "FPS", "2026", 59.99m, true, false),
                (276, "Left 4 Dead 3", "Valve", "Co-op shooter.", "Shooter", "2025", 49.99m, true, false),
                (277, "Team Fortress 3", "Valve", "Team shooter.", "Shooter", "2025", 0m, false, true),
                (278, "Artifact 2", "Valve", "Card game.", "Card", "2025", 0m, false, true),
                (279, "Magic: The Gathering Arena 2", "Wizards", "Card game.", "Card", "2025", 0m, false, true),
                (280, "Yu-Gi-Oh! Master Duel 2", "Konami", "Card game.", "Card", "2025", 0m, false, true),
                (281, "Soulframe", "Digital Extremes", "Sci-fi action MMO.", "MMORPG", "2024", 0m, false, true),
                (282, "Concord", "Firewalk Studios", "Team hero shooter.", "Shooter", "2024", 0m, false, true),
                (283, "Blasphemous 2", "The Game Kitchen", "2D action game.", "Action", "2023", 29.99m, true, false),
                (284, "Death's Door", "Acid Nerve", "Action adventure.", "Action", "2021", 29.99m, true, false),
                (285, "Salt and Sanctuary", "Ska Studios", "2D action RPG.", "RPG", "2016", 17.99m, false, false)
            };

            foreach (var game in moreGames)
            {
                if (games.Count >= 584) break;
                
                games.Add(new Models.Game
                {
                    Id = game.Id,
                    Title = game.Title,
                    Developer = game.Developer,
                    Description = game.Description,
                    Genre = game.Genre,
                    ReleaseDate = game.ReleaseDate,
                    CoverImagePath = "",
                    Price = game.Price,
                    AvailableOnGamePass = game.GamePass,
                    MicrosoftStoreUrl = $"https://www.microsoft.com/store/apps/{game.Title.Replace(" ", "").Replace(":", "")}",
                    GamePassUrl = "https://www.xbox.com/en-US/game-pass",
                    IsFree = game.IsFree,
                    Currency = "USD",
                    InstallPath = $"C:\\Program Files\\Games\\{game.Title.Replace(" ", "").Replace(":", "")}\\game.exe",
                    IsInstalled = false
                });
            }

            // Add more indie and AAA games (331+)
            // Add more indie games (286-335)
            var evenMoreGames = new (int Id, string Title, string Developer, string Description, string Genre, string ReleaseDate, decimal Price, bool GamePass, bool IsFree)[]
            {
                (286, "Blasphemous 2: Crimson Mist DLC", "The Game Kitchen", "Action DLC.", "Action", "2024", 9.99m, false, false),
                (287, "Viewfinder: Echoes of Memory", "Geometric", "Puzzle DLC.", "Puzzle", "2024", 8.99m, false, false),
                (288, "Still Wakes the Deep: Crimson Depths", "Chinese Room", "Horror DLC.", "Horror", "2024", 11.99m, false, false),
                (289, "Dave the Diver: Deep Waters", "Nexon", "Adventure DLC.", "Adventure", "2024", 9.99m, false, false),
                (290, "Dredge: Abyssal Depths DLC", "Team17", "Horror DLC.", "Horror", "2024", 10.99m, false, false),
                (291, "Lies of P: Echo of Lies", "Round8", "Action DLC.", "Action", "2024", 15.99m, false, false),
                (292, "Steelrising: Autumn Mutation", "Spiders", "RPG DLC.", "RPG", "2024", 13.99m, false, false),
                (293, "Sea of Stars: Infinite Chronicle", "Sabotage", "JRPG DLC.", "RPG", "2024", 15.99m, false, false),
                (294, "Chained Echoes: Blood Moon Chapter", "Matthias", "JRPG DLC.", "RPG", "2024", 10.99m, false, false),
                (295, "A Space for the Unbound: Last Moment", "Mojiken", "Adventure DLC.", "Adventure", "2024", 9.99m, false, false),
                (296, "Cocoon Deluxe Edition", "Geometric", "Puzzle game.", "Puzzle", "2024", 24.99m, false, false),
                (297, "Furi Ultimate Edition", "The Game Bakers", "Action game.", "Action", "2024", 29.99m, false, false),
                (298, "Sifu Deluxe Edition", "Sloclap", "Action game.", "Action", "2024", 49.99m, true, false),
                (299, "Ghostrunner 2", "One More Level", "Cyber action.", "Action", "2024", 29.99m, true, false),
                (300, "Katana Zero: Echoes", "Askiisoft", "Action slasher.", "Action", "2024", 14.99m, false, false),
                (301, "Hyper Light Drifter Redux", "Heart Machine", "Action adventure.", "Action", "2024", 24.99m, false, false),
                (302, "Shovel Knight Showdown", "Yacht Club Games", "Fighting game.", "Fighting", "2019", 14.99m, false, false),
                (303, "Shovel Knight King of Cards", "Yacht Club Games", "Platformer game.", "Platformer", "2019", 24.99m, false, false),
                (304, "Ultrakill: Blood Moon Act", "Hakita", "FPS action.", "FPS", "2024", 24.99m, false, false),
                (305, "Anger Foot: Cybernetic Rampage", "doinksoft", "FPS game.", "FPS", "2024", 24.99m, true, false),
                (306, "Prodeus Expansion", "Berserk Games", "Retro FPS.", "FPS", "2024", 14.99m, false, false),
                (307, "Wrath: Aeon of Ruin DLC", "Killpixel", "FPS game.", "FPS", "2024", 9.99m, false, false),
                (308, "Amid Evil Expansion", "Indefatigable", "Retro FPS.", "FPS", "2024", 11.99m, false, false),
                (309, "Project Warlock 2", "Jakub Cislo", "Retro FPS.", "FPS", "2024", 24.99m, false, false),
                (310, "Nightmare Reaper Deluxe", "Blazing Bit Games", "Retro shooter.", "Shooter", "2024", 34.99m, false, false),
                (311, "Dusk Expansion", "New Blood", "Retro FPS.", "FPS", "2024", 14.99m, false, false),
                (312, "Hedon Deluxe", "David Revoy", "Retro FPS.", "FPS", "2024", 29.99m, false, false),
                (313, "Chants of Sennaar Expansion", "Rundiablos", "Puzzle game.", "Puzzle", "2024", 12.99m, false, false),
                (314, "Blasphemous 3", "The Game Kitchen", "2D action game.", "Action", "2025", 29.99m, false, false),
                (315, "Death's Door 2", "Acid Nerve", "Action adventure.", "Action", "2025", 39.99m, true, false),
                (316, "Salt and Sanctuary 2", "Ska Studios", "2D action RPG.", "RPG", "2025", 24.99m, false, false),
                (317, "Tunic: Extended Edition", "Andrew Shouldice", "Puzzle adventure.", "Adventure", "2024", 34.99m, true, false),
                (318, "Lies of P: Successor", "Round8 Studio", "Action souls-like.", "Action", "2025", 69.99m, false, false),
                (319, "Steelrising 2", "Spiders", "Action RPG.", "RPG", "2025", 59.99m, false, false),
                (320, "Chained Echoes 2", "Matthias Linda", "JRPG game.", "RPG", "2025", 44.99m, false, false)
            };

            foreach (var game in evenMoreGames)
            {
                if (games.Count >= 584) break;
                
                games.Add(new Models.Game
                {
                    Id = game.Id,
                    Title = game.Title,
                    Developer = game.Developer,
                    Description = game.Description,
                    Genre = game.Genre,
                    ReleaseDate = game.ReleaseDate,
                    CoverImagePath = "",
                    Price = game.Price,
                    AvailableOnGamePass = game.GamePass,
                    MicrosoftStoreUrl = $"https://www.microsoft.com/store/apps/{game.Title.Replace(" ", "").Replace(":", "")}",
                    GamePassUrl = "https://www.xbox.com/en-US/game-pass",
                    IsFree = game.IsFree,
                    Currency = "USD",
                    InstallPath = $"C:\\Program Files\\Games\\{game.Title.Replace(" ", "").Replace(":", "")}\\game.exe",
                    IsInstalled = false
                });
            }

            // Add more games (321+)
            var additionalBatch = new (int Id, string Title, string Developer, string Description, string Genre, string ReleaseDate, decimal Price, bool GamePass, bool IsFree)[]
            {
                (321, "Palworld: Sakuyu Festival DLC", "Pocketpair", "Creature catching.", "Action", "2024", 19.99m, true, false),
                (322, "Helldivers 2: Super Earth Defense", "Arrowhead", "Co-op shooter.", "Shooter", "2024", 19.99m, true, false),
                (323, "Indiana Jones and the Ancient Circle", "MachineGames", "Adventure action.", "Action", "2024", 69.99m, true, false),
                (324, "Tekken 9: Character Pass Vol 2", "Bandai Namco", "Fighting game DLC.", "Fighting", "2025", 29.99m, false, false),
                (325, "Street Fighter 7: Deluxe Edition", "Capcom", "Fighting game.", "Fighting", "2025", 79.99m, false, false),
                (326, "Mortal Kombat 1: Komplete Bundle", "NetherRealm", "Fighting game.", "Fighting", "2024", 79.99m, false, false),
                (327, "Dragon Ball Sparking ZERO DLC", "Spike Chunsoft", "Fighting action.", "Fighting", "2024", 29.99m, false, false),
                (328, "Jujutsu Kaisen Cursed Clash DLC", "Bandai Namco", "Fighting game.", "Fighting", "2024", 24.99m, false, false),
                (329, "My Hero Academia One's Justice 3", "Bandai Namco", "Fighting game.", "Fighting", "2024", 59.99m, false, false),
                (330, "One Piece Odyssey DLC", "Toei Animation", "JRPG game.", "RPG", "2024", 19.99m, false, false),
                (331, "Naruto Ultimate Ninja Storm Connections", "Cyber Connect 2", "Fighting game.", "Fighting", "2024", 59.99m, false, false),
                (332, "Bleach Brave Souls Collab Event", "KLab", "Mobile action RPG.", "RPG", "2024", 0m, false, true),
                (333, "Attack on Titan 2: Final Season", "Omega Force", "Action game.", "Action", "2024", 49.99m, false, false),
                (334, "Demon Slayer Hinokami Chronicles DLC", "Ufotable", "Fighting game.", "Fighting", "2024", 24.99m, false, false),
                (335, "Tower of God: New World", "Netmarble", "MMORPG game.", "MMORPG", "2024", 0m, false, true),
                (336, "Solo Leveling: Arise", "Netmarble", "MMORPG game.", "MMORPG", "2024", 0m, false, true),
                (337, "Blue Archive", "Nexon", "Mobile strategy RPG.", "Strategy", "2024", 0m, false, true),
                (338, "Honkai: Star Rail", "HoYoverse", "Turn-based RPG.", "RPG", "2024", 0m, false, true),
                (339, "Genshin Impact: Fontaine Update", "HoYoverse", "Action RPG.", "RPG", "2024", 0m, false, true),
                (340, "Zenless Zone Zero", "HoYoverse", "Action game.", "Action", "2024", 0m, false, true),
                (341, "Wuthering Waves", "Kuro Games", "Action RPG.", "RPG", "2024", 0m, false, true),
                (342, "Tower of Fantasy Collab", "Perfect World", "MMORPG action.", "MMORPG", "2024", 0m, false, true),
                (343, "Lost Ark: Spire Expansion", "Smilegate", "MMORPG expansion.", "MMORPG", "2024", 19.99m, false, false),
                (344, "New World: Aeternum Update", "Amazon Games", "MMORPG expansion.", "MMORPG", "2024", 39.99m, false, false),
                (345, "Final Fantasy XIV: Endwalker Plus", "Square Enix", "MMORPG expansion.", "MMORPG", "2024", 39.99m, false, false),
                (346, "World of Warcraft: The Midnight", "Blizzard", "MMORPG expansion.", "MMORPG", "2025", 49.99m, false, false),
                (347, "Guild Wars 2: Janthir Wilds", "ArenaNet", "MMORPG expansion.", "MMORPG", "2024", 29.99m, false, false),
                (348, "Black Desert Online: Hopthorne", "Pearl Abyss", "MMORPG expansion.", "MMORPG", "2024", 0m, false, true),
                (349, "Elder Scrolls Online: Gold Road Plus", "ZeniMax", "MMORPG expansion.", "MMORPG", "2024", 44.99m, true, false),
                (350, "Teso Housing Update 2024", "ZeniMax", "MMORPG update.", "MMORPG", "2024", 0m, true, false),
                (351, "ESO Murkmire Expansion", "ZeniMax", "MMORPG expansion.", "MMORPG", "2024", 19.99m, true, false),
                (352, "Path of Exile 2: Expansion 1", "Grinding Gear", "Action RPG expansion.", "RPG", "2024", 29.99m, false, false),
                (353, "Diablo IV: Vessel of Hatred", "Blizzard", "Action RPG expansion.", "RPG", "2024", 39.99m, true, false),
                (354, "Lost Ark 2", "Smilegate", "MMORPG game.", "MMORPG", "2025", 39.99m, false, false),
                (355, "Torchlight Infinite", "Echtra Games", "Action RPG.", "RPG", "2024", 0m, false, true),
                (356, "Torchlight IV Deluxe", "Echtra Games", "Action RPG.", "RPG", "2024", 39.99m, true, false),
                (357, "Titan Quest III", "Relic Entertainment", "Action RPG.", "RPG", "2025", 44.99m, false, false),
                (358, "Grim Dawn: The Crucible", "Crate Entertainment", "Action RPG expansion.", "RPG", "2024", 24.99m, false, false),
                (359, "Risk of Rain Returns", "Hopoo Games", "Roguelike shooter.", "Shooter", "2024", 34.99m, true, false),
                (360, "Hades: Echoes of the Titans", "Supergiant Games", "Roguelike action.", "Action", "2024", 29.99m, true, false),
                (361, "Dead Cells: Return to Castlevania", "Motion Twin", "Roguelike action.", "Action", "2024", 29.99m, true, false),
                (362, "Slay the Spire 2", "Mega Crit Games", "Roguelike deck builder.", "Card", "2025", 34.99m, true, false),
                (363, "Monster Train Ultimate", "Shiny Shoe", "Roguelike card game.", "Card", "2024", 24.99m, false, false),
                (364, "Inscryption: Echoes of the Unworthy", "Daniel Mullins", "Roguelike card game.", "Card", "2024", 24.99m, true, false),
                (365, "Hearthstone: Showdown", "Blizzard", "Digital card game.", "Card", "2024", 0m, false, true),
                (366, "Magic Arena: Thunder 2025", "Wizards", "Card game update.", "Card", "2024", 0m, false, true),
                (367, "Legends of Runeterra 2.0", "Riot Games", "Card game update.", "Card", "2024", 0m, false, true),
                (368, "Yu-Gi-Oh! Master Duel Updates", "Konami", "Card game.", "Card", "2024", 0m, false, true),
                (369, "Dragon Age Inquisition Enhanced", "BioWare", "RPG remaster.", "RPG", "2024", 49.99m, true, false),
                (370, "Mass Effect Legendary Plus", "BioWare", "RPG trilogy.", "RPG", "2024", 69.99m, true, false),
                (371, "Knights of the Old Republic Remake", "Aspyr", "Star Wars RPG.", "RPG", "2025", 59.99m, false, false),
                (372, "Jade Empire Remaster", "BioWare", "Asian RPG.", "RPG", "2024", 39.99m, false, false),
                (373, "NieR Replicant 2", "PlatinumGames", "Action game.", "Action", "2025", 59.99m, true, false),
                (374, "Bayonetta Origins Deluxe", "PlatinumGames", "Action game.", "Action", "2024", 69.99m, false, false),
                (375, "Metal Gear Solid: Remake", "Kojima Productions", "Stealth action.", "Action", "2025", 69.99m, true, false),
                (376, "Splinter Cell: Blacklist Enhanced", "Ubisoft", "Stealth action.", "Action", "2024", 49.99m, true, false),
                (377, "Hitman World of Assassination", "IO Interactive", "Stealth game.", "Action", "2024", 69.99m, true, false),
                (378, "Dishonored 3", "Arkane Studios", "Stealth action.", "Action", "2025", 69.99m, true, false),
                (379, "Prey 2", "Arkane Studios", "Sci-fi stealth action.", "Action", "2025", 69.99m, true, false),
                (380, "Thief Reborn", "Eidos Montreal", "Stealth action.", "Action", "2025", 59.99m, false, false),
                (381, "Dragon's Dogma 3", "Capcom", "Action RPG.", "RPG", "2025", 69.99m, true, false),
                (382, "Monster Hunter Wilds Plus", "Capcom", "Action RPG.", "RPG", "2025", 79.99m, true, false),
                (383, "Resident Evil 9", "Capcom", "Horror survival.", "Horror", "2025", 69.99m, true, false),
                (384, "Street Fighter 7", "Capcom", "Fighting game.", "Fighting", "2025", 59.99m, true, false),
                (385, "Devil May Cry 6", "Capcom", "Action game.", "Action", "2025", 69.99m, true, false),
                (386, "Final Fantasy XXXII", "Square Enix", "JRPG game.", "RPG", "2025", 79.99m, true, false),
                (387, "Dragon Quest XIII", "Square Enix", "JRPG game.", "RPG", "2025", 69.99m, true, false),
                (388, "Kingdom Hearts IV", "Square Enix", "Action RPG.", "RPG", "2025", 69.99m, true, false),
                (389, "Chrono Trigger Remaster", "Square Enix", "JRPG classic.", "RPG", "2024", 39.99m, false, false),
                (390, "Deus Ex: Awakening", "Eidos Montreal", "Sci-fi action.", "Action", "2025", 59.99m, true, false),
                (391, "Thief 5", "Eidos Montreal", "Stealth action.", "Action", "2025", 59.99m, true, false),
                (392, "Shadow of the Tomb Raider 2", "Crystal Dynamics", "Action adventure.", "Adventure", "2025", 69.99m, true, false),
                (393, "Lara Croft and the Guardian of Light 2", "Crystal Dynamics", "Action puzzle.", "Puzzle", "2025", 39.99m, false, false),
                (394, "Just Cause 5", "Avalanche Studios", "Action adventure.", "Adventure", "2025", 69.99m, true, false),
                (395, "Mad Max: Fury Reborn", "Avalanche Studios", "Action racing.", "Racing", "2025", 59.99m, false, false),
                (396, "RAGE 3", "id Software", "FPS action.", "FPS", "2025", 69.99m, true, false),
                (397, "Doom Eternal 2", "id Software", "FPS action.", "FPS", "2025", 69.99m, true, false),
                (398, "Quake Champions 2025", "id Software", "FPS multiplayer.", "FPS", "2025", 59.99m, true, false),
                (399, "Wolfenstein: New Order Remaster", "Machine Games", "FPS action.", "FPS", "2024", 49.99m, false, false),
                (400, "Gears 6", "The Coalition", "Cover shooter.", "Shooter", "2025", 69.99m, true, false),
                (401, "Halo Infinite 2", "343 Industries", "FPS action.", "FPS", "2025", 69.99m, true, false),
                (402, "Forza Motorsport 2026", "Turn 10", "Racing sim.", "Racing", "2025", 69.99m, true, false),
                (403, "Forza Horizon 6", "Playground Games", "Racing game.", "Racing", "2025", 69.99m, true, false),
                (404, "Flight Simulator 2025", "Asobo Studio", "Flight sim.", "Simulation", "2024", 59.99m, false, false),
                (405, "Psychonauts 3", "Double Fine", "Adventure game.", "Adventure", "2025", 49.99m, true, false),
                (406, "Broken Age 2", "Double Fine", "Adventure game.", "Adventure", "2025", 29.99m, false, false),
                (407, "Brutal Legend 2", "Double Fine", "Action adventure.", "Action", "2025", 49.99m, false, false),
                (408, "Stardew Valley 1.7 Ultra", "ConcernedApe", "Farming sim.", "Simulation", "2024", 14.99m, false, false),
                (409, "Terraria 2", "Re-Logic", "Sandbox adventure.", "Adventure", "2025", 29.99m, true, false),
                (410, "Rimworld 2", "Ludeon Studios", "Colony sim.", "Simulation", "2025", 39.99m, false, false),
                (411, "Dwarf Fortress Enhanced", "Toady One", "Roguelike sim.", "Simulation", "2024", 19.99m, false, false),
                (412, "Cities Skylines 3", "Colossal Order", "City builder.", "Simulation", "2025", 59.99m, true, false),
                (413, "Sim City Reborn", "Maxis", "City builder.", "Simulation", "2025", 59.99m, true, false),
                (414, "The Sims 5 Deluxe", "Maxis", "Life sim.", "Simulation", "2024", 79.99m, true, false),
                (415, "Crusader Kings IV", "Paradox", "Grand strategy.", "Strategy", "2025", 49.99m, true, false),
                (416, "Europa Universalis VI", "Paradox", "Grand strategy.", "Strategy", "2025", 49.99m, true, false),
                (417, "Hearts of Iron V", "Paradox", "Grand strategy.", "Strategy", "2025", 49.99m, true, false),
                (418, "Stellaris 2", "Paradox", "Space strategy.", "Strategy", "2025", 49.99m, true, false),
                (419, "Total War: Medieval IV", "Creative Assembly", "Strategy game.", "Strategy", "2025", 69.99m, true, false),
                (420, "StarCraft III", "Blizzard", "RTS game.", "Strategy", "2025", 59.99m, true, false),
                (421, "Warcraft 4", "Blizzard", "RTS game.", "Strategy", "2025", 59.99m, true, false),
                (422, "Diablo 5", "Blizzard", "Action RPG.", "RPG", "2025", 69.99m, true, false),
                (423, "Overwatch 3", "Blizzard", "Shooter game.", "Shooter", "2025", 69.99m, true, false),
                (424, "World of Warcraft: Final Expansion", "Blizzard", "MMORPG.", "RPG", "2025", 59.99m, true, false),
                (425, "Valorant 2.0", "Riot Games", "Tactical shooter.", "Shooter", "2025", 0m, false, true),
                (426, "League of Legends 2025", "Riot Games", "MOBA game.", "Strategy", "2025", 0m, false, true),
                (427, "Apex Legends Reborn", "Respawn", "Battle royale.", "Shooter", "2025", 0m, false, true),
                (428, "PUBG: New Horizons", "Krafton", "Battle royale.", "Shooter", "2025", 0m, false, true),
                (429, "Fortnite 2025 Season", "Epic Games", "Battle royale.", "Shooter", "2025", 0m, false, true),
                (430, "Call of Duty: Black Ops 7", "Infinity Ward", "FPS game.", "FPS", "2025", 69.99m, true, false),
                (431, "Call of Duty: Modern Warfare 4", "Infinity Ward", "FPS game.", "FPS", "2025", 69.99m, true, false),
                (432, "Destiny 3", "Bungie", "Shooter RPG.", "Shooter", "2025", 69.99m, true, false),
                (433, "The Division 3", "Massive Entertainment", "Shooter RPG.", "Shooter", "2025", 69.99m, true, false),
                (434, "Rainbow Six Siege 2027", "Ubisoft", "Tactical shooter.", "Shooter", "2025", 59.99m, true, false),
                (435, "Splinter Cell: Blacklist 2", "Ubisoft", "Stealth action.", "Action", "2025", 59.99m, true, false),
                (436, "Far Cry 7", "Ubisoft", "Action adventure.", "Adventure", "2025", 69.99m, true, false),
                (437, "Assassin's Creed Mirage 2", "Ubisoft", "Action adventure.", "Adventure", "2025", 69.99m, true, false),
                (438, "Watch Dogs 4", "Ubisoft", "Hacker action.", "Action", "2025", 69.99m, true, false),
                (439, "Prince of Persia: Sands Reborn", "Ubisoft", "Action adventure.", "Adventure", "2025", 59.99m, true, false),
                (440, "Beyond Good and Evil 2", "Ubisoft", "Action adventure.", "Adventure", "2025", 69.99m, false, false),
                (441, "Rayman Legends 2", "Ubisoft", "Platformer game.", "Platformer", "2025", 39.99m, false, false),
                (442, "Just Dance 2026", "Ubisoft", "Rhythm game.", "Puzzle", "2025", 59.99m, false, false),
                (443, "Rocksmith 3", "Ubisoft", "Music game.", "Puzzle", "2025", 79.99m, false, false),
                (444, "GTA 7", "Rockstar Games", "Action adventure.", "Adventure", "2026", 69.99m, true, false),
                (445, "Red Dead Redemption 3", "Rockstar Games", "Western action.", "Action", "2025", 69.99m, true, false),
                (446, "Bully 2", "Rockstar Games", "Adventure game.", "Adventure", "2025", 59.99m, false, false),
                (447, "Max Payne 4", "Remedy Entertainment", "Noir action.", "Action", "2025", 59.99m, true, false),
                (448, "Alan Wake 3", "Remedy Entertainment", "Horror action.", "Horror", "2025", 69.99m, true, false),
                (449, "Control 2", "Remedy Entertainment", "Action adventure.", "Adventure", "2025", 69.99m, true, false),
                (450, "Death Note: Kill or Die", "Bandai Namco", "Action game.", "Action", "2025", 49.99m, false, false),
                (451, "Tekken 9", "Bandai Namco", "Fighting game.", "Fighting", "2025", 59.99m, true, false),
                (452, "Pac-Man World 5", "Bandai Namco", "Platformer game.", "Platformer", "2025", 39.99m, false, false),
                (453, "Dark Souls IV", "FromSoftware", "Action RPG.", "RPG", "2025", 69.99m, true, false),
                (454, "Bloodborne 2", "FromSoftware", "Action RPG.", "RPG", "2025", 69.99m, true, false),
                (455, "Sekiro 2: Shadows Reborn", "FromSoftware", "Action RPG.", "RPG", "2025", 69.99m, true, false),
                (456, "Elden Ring 2", "FromSoftware", "Action RPG.", "RPG", "2026", 69.99m, true, false),
                (457, "Hollow Knight: Silksong 2", "Team Cherry", "Metroidvania.", "Adventure", "2025", 29.99m, false, false),
                (458, "Celeste 2", "Maddy Makes Games", "Platformer game.", "Platformer", "2025", 24.99m, false, false),
                (459, "Shovel Knight Dig 2", "Yacht Club", "Action game.", "Action", "2024", 24.99m, false, false),
                (460, "Mega Man 12", "Capcom", "Platformer game.", "Platformer", "2025", 29.99m, false, false),
                (461, "Castlevania: Lords of Shadow 3", "Mercury Steam", "Action adventure.", "Adventure", "2025", 59.99m, true, false),
                (462, "Metroid Prime 5", "Retro Studios", "FPS adventure.", "Adventure", "2025", 59.99m, true, false),
                (463, "Portal 3", "Valve", "Puzzle FPS.", "Puzzle", "2025", 49.99m, true, false),
                (464, "Half-Life 3", "Valve", "FPS action.", "FPS", "2025", 69.99m, true, false),
                (465, "Left 4 Dead 3", "Valve", "Zombie shooter.", "Shooter", "2025", 29.99m, true, false),
                (466, "Team Fortress 3", "Valve", "Team shooter.", "Shooter", "2025", 0m, false, true),
                (467, "Counter-Strike 3", "Valve", "Tactical shooter.", "Shooter", "2025", 0m, false, true),
                (468, "Dota 3", "Valve", "MOBA game.", "Strategy", "2025", 0m, false, true),
                (469, "Artifact 2", "Valve", "Card game.", "Card", "2025", 29.99m, false, false),
                (470, "Baldur's Gate 4", "Larian", "RPG game.", "RPG", "2026", 69.99m, true, false),
                (471, "Divinity Original Sin 3", "Larian", "RPG game.", "RPG", "2025", 59.99m, true, false),
                (472, "The Outer Worlds 2", "Obsidian", "Action RPG.", "RPG", "2025", 69.99m, true, false),
                (473, "Pillars of Eternity 3", "Obsidian", "RPG game.", "RPG", "2025", 49.99m, true, false),
                (475, "Starfield: Nova Visions", "Bethesda", "Sci-fi RPG.", "RPG", "2025", 69.99m, true, false),
                (476, "The Elder Scrolls VII: Redguard", "Bethesda", "Fantasy RPG.", "RPG", "2026", 69.99m, true, false),
                (477, "Fallout 5", "Bethesda", "Post-apocalyptic.", "RPG", "2026", 69.99m, true, false),
                (478, "Doom: The Dark Dimension", "id Software", "FPS action.", "FPS", "2025", 69.99m, true, false),
                (479, "Wolfenstein III", "Machine Games", "FPS action.", "FPS", "2025", 69.99m, true, false),
                (480, "Dishonored Reborn", "Arkane Studios", "Stealth action.", "Action", "2025", 59.99m, true, false),
                (481, "Prey Echoes", "Arkane Studios", "Sci-fi stealth action.", "Action", "2025", 69.99m, true, false),
                (482, "Redfall Rising", "Arkane Studios", "Co-op action.", "Action", "2025", 69.99m, true, false),
                (483, "Avengers: Galactic Strike", "Marvel Games", "Action adventure.", "Adventure", "2025", 69.99m, true, false),
                (484, "Perfect Dark: Reborn", "The Initiative", "Stealth action.", "Action", "2025", 59.99m, true, false),
                (485, "Dragon's Dogma 3", "Capcom", "Action RPG.", "RPG", "2025", 69.99m, true, false),
                (486, "Monster Hunter Wilds Plus", "Capcom", "Action RPG.", "RPG", "2025", 79.99m, true, false),
                (487, "Resident Evil 9", "Capcom", "Horror survival.", "Horror", "2025", 69.99m, true, false),
                (488, "Witcher 4", "CD Projekt Red", "Action RPG.", "RPG", "2026", 69.99m, true, false),
                (489, "Cyberpunk 2088", "CD Projekt Red", "Sci-fi RPG.", "RPG", "2025", 69.99m, true, false),
                (490, "Baldur's Gate 4", "Larian", "Fantasy RPG.", "RPG", "2026", 69.99m, true, false),
                (491, "Starfield 2", "Bethesda", "Sci-fi RPG.", "RPG", "2026", 79.99m, true, false),
                (492, "Fallout 5", "Bethesda", "Post-apocalyptic RPG.", "RPG", "2026", 69.99m, true, false),
                (493, "Dragon Age: Next Evolution", "BioWare", "Fantasy RPG.", "RPG", "2025", 69.99m, true, false),
                (494, "Mass Effect Legendary Plus", "BioWare", "Sci-fi RPG.", "RPG", "2025", 69.99m, true, false)
            };

            foreach (var game in additionalBatch)
            {
                if (games.Count >= 584) break;
                
                games.Add(new Models.Game
                {
                    Id = game.Id,
                    Title = game.Title,
                    Developer = game.Developer,
                    Description = game.Description,
                    Genre = game.Genre,
                    ReleaseDate = game.ReleaseDate,
                    CoverImagePath = "",
                    Price = game.Price,
                    AvailableOnGamePass = game.GamePass,
                    MicrosoftStoreUrl = $"https://www.microsoft.com/store/apps/{game.Title.Replace(" ", "").Replace(":", "")}",
                    GamePassUrl = "https://www.xbox.com/en-US/game-pass",
                    IsFree = game.IsFree,
                    Currency = "USD",
                    InstallPath = $"C:\\Program Files\\Games\\{game.Title.Replace(" ", "").Replace(":", "")}\\game.exe",
                    IsInstalled = false
                });
            }

            // Fill remaining slots up to 584 with placeholders if needed
            while (games.Count < 584)
            {
                currentId++;
                int genreIndex = (currentId - 1) % 8;
                string[] genres = { "Action", "RPG", "Strategy", "Racing", "Sports", "Puzzle", "Simulation", "Adventure" };
                string[] developers = { "Microsoft Studios", "Third Party Dev", "Indie Studio", "Major Publisher", "Game Creators" };

                games.Add(new Models.Game
                {
                    Id = currentId,
                    Title = $"Game {currentId}",
                    Developer = developers[(currentId - 1) % developers.Length],
                    Description = $"An exciting {genres[genreIndex]} game.",
                    Genre = genres[genreIndex],
                    ReleaseDate = "2024",
                    CoverImagePath = "",
                    Price = 29.99m,
                    AvailableOnGamePass = currentId % 2 == 0,
                    MicrosoftStoreUrl = $"https://www.microsoft.com/store/apps/Game{currentId}",
                    GamePassUrl = "https://www.xbox.com/en-US/game-pass",
                    IsFree = currentId % 10 == 0,
                    Currency = "USD",
                    InstallPath = $"C:\\Program Files\\Games\\Game{currentId}\\Game{currentId}.exe",
                    IsInstalled = false
                });
            }
        }

        // Legacy games - no longer used but kept for reference
        // The 594-game catalog is now generated dynamically in GenerateRemainingGames()
    }
}



