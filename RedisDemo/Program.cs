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
                Console.WriteLine("Connecting to Redis...");

                var options = ConfigurationOptions.Parse("localhost:6379");
                options.ConnectTimeout = 10000; // 10 seconds timeout
                options.SyncTimeout = 10000;
                options.AbortOnConnectFail = false;

                ConnectionMultiplexer redis = await ConnectionMultiplexer.ConnectAsync(options);

                if (!redis.IsConnected)
                {
                    Console.WriteLine("❌ Failed to connect to Redis!");
                    Console.WriteLine("\nPlease make sure that:");
                    Console.WriteLine("1. Docker is running");
                    Console.WriteLine("2. Redis container is running (docker ps)");
                    Console.WriteLine("3. Port 6379 is open");
                    Console.ReadLine();
                    return;
                }

                IDatabase db = redis.GetDatabase();
                Console.WriteLine("✓ Connected to Redis successfully\n");

                // Step 2: Save data (Set)
                Console.WriteLine("--- Saving Data ---");
                await db.StringSetAsync("name", "John");
                await db.StringSetAsync("age", "25");
                await db.StringSetAsync("city", "New York");
                Console.WriteLine("Data saved successfully\n");

                // Step 3: Read data (Get)
                Console.WriteLine("--- Reading Data ---");
                string name = await db.StringGetAsync("name");
                string age = await db.StringGetAsync("age");
                string city = await db.StringGetAsync("city");

                Console.WriteLine($"Name: {name}");
                Console.WriteLine($"Age: {age}");
                Console.WriteLine($"City: {city}\n");

                // Step 4: Working with Expiration
                Console.WriteLine("--- Setting Expiration ---");
                await db.StringSetAsync("temp_data", "This data will live for 10 seconds", TimeSpan.FromSeconds(10));
                Console.WriteLine("Temporary data saved (10 seconds)\n");

                // Step 5: Working with Hash
                Console.WriteLine("--- Working with Hash ---");
                var userHash = new HashEntry[]
                {
                    new HashEntry("username", "john123"),
                    new HashEntry("email", "john@example.com"),
                    new HashEntry("score", "100")
                };
                await db.HashSetAsync("user:1", userHash);
                Console.WriteLine("Hash saved successfully\n");

                // Reading from Hash
                var username = await db.HashGetAsync("user:1", "username");
                var email = await db.HashGetAsync("user:1", "email");
                Console.WriteLine($"Username: {username}");
                Console.WriteLine($"Email: {email}\n");

                // Step 6: Working with List
                Console.WriteLine("--- Working with List ---");
                await db.ListRightPushAsync("tasks", "First task");
                await db.ListRightPushAsync("tasks", "Second task");
                await db.ListRightPushAsync("tasks", "Third task");

                long listLength = await db.ListLengthAsync("tasks");
                Console.WriteLine($"Number of tasks: {listLength}");

                var allTasks = await db.ListRangeAsync("tasks");
                Console.WriteLine("Task list:");
                foreach (var task in allTasks)
                {
                    Console.WriteLine($"  - {task}");
                }
                Console.WriteLine();

                // Step 7: Working with Set
                Console.WriteLine("--- Working with Set ---");
                await db.SetAddAsync("tags", "CSharp");
                await db.SetAddAsync("tags", "Redis");
                await db.SetAddAsync("tags", "Docker");
                await db.SetAddAsync("tags", "CSharp"); // Duplicate won't be added

                var tags = await db.SetMembersAsync("tags");
                Console.WriteLine("Tags:");
                foreach (var tag in tags)
                {
                    Console.WriteLine($"  - {tag}");
                }
                Console.WriteLine();

                // Step 8: Delete key
                Console.WriteLine("--- Deleting Data ---");
                bool deleted = await db.KeyDeleteAsync("temp_data");
                Console.WriteLine($"Deleted: {deleted}\n");

                // Step 9: Check if key exists
                bool exists = await db.KeyExistsAsync("name");
                Console.WriteLine($"Key 'name' exists: {exists}\n");

                // Close connection
                await redis.CloseAsync();
                Console.WriteLine("✓ Connection closed");

                Console.WriteLine("\nPress Enter to exit...");
                Console.ReadLine();
            }
            catch (RedisConnectionException ex)
            {
                Console.WriteLine("❌ Error connecting to Redis:");
                Console.WriteLine(ex.Message);
                Console.WriteLine("\nSolutions:");
                Console.WriteLine("1. Run 'docker ps' and make sure Redis is running");
                Console.WriteLine("2. Run: docker run -d --name redis-test -p 6379:6379 redis");
                Console.WriteLine("3. If using Docker Desktop, make sure it's running");
                Console.ReadLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error: {ex.Message}");
                Console.ReadLine();
            }
        }
    }
}