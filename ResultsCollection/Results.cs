using System;
using Newtonsoft.Json;

namespace BSTU.Results.Collection
{
    public class Result
    {
        public int Key { get; private set; }
        public string? Value { get; set; }

        public Result(int key, string? value)
        {
            Key = key;
            Value = value;
        }
    }

    public interface IResultsService
    {
        IEnumerable<Result> GetResults();
        Result GetResult(int key);
        void AddResult(string value);
        void RemoveResult(int key);
        void EditResult(int key, string newvalue); 
    }

    public class ResultService : IResultsService
    {
        private static ResultService instance;

        private readonly string _filePath = "C:\\Users\\useer-b9497e4c\\source\\repos\\ASPA\\ASPA0010_1\\Results.json";
        private readonly object locker = new object();
        private int _nextKey = 0; 

        public static ResultService getInstance()
        {
            if (instance == null)
                instance = new ResultService();
            return instance;
        }

        public ResultService()
        {
            if (File.Exists(_filePath))
            {
                var json = File.ReadAllText(_filePath);
                var results = JsonConvert.DeserializeObject<List<Result>>(json) ?? new List<Result>();

                if (results.Any())
                    _nextKey = results.Max(r => r.Key) + 1; 
            }
        }

        public void AddResult(string value)
        {
            lock (locker)
            {
                List<Result> results;

                if (!File.Exists(_filePath))
                    results = new List<Result>();
                else
                {
                    var json = File.ReadAllText(_filePath);
                    results = JsonConvert.DeserializeObject<List<Result>>(json) ?? new List<Result>();
                }

                results.Add(new Result(_nextKey++, value));

                File.WriteAllText(_filePath, JsonConvert.SerializeObject(results, Formatting.Indented));
            }
        }

        public void EditResult(int key, string newvalue)
        {
            lock (locker)
            {
                var json = File.ReadAllText(_filePath);
                var results = JsonConvert.DeserializeObject<List<Result>>(json);

                var resultToEdit = results.FirstOrDefault(r => r.Key == key);
                if (resultToEdit != null)
                {
                    resultToEdit.Value = newvalue;
                    File.WriteAllText(_filePath, JsonConvert.SerializeObject(results, Formatting.Indented));
                }
                else
                    throw new KeyNotFoundException($"Result with key {key} not found.");
            }
        }

        public Result GetResult(int key)
        {
            lock(locker)
            {
                var json = File.ReadAllText(this._filePath);
                return (JsonConvert.DeserializeObject<IEnumerable<Result>>(json)).Where(x => x.Key == key).FirstOrDefault();
            }
        }

        public IEnumerable<Result> GetResults()
        {
            lock (locker)
            {
                var json = File.ReadAllText(this._filePath);
                return JsonConvert.DeserializeObject<IEnumerable<Result>>(json);
            }
        }

        public void RemoveResult(int key)
        {
            lock (locker)
            {
                var json = File.ReadAllText(_filePath);
                var results = JsonConvert.DeserializeObject<List<Result>>(json);

                var resultToRemove = results.FirstOrDefault(r => r.Key == key);
                if (resultToRemove != null)
                {
                    results.Remove(resultToRemove);
                    File.WriteAllText(_filePath, JsonConvert.SerializeObject(results, Formatting.Indented));
                }
                else
                    throw new KeyNotFoundException($"Result with key {key} not found."); 
            }
        }
    }
}
