// ============================================
// TASK 1: HIGH-PERFORMANCE METRICS COLLECTOR
// ============================================
// 
// CONTEXT:
// You need to build a metrics collection system that minimizes heap allocations
// and works efficiently in a multi-threaded environment.
//
// REQUIREMENTS:
// 1. Use struct for storing metrics (value type semantics)
// 2. Make it thread-safe without using 'lock' statement
// 3. Implement async method for batch processing
// 4. Minimize boxing/unboxing operations
// 5. Add method for parallel statistics calculation
// ============================================

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Buffers;

// ============================================
// STARTER CODE (INEFFICIENT VERSION)
// ============================================

// If needed you can change params or returned types
public interface IMetricsCollector
{
    Task RecordMetricAsync(string name, double value);

    Task RecordMetricsBatchAsync(string name, IEnumerable<double> values, CancellationToken ct = default);

    Task<MetricStats> CalculateStatsAsync(string name, CancellationToken ct = default);

    Task<ICollection<MetricData>> GetRecentMetricsAsync(string name, TimeSpan window);
}

public readonly struct MetricData
{
    // YOUR CODE HERE
    // Required fields:
    // - Value (double)
    // - Timestamp (long ticks or DateTime)
}

public readonly struct MetricStats(int count, double sum, double average, double min, double max)
{
    public readonly int Count = count;      // Total number of values
    public readonly double Sum = sum;     // Sum of all values  
    public readonly double Average = average; // Mean value
    public readonly double Min = min;     // Minimum value
    public readonly double Max = max;     // Maximum value

    public override string ToString()
        => $"Count: {Count}, Sum: {Sum:F2}, Avg: {Average:F2}, Min: {Min:F2}, Max: {Max:F2}";
}

public class MetricsCollector : IMetricsCollector
{
    private Dictionary<string, List<double>> _metrics = new();
    
    private Dictionary<string, DateTime> _lastUpdated = new();
    
    private int _totalMetricsRecorded = 0;

    public Task RecordMetricAsync(string name, double value)
    {
        if (!_metrics.ContainsKey(name))
        {
            _metrics[name] = new List<double>();
            _lastUpdated[name] = DateTime.UtcNow;
        }
        
        _metrics[name].Add(value);
        
        _totalMetricsRecorded++;
        
        return Task.CompletedTask;
    }

    public Task RecordMetricsBatchAsync(string name, IEnumerable<double> values, CancellationToken ct = default)
    {
        if (!_metrics.ContainsKey(name))
        {
            _metrics[name] = new List<double>();
            _lastUpdated[name] = DateTime.UtcNow;
        }
        
        _metrics[name].AddRange(values);
        
        _totalMetricsRecorded += values.Count();
        
        return Task.CompletedTask;
    }

    public Task<MetricStats> CalculateStatsAsync(string name, CancellationToken ct = default)
    {
        var values = _metrics[name];
        
        var stats = new MetricStats(
            values.Count,
            values.Sum(),
            values.Average(),
            values.Min(),
            values.Max()
        );
        
        return Task.FromResult(stats);
    }

    public Task<ICollection<MetricData>> GetRecentMetricsAsync(string name, TimeSpan window)
    {
        var result = new List<MetricData>();
        
        return Task.FromResult<ICollection<MetricData>>(result);
    }
}

// ============================================
// YOUR IMPLEMENTATION
// ============================================

// TODO: Implement the optimized collector
public class OptimizedMetricsCollector : IMetricsCollector
{
    public OptimizedMetricsCollector()
    {
        // YOUR CODE HERE
    }
    
    public Task RecordMetricAsync(string name, double value)
    {
        // YOUR CODE HERE
        // 
        // Requirements:
        // 1. Must be thread-safe without locks
        // 2. Minimize allocations
        // 3. Store timestamp with each metric
        // 4. Handle first-time metric names efficiently
        
        throw new NotImplementedException();
    }
    
    public async Task RecordMetricsBatchAsync(string name, IEnumerable<double> values, CancellationToken ct = default)
    {
        // YOUR CODE HERE
        //
        // Requirements:
        // 1. Process efficiently for large batches
        // 2. Support cancellation
        // 3. Minimize memory allocations
        // 4. Consider parallel processing for large batches
        
        throw new NotImplementedException();
    }
    
    public async Task<MetricStats> CalculateStatsAsync(string name, CancellationToken ct = default)
    {
        // YOUR CODE HERE
        //
        // Requirements:
        // 1. Calculate stats without blocking writers
        // 2. Support cancellation for long operations
        // 3. Handle missing metrics gracefully
        // 4. Optimize for large datasets (millions of points)
        
        throw new NotImplementedException();
    }
    
    public async Task<ICollection<MetricData>> GetRecentMetricsAsync(string name, TimeSpan window)
    {
        // YOUR CODE HERE
        //
        // Requirements:
        // 1. Return only metrics within the time window
        // 2. Don't allocate if no metrics exist
        // 3. Minimize allocations for results
        // 4. Maintain chronological order
        
        throw new NotImplementedException();
    }
}

// ============================================
// TEST YOUR IMPLEMENTATION
// ============================================

internal class Program
{
    public static async Task Main(string[] args)
    {
        var collector = new MetricsCollector();
        // var collector = new OptimizedMetricsCollector();
        
        // Example 1: Basic recording
        Console.WriteLine("1. Recording individual metrics:");
        await collector.RecordMetricAsync("cpu_usage", 45.5);
        await collector.RecordMetricAsync("cpu_usage", 67.2);
        await collector.RecordMetricAsync("cpu_usage", 23.8);
        
        var cpuStats = await collector.CalculateStatsAsync("cpu_usage");
        Console.WriteLine($"   CPU Stats: {cpuStats}\n");
        
        // Example 2: Batch recording
        Console.WriteLine("2. Batch recording (1000 values):");
        var batchData = Enumerable.Range(0, 1000)
            .Select(i => 50.0 + Random.Shared.NextDouble() * 50); // 50-100 range
        
        await collector.RecordMetricsBatchAsync("memory_usage", batchData);
        
        var memStats = await collector.CalculateStatsAsync("memory_usage");
        Console.WriteLine($"   Memory Stats: {memStats}\n");
        
        // Example 3: Concurrent recording (thread-safety test)
        Console.WriteLine("3. Testing concurrent access (10 threads, 100 values each):");
        
        var tasks = Enumerable.Range(0, 10)
            .Select(threadId => Task.Run(async () =>
            {
                for (int i = 0; i < 100; i++)
                {
                    await collector.RecordMetricAsync("concurrent_test", threadId * 100 + i);
                }
            }));
        
        await Task.WhenAll(tasks);
        
        var concurrentStats = await collector.CalculateStatsAsync("concurrent_test");
        Console.WriteLine($"   Concurrent Stats: {concurrentStats}");
        Console.WriteLine($"   Expected count: 1000, Actual: {concurrentStats.Count}\n");
        
        // Example 4: Recent metrics
        Console.WriteLine("4. Getting recent metrics (last 5 seconds):");
        var recent = await collector.GetRecentMetricsAsync("cpu_usage", TimeSpan.FromSeconds(5));
        Console.WriteLine($"   Found {recent.Count} recent CPU metrics\n");
    }
}
