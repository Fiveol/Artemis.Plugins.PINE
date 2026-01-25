using Artemis.Core.Modules;

namespace Artemis.Plugins.PINE
{
    public class PineDataModel : DataModel
    {
        public string GameId { get; set; } = string.Empty;
        public string GameName { get; set; } = string.Empty;

        public Parappa2Model Parappa2 { get; set; } = new();
    }
}