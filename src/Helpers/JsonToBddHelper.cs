using Reqnroll;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace DemandStream.Automation.Helpers
{
    /// <summary>
    /// Converts JSON test data into Reqnroll Table or dictionary format for BDD scenarios.
    /// Supports both runtime table injection and examples generation.
    /// </summary>
    public class JsonToBddHelper
    {
        private readonly string _jsonFilePath;
        private JsonElement _rootElement;

        public JsonToBddHelper(string jsonFilePath = "testdata.json")
        {
            _jsonFilePath = Path.Combine(Directory.GetCurrentDirectory(), jsonFilePath);
            if (!File.Exists(_jsonFilePath))
                throw new FileNotFoundException($"Test data file not found: {_jsonFilePath}");

            var jsonContent = File.ReadAllText(_jsonFilePath);
            _rootElement = JsonSerializer.Deserialize<JsonElement>(jsonContent);
        }

        /// <summary>
        /// Gets a specific data node by path (e.g., "Users[0]" or "FormData[1]").
        /// Returns as a dictionary of string key-value pairs.
        /// </summary>
        public Dictionary<string, string> GetDataAsDict(string path)
        {
            var element = ResolveJsonPath(path);
            return JsonElementToDictionary(element);
        }

        /// <summary>
        /// Gets all items from a JSON array as a list of dictionaries.
        /// </summary>
        public List<Dictionary<string, string>> GetArrayAsDictList(string arrayPath)
        {
            var element = ResolveJsonPath(arrayPath);
            var result = new List<Dictionary<string, string>>();

            if (element.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in element.EnumerateArray())
                {
                    result.Add(JsonElementToDictionary(item));
                }
            }

            return result;
        }

        /// <summary>
        /// Converts JSON array into a Reqnroll Table for scenario outlines or step table arguments.
        /// Column headers are derived from the first object's keys.
        /// </summary>
        public Table ConvertArrayToTable(string arrayPath)
        {
            var dictList = GetArrayAsDictList(arrayPath);
            if (dictList.Count == 0)
                throw new InvalidOperationException($"No data found at path: {arrayPath}");

            // Extract column headers from the first item
            var headers = dictList[0].Keys.ToList();
            var table = new Table(string.Join("|", headers));

            // Add rows
            foreach (var item in dictList)
            {
                var row = headers.Select(h => item.ContainsKey(h) ? item[h] : "").ToList();
                table.AddRow(row.ToArray());
            }

            return table;
        }

        /// <summary>
        /// Resolves a JSON path like "Users[0]" or "FormData[1].Email" and returns the element.
        /// </summary>
        private JsonElement ResolveJsonPath(string path)
        {
            var parts = path.Split(new[] { '[', ']', '.' }, StringSplitOptions.RemoveEmptyEntries);
            var current = _rootElement;

            foreach (var part in parts)
            {
                if (int.TryParse(part, out var index))
                {
                    // Array index
                    current = current.EnumerateArray().ElementAt(index);
                }
                else
                {
                    // Object property
                    if (current.TryGetProperty(part, out var property))
                    {
                        current = property;
                    }
                    else
                    {
                        throw new KeyNotFoundException($"Property '{part}' not found in JSON at path: {path}");
                    }
                }
            }

            return current;
        }

        /// <summary>
        /// Converts a JsonElement to a Dictionary<string, string>.
        /// </summary>
        private static Dictionary<string, string> JsonElementToDictionary(JsonElement element)
        {
            var result = new Dictionary<string, string>();

            if (element.ValueKind != JsonValueKind.Object)
                throw new InvalidOperationException("JsonElement must be an object.");

            foreach (var prop in element.EnumerateObject())
            {
                result[prop.Name] = prop.Value.GetRawText().Trim('"');
            }

            return result;
        }

        /// <summary>
        /// Gets a specific value from a data node.
        /// </summary>
        public string GetValue(string path, string key)
        {
            var dict = GetDataAsDict(path);
            return dict.ContainsKey(key) ? dict[key] : string.Empty;
        }

        /// <summary>
        /// Filters array items by a key-value condition and returns matching items.
        /// </summary>
        public List<Dictionary<string, string>> FilterArray(string arrayPath, string filterKey, string filterValue)
        {
            var items = GetArrayAsDictList(arrayPath);
            return items.Where(item => item.ContainsKey(filterKey) && item[filterKey] == filterValue).ToList();
        }
    }
}
