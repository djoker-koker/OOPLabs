using Study.LabWork2.Abstractions.Feature.Task1.SubTask2;
using Study.LabWork2.Abstractions.Feature.Task1.SubTask2.DtoModels;
using System.Diagnostics;

namespace Study.LabWork2.Feature.Task1.SubTask2;

public sealed class NumberSetProcessor : INumberSetProcessor
{
    private static readonly List<int[]> FixedDataSets = Enumerable
        .Range(0, 15)
        .Select(setIndex => Enumerable
            .Range(0, 100)
            .Select(numberIndex => ((setIndex * 37 + numberIndex * 23 + 11) % 100) + 1)
            .ToArray())
        .ToList();

    private readonly List<int[]> _dataSets;
    private readonly int _maxConcurrentThreads;
    private readonly List<ResultEntryDto> _results = new();
    private int _totalSum;
    private readonly object _resultsLock = new();
    private readonly Mutex _totalSumMutex = new();
    private readonly SemaphoreSlim _semaphore;
    private TimeSpan _executionTime;

    public NumberSetProcessor() : this(3)
    {
    }

    public NumberSetProcessor(int maxConcurrentThreads)
    {
        _maxConcurrentThreads = maxConcurrentThreads;
        _semaphore = new SemaphoreSlim(maxConcurrentThreads, maxConcurrentThreads);
        _dataSets = FixedDataSets;
    }

    internal NumberSetProcessor(List<int[]> testDataSets, int maxConcurrentThreads = 3)
    {
        _maxConcurrentThreads = maxConcurrentThreads;
        _semaphore = new SemaphoreSlim(maxConcurrentThreads, maxConcurrentThreads);
        _dataSets = testDataSets;
    }

    public void Process()
    {
        var sw = Stopwatch.StartNew();
        var threads = new List<Thread>();

        for (int i = 0; i < _dataSets.Count; i++)
        {
            int index = i;
            var thread = new Thread(() => ProcessSet(index));
            threads.Add(thread);
            thread.Start();
        }

        foreach (var t in threads) t.Join();
        sw.Stop();
        _executionTime = sw.Elapsed;
    }

    private void ProcessSet(int setIndex)
    {
        _semaphore.Wait();
        try
        {
            int sum = _dataSets[setIndex].Sum();
            int threadId = Thread.CurrentThread.ManagedThreadId;

            lock (_resultsLock)
            {
                _results.Add(new ResultEntryDto
                {
                    SetNumber = setIndex + 1,
                    Sum = sum,
                    ThreadId = threadId
                });
            }

            _totalSumMutex.WaitOne();
            try
            {
                _totalSum += sum;
            }
            finally
            {
                _totalSumMutex.ReleaseMutex();
            }

            Console.WriteLine($"Набор {setIndex + 1}: сумма = {sum}, поток {threadId}");
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public ProcessingResultDto GetResult()
    {
        return new ProcessingResultDto
        {
            Results = _results.OrderBy(r => r.SetNumber).ToList(),
            TotalSum = _totalSum,
            ExecutionTime = _executionTime,
            ProcessedSetsCount = _results.Count
        };
    }
}
