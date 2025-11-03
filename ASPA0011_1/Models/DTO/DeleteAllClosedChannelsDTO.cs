using System.Text.Json.Serialization;

namespace ASPA0011_1.Models.DTO
{
    public class DeleteAllClosedChannelsDTO
    {
        public string command { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public ChannelServiceLibary.State? State { get; set; }
    }
}
