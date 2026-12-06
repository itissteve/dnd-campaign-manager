// Steven Shryock
// COP4813 Web Application Programming - MyApp Prototype: DnD Campaign Manager
// December 2026

namespace DndCampaignManager.Models.Data
{
    // in-memory data, resets on restart
    public static class CampaignData
    {
        public static List<Campaign> Campaigns { get; } = new()
        {
            new Campaign { CampaignId = 1, Name = "The Sunken Crown", NextGame = new DateTime(2026, 12, 11) }
        };

        public static List<Character> Characters { get; } = new()
        {
            new Character { CharacterId = 1, CampaignId = 1, Name = "Bram Ashford", Player = "Player 1", Class = "Fighter", Level = 5 },
            new Character { CharacterId = 2, CampaignId = 1, Name = "Lyra Vell", Player = "Player 2", Class = "Wizard", Level = 5 },
            new Character { CharacterId = 3, CampaignId = 1, Name = "Pip Underbough", Player = "Player 3", Class = "Rogue", Level = 5 },
            new Character { CharacterId = 4, CampaignId = 1, Name = "Sister Maren", Player = "Player 4", Class = "Cleric", Level = 5 }
        };

        public static List<Npc> Npcs { get; } = new()
        {
            new Npc
            {
                NpcId = 1, CampaignId = 1, Name = "Old Wren", Role = "Lighthouse keeper", Location = "Greyhollow Point",
                Notes = "Runs the lighthouse alone and has for a long time. Gave the party a brass key and asked them not to open the lower door after dark. Got quiet when anyone brought up the docks.",
                DmNotes = "She sank the crown herself to keep her brother from selling it. The key opens the vault, not the cellar."
            },
            new Npc
            {
                NpcId = 2, CampaignId = 1, Name = "Captain Ilsa Varr", Role = "Harbor guard", Location = "Port Ellery",
                Notes = "Captain of the harbor watch. Fair but tired of adventurers causing trouble on her docks.",
                DmNotes = "Owes Mott money. Will look the other way once."
            },
            new Npc
            {
                NpcId = 3, CampaignId = 1, Name = "Mott", Role = "Fence", Location = "Port Ellery",
                Notes = "Buys and sells things nobody asks questions about. Works out of the back of a net shop."
            },
            new Npc
            {
                NpcId = 4, CampaignId = 1, Name = "The Hooded Figure", Role = "Unknown", Location = "Greyhollow Point", Status = "Unknown",
                Notes = "Seen watching the party from the rocks below the lighthouse.",
                DmNotes = "Wren's brother. The party finds out at the docks.",
                IsHidden = true
            }
        };

        public static List<GameSession> Sessions { get; } = new()
        {
            new GameSession
            {
                GameSessionId = 1, CampaignId = 1, Number = 11, DatePlayed = new DateTime(2026, 10, 16), Title = "Fish and Fences",
                Summary = "Sold the silver from the shipwreck to Mott at the net shop. He paid less than half what it was worth but gave the party a name: someone at the lighthouse knows where the crown went.",
                NpcIds = new() { 3 }, CharacterIds = new() { 1, 2, 3, 4 }
            },
            new GameSession
            {
                GameSessionId = 2, CampaignId = 1, Number = 12, DatePlayed = new DateTime(2026, 10, 23), Title = "Trouble at the Harbor",
                Summary = "Bram started a fight on the docks and the harbor watch showed up. Captain Varr let the party go with a warning and told them the road to Greyhollow Point.",
                DmNotes = "Varr was going to arrest them until Pip mentioned Mott.",
                NpcIds = new() { 2 }, CharacterIds = new() { 1, 3, 4 }
            },
            new GameSession
            {
                GameSessionId = 3, CampaignId = 1, Number = 13, DatePlayed = new DateTime(2026, 10, 30), Title = "The Lighthouse",
                Summary = "The party reached the lighthouse at Greyhollow Point and met the keeper, Old Wren. She gave them a brass key and warned them not to open the lower door after dark. On the way out Pip spotted someone in a hood watching from the rocks.",
                DmNotes = "The hooded figure followed them back to town.",
                NpcIds = new() { 1, 4 }, CharacterIds = new() { 1, 2, 3 }
            }
        };

        public static List<Npc> VisibleNpcs(bool isDm) =>
            Npcs.Where(n => isDm || !n.IsHidden).ToList();

        public static int NextSessionId() => Sessions.Max(s => s.GameSessionId) + 1;
        public static int NextNpcId() => Npcs.Max(n => n.NpcId) + 1;
    }
}
