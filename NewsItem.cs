using System;

namespace NewsAggregator
{
    public class NewsItem
    {
        public string Title { get; set; }
        public string Link { get; set; }
        public DateTime Published { get; set; }
        public string ImageUrl { get; set; }
    }
}
