namespace PostmanClone;

public partial class Dashboard : Form
{
    public Dashboard()
    {
        InitializeComponent();
    }

    private async void sendButton_Click(object sender, EventArgs e)
    {
        // Validate the APi Url

        try
        {
            systemStatus.Text = "Calling Api...";

            // Sample code - replace with actual Api call
            await Task.Delay(2000);

            systemStatus.Text = "Ready";
        }
        catch (Exception ex)
        {
            responseTextbox.Text = $"Error: {ex.Message}";
            systemStatus.Text = "Error";
        }
    }
}
