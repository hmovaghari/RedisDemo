using NRedisStack;
using NRedisStack.RedisStackCommands;
using StackExchange.Redis;

namespace RedisDemo
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("=== Redis Demo with C# ===\n");

            // Step 1: Connect to Redis
            try
            {
                ConfigurationOptions conf = new ConfigurationOptions
                {
                    EndPoints = { "localhost:6379" },
                    ConnectTimeout = 10000, // 10000 10 seconds
                    SyncTimeout = 10000,    // 10000 10 seconds
                    AllowAdmin = true,
                    AbortOnConnectFail = false
                };

                var muxer = await ConnectionMultiplexer.ConnectAsync(conf);
                var db = muxer.GetDatabase();

                // Test the connection
                Console.WriteLine("Attempting to connect to Redis...");
                await db.PingAsync();
                Console.WriteLine("Successfully connected to Redis!");

                await db.StringSetAsync("foo", "bar");
                string? fooResult = await db.StringGetAsync("foo");
                Console.WriteLine($"Test key value: {fooResult}"); // >>> bar

                var hash = new HashEntry[]
                {
                    new HashEntry("name", "John"),
                    new HashEntry("surname", "Smith"),
                    new HashEntry("company", "Redis"),
                    new HashEntry("age", "29"),
                };
                await db.HashSetAsync("user-session:123", hash);

                var hashFields = await db.HashGetAllAsync("user-session:123");
                Console.WriteLine(String.Join("; ", hashFields));
                // >>> name: John; surname: Smith; company: Redis; age: 29

                IBloomCommands bf = db.BF();
                ICuckooCommands cf = db.CF();
                ICmsCommands cms = db.CMS();
                ITopKCommands topk = db.TOPK();
                ITdigestCommands tdigest = db.TDIGEST();
                ISearchCommands ft = db.FT();
                IJsonCommands json = db.JSON();
                ITimeSeriesCommands ts = db.TS();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                Console.WriteLine("\nPress Enter to exit...");
                Console.ReadLine();
            }
        }
    }
}