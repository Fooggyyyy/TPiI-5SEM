using System.Text.Json.Serialization;

namespace ASPA0011_1.Models.DTO
{
    public class AddChannelRequestDTO
    {
        public string? Command { get; set; }
        public string? Name { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public ChannelServiceLibary.State State { get; set; }
        public string Description { get; set; }
    }
}
