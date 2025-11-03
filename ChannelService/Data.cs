using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
namespace ChannelServiceLibary
{
    public enum State
    {
        CLOSED,
        ACTIVE
    }
    public class ChannelItem
    {
        public Guid id { get; set; }
        public string? name { get; set; }
        [property: System.Text.Json.Serialization.JsonConverter(typeof(System.Text.Json.Serialization.JsonStringEnumConverter))]
        public State state { get; set; }
        public string description { get; set; }

        public ChannelItem(string? name, State state, string description)
        {
            this.id = Guid.NewGuid();
            this.name = name;
            this.state = state;
            this.description = description;
        }
    }

    public class ErrorMessage
    {
        public Guid id { get; set; }
        public string? error { get; set; }

        public ErrorMessage(string? error)
        {
            id = Guid.NewGuid();
            this.error = error;
        }
    }

    public interface IChannelService
    {
        Task<object> DeleteAllClosedChannels(string? command, State? state = null);
        Task<object> UpdateItems(string command, Guid? id, State? state = null, string? reason = null);
        Task<object> GetAllChannels();
        Task<object> AddChannel(string? command, string? name, State state, string description);

    }

    public class Exception404 : Exception
    {
        public Exception404(string message)
            : base(message)
        {
        }
    }
}
