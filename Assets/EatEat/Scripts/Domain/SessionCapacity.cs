namespace EatEat.Domain
{
    public static class SessionCapacity
    {
        public const int MaxPlayers = 4;

        public static bool CanJoin(int occupiedSlots)
        {
            return occupiedSlots >= 0 && occupiedSlots < MaxPlayers;
        }
    }
}
