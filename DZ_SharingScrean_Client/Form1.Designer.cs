namespace DZ_SharingScrean_Client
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
            pictureBoxScreen = new PictureBox();
            btnStartStop = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBoxScreen).BeginInit();
            SuspendLayout();
            // 
            // pictureBoxScreen
            // 
            pictureBoxScreen.Location = new Point(12, 12);
            pictureBoxScreen.Name = "pictureBoxScreen";
            pictureBoxScreen.Size = new Size(631, 394);
            pictureBoxScreen.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxScreen.TabIndex = 0;
            pictureBoxScreen.TabStop = false;
            // 
            // btnStartStop
            // 
            btnStartStop.Location = new Point(665, 28);
            btnStartStop.Name = "btnStartStop";
            btnStartStop.Size = new Size(93, 24);
            btnStartStop.TabIndex = 1;
            btnStartStop.Text = "Start";
            btnStartStop.UseVisualStyleBackColor = true;
            btnStartStop.Click += btnStartStop_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 422);
            Controls.Add(btnStartStop);
            Controls.Add(pictureBoxScreen);
            Name = "Form1";
            Text = "Client";
            ((System.ComponentModel.ISupportInitialize)pictureBoxScreen).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBoxScreen;
        private Button btnStartStop;
    }
}
