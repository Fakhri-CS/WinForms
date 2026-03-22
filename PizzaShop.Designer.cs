namespace WindowsFormsApp1
{
    partial class PizzaShop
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
            this.label1 = new System.Windows.Forms.Label();
            this.gpSize = new System.Windows.Forms.GroupBox();
            this.rbLarge = new System.Windows.Forms.RadioButton();
            this.rbMedium = new System.Windows.Forms.RadioButton();
            this.rbSmall = new System.Windows.Forms.RadioButton();
            this.gpToppings = new System.Windows.Forms.GroupBox();
            this.cbGreenPeppers = new System.Windows.Forms.CheckBox();
            this.cbOlives = new System.Windows.Forms.CheckBox();
            this.cbMushrooms = new System.Windows.Forms.CheckBox();
            this.cbExtraCheese = new System.Windows.Forms.CheckBox();
            this.cbTomatoes = new System.Windows.Forms.CheckBox();
            this.cbOnion = new System.Windows.Forms.CheckBox();
            this.gpCrust = new System.Windows.Forms.GroupBox();
            this.rbThickCrust = new System.Windows.Forms.RadioButton();
            this.rbThinCrust = new System.Windows.Forms.RadioButton();
            this.gpPlace = new System.Windows.Forms.GroupBox();
            this.rbTakeOut = new System.Windows.Forms.RadioButton();
            this.rbEatIn = new System.Windows.Forms.RadioButton();
            this.gpSummry = new System.Windows.Forms.GroupBox();
            this.WhereToEat = new System.Windows.Forms.Label();
            this.Crust = new System.Windows.Forms.Label();
            this.Toppings = new System.Windows.Forms.Label();
            this.Size = new System.Windows.Forms.Label();
            this.TotalPrice = new System.Windows.Forms.Label();
            this.label = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnOrder = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.orderQuantity = new System.Windows.Forms.NumericUpDown();
            this.gpSize.SuspendLayout();
            this.gpToppings.SuspendLayout();
            this.gpCrust.SuspendLayout();
            this.gpPlace.SuspendLayout();
            this.gpSummry.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.orderQuantity)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Ivory;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(413, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(302, 45);
            this.label1.TabIndex = 0;
            this.label1.Text = "Make your pizza";
            // 
            // gpSize
            // 
            this.gpSize.BackColor = System.Drawing.Color.Beige;
            this.gpSize.Controls.Add(this.rbLarge);
            this.gpSize.Controls.Add(this.rbMedium);
            this.gpSize.Controls.Add(this.rbSmall);
            this.gpSize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.gpSize.Font = new System.Drawing.Font("Stencil", 14F);
            this.gpSize.ForeColor = System.Drawing.SystemColors.ControlText;
            this.gpSize.Location = new System.Drawing.Point(52, 125);
            this.gpSize.Name = "gpSize";
            this.gpSize.Size = new System.Drawing.Size(208, 149);
            this.gpSize.TabIndex = 1;
            this.gpSize.TabStop = false;
            this.gpSize.Text = "size";
            // 
            // rbLarge
            // 
            this.rbLarge.AutoSize = true;
            this.rbLarge.Font = new System.Drawing.Font("Stencil", 10F);
            this.rbLarge.Location = new System.Drawing.Point(43, 100);
            this.rbLarge.Name = "rbLarge";
            this.rbLarge.Size = new System.Drawing.Size(83, 24);
            this.rbLarge.TabIndex = 7;
            this.rbLarge.TabStop = true;
            this.rbLarge.Tag = "30";
            this.rbLarge.Text = "Large";
            this.rbLarge.UseVisualStyleBackColor = true;
            this.rbLarge.CheckedChanged += new System.EventHandler(this.rbLarge_CheckedChanged);
            // 
            // rbMedium
            // 
            this.rbMedium.AutoSize = true;
            this.rbMedium.Font = new System.Drawing.Font("Stencil", 10F);
            this.rbMedium.Location = new System.Drawing.Point(43, 67);
            this.rbMedium.Name = "rbMedium";
            this.rbMedium.Size = new System.Drawing.Size(96, 24);
            this.rbMedium.TabIndex = 6;
            this.rbMedium.TabStop = true;
            this.rbMedium.Tag = "20";
            this.rbMedium.Text = "Medium";
            this.rbMedium.UseVisualStyleBackColor = true;
            this.rbMedium.CheckedChanged += new System.EventHandler(this.rbMedium_CheckedChanged);
            // 
            // rbSmall
            // 
            this.rbSmall.AutoSize = true;
            this.rbSmall.Font = new System.Drawing.Font("Stencil", 10F);
            this.rbSmall.Location = new System.Drawing.Point(43, 34);
            this.rbSmall.Name = "rbSmall";
            this.rbSmall.Size = new System.Drawing.Size(82, 24);
            this.rbSmall.TabIndex = 5;
            this.rbSmall.TabStop = true;
            this.rbSmall.Tag = "10";
            this.rbSmall.Text = "Small";
            this.rbSmall.UseVisualStyleBackColor = true;
            this.rbSmall.CheckedChanged += new System.EventHandler(this.rbSmall_CheckedChanged);
            // 
            // gpToppings
            // 
            this.gpToppings.BackColor = System.Drawing.Color.Beige;
            this.gpToppings.Controls.Add(this.cbGreenPeppers);
            this.gpToppings.Controls.Add(this.cbOlives);
            this.gpToppings.Controls.Add(this.cbMushrooms);
            this.gpToppings.Controls.Add(this.cbExtraCheese);
            this.gpToppings.Controls.Add(this.cbTomatoes);
            this.gpToppings.Controls.Add(this.cbOnion);
            this.gpToppings.Font = new System.Drawing.Font("Stencil", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gpToppings.Location = new System.Drawing.Point(360, 88);
            this.gpToppings.Name = "gpToppings";
            this.gpToppings.Size = new System.Drawing.Size(379, 186);
            this.gpToppings.TabIndex = 2;
            this.gpToppings.TabStop = false;
            this.gpToppings.Text = "Toppings";
            this.gpToppings.Enter += new System.EventHandler(this.gpToppings_Enter);
            // 
            // cbGreenPeppers
            // 
            this.cbGreenPeppers.AutoSize = true;
            this.cbGreenPeppers.Font = new System.Drawing.Font("Stencil", 10F);
            this.cbGreenPeppers.Location = new System.Drawing.Point(200, 129);
            this.cbGreenPeppers.Name = "cbGreenPeppers";
            this.cbGreenPeppers.Size = new System.Drawing.Size(164, 24);
            this.cbGreenPeppers.TabIndex = 14;
            this.cbGreenPeppers.Tag = "10";
            this.cbGreenPeppers.Text = "Green Peppers";
            this.cbGreenPeppers.UseVisualStyleBackColor = true;
            this.cbGreenPeppers.CheckedChanged += new System.EventHandler(this.cbGreenPeppers_CheckedChanged);
            // 
            // cbOlives
            // 
            this.cbOlives.AutoSize = true;
            this.cbOlives.Font = new System.Drawing.Font("Stencil", 10F);
            this.cbOlives.Location = new System.Drawing.Point(200, 86);
            this.cbOlives.Name = "cbOlives";
            this.cbOlives.Size = new System.Drawing.Size(88, 24);
            this.cbOlives.TabIndex = 13;
            this.cbOlives.Tag = "10";
            this.cbOlives.Text = "Olives";
            this.cbOlives.UseVisualStyleBackColor = true;
            this.cbOlives.CheckedChanged += new System.EventHandler(this.cbOlives_CheckedChanged);
            // 
            // cbMushrooms
            // 
            this.cbMushrooms.AutoSize = true;
            this.cbMushrooms.Font = new System.Drawing.Font("Stencil", 10F);
            this.cbMushrooms.Location = new System.Drawing.Point(34, 86);
            this.cbMushrooms.Name = "cbMushrooms";
            this.cbMushrooms.Size = new System.Drawing.Size(136, 24);
            this.cbMushrooms.TabIndex = 10;
            this.cbMushrooms.Tag = "10";
            this.cbMushrooms.Text = "Mushrooms";
            this.cbMushrooms.UseVisualStyleBackColor = true;
            this.cbMushrooms.CheckedChanged += new System.EventHandler(this.cbMushrooms_CheckedChanged);
            // 
            // cbExtraCheese
            // 
            this.cbExtraCheese.AutoSize = true;
            this.cbExtraCheese.Font = new System.Drawing.Font("Stencil", 10F);
            this.cbExtraCheese.Location = new System.Drawing.Point(34, 43);
            this.cbExtraCheese.Name = "cbExtraCheese";
            this.cbExtraCheese.Size = new System.Drawing.Size(151, 24);
            this.cbExtraCheese.TabIndex = 9;
            this.cbExtraCheese.Tag = "10";
            this.cbExtraCheese.Text = "Extra Cheese";
            this.cbExtraCheese.UseVisualStyleBackColor = true;
            this.cbExtraCheese.CheckedChanged += new System.EventHandler(this.cbExtraCheese_CheckedChanged);
            // 
            // cbTomatoes
            // 
            this.cbTomatoes.AutoSize = true;
            this.cbTomatoes.Font = new System.Drawing.Font("Stencil", 10F);
            this.cbTomatoes.Location = new System.Drawing.Point(34, 129);
            this.cbTomatoes.Name = "cbTomatoes";
            this.cbTomatoes.Size = new System.Drawing.Size(117, 24);
            this.cbTomatoes.TabIndex = 11;
            this.cbTomatoes.Tag = "10";
            this.cbTomatoes.Text = "Tomatoes";
            this.cbTomatoes.UseVisualStyleBackColor = true;
            this.cbTomatoes.CheckedChanged += new System.EventHandler(this.cbTomatoes_CheckedChanged);
            // 
            // cbOnion
            // 
            this.cbOnion.AutoSize = true;
            this.cbOnion.Font = new System.Drawing.Font("Stencil", 10F);
            this.cbOnion.Location = new System.Drawing.Point(200, 43);
            this.cbOnion.Name = "cbOnion";
            this.cbOnion.Size = new System.Drawing.Size(82, 24);
            this.cbOnion.TabIndex = 12;
            this.cbOnion.Tag = "10";
            this.cbOnion.Text = "Onion";
            this.cbOnion.UseVisualStyleBackColor = true;
            this.cbOnion.CheckedChanged += new System.EventHandler(this.cbOnion_CheckedChanged);
            // 
            // gpCrust
            // 
            this.gpCrust.BackColor = System.Drawing.Color.Beige;
            this.gpCrust.Controls.Add(this.rbThickCrust);
            this.gpCrust.Controls.Add(this.rbThinCrust);
            this.gpCrust.Font = new System.Drawing.Font("Stencil", 14F);
            this.gpCrust.Location = new System.Drawing.Point(52, 343);
            this.gpCrust.Name = "gpCrust";
            this.gpCrust.Size = new System.Drawing.Size(208, 131);
            this.gpCrust.TabIndex = 3;
            this.gpCrust.TabStop = false;
            this.gpCrust.Text = "Crust Type";
            // 
            // rbThickCrust
            // 
            this.rbThickCrust.AutoSize = true;
            this.rbThickCrust.Font = new System.Drawing.Font("Stencil", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbThickCrust.Location = new System.Drawing.Point(37, 71);
            this.rbThickCrust.Name = "rbThickCrust";
            this.rbThickCrust.Size = new System.Drawing.Size(140, 24);
            this.rbThickCrust.TabIndex = 5;
            this.rbThickCrust.TabStop = true;
            this.rbThickCrust.Tag = "20";
            this.rbThickCrust.Text = "Thick Crust";
            this.rbThickCrust.UseVisualStyleBackColor = true;
            this.rbThickCrust.CheckedChanged += new System.EventHandler(this.rbThickCrust_CheckedChanged);
            // 
            // rbThinCrust
            // 
            this.rbThinCrust.AutoSize = true;
            this.rbThinCrust.Font = new System.Drawing.Font("Stencil", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbThinCrust.Location = new System.Drawing.Point(37, 35);
            this.rbThinCrust.Name = "rbThinCrust";
            this.rbThinCrust.Size = new System.Drawing.Size(129, 24);
            this.rbThinCrust.TabIndex = 4;
            this.rbThinCrust.TabStop = true;
            this.rbThinCrust.Tag = "10";
            this.rbThinCrust.Text = "Thin Crust";
            this.rbThinCrust.UseVisualStyleBackColor = true;
            this.rbThinCrust.CheckedChanged += new System.EventHandler(this.rbThinCrust_CheckedChanged);
            // 
            // gpPlace
            // 
            this.gpPlace.BackColor = System.Drawing.Color.Beige;
            this.gpPlace.Controls.Add(this.rbTakeOut);
            this.gpPlace.Controls.Add(this.rbEatIn);
            this.gpPlace.Font = new System.Drawing.Font("Stencil", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gpPlace.Location = new System.Drawing.Point(380, 356);
            this.gpPlace.Name = "gpPlace";
            this.gpPlace.Size = new System.Drawing.Size(335, 92);
            this.gpPlace.TabIndex = 4;
            this.gpPlace.TabStop = false;
            this.gpPlace.Text = "Where to eat";
            // 
            // rbTakeOut
            // 
            this.rbTakeOut.AutoSize = true;
            this.rbTakeOut.Font = new System.Drawing.Font("Stencil", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbTakeOut.Location = new System.Drawing.Point(200, 40);
            this.rbTakeOut.Name = "rbTakeOut";
            this.rbTakeOut.Size = new System.Drawing.Size(110, 24);
            this.rbTakeOut.TabIndex = 1;
            this.rbTakeOut.TabStop = true;
            this.rbTakeOut.Text = "Take Out";
            this.rbTakeOut.UseVisualStyleBackColor = true;
            this.rbTakeOut.CheckedChanged += new System.EventHandler(this.rbTakeOut_CheckedChanged);
            // 
            // rbEatIn
            // 
            this.rbEatIn.AutoSize = true;
            this.rbEatIn.Font = new System.Drawing.Font("Stencil", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbEatIn.Location = new System.Drawing.Point(23, 40);
            this.rbEatIn.Name = "rbEatIn";
            this.rbEatIn.Size = new System.Drawing.Size(83, 24);
            this.rbEatIn.TabIndex = 0;
            this.rbEatIn.TabStop = true;
            this.rbEatIn.Text = "Eat In";
            this.rbEatIn.UseVisualStyleBackColor = true;
            this.rbEatIn.CheckedChanged += new System.EventHandler(this.rbEatIn_CheckedChanged);
            // 
            // gpSummry
            // 
            this.gpSummry.BackColor = System.Drawing.Color.Beige;
            this.gpSummry.Controls.Add(this.WhereToEat);
            this.gpSummry.Controls.Add(this.Crust);
            this.gpSummry.Controls.Add(this.Toppings);
            this.gpSummry.Controls.Add(this.Size);
            this.gpSummry.Controls.Add(this.TotalPrice);
            this.gpSummry.Controls.Add(this.label);
            this.gpSummry.Controls.Add(this.label5);
            this.gpSummry.Controls.Add(this.label4);
            this.gpSummry.Controls.Add(this.label3);
            this.gpSummry.Controls.Add(this.label2);
            this.gpSummry.Font = new System.Drawing.Font("Stencil", 14F);
            this.gpSummry.Location = new System.Drawing.Point(839, 88);
            this.gpSummry.Name = "gpSummry";
            this.gpSummry.Size = new System.Drawing.Size(280, 386);
            this.gpSummry.TabIndex = 5;
            this.gpSummry.TabStop = false;
            this.gpSummry.Text = "Order Summry";
            // 
            // WhereToEat
            // 
            this.WhereToEat.AutoSize = true;
            this.WhereToEat.ForeColor = System.Drawing.Color.Red;
            this.WhereToEat.Location = new System.Drawing.Point(152, 204);
            this.WhereToEat.Name = "WhereToEat";
            this.WhereToEat.Size = new System.Drawing.Size(0, 29);
            this.WhereToEat.TabIndex = 9;
            // 
            // Crust
            // 
            this.Crust.AutoSize = true;
            this.Crust.ForeColor = System.Drawing.Color.Red;
            this.Crust.Location = new System.Drawing.Point(134, 166);
            this.Crust.Name = "Crust";
            this.Crust.Size = new System.Drawing.Size(0, 29);
            this.Crust.TabIndex = 8;
            // 
            // Toppings
            // 
            this.Toppings.AutoSize = true;
            this.Toppings.Font = new System.Drawing.Font("Stencil", 8F);
            this.Toppings.ForeColor = System.Drawing.Color.Red;
            this.Toppings.Location = new System.Drawing.Point(117, 90);
            this.Toppings.MaximumSize = new System.Drawing.Size(200, 100);
            this.Toppings.Name = "Toppings";
            this.Toppings.Size = new System.Drawing.Size(0, 17);
            this.Toppings.TabIndex = 7;
            // 
            // Size
            // 
            this.Size.AutoSize = true;
            this.Size.ForeColor = System.Drawing.Color.Red;
            this.Size.Location = new System.Drawing.Point(71, 38);
            this.Size.Name = "Size";
            this.Size.Size = new System.Drawing.Size(0, 29);
            this.Size.TabIndex = 6;
            // 
            // TotalPrice
            // 
            this.TotalPrice.AutoSize = true;
            this.TotalPrice.Font = new System.Drawing.Font("Stencil", 19F);
            this.TotalPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.TotalPrice.Location = new System.Drawing.Point(159, 255);
            this.TotalPrice.Name = "TotalPrice";
            this.TotalPrice.Size = new System.Drawing.Size(0, 38);
            this.TotalPrice.TabIndex = 5;
            this.TotalPrice.UseWaitCursor = true;
            // 
            // label
            // 
            this.label.AutoSize = true;
            this.label.Font = new System.Drawing.Font("Stencil", 10F);
            this.label.Location = new System.Drawing.Point(15, 254);
            this.label.Name = "label";
            this.label.Size = new System.Drawing.Size(119, 20);
            this.label.TabIndex = 4;
            this.label.Text = "Total Price:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Stencil", 10F);
            this.label5.Location = new System.Drawing.Point(15, 210);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(133, 20);
            this.label5.TabIndex = 3;
            this.label5.Text = "Where to eat:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Stencil", 10F);
            this.label4.Location = new System.Drawing.Point(15, 166);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(113, 20);
            this.label4.TabIndex = 2;
            this.label4.Text = "Crust Type:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Stencil", 10F);
            this.label3.Location = new System.Drawing.Point(15, 87);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(96, 20);
            this.label3.TabIndex = 1;
            this.label3.Text = "Toppings:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Stencil", 10F);
            this.label2.Location = new System.Drawing.Point(15, 43);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(50, 20);
            this.label2.TabIndex = 0;
            this.label2.Text = "Size:";
            // 
            // btnOrder
            // 
            this.btnOrder.BackColor = System.Drawing.Color.LightYellow;
            this.btnOrder.FlatAppearance.BorderColor = System.Drawing.Color.Olive;
            this.btnOrder.FlatAppearance.BorderSize = 2;
            this.btnOrder.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LemonChiffon;
            this.btnOrder.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Cornsilk;
            this.btnOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOrder.Font = new System.Drawing.Font("Tahoma", 10F);
            this.btnOrder.Location = new System.Drawing.Point(403, 474);
            this.btnOrder.Name = "btnOrder";
            this.btnOrder.Size = new System.Drawing.Size(116, 43);
            this.btnOrder.TabIndex = 6;
            this.btnOrder.Text = "Order";
            this.btnOrder.UseVisualStyleBackColor = false;
            this.btnOrder.Click += new System.EventHandler(this.btnOrder_Click);
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.LightYellow;
            this.btnReset.FlatAppearance.BorderColor = System.Drawing.Color.Olive;
            this.btnReset.FlatAppearance.BorderSize = 2;
            this.btnReset.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LemonChiffon;
            this.btnReset.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Cornsilk;
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.Font = new System.Drawing.Font("Tahoma", 10F);
            this.btnReset.Location = new System.Drawing.Point(580, 474);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(116, 43);
            this.btnReset.TabIndex = 7;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // orderQuantity
            // 
            this.orderQuantity.Location = new System.Drawing.Point(70, 536);
            this.orderQuantity.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.orderQuantity.Name = "orderQuantity";
            this.orderQuantity.Size = new System.Drawing.Size(43, 24);
            this.orderQuantity.TabIndex = 8;
            this.orderQuantity.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.orderQuantity.ValueChanged += new System.EventHandler(this.orderQuantity_ValueChanged);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.Ivory;
            this.ClientSize = new System.Drawing.Size(1297, 671);
            this.Controls.Add(this.orderQuantity);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnOrder);
            this.Controls.Add(this.gpSummry);
            this.Controls.Add(this.gpPlace);
            this.Controls.Add(this.gpCrust);
            this.Controls.Add(this.gpToppings);
            this.Controls.Add(this.gpSize);
            this.Controls.Add(this.label1);
            this.Cursor = System.Windows.Forms.Cursors.Default;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.HelpButton = true;
            this.Name = "Form2";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form2";
            this.TopMost = true;
            this.TransparencyKey = System.Drawing.Color.White;
            this.gpSize.ResumeLayout(false);
            this.gpSize.PerformLayout();
            this.gpToppings.ResumeLayout(false);
            this.gpToppings.PerformLayout();
            this.gpCrust.ResumeLayout(false);
            this.gpCrust.PerformLayout();
            this.gpPlace.ResumeLayout(false);
            this.gpPlace.PerformLayout();
            this.gpSummry.ResumeLayout(false);
            this.gpSummry.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.orderQuantity)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox gpSize;
        private System.Windows.Forms.RadioButton rbLarge;
        private System.Windows.Forms.RadioButton rbMedium;
        private System.Windows.Forms.RadioButton rbSmall;
        private System.Windows.Forms.GroupBox gpToppings;
        private System.Windows.Forms.CheckBox cbGreenPeppers;
        private System.Windows.Forms.CheckBox cbOlives;
        private System.Windows.Forms.CheckBox cbMushrooms;
        private System.Windows.Forms.CheckBox cbExtraCheese;
        private System.Windows.Forms.CheckBox cbTomatoes;
        private System.Windows.Forms.CheckBox cbOnion;
        private System.Windows.Forms.GroupBox gpCrust;
        private System.Windows.Forms.RadioButton rbThinCrust;
        private System.Windows.Forms.RadioButton rbThickCrust;
        private System.Windows.Forms.GroupBox gpPlace;
        private System.Windows.Forms.RadioButton rbTakeOut;
        private System.Windows.Forms.RadioButton rbEatIn;
        private System.Windows.Forms.GroupBox gpSummry;
        private System.Windows.Forms.Label label;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnOrder;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label TotalPrice;
        private System.Windows.Forms.Label Size;
        private System.Windows.Forms.Label Toppings;
        private System.Windows.Forms.Label Crust;
        private System.Windows.Forms.Label WhereToEat;
        private System.Windows.Forms.NumericUpDown orderQuantity;
    }
}