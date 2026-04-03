namespace Lab1_6
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private ListBox listBox1;
        private Button buttonStart;
        private Button buttonStop;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            listBox1 = new ListBox();
            buttonStart = new Button();
            buttonStop = new Button();
            SuspendLayout();
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 20;
            listBox1.Location = new Point(30, 30);
            listBox1.Size = new Size(300, 200);
            // 
            // buttonStart
            // 
            buttonStart.Location = new Point(30, 250);
            buttonStart.Size = new Size(120, 40);
            buttonStart.Text = "Start";
            buttonStart.Click += buttonStart_Click;
            // 
            // buttonStop
            // 
            buttonStop.Location = new Point(210, 250);
            buttonStop.Size = new Size(120, 40);
            buttonStop.Text = "Stop";
            buttonStop.Click += buttonStop_Click;
            // 
            // Form1
            // 
            ClientSize = new Size(360, 320);
            Controls.Add(listBox1);
            Controls.Add(buttonStart);
            Controls.Add(buttonStop);
            Text = "Lab1_6";
            ResumeLayout(false);
        }
    }
}