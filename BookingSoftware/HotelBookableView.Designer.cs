namespace BookingSoftware
{
    partial class HotelBookableView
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            HotalLabel = new Label();
            PriceLabel = new Label();
            StarRatingLabel = new Label();
            PublicRatingLabel = new Label();
            LocationLabel = new Label();
            DateRangeLabel = new Label();
            BookButton = new Button();
            BookedNumLabel = new Label();
            DiscountPriceLabel = new Label();
            CancellableLabel = new Label();
            SuspendLayout();
            // 
            // HotalLabel
            // 
            HotalLabel.AutoSize = true;
            HotalLabel.Font = new Font("Segoe UI", 12F, FontStyle.Underline);
            HotalLabel.Location = new Point(8, 8);
            HotalLabel.Name = "HotalLabel";
            HotalLabel.Size = new Size(69, 28);
            HotalLabel.TabIndex = 0;
            HotalLabel.Text = "HOTEL";
            // 
            // PriceLabel
            // 
            PriceLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            PriceLabel.AutoSize = true;
            PriceLabel.Font = new Font("Segoe UI", 12F);
            PriceLabel.ForeColor = Color.DarkGreen;
            PriceLabel.Location = new Point(624, 8);
            PriceLabel.Name = "PriceLabel";
            PriceLabel.Size = new Size(54, 28);
            PriceLabel.TabIndex = 1;
            PriceLabel.Text = "Price";
            // 
            // StarRatingLabel
            // 
            StarRatingLabel.AutoSize = true;
            StarRatingLabel.Location = new Point(16, 48);
            StarRatingLabel.Name = "StarRatingLabel";
            StarRatingLabel.Size = new Size(78, 20);
            StarRatingLabel.TabIndex = 2;
            StarRatingLabel.Text = "Star rating";
            // 
            // PublicRatingLabel
            // 
            PublicRatingLabel.AutoSize = true;
            PublicRatingLabel.Location = new Point(16, 72);
            PublicRatingLabel.Name = "PublicRatingLabel";
            PublicRatingLabel.Size = new Size(92, 20);
            PublicRatingLabel.TabIndex = 3;
            PublicRatingLabel.Text = "Public rating";
            // 
            // LocationLabel
            // 
            LocationLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            LocationLabel.AutoSize = true;
            LocationLabel.Font = new Font("Segoe UI", 12F);
            LocationLabel.Location = new Point(296, 8);
            LocationLabel.Name = "LocationLabel";
            LocationLabel.Size = new Size(87, 28);
            LocationLabel.TabIndex = 4;
            LocationLabel.Text = "Location";
            // 
            // DateRangeLabel
            // 
            DateRangeLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            DateRangeLabel.AutoSize = true;
            DateRangeLabel.Location = new Point(304, 48);
            DateRangeLabel.Name = "DateRangeLabel";
            DateRangeLabel.Size = new Size(67, 20);
            DateRangeLabel.TabIndex = 5;
            DateRangeLabel.Text = "Day-Day";
            // 
            // BookButton
            // 
            BookButton.Location = new Point(608, 88);
            BookButton.Name = "BookButton";
            BookButton.Size = new Size(70, 29);
            BookButton.TabIndex = 6;
            BookButton.Text = "Book";
            BookButton.UseVisualStyleBackColor = true;
            BookButton.Click += BookButton_Click;
            // 
            // BookedNumLabel
            // 
            BookedNumLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BookedNumLabel.AutoSize = true;
            BookedNumLabel.Location = new Point(582, 64);
            BookedNumLabel.Name = "BookedNumLabel";
            BookedNumLabel.Size = new Size(100, 20);
            BookedNumLabel.TabIndex = 15;
            BookedNumLabel.Text = "Booking Num";
            // 
            // DiscountPriceLabel
            // 
            DiscountPriceLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            DiscountPriceLabel.AutoSize = true;
            DiscountPriceLabel.Font = new Font("Segoe UI", 12F);
            DiscountPriceLabel.ForeColor = Color.DarkGreen;
            DiscountPriceLabel.Location = new Point(624, 32);
            DiscountPriceLabel.Name = "DiscountPriceLabel";
            DiscountPriceLabel.Size = new Size(54, 28);
            DiscountPriceLabel.TabIndex = 16;
            DiscountPriceLabel.Text = "Price";
            DiscountPriceLabel.Visible = false;
            // 
            // CancellableLabel
            // 
            CancellableLabel.AutoSize = true;
            CancellableLabel.Location = new Point(294, 104);
            CancellableLabel.Name = "CancellableLabel";
            CancellableLabel.Size = new Size(86, 20);
            CancellableLabel.TabIndex = 17;
            CancellableLabel.Text = "Cancellable";
            // 
            // HotelBookableView
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(CancellableLabel);
            Controls.Add(DiscountPriceLabel);
            Controls.Add(BookedNumLabel);
            Controls.Add(BookButton);
            Controls.Add(DateRangeLabel);
            Controls.Add(LocationLabel);
            Controls.Add(PublicRatingLabel);
            Controls.Add(StarRatingLabel);
            Controls.Add(PriceLabel);
            Controls.Add(HotalLabel);
            MaximumSize = new Size(690, 130);
            MinimumSize = new Size(690, 130);
            Name = "HotelBookableView";
            Size = new Size(688, 128);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label HotalLabel;
        private Label PriceLabel;
        private Label StarRatingLabel;
        private Label PublicRatingLabel;
        private Label LocationLabel;
        private Label DateRangeLabel;
        private Button BookButton;
        private Label BookedNumLabel;
        private Label DiscountPriceLabel;
        private Label CancellableLabel;
    }
}
