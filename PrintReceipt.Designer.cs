namespace possystem
{
    partial class PrintReceipt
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PrintReceipt));
            lblorder = new Label();
            lbltotal = new Label();
            lblchange = new Label();
            lblpay = new Label();
            btnlogout = new Button();
            btnback = new Button();
            SuspendLayout();
            // 
            // lblorder
            // 
            lblorder.AutoSize = true;
            lblorder.BackColor = Color.Transparent;
            lblorder.Location = new Point(252, 257);
            lblorder.Name = "lblorder";
            lblorder.Size = new Size(64, 25);
            lblorder.TabIndex = 0;
            lblorder.Text = "order: ";
            // 
            // lbltotal
            // 
            lbltotal.BackColor = Color.Transparent;
            lbltotal.Location = new Point(252, 447);
            lbltotal.Name = "lbltotal";
            lbltotal.Size = new Size(232, 45);
            lbltotal.TabIndex = 1;
            lbltotal.Text = "total: ";
            // 
            // lblchange
            // 
            lblchange.BackColor = Color.Transparent;
            lblchange.Location = new Point(252, 594);
            lblchange.Name = "lblchange";
            lblchange.Size = new Size(154, 45);
            lblchange.TabIndex = 2;
            lblchange.Text = "change: ";
            // 
            // lblpay
            // 
            lblpay.BackColor = Color.Transparent;
            lblpay.Location = new Point(252, 521);
            lblpay.Name = "lblpay";
            lblpay.Size = new Size(154, 45);
            lblpay.TabIndex = 3;
            lblpay.Text = "payment: ";
            // 
            // btnlogout
            // 
            btnlogout.BackColor = Color.Red;
            btnlogout.ForeColor = Color.White;
            btnlogout.Location = new Point(44, 630);
            btnlogout.Name = "btnlogout";
            btnlogout.Size = new Size(112, 34);
            btnlogout.TabIndex = 4;
            btnlogout.Text = "Logout";
            btnlogout.UseVisualStyleBackColor = false;
            btnlogout.Click += btnlogout_Click;
            // 
            // btnback
            // 
            btnback.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnback.Location = new Point(44, 32);
            btnback.Name = "btnback";
            btnback.Size = new Size(112, 34);
            btnback.TabIndex = 5;
            btnback.Text = "Back";
            btnback.UseVisualStyleBackColor = true;
            btnback.Click += btnback_Click;
            // 
            // PrintReceipt
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(982, 698);
            Controls.Add(btnback);
            Controls.Add(btnlogout);
            Controls.Add(lblchange);
            Controls.Add(lblpay);
            Controls.Add(lbltotal);
            Controls.Add(lblorder);
            DoubleBuffered = true;
            Name = "PrintReceipt";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Receipt";
            Load += Form3_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblorder;
        private Label lbltotal;
        private Label lblchange;
        private Label lblpay;
        private Button btnlogout;
        private Button btnback;
    }
}