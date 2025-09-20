using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.ServiceModel.Syndication;
using System.Threading.Tasks;
using System.Xml;

namespace NewsAggregator
{
    public class NewsFetcher
    {
        private static readonly HttpClient client = new HttpClient();

        public async Task<List<NewsItem>> GetHeadlinesAsync(string feedUrl)
        {
            var items = new List<NewsItem>();

            try
            {
                using var stream = await client.GetStreamAsync(feedUrl);
                using var reader = XmlReader.Create(stream);
                var feed = SyndicationFeed.Load(reader);

                foreach (var entry in feed.Items.Take(20))
                {
                    var img = entry.Links.FirstOrDefault(l => l.MediaType?.StartsWith("image") == true)?.Uri.ToString();

                    items.Add(new NewsItem
                    {
                        Title = entry.Title.Text,
                        Link = entry.Links.FirstOrDefault()?.Uri.ToString(),
                        Published = entry.PublishDate.UtcDateTime,
                        ImageUrl = img
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching {feedUrl}: {ex.Message}");
            }

            return items;
        }
    }
}
