using Jint;

public class Program
{
    static readonly EnginePool _pool = new EnginePool(20); //桌面应用程序一般不会并发太高，20 个引擎池足够了，建议用5

    public static void Main(string[] args)
    {
        Console.WriteLine(NewId());
        Console.WriteLine(NewIdVar());
        Console.WriteLine(NewIdFunc());
        Console.ReadLine();
    }

    static string NewId()
    {
        var engine = _pool.Rent();
        try
        {
            return engine.Evaluate("UkeConst()").AsString();
        }
        finally
        {
            _pool.Return(engine);
        }
    }

    static string NewIdVar()
    {
        var engine = _pool.Rent();
        try
        {
            return engine.Invoke("UkeVar").AsString();
        }
        finally
        {
            _pool.Return(engine);
        }
    }

    static string NewIdFunc()
    {
        var engine = _pool.Rent();
        try
        {
            return engine.Invoke("UkeFunc").AsString();
        }
        finally
        {
            _pool.Return(engine);
        }
    }
}
