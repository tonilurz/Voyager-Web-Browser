namespace Voyager
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonGO_Click(object sender, EventArgs e)
        {
            //When the user clicks the Search Button they are raising the event
            //Gets the URL from the address bar and navigates to it
            string url = textBoxSearchBar.Text;

            //Check the url the users typed in and correct the most common errors to help the user
            if (!url.StartsWith("http"))
            {
                //Adds the prefix if missing
                url = "https://" + url;
            }
            //Check if the user left the search bar blank
            if (textBoxSearchBar.Text == string.Empty.Trim())
            {
                // Message box to alert the user
                MessageBox.Show("Please enter a valid URL.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            // Navigate to the URL
            else
            {
                webView21Main.CoreWebView2.Navigate(url);
            }
        }

        private void buttonReset_Click(object sender, EventArgs e)
        {
            //This will allow the user to reseet the address 
            webView21Main.Stop();
            webView21Main.GoBack();
        }

        private void buttonReset2_Click(object sender, EventArgs e)
        {
            webView212.Stop();
            webView212.GoBack();
        }

        private void buttonGo2_Click(object sender, EventArgs e)
        {

            //When the user clicks the Search Button they are raising the event
            //Gets the URL from the address bar and navigates to it
            string url = textBoxSearchBar2.Text;

            //Check the url the users typed in and correct the most common errors to help the user
            if (!url.StartsWith("http"))
            {
                //Adds the prefix if missing
                url = "https://" + url;
            }
            //Check if the user left the search bar blank
            if (textBoxSearchBar2.Text == string.Empty.Trim())
            {
                // Message box to alert the user
                MessageBox.Show("Please enter a valid URL.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            // Navigate to the URL
            else
            {
                webView212.CoreWebView2.Navigate(url);
            }

        }
    }
}
