using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

namespace MyFirstApp
{
    // Represent a single to-do item
    public class TaskItem
    {
        public string Title { get; set; } = string.Empty;
        public bool Done { get; set; } = false;
    }

    public static class Program
    {
        // Data directory and file stored in user Documents folder
        private static readonly string DataDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "MyFirstApp");
        private static readonly string DataFile = Path.Combine(DataDir, "todos.json");

        public static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Directory.CreateDirectory(DataDir);

            var tasks = LoadTasks();

            Console.WriteLine("Simple To-Do List (English)");
            Console.WriteLine($"Data file: {DataFile}");
            Console.WriteLine("Type 'help' to see commands.");

            while (true)
            {
                Console.Write("> ");
                var line = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(line)) continue;

                var parts = line.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
                var cmd = parts[0].ToLowerInvariant();
                var arg = parts.Length > 1 ? parts[1].Trim() : string.Empty;

                switch (cmd)
                {
                    case "add":
                        if (string.IsNullOrEmpty(arg))
                        {
                            Console.Write("Task text: ");
                            arg = Console.ReadLine() ?? string.Empty;
                        }
                        if (!string.IsNullOrWhiteSpace(arg))
                        {
                            tasks.Add(new TaskItem { Title = arg.Trim(), Done = false });
                            SaveTasks(tasks);
                            Console.WriteLine("Task added.");
                        }
                        break;

                    case "list":
                        if (tasks.Count == 0)
                        {
                            Console.WriteLine("No tasks.");
                        }
                        else
                        {
                            for (int i = 0; i < tasks.Count; i++)
                            {
                                var t = tasks[i];
                                var mark = t.Done ? "[x]" : "[ ]";
                                Console.WriteLine($"{i + 1}. {mark} {t.Title}");
                            }
                        }
                        break;

                    case "done":
                        if (int.TryParse(arg, out var idx1) && idx1 >= 1 && idx1 <= tasks.Count)
                        {
                            tasks[idx1 - 1].Done = true;
                            SaveTasks(tasks);
                            Console.WriteLine("Marked as done.");
                        }
                        else
                        {
                            Console.WriteLine("Please specify a valid task number.");
                        }
                        break;

                    case "remove":
                        if (int.TryParse(arg, out var idx2) && idx2 >= 1 && idx2 <= tasks.Count)
                        {
                            tasks.RemoveAt(idx2 - 1);
                            SaveTasks(tasks);
                            Console.WriteLine("Task removed.");
                        }
                        else
                        {
                            Console.WriteLine("Please specify a valid task number.");
                        }
                        break;

                    case "clear":
                        Console.Write("Are you sure you want to remove all tasks? (y/N): ");
                        var confirm = Console.ReadLine();
                        if (!string.IsNullOrEmpty(confirm) && confirm.Trim().ToLowerInvariant().StartsWith("y"))
                        {
                            tasks.Clear();
                            SaveTasks(tasks);
                            Console.WriteLine("All tasks removed.");
                        }
                        else Console.WriteLine("Aborted.");
                        break;

                    case "save":
                        SaveTasks(tasks);
                        Console.WriteLine("Saved.");
                        break;

                    case "help":
                        ShowHelp();
                        break;

                    case "exit":
                        SaveTasks(tasks);
                        Console.WriteLine("Goodbye.");
                        return;

                    default:
                        Console.WriteLine("Unknown command. Type 'help' to see available commands.");
                        break;
                }
            }
        }

        // LoadTasks reads the JSON file from disk and deserializes it into a list of TaskItem.
        // If the file does not exist or deserialization fails, it returns an empty list to avoid crashing.
        private static List<TaskItem> LoadTasks()
        {
            try
            {
                if (!File.Exists(DataFile)) return new List<TaskItem>();
                var json = File.ReadAllText(DataFile, Encoding.UTF8);
                return JsonSerializer.Deserialize<List<TaskItem>>(json) ?? new List<TaskItem>();
            }
            catch
            {
                return new List<TaskItem>();
            }
        }

        // SaveTasks serializes the in-memory list to a pretty-printed JSON file using UTF-8 encoding.
        private static void SaveTasks(List<TaskItem> tasks)
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                var json = JsonSerializer.Serialize(tasks, options);
                File.WriteAllText(DataFile, json, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving tasks: {ex.Message}");
            }
        }

        // ShowHelp prints the available commands and a short description for each
        private static void ShowHelp()
        {
            Console.WriteLine("Commands:");
            Console.WriteLine(" add <text>    - Add a new task (or just type 'add' to be prompted)");
            Console.WriteLine(" list          - List all tasks with index and status");
            Console.WriteLine(" done <num>    - Mark task number <num> as done");
            Console.WriteLine(" remove <num>  - Remove task number <num>");
            Console.WriteLine(" clear         - Remove all tasks");
            Console.WriteLine(" save          - Save tasks to disk now");
            Console.WriteLine(" help          - Show this help");
            Console.WriteLine(" exit          - Save and exit the application");
        }
    }
}
