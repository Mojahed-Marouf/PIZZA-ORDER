namespace PIZZA_ORDER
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
            this.label1 = new System.Windows.Forms.Label();
            this.gbsize = new System.Windows.Forms.GroupBox();
            this.rblarge = new System.Windows.Forms.RadioButton();
            this.rbsmaill = new System.Windows.Forms.RadioButton();
            this.rbmedium = new System.Windows.Forms.RadioButton();
            this.gbcrust = new System.Windows.Forms.GroupBox();
            this.rbThin = new System.Windows.Forms.RadioButton();
            this.rbthink = new System.Windows.Forms.RadioButton();
            this.gbWhere = new System.Windows.Forms.GroupBox();
            this.rbetin = new System.Windows.Forms.RadioButton();
            this.rbtakeout = new System.Windows.Forms.RadioButton();
            this.cbchesse = new System.Windows.Forms.CheckBox();
            this.cbmushrooms = new System.Windows.Forms.CheckBox();
            this.cbtomatoes = new System.Windows.Forms.CheckBox();
            this.cbonion = new System.Windows.Forms.CheckBox();
            this.cbolives = new System.Windows.Forms.CheckBox();
            this.btorderpizza = new System.Windows.Forms.Button();
            this.btresetform = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.lbsize = new System.Windows.Forms.Label();
            this.lcrust = new System.Windows.Forms.Label();
            this.lbwhere = new System.Windows.Forms.Label();
            this.lbPrize = new System.Windows.Forms.Label();
            this.lbTopings = new System.Windows.Forms.Label();
            this.gptoppings = new System.Windows.Forms.GroupBox();
            this.gbsize.SuspendLayout();
            this.gbcrust.SuspendLayout();
            this.gbWhere.SuspendLayout();
            this.gptoppings.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Ravie", 28.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(180, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(635, 62);
            this.label1.TabIndex = 0;
            this.label1.Text = "MAKE YOUR PIZZA";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // gbsize
            // 
            this.gbsize.Controls.Add(this.rblarge);
            this.gbsize.Controls.Add(this.rbsmaill);
            this.gbsize.Controls.Add(this.rbmedium);
            this.gbsize.Location = new System.Drawing.Point(32, 98);
            this.gbsize.Name = "gbsize";
            this.gbsize.Size = new System.Drawing.Size(152, 185);
            this.gbsize.TabIndex = 1;
            this.gbsize.TabStop = false;
            this.gbsize.Text = "Size";
            // 
            // rblarge
            // 
            this.rblarge.AutoSize = true;
            this.rblarge.Location = new System.Drawing.Point(38, 117);
            this.rblarge.Name = "rblarge";
            this.rblarge.Size = new System.Drawing.Size(63, 20);
            this.rblarge.TabIndex = 4;
            this.rblarge.Tag = "40";
            this.rblarge.Text = "Large";
            this.rblarge.UseVisualStyleBackColor = true;
            this.rblarge.CheckedChanged += new System.EventHandler(this.rblarge_CheckedChanged);
            // 
            // rbsmaill
            // 
            this.rbsmaill.AutoSize = true;
            this.rbsmaill.Location = new System.Drawing.Point(38, 34);
            this.rbsmaill.Name = "rbsmaill";
            this.rbsmaill.Size = new System.Drawing.Size(62, 20);
            this.rbsmaill.TabIndex = 2;
            this.rbsmaill.Tag = "20";
            this.rbsmaill.Text = "Small";
            this.rbsmaill.UseVisualStyleBackColor = true;
            this.rbsmaill.CheckedChanged += new System.EventHandler(this.rbsmaill_CheckedChanged);
            // 
            // rbmedium
            // 
            this.rbmedium.AutoSize = true;
            this.rbmedium.Checked = true;
            this.rbmedium.Location = new System.Drawing.Point(38, 74);
            this.rbmedium.Name = "rbmedium";
            this.rbmedium.Size = new System.Drawing.Size(76, 20);
            this.rbmedium.TabIndex = 3;
            this.rbmedium.TabStop = true;
            this.rbmedium.Tag = "30";
            this.rbmedium.Text = "Medium";
            this.rbmedium.UseVisualStyleBackColor = true;
            this.rbmedium.CheckedChanged += new System.EventHandler(this.rmmedium_CheckedChanged);
            // 
            // gbcrust
            // 
            this.gbcrust.Controls.Add(this.rbThin);
            this.gbcrust.Controls.Add(this.rbthink);
            this.gbcrust.Location = new System.Drawing.Point(32, 299);
            this.gbcrust.Name = "gbcrust";
            this.gbcrust.Size = new System.Drawing.Size(152, 150);
            this.gbcrust.TabIndex = 2;
            this.gbcrust.TabStop = false;
            this.gbcrust.Text = "Crust Type";
            // 
            // rbThin
            // 
            this.rbThin.AutoSize = true;
            this.rbThin.Checked = true;
            this.rbThin.Location = new System.Drawing.Point(38, 33);
            this.rbThin.Name = "rbThin";
            this.rbThin.Size = new System.Drawing.Size(87, 20);
            this.rbThin.TabIndex = 22;
            this.rbThin.TabStop = true;
            this.rbThin.Tag = "0";
            this.rbThin.Text = "Thin Crust";
            this.rbThin.UseVisualStyleBackColor = true;
            this.rbThin.CheckedChanged += new System.EventHandler(this.rbThin_CheckedChanged_1);
            // 
            // rbthink
            // 
            this.rbthink.AutoSize = true;
            this.rbthink.Location = new System.Drawing.Point(38, 73);
            this.rbthink.Name = "rbthink";
            this.rbthink.Size = new System.Drawing.Size(94, 20);
            this.rbthink.TabIndex = 23;
            this.rbthink.Tag = "10";
            this.rbthink.Text = "Think Crust";
            this.rbthink.UseVisualStyleBackColor = true;
            this.rbthink.CheckedChanged += new System.EventHandler(this.rbthink_CheckedChanged);
            // 
            // gbWhere
            // 
            this.gbWhere.Controls.Add(this.rbetin);
            this.gbWhere.Controls.Add(this.rbtakeout);
            this.gbWhere.Location = new System.Drawing.Point(334, 311);
            this.gbWhere.Name = "gbWhere";
            this.gbWhere.Size = new System.Drawing.Size(320, 82);
            this.gbWhere.TabIndex = 3;
            this.gbWhere.TabStop = false;
            this.gbWhere.Text = "Where To Eat";
            // 
            // rbetin
            // 
            this.rbetin.AutoSize = true;
            this.rbetin.Checked = true;
            this.rbetin.Location = new System.Drawing.Point(38, 34);
            this.rbetin.Name = "rbetin";
            this.rbetin.Size = new System.Drawing.Size(61, 20);
            this.rbetin.TabIndex = 2;
            this.rbetin.TabStop = true;
            this.rbetin.Text = "Eat In";
            this.rbetin.UseVisualStyleBackColor = true;
            this.rbetin.CheckedChanged += new System.EventHandler(this.rbetin_CheckedChanged);
            // 
            // rbtakeout
            // 
            this.rbtakeout.AutoSize = true;
            this.rbtakeout.Location = new System.Drawing.Point(168, 34);
            this.rbtakeout.Name = "rbtakeout";
            this.rbtakeout.Size = new System.Drawing.Size(81, 20);
            this.rbtakeout.TabIndex = 3;
            this.rbtakeout.Text = "Take out";
            this.rbtakeout.UseVisualStyleBackColor = true;
            this.rbtakeout.CheckedChanged += new System.EventHandler(this.rbtakeout_CheckedChanged);
            // 
            // cbchesse
            // 
            this.cbchesse.AutoSize = true;
            this.cbchesse.Location = new System.Drawing.Point(39, 43);
            this.cbchesse.Name = "cbchesse";
            this.cbchesse.Size = new System.Drawing.Size(108, 20);
            this.cbchesse.TabIndex = 5;
            this.cbchesse.Tag = "5";
            this.cbchesse.Text = "Extra Chesse";
            this.cbchesse.UseVisualStyleBackColor = true;
            this.cbchesse.CheckedChanged += new System.EventHandler(this.cbchesse_CheckedChanged);
            // 
            // cbmushrooms
            // 
            this.cbmushrooms.AutoSize = true;
            this.cbmushrooms.Location = new System.Drawing.Point(40, 78);
            this.cbmushrooms.Name = "cbmushrooms";
            this.cbmushrooms.Size = new System.Drawing.Size(99, 20);
            this.cbmushrooms.TabIndex = 6;
            this.cbmushrooms.Tag = "5";
            this.cbmushrooms.Text = "Mushrooms";
            this.cbmushrooms.UseVisualStyleBackColor = true;
            this.cbmushrooms.CheckedChanged += new System.EventHandler(this.cbmushrooms_CheckedChanged);
            // 
            // cbtomatoes
            // 
            this.cbtomatoes.AutoSize = true;
            this.cbtomatoes.Location = new System.Drawing.Point(40, 117);
            this.cbtomatoes.Name = "cbtomatoes";
            this.cbtomatoes.Size = new System.Drawing.Size(91, 20);
            this.cbtomatoes.TabIndex = 7;
            this.cbtomatoes.Tag = "5";
            this.cbtomatoes.Text = "Tomatoes";
            this.cbtomatoes.UseVisualStyleBackColor = true;
            this.cbtomatoes.CheckedChanged += new System.EventHandler(this.cbtomatoes_CheckedChanged);
            // 
            // cbonion
            // 
            this.cbonion.AutoSize = true;
            this.cbonion.Location = new System.Drawing.Point(169, 43);
            this.cbonion.Name = "cbonion";
            this.cbonion.Size = new System.Drawing.Size(64, 20);
            this.cbonion.TabIndex = 8;
            this.cbonion.Tag = "5";
            this.cbonion.Text = "Onion";
            this.cbonion.UseVisualStyleBackColor = true;
            this.cbonion.CheckedChanged += new System.EventHandler(this.cbonion_CheckedChanged);
            // 
            // cbolives
            // 
            this.cbolives.AutoSize = true;
            this.cbolives.Location = new System.Drawing.Point(169, 78);
            this.cbolives.Name = "cbolives";
            this.cbolives.Size = new System.Drawing.Size(67, 20);
            this.cbolives.TabIndex = 9;
            this.cbolives.Tag = "5";
            this.cbolives.Text = "Olives";
            this.cbolives.UseVisualStyleBackColor = true;
            this.cbolives.CheckedChanged += new System.EventHandler(this.cbolives_CheckedChanged);
            // 
            // btorderpizza
            // 
            this.btorderpizza.Location = new System.Drawing.Point(366, 412);
            this.btorderpizza.Name = "btorderpizza";
            this.btorderpizza.Size = new System.Drawing.Size(113, 23);
            this.btorderpizza.TabIndex = 11;
            this.btorderpizza.Text = "Order Pizza";
            this.btorderpizza.UseVisualStyleBackColor = true;
            this.btorderpizza.Click += new System.EventHandler(this.btorderpizza_Click);
            // 
            // btresetform
            // 
            this.btresetform.Location = new System.Drawing.Point(514, 412);
            this.btresetform.Name = "btresetform";
            this.btresetform.Size = new System.Drawing.Size(113, 23);
            this.btresetform.TabIndex = 12;
            this.btresetform.Text = "Reset Form";
            this.btresetform.UseVisualStyleBackColor = true;
            this.btresetform.Click += new System.EventHandler(this.btresetform_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(756, 98);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(101, 16);
            this.label3.TabIndex = 13;
            this.label3.Text = "Order Summary\r\n";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(774, 172);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(77, 16);
            this.label4.TabIndex = 14;
            this.label4.Text = "Toppings:";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(774, 136);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(41, 16);
            this.label5.TabIndex = 15;
            this.label5.Text = "Size:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(774, 281);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(86, 16);
            this.label6.TabIndex = 16;
            this.label6.Text = "Crust Type:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(774, 311);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(106, 16);
            this.label7.TabIndex = 17;
            this.label7.Text = "Where To Eat:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(774, 375);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(87, 16);
            this.label8.TabIndex = 18;
            this.label8.Text = "Total Price:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(822, 136);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(0, 16);
            this.label9.TabIndex = 19;
            // 
            // lbsize
            // 
            this.lbsize.AutoSize = true;
            this.lbsize.Location = new System.Drawing.Point(821, 136);
            this.lbsize.Name = "lbsize";
            this.lbsize.Size = new System.Drawing.Size(55, 16);
            this.lbsize.TabIndex = 20;
            this.lbsize.Text = "Medium";
            // 
            // lcrust
            // 
            this.lcrust.AutoSize = true;
            this.lcrust.Location = new System.Drawing.Point(866, 281);
            this.lcrust.Name = "lcrust";
            this.lcrust.Size = new System.Drawing.Size(66, 16);
            this.lcrust.TabIndex = 21;
            this.lcrust.Text = "Thin Crust";
            // 
            // lbwhere
            // 
            this.lbwhere.AutoSize = true;
            this.lbwhere.Location = new System.Drawing.Point(866, 336);
            this.lbwhere.Name = "lbwhere";
            this.lbwhere.Size = new System.Drawing.Size(40, 16);
            this.lbwhere.TabIndex = 22;
            this.lbwhere.Text = "Eat In";
            // 
            // lbPrize
            // 
            this.lbPrize.AutoSize = true;
            this.lbPrize.Font = new System.Drawing.Font("Wide Latin", 28.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbPrize.ForeColor = System.Drawing.Color.ForestGreen;
            this.lbPrize.Location = new System.Drawing.Point(812, 401);
            this.lbPrize.Name = "lbPrize";
            this.lbPrize.Size = new System.Drawing.Size(136, 58);
            this.lbPrize.TabIndex = 23;
            this.lbPrize.Text = "$0";
            this.lbPrize.Click += new System.EventHandler(this.lbPrize_Click);
            // 
            // lbTopings
            // 
            this.lbTopings.AutoSize = true;
            this.lbTopings.Location = new System.Drawing.Point(805, 204);
            this.lbTopings.Name = "lbTopings";
            this.lbTopings.Size = new System.Drawing.Size(86, 16);
            this.lbTopings.TabIndex = 24;
            this.lbTopings.Text = "No Toppings";
            // 
            // gptoppings
            // 
            this.gptoppings.Controls.Add(this.cbolives);
            this.gptoppings.Controls.Add(this.cbonion);
            this.gptoppings.Controls.Add(this.cbtomatoes);
            this.gptoppings.Controls.Add(this.cbmushrooms);
            this.gptoppings.Controls.Add(this.cbchesse);
            this.gptoppings.Location = new System.Drawing.Point(368, 95);
            this.gptoppings.Name = "gptoppings";
            this.gptoppings.Size = new System.Drawing.Size(333, 188);
            this.gptoppings.TabIndex = 25;
            this.gptoppings.TabStop = false;
            this.gptoppings.Text = "Toppings";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1174, 481);
            this.Controls.Add(this.gptoppings);
            this.Controls.Add(this.lbTopings);
            this.Controls.Add(this.lbPrize);
            this.Controls.Add(this.lbwhere);
            this.Controls.Add(this.lcrust);
            this.Controls.Add(this.lbsize);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btresetform);
            this.Controls.Add(this.btorderpizza);
            this.Controls.Add(this.gbWhere);
            this.Controls.Add(this.gbcrust);
            this.Controls.Add(this.gbsize);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Pizza Order";
            this.Load += new System.EventHandler(this.ll);
            this.gbsize.ResumeLayout(false);
            this.gbsize.PerformLayout();
            this.gbcrust.ResumeLayout(false);
            this.gbcrust.PerformLayout();
            this.gbWhere.ResumeLayout(false);
            this.gbWhere.PerformLayout();
            this.gptoppings.ResumeLayout(false);
            this.gptoppings.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox gbsize;
        private System.Windows.Forms.RadioButton rblarge;
        private System.Windows.Forms.RadioButton rbsmaill;
        private System.Windows.Forms.RadioButton rbmedium;
        private System.Windows.Forms.GroupBox gbcrust;
        private System.Windows.Forms.GroupBox gbWhere;
        private System.Windows.Forms.RadioButton rbetin;
        private System.Windows.Forms.RadioButton rbtakeout;
        private System.Windows.Forms.CheckBox cbchesse;
        private System.Windows.Forms.CheckBox cbmushrooms;
        private System.Windows.Forms.CheckBox cbtomatoes;
        private System.Windows.Forms.CheckBox cbonion;
        private System.Windows.Forms.CheckBox cbolives;
        private System.Windows.Forms.Button btorderpizza;
        private System.Windows.Forms.Button btresetform;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lbsize;
        private System.Windows.Forms.Label lcrust;
        private System.Windows.Forms.RadioButton rbThin;
        private System.Windows.Forms.RadioButton rbthink;
        private System.Windows.Forms.Label lbwhere;
        private System.Windows.Forms.Label lbPrize;
        private System.Windows.Forms.Label lbTopings;
        private System.Windows.Forms.GroupBox gptoppings;
    }
}

