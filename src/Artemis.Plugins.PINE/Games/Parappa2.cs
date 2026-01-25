namespace Artemis.Plugins.PINE
{
    public class Parappa2 : IGameReader
    {
        private readonly PineClient _pine;
        private readonly PineDataModel _root;

        private const uint RankAddress = 0x0018931C;
        private const uint PlayStateAddress = 0x00189318;

        public Parappa2(PineClient pine, PineDataModel root)
        {
            _pine = pine;
            _root = root;
        }

        public void Update()
        {
            byte rawPlay = _pine.Read8(PlayStateAddress);
            _root.Parappa2.IsPlaying = rawPlay == 0x04;

            if (!_root.Parappa2.IsPlaying)
            {
                _root.Parappa2.Rank = Parappa2Rank.NotPlaying;
                return;
            }

            byte rawRank = _pine.Read8(RankAddress);
            _root.Parappa2.Rank = (Parappa2Rank)rawRank;
        }
    }

    public class Parappa2Model
    {
        public bool IsPlaying { get; set; } = false;
        public Parappa2Rank Rank { get; set; } = Parappa2Rank.NotPlaying;
    }

    public enum Parappa2Rank
    {
        NotPlaying = -1,

        Cool = 0,
        CoolToGood = 1,
        GoodToCool = 2,
        Good = 3,
        GoodToBad = 4,
        BadToGood = 5,
        Bad = 6,
        BadToAwful = 7,
        AwfulToBad = 8,
        Awful = 9,
        AwfulToLose = 10,
        LoseToAwful = 11,
        Lose = 12
    }
}