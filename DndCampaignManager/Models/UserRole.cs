// Steven Shryock
// COP4813 Web Application Programming - MyApp Prototype: DnD Campaign Manager
// December 2026

using Microsoft.AspNetCore.Http;

namespace DndCampaignManager.Models
{
    // fake sign in for now
    public static class UserRole
    {
        private const string Key = "role";
        public const int PlayerCharacterId = 3;   // Pip

        public static bool IsDm(this ISession session) =>
            session.GetString(Key) != "Player";

        public static void ToggleRole(this ISession session) =>
            session.SetString(Key, session.IsDm() ? "Player" : "DM");
    }
}
