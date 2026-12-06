using System;
using System.Collections.Generic;
using ThuumLauncher.Models;

namespace ThuumLauncher.Data
{
    public static class GameDatabase
    {
        public static List<Game> GetAllGames()
        {
            return new List<Game>
            {
                // Elder Scrolls Series
                new Game { Id = 1, Title = "The Elder Scrolls: Arena", Developer = "Bethesda Softworks", Description = "The original Elder Scrolls game.", Genre = "RPG", ReleaseDate = "1994", Price = 9.99m, AvailableOnGamePass = false },
                new Game { Id = 2, Title = "The Elder Scrolls II: Daggerfall", Developer = "Bethesda Softworks", Description = "Journey through Daggerfall.", Genre = "RPG", ReleaseDate = "1996", Price = 9.99m, AvailableOnGamePass = false },
                new Game { Id = 3, Title = "The Elder Scrolls III: Morrowind", Developer = "Bethesda Softworks", Description = "Explore Morrowind.", Genre = "RPG", ReleaseDate = "2002", Price = 9.99m, AvailableOnGamePass = false },
                new Game { Id = 4, Title = "The Elder Scrolls IV: Oblivion", Developer = "Bethesda Game Studios", Description = "Experience Oblivion.", Genre = "RPG", ReleaseDate = "2006", Price = 19.99m, AvailableOnGamePass = true },
                new Game { Id = 5, Title = "The Elder Scrolls V: Skyrim", Developer = "Bethesda Game Studios", Description = "Become the Dragonborn.", Genre = "RPG", ReleaseDate = "2011", Price = 59.99m, AvailableOnGamePass = true },
                new Game { Id = 6, Title = "The Elder Scrolls Online", Developer = "ZeniMax Online Studios", Description = "MMORPG in the Elder Scrolls universe.", Genre = "MMORPG", ReleaseDate = "2014", Price = 19.99m, AvailableOnGamePass = true },

                // Fallout Series
                new Game { Id = 7, Title = "Fallout", Developer = "Interplay Productions", Description = "Post-apocalyptic RPG.", Genre = "RPG", ReleaseDate = "1997", Price = 9.99m, AvailableOnGamePass = false },
                new Game { Id = 8, Title = "Fallout 2", Developer = "Interplay Productions", Description = "Post-apocalyptic sequel.", Genre = "RPG", ReleaseDate = "1998", Price = 9.99m, AvailableOnGamePass = false },
                new Game { Id = 9, Title = "Fallout 3", Developer = "Bethesda Game Studios", Description = "Post-nuclear Washington D.C.", Genre = "RPG", ReleaseDate = "2008", Price = 19.99m, AvailableOnGamePass = true, CoverImagePath = "StoreImages/Fallout_3.jpg" },
                new Game { Id = 10, Title = "Fallout: New Vegas", Developer = "Obsidian Entertainment", Description = "Post-apocalyptic Mojave.", Genre = "RPG", ReleaseDate = "2010", Price = 19.99m, AvailableOnGamePass = true },
                new Game { Id = 11, Title = "Fallout 4", Developer = "Bethesda Game Studios", Description = "Survive post-apocalyptic Boston.", Genre = "RPG", ReleaseDate = "2015", Price = 59.99m, AvailableOnGamePass = true },
                new Game { Id = 12, Title = "Fallout 76", Developer = "Bethesda Game Studios", Description = "Multiplayer post-apocalyptic game.", Genre = "RPG", ReleaseDate = "2018", Price = 29.99m, AvailableOnGamePass = true },

                // Halo Series
                new Game { Id = 13, Title = "Halo: Combat Evolved", Developer = "Bungie", Description = "Epic sci-fi FPS.", Genre = "FPS", ReleaseDate = "2001", Price = 49.99m, AvailableOnGamePass = true },
                new Game { Id = 14, Title = "Halo 2", Developer = "Bungie", Description = "Iconic FPS multiplayer.", Genre = "FPS", ReleaseDate = "2004", Price = 49.99m, AvailableOnGamePass = true },
                new Game { Id = 15, Title = "Halo 3", Developer = "Bungie", Description = "Epic FPS conclusion.", Genre = "FPS", ReleaseDate = "2007", Price = 59.99m, AvailableOnGamePass = true },
                new Game { Id = 16, Title = "Halo: Reach", Developer = "Bungie", Description = "Prequel FPS adventure.", Genre = "FPS", ReleaseDate = "2010", Price = 59.99m, AvailableOnGamePass = true },
                new Game { Id = 17, Title = "Halo 4", Developer = "343 Industries", Description = "FPS continuation.", Genre = "FPS", ReleaseDate = "2012", Price = 59.99m, AvailableOnGamePass = true },
                new Game { Id = 18, Title = "Halo 5: Guardians", Developer = "343 Industries", Description = "Modern FPS action.", Genre = "FPS", ReleaseDate = "2015", Price = 59.99m, AvailableOnGamePass = true },
                new Game { Id = 19, Title = "Halo Infinite", Developer = "343 Industries", Description = "Latest Halo adventure.", Genre = "FPS", ReleaseDate = "2021", Price = 0m, AvailableOnGamePass = true },
                new Game { Id = 20, Title = "Halo: The Master Chief Collection", Developer = "343 Industries", Description = "All classic Halo games.", Genre = "FPS", ReleaseDate = "2014", Price = 59.99m, AvailableOnGamePass = true },

                // Forza Series
                new Game { Id = 21, Title = "Forza Motorsport", Developer = "Turn 10 Studios", Description = "Realistic racing simulation.", Genre = "Racing", ReleaseDate = "2005", Price = 49.99m, AvailableOnGamePass = true },
                new Game { Id = 22, Title = "Forza Motorsport 2", Developer = "Turn 10 Studios", Description = "Advanced racing sim.", Genre = "Racing", ReleaseDate = "2007", Price = 59.99m, AvailableOnGamePass = true },
                new Game { Id = 23, Title = "Forza Motorsport 3", Developer = "Turn 10 Studios", Description = "Next-gen racing.", Genre = "Racing", ReleaseDate = "2009", Price = 59.99m, AvailableOnGamePass = true },
                new Game { Id = 24, Title = "Forza Motorsport 4", Developer = "Turn 10 Studios", Description = "Ultimate racing experience.", Genre = "Racing", ReleaseDate = "2011", Price = 59.99m, AvailableOnGamePass = true },
                new Game { Id = 25, Title = "Forza Motorsport 5", Developer = "Turn 10 Studios", Description = "Next-gen racing sim.", Genre = "Racing", ReleaseDate = "2013", Price = 59.99m, AvailableOnGamePass = true },
                new Game { Id = 26, Title = "Forza Motorsport 6", Developer = "Turn 10 Studios", Description = "Advanced motorsport sim.", Genre = "Racing", ReleaseDate = "2015", Price = 59.99m, AvailableOnGamePass = true },
                new Game { Id = 27, Title = "Forza Motorsport 7", Developer = "Turn 10 Studios", Description = "Ultimate racing collection.", Genre = "Racing", ReleaseDate = "2017", Price = 59.99m, AvailableOnGamePass = true },
                new Game { Id = 28, Title = "Forza Motorsport", Developer = "Turn 10 Studios", Description = "Modern racing sim.", Genre = "Racing", ReleaseDate = "2023", Price = 69.99m, AvailableOnGamePass = true },

                // Forza Horizon Series
                new Game { Id = 29, Title = "Forza Horizon", Developer = "Playground Games", Description = "Open-world racing.", Genre = "Racing", ReleaseDate = "2012", Price = 59.99m, AvailableOnGamePass = true },
                new Game { Id = 30, Title = "Forza Horizon 2", Developer = "Playground Games", Description = "European racing adventure.", Genre = "Racing", ReleaseDate = "2014", Price = 59.99m, AvailableOnGamePass = true },
                new Game { Id = 31, Title = "Forza Horizon 3", Developer = "Playground Games", Description = "Australian racing exploration.", Genre = "Racing", ReleaseDate = "2016", Price = 69.99m, AvailableOnGamePass = true },
                new Game { Id = 32, Title = "Forza Horizon 4", Developer = "Playground Games", Description = "British racing adventure.", Genre = "Racing", ReleaseDate = "2018", Price = 69.99m, AvailableOnGamePass = true },
                new Game { Id = 33, Title = "Forza Horizon 5", Developer = "Playground Games", Description = "Mexican racing exploration.", Genre = "Racing", ReleaseDate = "2021", Price = 69.99m, AvailableOnGamePass = true },

                // Gears Series
                new Game { Id = 34, Title = "Gears of War", Developer = "Epic Games", Description = "Cover-based action shooter.", Genre = "Action", ReleaseDate = "2006", Price = 59.99m, AvailableOnGamePass = true },
                new Game { Id = 35, Title = "Gears of War 2", Developer = "Epic Games", Description = "Intense action sequel.", Genre = "Action", ReleaseDate = "2008", Price = 59.99m, AvailableOnGamePass = true },
                new Game { Id = 36, Title = "Gears of War 3", Developer = "Epic Games", Description = "Epic action conclusion.", Genre = "Action", ReleaseDate = "2011", Price = 59.99m, AvailableOnGamePass = true },
                new Game { Id = 37, Title = "Gears of War 4", Developer = "The Coalition", Description = "New action adventure.", Genre = "Action", ReleaseDate = "2016", Price = 59.99m, AvailableOnGamePass = true },
                new Game { Id = 38, Title = "Gears 5", Developer = "The Coalition", Description = "Modern action gameplay.", Genre = "Action", ReleaseDate = "2019", Price = 59.99m, AvailableOnGamePass = true },

                // DOOM Series
                new Game { Id = 39, Title = "DOOM", Developer = "id Software", Description = "Classic FPS action.", Genre = "FPS", ReleaseDate = "1993", Price = 9.99m, AvailableOnGamePass = false },
                new Game { Id = 40, Title = "DOOM II", Developer = "id Software", Description = "Iconic FPS continuation.", Genre = "FPS", ReleaseDate = "1994", Price = 9.99m, AvailableOnGamePass = false },
                new Game { Id = 41, Title = "DOOM 3", Developer = "id Software", Description = "Horror FPS reboot.", Genre = "FPS", ReleaseDate = "2004", Price = 19.99m, AvailableOnGamePass = false },
                new Game { Id = 42, Title = "DOOM (2016)", Developer = "id Software", Description = "Modern DOOM reboot.", Genre = "FPS", ReleaseDate = "2016", Price = 59.99m, AvailableOnGamePass = true },
                new Game { Id = 43, Title = "DOOM Eternal", Developer = "id Software", Description = "Fast-paced FPS action.", Genre = "FPS", ReleaseDate = "2020", Price = 59.99m, AvailableOnGamePass = true },

                // Minecraft
                new Game { Id = 44, Title = "Minecraft", Developer = "Mojang Studios", Description = "Creative sandbox game.", Genre = "Sandbox", ReleaseDate = "2011", Price = 29.99m, AvailableOnGamePass = true },

                // Other Microsoft/Xbox Studios Games
                new Game { Id = 45, Title = "Sea of Thieves", Developer = "Rare", Description = "Pirate adventure game.", Genre = "Adventure", ReleaseDate = "2018", Price = 29.99m, AvailableOnGamePass = true },
                new Game { Id = 46, Title = "Grounded", Developer = "Obsidian Entertainment", Description = "Survival game in a backyard.", Genre = "Survival", ReleaseDate = "2022", Price = 39.99m, AvailableOnGamePass = true },
                new Game { Id = 47, Title = "Psychonauts 2", Developer = "Double Fine Productions", Description = "Quirky adventure game.", Genre = "Adventure", ReleaseDate = "2021", Price = 29.99m, AvailableOnGamePass = true },
                new Game { Id = 48, Title = "State of Decay 2", Developer = "Undead Labs", Description = "Zombie survival game.", Genre = "Survival", ReleaseDate = "2018", Price = 29.99m, AvailableOnGamePass = true },
                new Game { Id = 49, Title = "The Outer Worlds", Developer = "Obsidian Entertainment", Description = "Sci-fi RPG adventure.", Genre = "RPG", ReleaseDate = "2019", Price = 29.99m, AvailableOnGamePass = true },
                new Game { Id = 50, Title = "Starfield", Developer = "Bethesda Game Studios", Description = "Space exploration RPG.", Genre = "RPG", ReleaseDate = "2023", Price = 69.99m, AvailableOnGamePass = true },

                // Additional Popular PC Games (continuing to 584)
                new Game { Id = 51, Title = "The Witcher 3: Wild Hunt", Developer = "CD Projekt Red", Description = "Fantasy RPG adventure.", Genre = "RPG", ReleaseDate = "2015", Price = 49.99m, AvailableOnGamePass = false },
                new Game { Id = 52, Title = "Cyberpunk 2077", Developer = "CD Projekt Red", Description = "Futuristic RPG experience.", Genre = "RPG", ReleaseDate = "2020", Price = 59.99m, AvailableOnGamePass = false },
                new Game { Id = 53, Title = "Elden Ring", Developer = "FromSoftware", Description = "Action RPG adventure.", Genre = "RPG", ReleaseDate = "2022", Price = 59.99m, AvailableOnGamePass = false },
                new Game { Id = 54, Title = "Dark Souls", Developer = "FromSoftware", Description = "Challenging action RPG.", Genre = "RPG", ReleaseDate = "2011", Price = 39.99m, AvailableOnGamePass = false },
                new Game { Id = 55, Title = "Dark Souls 2", Developer = "FromSoftware", Description = "Dark action RPG sequel.", Genre = "RPG", ReleaseDate = "2014", Price = 39.99m, AvailableOnGamePass = false },
                new Game { Id = 56, Title = "Dark Souls 3", Developer = "FromSoftware", Description = "Final Dark Souls adventure.", Genre = "RPG", ReleaseDate = "2016", Price = 59.99m, AvailableOnGamePass = false },
                new Game { Id = 57, Title = "Bloodborne", Developer = "FromSoftware", Description = "Gothic action RPG.", Genre = "RPG", ReleaseDate = "2015", Price = 59.99m, AvailableOnGamePass = false },
                new Game { Id = 58, Title = "Sekiro: Shadows Die Twice", Developer = "FromSoftware", Description = "Action adventure challenge.", Genre = "Action", ReleaseDate = "2019", Price = 59.99m, AvailableOnGamePass = false },
                new Game { Id = 59, Title = "Monster Hunter: World", Developer = "Capcom", Description = "Co-op hunting adventure.", Genre = "Action", ReleaseDate = "2018", Price = 49.99m, AvailableOnGamePass = false },
                new Game { Id = 60, Title = "Monster Hunter Rise", Developer = "Capcom", Description = "Monster hunting game.", Genre = "Action", ReleaseDate = "2021", Price = 39.99m, AvailableOnGamePass = false }
            };
        }
    }
}
