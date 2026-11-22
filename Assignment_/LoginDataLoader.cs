using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Assignment_
{
    internal class LoginDataLoader
    {
        public List<LoginAttempt> LoadFromJson(string path)
        {
            List<LoginAttempt> attempts = new List<LoginAttempt>();
            if(!File.Exists(path))
            {
                Console.WriteLine("File not found\nCheck path");
                return attempts;
            }
            try
            {
                string json = File.ReadAllText(path);
                using (JsonDocument doc = JsonDocument.Parse(json))
                {
                    if (doc.RootElement.ValueKind != JsonValueKind.Array)
                    {
                        Console.WriteLine("The JSON must be an array of login records.");
                        return attempts;
                    }
                    foreach (JsonElement record in doc.RootElement.EnumerateArray())
                    {
                        LoginAttempt attempt = ParseRecord(record);
                        if (attempt != null)
                            attempts.Add(attempt);
                        else
                            Console.WriteLine("Skipped an invalid record");
                    }
                }
            }
            catch (JsonException ex)
            {
                Console.WriteLine("The file is not valid JSON. "+ex.Message);
            }
            return attempts;
        }

        private LoginAttempt ParseRecord(JsonElement record)
        {
            if (record.ValueKind != JsonValueKind.Object)
                return null;

            if (!record.TryGetProperty("username", out JsonElement userEl) ||
                !record.TryGetProperty("timestamp", out JsonElement timeEl) ||
                !record.TryGetProperty("ipAddress", out JsonElement ipEl) ||
                !record.TryGetProperty("successful", out JsonElement okEl))
                return null;

            if (userEl.ValueKind != JsonValueKind.String ||
                timeEl.ValueKind != JsonValueKind.String ||
                ipEl.ValueKind != JsonValueKind.String)
                return null;

            if (okEl.ValueKind != JsonValueKind.True && okEl.ValueKind != JsonValueKind.False)
                return null;

            string username = userEl.GetString().Trim();
            string ip = ipEl.GetString().Trim();

            if (username == "" || !IPAddress.TryParse(ip, out _))
                return null;

            if (!DateTime.TryParse(timeEl.GetString(), out DateTime timestamp))
                return null;

            return new LoginAttempt
            {
                Username = username,
                Timestamp = timestamp,
                IpAddress = ip,
                Successful = okEl.GetBoolean()
            };
        }
    }
}
