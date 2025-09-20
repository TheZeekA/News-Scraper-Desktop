using System.Collections.Generic;
using System.Windows;

namespace News_Scraper
{
    public partial class FeedsManager : Window
    {
        public List<string> Feeds { get; private set; }

        public FeedsManager(List<string> feeds)
        {
            InitializeComponent();
            Feeds = feeds ?? new List<string>();
            FeedList.ItemsSource = Feeds;
        }

        private void AddFeed_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(FeedInput.Text))
            {
                var newFeed = FeedInput.Text.Trim();
                if (!Feeds.Contains(newFeed))
                {
                    Feeds.Add(newFeed);
                    FeedList.Items.Refresh();
                    FeedInput.Clear();
                }
                else
                {
                    MessageBox.Show("This feed is already in the list.", "Duplicate Feed", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        private void RemoveFeed_Click(object sender, RoutedEventArgs e)
        {
            if (FeedList.SelectedItem is string feed)
            {
                Feeds.Remove(feed);
                FeedList.Items.Refresh();
            }
        }

        private void SaveClose_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            Close();
        }
    }
}
