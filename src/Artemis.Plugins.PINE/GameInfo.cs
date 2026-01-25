namespace Artemis.Plugins.PINE
{
    public static class GameInfo
    {
        public const string Parappa2 = "SCUS-97167";

        public static string GetGameName(string gameId)
        {
            return gameId switch
            {
                Parappa2 => "PaRappa the Rapper 2",
                _ => "Unknown Game"
            };
        }

        public static IGameReader? CreateReader(string gameId, PineClient pine, PineDataModel model)
        {
            return gameId switch
            {
                Parappa2 => new Parappa2(pine, model),
                _ => null
            };
        }
    }
}