namespace game2
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.update = new System.Windows.Forms.Timer(this.components);
            this.always = new System.Windows.Forms.Timer(this.components);
            this.seaweed = new System.Windows.Forms.Timer(this.components);
            this.fallingObjects = new System.Windows.Forms.Timer(this.components);
            this.addEnemy = new System.Windows.Forms.Timer(this.components);
            this.hungryFy = new System.Windows.Forms.Timer(this.components);
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.timer2 = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            // 
            // update
            // 
            this.update.Interval = 1;
            this.update.Tick += new System.EventHandler(this.update_Tick);
            // 
            // always
            // 
            this.always.Interval = 20;
            this.always.Tick += new System.EventHandler(this.always_Tick);
            // 
            // seaweed
            // 
            this.seaweed.Interval = 1000;
            this.seaweed.Tick += new System.EventHandler(this.seaweed_Tick);
            // 
            // fallingObjects
            // 
            this.fallingObjects.Interval = 3000;
            this.fallingObjects.Tick += new System.EventHandler(this.fallingObjects_Tick);
            // 
            // addEnemy
            // 
            this.addEnemy.Interval = 2000;
            // 
            // hungryFy
            // 
            this.hungryFy.Interval = 3000;
            this.hungryFy.Tick += new System.EventHandler(this.hungryFy_Tick);
            // 
            // timer2
            // 
            this.timer2.Tick += new System.EventHandler(this.timer2_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.CornflowerBlue;
            this.ClientSize = new System.Drawing.Size(1200, 703);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyDown);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyUp);
            this.ResumeLayout(false);

        }

        #endregion

       // private System.Windows.Forms.Label log1;
        private System.Windows.Forms.Timer update;
        private System.Windows.Forms.Timer always;
        private System.Windows.Forms.Timer seaweed;
        private System.Windows.Forms.Timer fallingObjects;
        private System.Windows.Forms.Timer addEnemy;
        private System.Windows.Forms.Timer hungryFy;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Timer timer2;
    }
}

