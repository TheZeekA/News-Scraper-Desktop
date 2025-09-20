using NewsAggregator;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace News_Scraper
{
    public partial class MainWindow : Window
    {
        private readonly NewsFetcher fetcher = new NewsFetcher();
        private readonly string feedsFile = "feeds.json";
        private List<string> feeds = new List<string>();

        public MainWindow()
        {
            InitializeComponent();
            LoadFeeds();
            LoadHeadlines();
        }

        private void LoadFeeds()
        {
            if (File.Exists(feedsFile))
            {
                var json = File.ReadAllText(feedsFile);
                feeds = JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();
            }
            else
            {
                feeds = new List<string>
                {
                    "https://feeds.bbci.co.uk/news/rss.xml",
                    "https://rss.cnn.com/rss/edition.rss",
                    "https://www.reuters.com/rssFeed/worldNews"
                };
                SaveFeeds();
            }
        }

        private void SaveFeeds()
        {
            var json = JsonSerializer.Serialize(feeds);
            File.WriteAllText(feedsFile, json);
        }

        private async void LoadHeadlines()
        {
            var allNews = new List<NewsItem>();

            var tasks = new List<Task<List<NewsItem>>>();
            foreach (var feed in feeds)
                tasks.Add(fetcher.GetHeadlinesAsync(feed));

            var results = await Task.WhenAll(tasks);
            foreach (var r in results) allNews.AddRange(r);

            // Sort newest first
            allNews.Sort((a, b) => b.Published.CompareTo(a.Published));

            NewsList.ItemsSource = allNews;
        }

        // Fixed: use FrameworkElement to get DataContext
        private async void Headline_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is FrameworkElement fe && fe.DataContext is NewsItem item && !string.IsNullOrEmpty(item.Link))
            {
                await ArticleViewer.EnsureCoreWebView2Async(null);
                ArticleViewer.CoreWebView2.Navigate(item.Link);
            }
        }

        private void ManageFeeds_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new FeedsManager(new List<string>(feeds));
            dlg.Owner = this;
            if (dlg.ShowDialog() == true)
            {
                feeds = dlg.Feeds;
                SaveFeeds();
                LoadHeadlines();
            }
        }
    }
}
