using System;
using System.Collections.Concurrent;
using System.Threading;
using Jint;

public class EnginePool
{
    private readonly ConcurrentBag<Engine> _bag = new ConcurrentBag<Engine>();
    private readonly SemaphoreSlim _semaphore;
    private readonly int _maxSize;
    private int _currentSize;

    public EnginePool(int maxSize = 20)
    {
        _maxSize = maxSize;
        _semaphore = new SemaphoreSlim(maxSize, maxSize);
    }

    private Engine CreateEngine()
    {
        var engine = new Engine(cfg => cfg
            .LimitRecursion(64)
            .MaxStatements(10000)
            .TimeoutInterval(TimeSpan.FromSeconds(1))
        );

        // 这里初始化你的 JS 脚本
        engine.Execute(@"
            const UkeConst = () => {
                const t = Date.now().toString(36),
                      e = Math.random().toString(36).substr(2, 9);
                return `app_${t}_${e}`;
            };

            var UkeVar = () => {
                const t = Date.now().toString(36),
                      e = Math.random().toString(36).substr(2, 9);
                return `app_${t}_${e}`;
            };

            function UkeFunc() {
                const t = Date.now().toString(36),
                      e = Math.random().toString(36).substr(2, 9);
                return `app_${t}_${e}`;
            };
        ");

        return engine;
    }

    public Engine Rent()
    {
        _semaphore.Wait();

        if (_bag.TryTake(out var engine))
            return engine;

        if (Interlocked.Increment(ref _currentSize) <= _maxSize)
            return CreateEngine();

        Interlocked.Decrement(ref _currentSize);

        // 这里做兜底：等待其它线程归还
        while (!_bag.TryTake(out engine))
        {
            Thread.Sleep(1);
        }
        return engine;
    }

    public void Return(Engine engine)
    {
        _bag.Add(engine);
        _semaphore.Release();
    }
}
