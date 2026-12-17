
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        Console.WriteLine("===== HELPDESK TICKET SYSTEM =====");
Console.WriteLine("Version: " +
    System.Reflection.Assembly.GetExecutingAssembly()
    .GetName().Version);
        Console.Write("Enter username: ");

        string username = (Console.ReadLine() ?? "").Trim();

        if (string.IsNullOrWhiteSpace(username))
        {
            Console.WriteLine("Username is required.");
            return;
        }

        Console.WriteLine("\n1. Add Ticket");
        Console.WriteLine("2. View Tickets");
        Console.WriteLine("3. Exit");
        Console.Write("Choose an option: ");

        string choice = Console.ReadLine() ?? "";

        if (choice == "1")
        {
            Console.Write("Enter ticket title: ");

            string title = (Console.ReadLine() ?? "").Trim();

            if (string.IsNullOrWhiteSpace(title))
            {
                Console.WriteLine("Ticket title is required.");
                WriteLog("WARNING", $"Empty ticket title submitted by user: {username}");
                return;
            }

            if (title.Length > 200)
            {
                Console.WriteLine("Ticket title must not exceed 200 characters.");
                return;
            }

            string record =
                ToCsvField(username) + "," +
                ToCsvField(title) + "," +
                ToCsvField("OPEN");


try
{
    File.AppendAllText("tickets.csv", record + Environment.NewLine);

    Console.WriteLine("Ticket added successfully!");
    WriteLog("INFO", $"Ticket created by user: {username}");
}
catch (UnauthorizedAccessException)
{
    Console.WriteLine("Error: You do not have permission to save the ticket.");
    WriteLog("ERROR", $"Ticket save permission denied for user: {username}");
}
catch (IOException)
{
    Console.WriteLine("Error: The ticket could not be saved. Please try again.");
    WriteLog("ERROR", $"Ticket save failed for user: {username}");
}

        }
        else if (choice == "2")
        {
            if (!File.Exists("tickets.csv"))
            {
                Console.WriteLine("No tickets found.");
                return;
            }

            Console.WriteLine("\n===== ALL TICKETS =====");

            foreach (string line in File.ReadAllLines("tickets.csv"))
            {
                List<string> fields = ParseCsvLine(line);

                if (fields.Count == 3)
                {
                    Console.WriteLine(
                        fields[1] + " [" + fields[2] + "] by " + fields[0]
                    );
                }
                else
                {
                    Console.WriteLine("Invalid ticket record found.");
                }
            }
        }
        else if (choice == "3")
        {
            Console.WriteLine("Thank you for using the system!");
        }
        else
        {
            Console.WriteLine("Invalid option.");
        }
    }

    static string ToCsvField(string value)
    {
        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }

    static List<string> ParseCsvLine(string line)
    {
        List<string> fields = new List<string>();
        StringBuilder field = new StringBuilder();
        bool insideQuotes = false;

        for (int i = 0; i < line.Length; i++)
        {
            char current = line[i];

            if (current == '"')
            {
                if (insideQuotes && i + 1 < line.Length &&
                    line[i + 1] == '"')
                {
                    field.Append('"');
                    i++;
                }
                else
                {
                    insideQuotes = !insideQuotes;
                }
            }
            else if (current == ',' && !insideQuotes)
            {
                fields.Add(field.ToString());
                field.Clear();
            }
            else
            {
                field.Append(current);
            }
        }

        if (insideQuotes)
        {
            throw new FormatException("Invalid CSV record: unmatched quotation mark.");
        }

        fields.Add(field.ToString());
        return fields;
    }

static void WriteLog(string level, string message)
{
    string appData = Environment.GetFolderPath(
        Environment.SpecialFolder.ApplicationData);

    string logFolder = Path.Combine(appData, "HelpdeskApp");

    Directory.CreateDirectory(logFolder);

    string logFile = Path.Combine(logFolder, "activity.log");

    string entry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {level} | 1.0.0 | {message}";

    File.AppendAllText(logFile, entry + Environment.NewLine);
}

}

