using System.Text.Json.Serialization;

namespace ASPA0011_1.Models.DTO
{
    public class UpdateChannelRequestDTO
    {
        public string? Command { get; set; }
        public Guid? id { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public ChannelServiceLibary.State? State { get; set; }
        public string? reason { get; set; }
    }
}
