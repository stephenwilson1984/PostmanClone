namespace PostmanClone;

partial class Dashboard
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        headerLabel = new Label();
        urlTextbox = new TextBox();
        sendButton = new Button();
        responseTextbox = new TextBox();
        responseLabel = new Label();
        statusStrip = new StatusStrip();
        systemStatus = new ToolStripStatusLabel();
        statusStrip.SuspendLayout();
        SuspendLayout();
        // 
        // headerLabel
        // 
        headerLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        headerLabel.Font = new Font("Segoe UI", 26.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
        headerLabel.Location = new Point(12, 9);
        headerLabel.Name = "headerLabel";
        headerLabel.Size = new Size(982, 47);
        headerLabel.TabIndex = 1;
        headerLabel.Text = "Postman Clone";
        headerLabel.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // urlTextbox
        // 
        urlTextbox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        urlTextbox.Location = new Point(12, 91);
        urlTextbox.Name = "urlTextbox";
        urlTextbox.PlaceholderText = "Enter URL";
        urlTextbox.Size = new Size(842, 29);
        urlTextbox.TabIndex = 3;
        // 
        // sendButton
        // 
        sendButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        sendButton.Location = new Point(860, 91);
        sendButton.Name = "sendButton";
        sendButton.Size = new Size(134, 29);
        sendButton.TabIndex = 4;
        sendButton.Text = "Send";
        sendButton.UseVisualStyleBackColor = true;
        sendButton.Click += sendButton_Click;
        // 
        // responseTextbox
        // 
        responseTextbox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        responseTextbox.BackColor = Color.White;
        responseTextbox.Location = new Point(12, 161);
        responseTextbox.Multiline = true;
        responseTextbox.Name = "responseTextbox";
        responseTextbox.ReadOnly = true;
        responseTextbox.ScrollBars = ScrollBars.Both;
        responseTextbox.Size = new Size(984, 539);
        responseTextbox.TabIndex = 5;
        // 
        // responseLabel
        // 
        responseLabel.AutoSize = true;
        responseLabel.Location = new Point(12, 137);
        responseLabel.Name = "responseLabel";
        responseLabel.Size = new Size(77, 21);
        responseLabel.TabIndex = 6;
        responseLabel.Text = "Response";
        // 
        // statusStrip
        // 
        statusStrip.Items.AddRange(new ToolStripItem[] { systemStatus });
        statusStrip.Location = new Point(0, 703);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(1008, 26);
        statusStrip.TabIndex = 7;
        // 
        // systemStatus
        // 
        systemStatus.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
        systemStatus.Name = "systemStatus";
        systemStatus.Size = new Size(53, 21);
        systemStatus.Text = "Ready";
        // 
        // Dashboard
        // 
        AutoScaleDimensions = new SizeF(9F, 21F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1008, 729);
        Controls.Add(statusStrip);
        Controls.Add(responseLabel);
        Controls.Add(responseTextbox);
        Controls.Add(sendButton);
        Controls.Add(urlTextbox);
        Controls.Add(headerLabel);
        Font = new Font("Segoe UI", 12F);
        Margin = new Padding(4);
        Name = "Dashboard";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Postman Clone";
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label headerLabel;
    private TextBox urlTextbox;
    private Button sendButton;
    private TextBox responseTextbox;
    private Label responseLabel;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel systemStatus;
}
