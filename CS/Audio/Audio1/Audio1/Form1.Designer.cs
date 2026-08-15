namespace Audio1
{
    partial class Form1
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
   btnPlay = new Button();
   btnStop = new Button();
   SuspendLayout();
   // 
   // btnPlay
   // 
   btnPlay.Location = new Point(0, 1);
   btnPlay.Name = "btnPlay";
   btnPlay.Size = new Size(75, 23);
   btnPlay.TabIndex = 0;
   btnPlay.Text = "播放";
   btnPlay.UseVisualStyleBackColor = true;
   btnPlay.Click += btnPlay_Click;
   // 
   // btnStop
   // 
   btnStop.Location = new Point(363, 214);
   btnStop.Name = "btnStop";
   btnStop.Size = new Size(75, 23);
   btnStop.TabIndex = 1;
   btnStop.Text = "暂停";
   btnStop.UseVisualStyleBackColor = true;
   btnStop.Click += btnStop_Click;
   // 
   // Form1
   // 
   AutoScaleDimensions = new SizeF(7F, 17F);
   AutoScaleMode = AutoScaleMode.Font;
   ClientSize = new Size(800, 450);
   Controls.Add(btnPlay);
   Controls.Add(btnStop);
   Name = "Form1";
   Text = "播放器练习";
   ResumeLayout(false);
  }

  #endregion

  private Button btnPlay;
  private Button btnStop;
 }
}
