using System;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;
using Microsoft.Win32;  // For registry auto-start

namespace CustomizedGreeting
{
    // Config class for JSON serialization
    public class GreetingConfig
    {
        public string DefaultName { get; set; } = "";
        public int DefaultAge { get; set; } = 0;
        public bool AutoRunOnBoot { get; set; } = false;
    }

    class Program
    {
        private static readonly string ConfigFilePath = "config.json";

        static void Main(string[] args)
        {
            GreetingConfig config = LoadOrSetupConfig();

            // Get current time
            DateTime currentTime = DateTime.Now;
            int hour = currentTime.Hour;
            DayOfWeek day = currentTime.DayOfWeek;

            // Dictionary for lookup of day names
            Dictionary<DayOfWeek, string> dayLookup = new Dictionary<DayOfWeek, string>
            {
                { DayOfWeek.Monday, "Monday" },
                { DayOfWeek.Tuesday, "Tuesday" },
                { DayOfWeek.Wednesday, "Wednesday" },
                { DayOfWeek.Thursday, "Thursday" },
                { DayOfWeek.Friday, "Friday" },
                { DayOfWeek.Saturday, "Saturday" },
                { DayOfWeek.Sunday, "Sunday" }
            };

            // Get name (use default or prompt for override)
            string name = config.DefaultName;
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("What's your name? (or press Enter for no name)");
                name = Console.ReadLine().Trim();
            }
            else
            {
                Console.WriteLine($"Using default name: {name}. Override? (y/n)");
                if (Console.ReadLine().Trim().ToLower() == "y")
                {
                    Console.WriteLine("Enter new name:");
                    name = Console.ReadLine().Trim();
                }
            }

            // Get age (similar logic)
            int age = config.DefaultAge;
            if (age == 0)
            {
                Console.WriteLine("How old are you?");
                string ageInput = Console.ReadLine().Trim();
                try
                {
                    age = int.Parse(ageInput);
                    if (age < 0) age = 0;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Invalid age – using 0.");
                    age = 0;
                }
            }
            else
            {
                Console.WriteLine($"Using default age: {age}. Override? (y/n)");
                if (Console.ReadLine().Trim().ToLower() == "y")
                {
                    Console.WriteLine("Enter new age:");
                    string ageInput = Console.ReadLine().Trim();
                    try
                    {
                        age = int.Parse(ageInput);
                        if (age < 0) age = 0;
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Invalid age – keeping default.");
                    }
                }
            }

            // Determine time of day
            string timeDescription;
            if (hour >= 6 && hour < 12)
            {
                timeDescription = "morning";
            }
            else if (hour >= 12 && hour < 18)
            {
                timeDescription = "afternoon";
            }
            else
            {
                timeDescription = "evening";
            }

            // Get day description from Dictionary
            string dayDescription = dayLookup.ContainsKey(day) ? dayLookup[day] : "unknown day";

            // Add age twist for more dynamism
            string ageTwist = (age < 18) ? "young and energetic" : "adult and wise";

            // Generate and print customized greeting
            string greeting = $"Good {timeDescription}, {name}! It's {dayDescription}, perfect time for a {ageTwist} person at {age} years old. Have a great day!";
            Console.WriteLine(greeting);

            // Handle auto-run if enabled
            if (config.AutoRunOnBoot)
            {
                SetupAutoRun();
            }

            // Wait for input before closing
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }

        // Load config or run setup if first time
        private static GreetingConfig LoadOrSetupConfig()
        {
            GreetingConfig config = new GreetingConfig();

            if (File.Exists(ConfigFilePath))
            {
                try
                {
                    string json = File.ReadAllText(ConfigFilePath);
                    config = JsonSerializer.Deserialize<GreetingConfig>(json) ?? config;
                    Console.WriteLine("Loaded config from file.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error loading config: {ex.Message}. Using defaults.");
                }
            }
            else
            {
                Console.WriteLine("First run! Let's set up defaults.");
                Console.WriteLine("Enter default name:");
                config.DefaultName = Console.ReadLine().Trim();

                Console.WriteLine("Enter default age:");
                string ageInput = Console.ReadLine().Trim();
                try
                {
                    config.DefaultAge = int.Parse(ageInput);
                    if (config.DefaultAge < 0) config.DefaultAge = 0;
                }
                catch
                {
                    config.DefaultAge = 0;
                }

                Console.WriteLine("Enable auto-run on boot? (y/n) – Note: Requires admin rights.");
                config.AutoRunOnBoot = Console.ReadLine().Trim().ToLower() == "y";

                // Save config
                try
                {
                    string json = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
                    File.WriteAllText(ConfigFilePath, json);
                    Console.WriteLine("Config saved! You can edit config.json anytime.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error saving config: {ex.Message}. Continuing with in-memory defaults.");
                }
            }

            return config;
        }

        // Set up auto-run on Windows boot (registry method)
        private static void SetupAutoRun()
        {
            try
            {
                string exePath = System.Reflection.Assembly.GetExecutingAssembly().Location;
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", true))
                {
                    key?.SetValue("CustomizedGreeting", exePath);
                    Console.WriteLine("Auto-run enabled via registry. Restart to test.");
                }
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Admin rights needed for registry. Manual alternative:");
                Console.WriteLine("- Create a shortcut to this .exe.");
                Console.WriteLine("- Copy it to: %APPDATA%\\Microsoft\\Windows\\Start Menu\\Programs\\Startup");
                Console.WriteLine("This will run it on boot without code.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Auto-run setup failed: {ex.Message}");
            }
        }
    }
}