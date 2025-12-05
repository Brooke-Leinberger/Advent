using System;
using System.IO;
using System.Text.Json;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net;

public class AdventIO
{
    private const string output_path = "output.json";
    private const string input_path = "input.json";
    private const string config_path = "config.json";

    private string root;
    private Dictionary<string, string> config = new Dictionary<string, string>();

    private CookieContainer jar = new CookieContainer();
    private HttpClientHandler handler = new HttpClientHandler();
    private HttpClient client;

    public AdventIO(uint year)
    {
        root = Path.GetFullPath(Path.Combine(System.IO.Directory.GetCurrentDirectory(), $"../../.."));

        string path = Path.Combine(root, config_path);
        Dictionary<string, string>? conf_disk = null;
        if (File.Exists(path)) conf_disk = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(path));
        if (conf_disk != null) config = config.Union(conf_disk).ToDictionary(pair => pair.Key, pair => pair.Value);

        handler.CookieContainer = jar;
        client = new HttpClient(handler);

        const string key = "session";
        if (config.ContainsKey(key))
        {
            Cookie cookie = new Cookie(key, config[key]);
            cookie.Domain = "adventofcode.com";
            jar.Add(cookie);
        }

        else Console.WriteLine("WARNING: INVALID SESSION TOKEN");
    }

    private void ClearLocal(string filename)
    {
        string path = Path.Combine(root, output_path);
        if (File.Exists(path)) File.Delete(path);
    }

    public void ClearOutput() => ClearLocal(output_path);
    public void ClearInput() => ClearLocal(input_path);

    private string? QueryInput(uint year, uint day)
    {
        string cookie = "session="+ config["session"];

        WebRequest request = (HttpWebRequest) WebRequest.Create($"https://adventofcode.com/{year}/day/{day}/input");
        request.Headers.Add(HttpRequestHeader.Cookie, cookie);

        string? content = null;
        using(var reader = new StreamReader(request.GetResponse().GetResponseStream()))
        {
            content = reader.ReadToEnd();
        }

        return content;
    }

    public string? GetInput(uint year, uint day)
    {
        string path = Path.Combine(root, year.ToString(), input_path);
        Dictionary<uint, Dictionary<uint, string>>? dayInputs = null;
        if (!File.Exists(path)) File.Create(path);
        else
        {
            try
            {
                dayInputs = JsonSerializer.Deserialize<Dictionary<uint, Dictionary<uint, string>>>(File.ReadAllText(path));
            }
            catch (JsonException)
            {
                dayInputs = null;
            }
        }
        if (dayInputs == null) dayInputs = new Dictionary<uint, Dictionary<uint, string>>();

        if (!dayInputs.ContainsKey(year)) dayInputs.Add(year, new Dictionary<uint, string>());
        if (!dayInputs[year].ContainsKey(day))
        {
            Console.WriteLine("WARNING: Cache miss! Querying AOC website...");
            string? query = QueryInput(year, day);
            if (query == null)
            {
                Console.WriteLine("WARNING: Failed to query puzzle input {0}_{1}", year, day);
                return null;
            }

            dayInputs[year].Add(day, query);
            Console.WriteLine("Cached input for {0}_{1}", year, day);
        }

        File.WriteAllText(path, JsonSerializer.Serialize(dayInputs));
        return dayInputs[year][day];
    }

    public void SetOutput(int value, uint year, uint day)
    {
        string path = Path.Combine(root, year.ToString(), output_path);
        Dictionary<uint, Dictionary<uint, int>>? dayOutputs = null;
        if (!File.Exists(path)) File.Create(path);
        else dayOutputs = JsonSerializer.Deserialize<Dictionary<uint, Dictionary<uint, int>>>(File.ReadAllText(path));
        if (dayOutputs == null) dayOutputs = new Dictionary<uint, Dictionary<uint, int>>();

        if (!dayOutputs.ContainsKey(year)) dayOutputs.Add(year, new Dictionary<uint, int>());
        dayOutputs[year][day] = value;

        File.WriteAllText(path, JsonSerializer.Serialize(dayOutputs));
        return;
    }
}