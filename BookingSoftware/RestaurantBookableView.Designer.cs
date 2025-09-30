namespace BookingSoftware
{
    partial class RestaurantBookableView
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
            BookButton = new Button();
            DateLabel = new Label();
            LocationLabel = new Label();
            PublicRatingLabel = new Label();
            StarRatingLabel = new Label();
            PriceLabel = new Label();
            RestaurantLabel = new Label();
            BookedNumLabel = new Label();
            CuisineLabel = new Label();
            DiscountPriceLabel = new Label();
            CancellableLabel = new Label();
            SuspendLayout();
            // 
            // BookButton
            // 
            BookButton.Location = new Point(608, 88);
            BookButton.Name = "BookButton";
            BookButton.Size = new Size(70, 29);
            BookButton.TabIndex = 13;
            BookButton.Text = "Book";
            BookButton.UseVisualStyleBackColor = true;
            BookButton.Click += BookButton_Click;
            // 
            // DateLabel
            // 
            DateLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            DateLabel.AutoSize = true;
            DateLabel.Location = new Point(320, 51);
            DateLabel.Name = "DateLabel";
            DateLabel.Size = new Size(35, 20);
            DateLabel.TabIndex = 12;
            DateLabel.Text = "Day";
            // 
            // LocationLabel
            // 
            LocationLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            LocationLabel.AutoSize = true;
            LocationLabel.Font = new Font("Segoe UI", 12F);
            LocationLabel.Location = new Point(298, 11);
            LocationLabel.Name = "LocationLabel";
            LocationLabel.Size = new Size(87, 28);
            LocationLabel.TabIndex = 11;
            LocationLabel.Text = "Location";
            // 
            // PublicRatingLabel
            // 
            PublicRatingLabel.AutoSize = true;
            PublicRatingLabel.Location = new Point(16, 96);
            PublicRatingLabel.Name = "PublicRatingLabel";
            PublicRatingLabel.Size = new Size(92, 20);
            PublicRatingLabel.TabIndex = 10;
            PublicRatingLabel.Text = "Public rating";
            // 
            // StarRatingLabel
            // 
            StarRatingLabel.AutoSize = true;
            StarRatingLabel.Location = new Point(16, 72);
            StarRatingLabel.Name = "StarRatingLabel";
            StarRatingLabel.Size = new Size(78, 20);
            StarRatingLabel.TabIndex = 9;
            StarRatingLabel.Text = "Star rating";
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
            PriceLabel.TabIndex = 8;
            PriceLabel.Text = "Price";
            // 
            // RestaurantLabel
            // 
            RestaurantLabel.AutoSize = true;
            RestaurantLabel.Font = new Font("Segoe UI", 12F, FontStyle.Underline);
            RestaurantLabel.Location = new Point(10, 11);
            RestaurantLabel.Name = "RestaurantLabel";
            RestaurantLabel.Size = new Size(131, 28);
            RestaurantLabel.TabIndex = 7;
            RestaurantLabel.Text = "RESTAURANT";
            // 
            // BookedNumLabel
            // 
            BookedNumLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BookedNumLabel.AutoSize = true;
            BookedNumLabel.Location = new Point(582, 64);
            BookedNumLabel.Name = "BookedNumLabel";
            BookedNumLabel.Size = new Size(100, 20);
            BookedNumLabel.TabIndex = 14;
            BookedNumLabel.Text = "Booking Num";
            // 
            // CuisineLabel
            // 
            CuisineLabel.AutoSize = true;
            CuisineLabel.Location = new Point(16, 48);
            CuisineLabel.Name = "CuisineLabel";
            CuisineLabel.Size = new Size(56, 20);
            CuisineLabel.TabIndex = 15;
            CuisineLabel.Text = "Cuisine";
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
            // RestaurantBookableView
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(CancellableLabel);
            Controls.Add(DiscountPriceLabel);
            Controls.Add(CuisineLabel);
            Controls.Add(BookedNumLabel);
            Controls.Add(BookButton);
            Controls.Add(DateLabel);
            Controls.Add(LocationLabel);
            Controls.Add(PublicRatingLabel);
            Controls.Add(StarRatingLabel);
            Controls.Add(PriceLabel);
            Controls.Add(RestaurantLabel);
            MaximumSize = new Size(690, 130);
            MinimumSize = new Size(690, 130);
            Name = "RestaurantBookableView";
            Size = new Size(688, 128);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button BookButton;
        private Label DateLabel;
        private Label LocationLabel;
        private Label PublicRatingLabel;
        private Label StarRatingLabel;
        private Label PriceLabel;
        private Label RestaurantLabel;
        private Label BookedNumLabel;
        private Label CuisineLabel;
        private Label DiscountPriceLabel;
        private Label CancellableLabel;
    }
}
