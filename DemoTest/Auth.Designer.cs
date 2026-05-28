namespace DemoTest
{
    partial class Auth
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Auth));
            this.label1 = new System.Windows.Forms.Label();
            this.LoginTextBox = new System.Windows.Forms.TextBox();
            this.PasswordTextBox = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.LeftTPictureBox = new System.Windows.Forms.PictureBox();
            this.RightTPictureBox = new System.Windows.Forms.PictureBox();
            this.LeftBPictureBox = new System.Windows.Forms.PictureBox();
            this.RightBPictureBox = new System.Windows.Forms.PictureBox();
            this.RefreshButton = new System.Windows.Forms.Button();
            this.LoginButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.LeftTPictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RightTPictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.LeftBPictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RightBPictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(31, 37);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(38, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Логин";
            // 
            // LoginTextBox
            // 
            this.LoginTextBox.Location = new System.Drawing.Point(34, 53);
            this.LoginTextBox.Name = "LoginTextBox";
            this.LoginTextBox.Size = new System.Drawing.Size(125, 20);
            this.LoginTextBox.TabIndex = 1;
            // 
            // PasswordTextBox
            // 
            this.PasswordTextBox.Location = new System.Drawing.Point(34, 106);
            this.PasswordTextBox.Name = "PasswordTextBox";
            this.PasswordTextBox.PasswordChar = '^';
            this.PasswordTextBox.Size = new System.Drawing.Size(125, 20);
            this.PasswordTextBox.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(31, 90);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(45, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Пароль";
            // 
            // LeftTPictureBox
            // 
            this.LeftTPictureBox.Image = ((System.Drawing.Image)(resources.GetObject("LeftTPictureBox.Image")));
            this.LeftTPictureBox.Location = new System.Drawing.Point(12, 189);
            this.LeftTPictureBox.Name = "LeftTPictureBox";
            this.LeftTPictureBox.Size = new System.Drawing.Size(76, 68);
            this.LeftTPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.LeftTPictureBox.TabIndex = 4;
            this.LeftTPictureBox.TabStop = false;
            // 
            // RightTPictureBox
            // 
            this.RightTPictureBox.Image = ((System.Drawing.Image)(resources.GetObject("RightTPictureBox.Image")));
            this.RightTPictureBox.Location = new System.Drawing.Point(94, 189);
            this.RightTPictureBox.Name = "RightTPictureBox";
            this.RightTPictureBox.Size = new System.Drawing.Size(76, 68);
            this.RightTPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.RightTPictureBox.TabIndex = 5;
            this.RightTPictureBox.TabStop = false;
            // 
            // LeftBPictureBox
            // 
            this.LeftBPictureBox.Image = ((System.Drawing.Image)(resources.GetObject("LeftBPictureBox.Image")));
            this.LeftBPictureBox.Location = new System.Drawing.Point(12, 263);
            this.LeftBPictureBox.Name = "LeftBPictureBox";
            this.LeftBPictureBox.Size = new System.Drawing.Size(76, 68);
            this.LeftBPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.LeftBPictureBox.TabIndex = 6;
            this.LeftBPictureBox.TabStop = false;
            // 
            // RightBPictureBox
            // 
            this.RightBPictureBox.Image = ((System.Drawing.Image)(resources.GetObject("RightBPictureBox.Image")));
            this.RightBPictureBox.Location = new System.Drawing.Point(94, 263);
            this.RightBPictureBox.Name = "RightBPictureBox";
            this.RightBPictureBox.Size = new System.Drawing.Size(76, 68);
            this.RightBPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.RightBPictureBox.TabIndex = 7;
            this.RightBPictureBox.TabStop = false;
            // 
            // RefreshButton
            // 
            this.RefreshButton.Location = new System.Drawing.Point(197, 207);
            this.RefreshButton.Name = "RefreshButton";
            this.RefreshButton.Size = new System.Drawing.Size(88, 35);
            this.RefreshButton.TabIndex = 8;
            this.RefreshButton.Text = "Перемешать";
            this.RefreshButton.UseVisualStyleBackColor = true;
            this.RefreshButton.Click += new System.EventHandler(this.RefreshButton_Click);
            // 
            // LoginButton
            // 
            this.LoginButton.Location = new System.Drawing.Point(197, 276);
            this.LoginButton.Name = "LoginButton";
            this.LoginButton.Size = new System.Drawing.Size(88, 35);
            this.LoginButton.TabIndex = 9;
            this.LoginButton.Text = "Войти";
            this.LoginButton.UseVisualStyleBackColor = true;
            this.LoginButton.Click += new System.EventHandler(this.LoginButton_Click);
            // 
            // Auth
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(321, 450);
            this.Controls.Add(this.LoginButton);
            this.Controls.Add(this.RefreshButton);
            this.Controls.Add(this.RightBPictureBox);
            this.Controls.Add(this.LeftBPictureBox);
            this.Controls.Add(this.RightTPictureBox);
            this.Controls.Add(this.LeftTPictureBox);
            this.Controls.Add(this.PasswordTextBox);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.LoginTextBox);
            this.Controls.Add(this.label1);
            this.MaximumSize = new System.Drawing.Size(337, 489);
            this.MinimumSize = new System.Drawing.Size(337, 489);
            this.Name = "Auth";
            this.Text = "Авторизация";
            ((System.ComponentModel.ISupportInitialize)(this.LeftTPictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RightTPictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.LeftBPictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RightBPictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox LoginTextBox;
        private System.Windows.Forms.TextBox PasswordTextBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox LeftTPictureBox;
        private System.Windows.Forms.PictureBox RightTPictureBox;
        private System.Windows.Forms.PictureBox LeftBPictureBox;
        private System.Windows.Forms.PictureBox RightBPictureBox;
        private System.Windows.Forms.Button RefreshButton;
        private System.Windows.Forms.Button LoginButton;
    }
}