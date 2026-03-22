using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Schema;

namespace WindowsFormsApp1
{
    public partial class PizzaShop : Form
    {
        public PizzaShop()
        {
            InitializeComponent();
        }
        float SizePrice()
        {
            if (rbSmall.Checked) return Convert.ToSingle(rbSmall.Tag);
            else if (rbMedium.Checked) return Convert.ToSingle(rbMedium.Tag);
            else return Convert.ToSingle(rbLarge.Tag);
        }
        float CrustPrice()
        {
            if (rbThickCrust.Checked) return Convert.ToSingle(rbThickCrust.Tag);
            else return Convert.ToSingle(rbThinCrust.Tag);
        }
        float ToppingsPrice()
        {
            float tPrice = 0;
            if (cbExtraCheese.Checked) tPrice += Convert.ToSingle(cbExtraCheese.Tag);
            if (cbMushrooms.Checked) tPrice += Convert.ToSingle(cbMushrooms.Tag);
            if (cbTomatoes.Checked) tPrice += Convert.ToSingle(cbTomatoes.Tag);
            if (cbOnion.Checked) tPrice += Convert.ToSingle(cbOnion.Tag);
            if (cbOlives.Checked) tPrice += Convert.ToSingle(cbOlives.Tag);
            if (cbGreenPeppers.Checked) tPrice += Convert.ToSingle(cbGreenPeppers.Tag) ;
            return tPrice;
        }
        float totalPrice()
        {
            return (float)orderQuantity.Value * (SizePrice() + CrustPrice() + ToppingsPrice());
        }
        void UpdatePrice()
        {
            TotalPrice.Text = "$" + totalPrice().ToString();
        }
        void UpdateCrust()
        {
            if (rbThinCrust.Checked) Crust.Text = "Thin Crust";
            else Crust.Text = "Thick Crust";
            UpdatePrice();

        }
        void UpdateSize()
        {
            if (rbSmall.Checked) Size.Text = "Small";
            else if (rbMedium.Checked) Size.Text = "Medium";
            else Size.Text = "Large";
            UpdatePrice();
        }
        private void rbSmall_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rbMedium_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rbLarge_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rbThinCrust_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrust();
        }

        private void rbThickCrust_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrust();
        }

        private void rbEatIn_CheckedChanged(object sender, EventArgs e)
        {
            WhereToEat.Text = "Eat In";
        }

        private void rbTakeOut_CheckedChanged(object sender, EventArgs e)
        {
            WhereToEat.Text = "Take Out";
        }

        private void gpToppings_Enter(object sender, EventArgs e)
        {

        }
        void UpdateToppings()
        {
            string toppings = "";
            if (cbExtraCheese.Checked) toppings += "Extra Cheese";
            if (cbMushrooms.Checked) toppings += ", Mushrooms";
            if (cbTomatoes.Checked) toppings += ", Tomatoes";
            if (cbOnion.Checked) toppings += ", Onion";
            if (cbOlives.Checked) toppings += ", Olives";
            if (cbGreenPeppers.Checked) toppings += ", Green Peppers";
            if (toppings.StartsWith(",")) toppings = toppings.Substring(1, toppings.Length - 1).Trim();
            if (toppings == "") toppings = "No Toppings";
            Toppings.Text = toppings;
            UpdatePrice();
        }
        private void cbExtraCheese_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void cbMushrooms_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void cbTomatoes_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void cbOnion_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void cbOlives_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void cbGreenPeppers_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();

        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
            gpCrust.Enabled = gpPlace.Enabled = gpSize.Enabled = gpToppings.Enabled =  false;
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            
        }

        private void orderQuantity_ValueChanged(object sender, EventArgs e)
        {
            UpdatePrice();
        }
    }
}
