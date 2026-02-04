using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PIZZA_ORDER
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        float CalulateToppingsPrice()
        {
            float ToppingPrice = 0;
            if (cbchesse.Checked)
                ToppingPrice += Convert.ToSingle(cbchesse.Tag);
            if (cbonion.Checked)
                ToppingPrice += Convert.ToSingle(cbonion.Tag);
            if (cbolives.Checked)
                ToppingPrice += Convert.ToSingle(cbolives.Tag);
            
            if (cbtomatoes.Checked)
                ToppingPrice += Convert.ToSingle(cbtomatoes.Tag);
            if (cbmushrooms.Checked)
                ToppingPrice += Convert.ToSingle(cbmushrooms.Tag);
            return ToppingPrice;
        }
        float GetCrustPrice()
        {
            if (rbthink.Checked)
            {
                return Convert.ToSingle(rbthink.Tag);
            }
            else
            {
                return Convert.ToSingle(rbThin.Tag);
            }
        }
        float GetSizePrice()
        {
            if (rbsmaill.Checked)
            {
                return Convert.ToSingle(rbsmaill.Tag);
            }
            else if (rbmedium.Checked)
            {
                return Convert.ToSingle(rbmedium.Tag);
            }
            else
            {
                return Convert.ToSingle(rblarge.Tag);
            }
        }
        float CalculateTotalPrice()
        {
            return GetSizePrice() + GetCrustPrice() + CalulateToppingsPrice();
        }
        void UpdateTotalPrice()
        {
            lbPrize.Text = "$" + CalculateTotalPrice().ToString();
        }
        void UpdateCrust()
        {
            if (rbThin.Checked)
            {
                lcrust.Text = "Thin";
                return;
            }
            if (rbthink.Checked)
            {
                lcrust.Text = "Think";
                return;
            }
        }
        void UpdateSize()
        {
            UpdateTotalPrice();
            if (rbsmaill.Checked)
            {
                lbsize.Text = "Small";
                return;
            }
            if (rbmedium.Checked)
            {
                lbsize.Text = "Medium";
                return;
            }
            if (rblarge.Checked)
            {
                lbsize.Text = "Large";
                return;
            }

        }
        void UpdateToppings()
        {
            UpdateTotalPrice();
            string sToppings = "";
            if (cbchesse.Checked)
            {
                sToppings += "Extra Chesse";
            }
            if (cbonion.Checked)
            {
                sToppings += ", Onion";
            }
            if (cbolives.Checked)
            {
                sToppings += ", Olives";

            }
            if (cbtomatoes.Checked)
            {
                sToppings += ", Tomatoes";

            }
            if (cbmushrooms.Checked)
            {
                sToppings += ", Mushrooms";

            }
          
            if(sToppings.StartsWith(","))
            {
                sToppings = sToppings.Substring(1,sToppings.Length-1).Trim();
            }
            if (sToppings == "")
            {
                sToppings = "No Toppings";

            }

            lbTopings.Text = sToppings; 

        }
        private void label1_Click(object sender, EventArgs e)
        {

        }



        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void rbsmaill_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rmmedium_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();

        }

        private void rblarge_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();

        }




        private void rbThin_CheckedChanged_1(object sender, EventArgs e)
        {
            UpdateCrust();
        }

        private void rbthink_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrust();

        }

        private void rbetin_CheckedChanged(object sender, EventArgs e)
        {
            lbwhere.Text = "Eat In";
        }

        private void rbtakeout_CheckedChanged(object sender, EventArgs e)
        {
            lbwhere.Text = "Take Out";

        }

        private void btorderpizza_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Confirm Order", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                if (MessageBox.Show("Order Placed Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Asterisk) == DialogResult.OK)
                {
                    gbcrust.Enabled = false;
                    gbsize.Enabled = false;
                    gbWhere.Enabled = false;
                    gptoppings.Enabled = false;
                    btorderpizza.Enabled = false;



                }
                else
                    return;
            }
        }

        private void btresetform_Click(object sender, EventArgs e)
        {
            rbmedium.Checked = true;
            rbThin.Checked = true;

            rbetin.Checked = true;

            gbcrust.Enabled = true;
            gbsize.Enabled = true;
            gbWhere.Enabled = true;
            gptoppings.Enabled = true;
            btorderpizza.Enabled = true;

            cbchesse.Checked = false;
            cbmushrooms.Checked = false;
            cbolives.Checked = false;

            cbonion.Checked = false;
            cbtomatoes.Checked = false;

            UpdateTotalPrice();


        }



        private void cbchesse_CheckedChanged(object sender, EventArgs e)
        {

            UpdateToppings();


        }

        private void cbonion_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();

        }

        private void cbmushrooms_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void cbolives_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void cbtomatoes_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();



        }

        private void ll(object sender, EventArgs e)
        {
            UpdateCrust();
            UpdateSize();
            UpdateTotalPrice();
            UpdateToppings();
            
        }

        private void lbPrize_Click(object sender, EventArgs e)
        {

        }
    }
}
