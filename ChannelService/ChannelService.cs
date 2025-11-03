using System.Threading.Channels;
using Microsoft.Extensions.Logging;
using Serilog.Events;
using Serilog;

namespace ChannelServiceLibary
{
    public class ChannelService : IChannelService
    {
        private readonly ILogger<ChannelService> _logger;
        private int _eventCounter = 0;

        public List<ChannelItem> ChannelItems { get; private set; }
        private Channel<ChannelItem> _Channel;
        private ChannelWriter<ChannelItem> _ChannelWriter;
        private ChannelReader<ChannelItem> _ChannelReader;

        private readonly int WaitEnqueue = 5; // секунды ожидания
        private UnboundedChannelOptions ChannelOptions = new UnboundedChannelOptions
        {
            SingleReader = false,
            SingleWriter = false,
            AllowSynchronousContinuations = true
        };

        public ChannelService(ILogger<ChannelService> logger)
        {
            _logger = logger;
            ChannelItems = new List<ChannelItem>();
            _Channel = Channel.CreateUnbounded<ChannelItem>(ChannelOptions);
            _ChannelWriter = _Channel.Writer;
            _ChannelReader = _Channel.Reader;
        }

        private int NextEventId() => ++_eventCounter;

        private void StartAnyFunction()
        {
            _Channel = Channel.CreateUnbounded<ChannelItem>();
            _ChannelWriter = _Channel.Writer;
            _ChannelReader = _Channel.Reader;

            foreach (var item in ChannelItems)
                _ChannelWriter.WriteAsync(item);
        }

        public async Task<object> AddChannel(string? command, string? name, State state, string description)
        {
            try
            {
                StartAnyFunction();

                if (command != "new")
                    throw new Exception404("Неверно указана команда");

                var newItem = new ChannelItem(name, state, description);

                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(WaitEnqueue));
                try
                {
                    await _ChannelWriter.WriteAsync(newItem, cts.Token);
                    ChannelItems.Add(newItem);
                    _logger.LogInformation(new EventId(NextEventId()), "Добавлен канал {Name} со статусом {State}", name, state);
                }
                catch (OperationCanceledException)
                {
                    _logger.LogError(new EventId(NextEventId()), "Превышено время ожидания WaitEnqueue для канала {Name}", name);
                    return new ErrorMessage($"Превышено время ожидания {WaitEnqueue} сек.");
                }

                return newItem;
            }
            catch (Exception404 e)
            {
                _logger.LogWarning(new EventId(NextEventId()), "Исключение 404: {Message}", e.Message);
                return new ErrorMessage(e.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(new EventId(NextEventId()), "Ошибка при добавлении канала: {Message}", ex.Message);
                return new ErrorMessage(ex.Message);
            }
        }

        public Task<object> DeleteAllClosedChannels(string? command, State? state = null)
        {
            try
            {
                StartAnyFunction();
                if (command != "del")
                    throw new Exception404("Неверно указана команда");

                int removed = 0;
                if (state != null)
                {
                    removed = ChannelItems.RemoveAll(x => x.state == State.CLOSED);
                    if(removed == 0)
                        throw new Exception404("Ничего не найдено");
                    _logger.LogInformation(new EventId(NextEventId()), "Удалено {Count} закрытых каналов", removed);
                }
                else
                {
                    removed = ChannelItems.Count;
                    if (removed == 0)
                        throw new Exception404("Ничего не найдено");
                    ChannelItems.Clear();
                    _logger.LogInformation(new EventId(NextEventId()), "Удалены все каналы ({Count})", removed);
                }
                

                return Task.FromResult<object>(ChannelItems);
            }
            catch (Exception404 e)
            {
                _logger.LogWarning(new EventId(NextEventId()), "Исключение 404: {Message}", e.Message);
                return Task.FromResult<object>(new ErrorMessage(e.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(new EventId(NextEventId()), "Ошибка при удалении каналов: {Message}", ex.Message);
                return Task.FromResult<object>(new ErrorMessage(ex.Message));
            }
        }

        public Task<object> GetAllChannels()
        {
            try
            {
                StartAnyFunction();
                _logger.LogInformation(new EventId(NextEventId()), "Запрошен список всех каналов ({Count})", ChannelItems.Count);
                return Task.FromResult<object>(ChannelItems);
            }
            catch (Exception ex)
            {
                _logger.LogError(new EventId(NextEventId()), "Ошибка при получении каналов: {Message}", ex.Message);
                return Task.FromResult<object>(new ErrorMessage(ex.Message));
            }
        }

        public Task<object> UpdateItems(string command, Guid? id, State? state = null, string? reason = null)
        {
            try
            {
                StartAnyFunction();

                if (command == "close" && reason != null && state == null)
                {
                    foreach (var item in ChannelItems)
                        if (!id.HasValue || item.id == id)
                            item.state = State.CLOSED;

                    _logger.LogInformation(new EventId(NextEventId()), "Закрыты каналы, reason: {Reason}", reason);
                }
                else if (command == "open" && reason == null)
                {
                    foreach (var item in ChannelItems)
                        if (!id.HasValue || id.HasValue && state != null)
                            item.state = state ?? State.ACTIVE;

                    _logger.LogInformation(new EventId(NextEventId()), "Открыты каналы, state: {State}", state ?? State.ACTIVE);
                }
                else
                {
                    throw new Exception404("Неверно указаны параметры");
                }

                return Task.FromResult<object>(ChannelItems);
            }
            catch (Exception404 e)
            {
                _logger.LogWarning(new EventId(NextEventId()), "Исключение 404: {Message}", e.Message);
                return Task.FromResult<object>(new ErrorMessage(e.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(new EventId(NextEventId()), "Ошибка при обновлении каналов: {Message}", ex.Message);
                return Task.FromResult<object>(new ErrorMessage(ex.Message));
            }
        }
    }
}
