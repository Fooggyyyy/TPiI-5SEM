using System.Threading.Channels;
using Microsoft.Extensions.Logging;

namespace GuidChannelServiceLibary
{
    public class GuidChannelService : IGuidChannelService
    {
        private readonly ILogger<GuidChannelService> _logger;
        private int _eventCounter = 0;

        public List<GuidChannel> ChannelItems { get; private set; } = new();
        private Channel<GuidChannel> _Channel;
        private ChannelWriter<GuidChannel> _ChannelWriter;
        private ChannelReader<GuidChannel> _ChannelReader;

        private readonly int WaitEnqueue = 5; // секунды ожидания
        private readonly UnboundedChannelOptions ChannelOptions = new UnboundedChannelOptions
        {
            SingleReader = false,
            SingleWriter = false,
            AllowSynchronousContinuations = true
        };

        public GuidChannelService(ILogger<GuidChannelService> logger)
        {
            _logger = logger;

            _Channel = Channel.CreateUnbounded<GuidChannel>(ChannelOptions);
            _ChannelWriter = _Channel.Writer;
            _ChannelReader = _Channel.Reader;
        }

        private int NextEventId() => ++_eventCounter;

        private void StartAnyFunction()
        {
            _Channel = Channel.CreateUnbounded<GuidChannel>();
            _ChannelWriter = _Channel.Writer;
            _ChannelReader = _Channel.Reader;

            foreach (var item in ChannelItems)
                _ChannelWriter.WriteAsync(item);
        }

        public Task<object> GetQueue()
        {
            try
            {
                StartAnyFunction();
                _logger.LogInformation(new EventId(NextEventId()), "Запрошена очередь, элементов: {Count}", ChannelItems.Count);
                return Task.FromResult<object>(ChannelItems);
            }
            catch (Exception ex)
            {
                _logger.LogError(new EventId(NextEventId()), "Ошибка при получении очереди: {Message}", ex.Message);
                return Task.FromResult<object>(new ErrorMessage(ex.Message));
            }
        }

        public async Task<object> QueueOperation(string command, Guid id, string? data = null)
        {
            try
            {
                StartAnyFunction();

                if (command == "dequeue" && data == null)
                {
                    var item = ChannelItems.FirstOrDefault(x => x.id == id);
                    if (item == null)
                    {
                        _logger.LogWarning(new EventId(NextEventId()), "Попытка удалить несуществующий канал {Id}", id);
                        throw new Exception404($"Элемент с id {id} не найден");
                    }

                    ChannelItems.Remove(item);
                    _logger.LogInformation(new EventId(NextEventId()), "Удалён канал {Name}", item.name);
                    return item;
                }
                else if (command == "peek" && data == null)
                {
                    var item = ChannelItems.FirstOrDefault(x => x.id == id);
                    if (item == null)
                    {
                        _logger.LogWarning(new EventId(NextEventId()), "Попытка просмотреть несуществующий канал {Id}", id);
                        throw new Exception404($"Элемент с id {id} не найден");
                    }

                    _logger.LogInformation(new EventId(NextEventId()), "Просмотр канала {Name}", item.name);
                    return item;
                }
                else if (command == "enqueue" && data != null)
                {
                    GuidChannelDTO? parsed;
                    try
                    {
                        parsed = System.Text.Json.JsonSerializer.Deserialize<GuidChannelDTO>(data);
                    }
                    catch
                    {
                        _logger.LogError(new EventId(NextEventId()), "Некорректный JSON: {Data}", data);
                        throw new Exception404("Некорректный формат JSON данных");
                    }

                    if (parsed == null)
                        throw new Exception404("JSON не содержит корректные данные");

                    var newChannel = new GuidChannel(parsed.name, parsed.state, parsed.description);

                    using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(WaitEnqueue));
                    try
                    {
                        await _ChannelWriter.WriteAsync(newChannel, cts.Token);
                        ChannelItems.Add(newChannel);
                        _logger.LogInformation(new EventId(NextEventId()), "Добавлен канал {Name} со статусом {State}", newChannel.name, newChannel.state);
                    }
                    catch (OperationCanceledException)
                    {
                        _logger.LogError(new EventId(NextEventId()), "Превышено время ожидания WaitEnqueue для канала {Name}", newChannel.name);
                        return new ErrorMessage($"Превышено время ожидания {WaitEnqueue} сек.");
                    }

                    return newChannel;
                }
                else
                {
                    throw new Exception404("Неверное количество аргументов");
                }
            }
            catch (Exception404 e)
            {
                _logger.LogWarning(new EventId(NextEventId()), "Исключение 404: {Message}", e.Message);
                return new ErrorMessage(e.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(new EventId(NextEventId()), "Ошибка сервиса: {Message}", ex.Message);
                return new ErrorMessage(ex.Message);
            }
        }
    }
}
