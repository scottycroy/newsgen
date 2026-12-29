using System.Xml.Linq;
using NewsGen.Models;

namespace NewsGen.Services;

public class RssService
{
    private readonly HttpClient _http;

    private readonly Dictionary<string, string> _feeds = new()
    {
        { "BBC News", "https://feeds.bbci.co.uk/news/rss.xml" },
        { "BBC World", "https://feeds.bbci.co.uk/news/world/rss.xml" },
        { "Al Jazeera", "https://www.aljazeera.com/xml/rss/all.xml" },
        { "The Guardian World", "https://www.theguardian.com/world/rss" }
    };

    public RssService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<NewsItem>> GetAllNewsAsync()
    {
        var allItems = new List<NewsItem>();
        var tasks = _feeds.Select(async feed =>
        {
            try
            {
                var items = await FetchFeedAsync(feed.Key, feed.Value);
                lock (allItems)
                {
                    allItems.AddRange(items);
                }
            }
            catch
            {
                // Ignore failed feeds so others still load
            }
        });

        await Task.WhenAll(tasks);
        return allItems
            .OrderByDescending(i => i.Published ?? DateTime.MinValue)
            .Take(100)
            .ToList();
    }

    private async Task<List<NewsItem>> FetchFeedAsync(string sourceName, string url)
    {
        var response = await _http.GetStringAsync(url);
        var doc = XDocument.Parse(response);
        var items = new List<NewsItem>();

        foreach (var item in doc.Descendants("item"))
        {
            var title = item.Element("title")?.Value?.Trim() ?? "";
            var link = item.Element("link")?.Value?.Trim() ?? "";
            var description = item.Element("description")?.Value?.Trim() ?? "";
            var pubDateStr = item.Element("pubDate")?.Value;

            DateTime? published = null;
            if (!string.IsNullOrEmpty(pubDateStr) && DateTime.TryParse(pubDateStr, out var dt))
            {
                published = dt.ToUniversalTime();
            }

            if (!string.IsNullOrEmpty(title))
            {
                items.Add(new NewsItem
                {
                    Title = title,
                    Link = link,
                    Description = description.Length > 200 ? description[..200] + "…" : description,
                    Published = published,
                    Source = sourceName
                });
            }
        }

        return items;
    }
}
