using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuidChannelServiceLibary
{
    public enum State
    {
        CLOSED,
        ACTIVE
    }
    public class GuidChannel
    {
        public Guid id { get; set; }
        public string? name { get; set; }
        [property: System.Text.Json.Serialization.JsonConverter(typeof(System.Text.Json.Serialization.JsonStringEnumConverter))]
        public State state { get; set; }
        public string description { get; set; }

        public GuidChannel(string? name, State state, string description)
        {
            this.id = Guid.NewGuid();
            this.name = name;
            this.state = state;
            this.description = description;
        }
    }

    public class GuidChannelDTO
    {
        public string? name { get; set; }

        [property: System.Text.Json.Serialization.JsonConverter(typeof(System.Text.Json.Serialization.JsonStringEnumConverter))]
        public State state { get; set; }

        public string description { get; set; }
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

    public interface IGuidChannelService
    {
        Task<object> QueueOperation(string command, Guid id, string? data = null);
        Task<Object> GetQueue();
    }

    public class Exception404 : Exception
    {
        public Exception404(string message)
            : base(message)
        {
        }
    }
}
