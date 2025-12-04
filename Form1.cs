using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Pizza
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        void UpdateSize()
        {
            
            UpdateTotalPrice();

            if (rbSamll.Checked)
            {
                lblSize.Text = "Small";
                return;
            }

            if (rbMedium.Checked)
            {
                lblSize.Text = "Medium";
                return;
            }

            if (rbLarge.Checked)
            {
                lblSize.Text = "Large";
                return;
            }

        }

        void UpdateToppings()
        {

            UpdateTotalPrice();

            string sToppings = "";

            if (chkExtraChees.Checked) 
            {
                sToppings = "Extra Chees";
            }


            if (chkOnion.Checked)
            {
                sToppings += ", Onion";
            }

            if (chkMushrooms.Checked)
            {
                sToppings += ", Mushrooms";
            }

            if (chkOlives.Checked)
            {
                sToppings += ", Olives";
            }

            if (chkTomatos.Checked)
            {
                sToppings += ", Tomatos";
            }

            if (chkGreenPeppers.Checked)
            {
                sToppings += ", Green Peppars";
            }

            if (sToppings.StartsWith(","))
            {
                sToppings=sToppings.Substring(1,sToppings.Length-1).Trim();
            }

            if (sToppings == "")
                sToppings = "No Toppings";

            lblToppings.Text = sToppings;
            

        }

        void UpdateCrust()
        {
            UpdateTotalPrice();
            if (rbThinCrust.Checked) 
            {
                lblCrustType.Text = "Think Crust";
                return;
            }

            if (rbThickCrust.Checked)
            {
                lblCrustType.Text = "Thick Crust";
                return;
            }


        }

        void UpdateWhereToEat()
        {
            UpdateTotalPrice();

            if (rbEatIn.Checked)
            {
                lblWhereToEat.Text = "Eat In.";
                return;
            }

            if (rbTakeOut.Checked)
            {
                lblWhereToEat.Text = "Take Out.";
                return;
            }

        }

        float GetSelectedSizePrice()
        {
            RadioButton selectedRb = null;
            if (rbSamll.Checked)
                selectedRb = rbSamll;
            else if (rbMedium.Checked)
                selectedRb = rbMedium;
            else
                selectedRb = rbLarge;

            // التحويل الآمن باستخدام float.TryParse
            if (selectedRb != null && selectedRb.Tag != null && float.TryParse(selectedRb.Tag.ToString(), out float price))
                return price;

            return 0;

        }

        float  CalculateToppingsPrice()
        {


            float ToppingsTotalPrice = 0;

            // دالة مساعدة لجمع سعر الإضافة بشكل آمن
            Action<CheckBox> addPrice = (chk) => {
                if (chk.Checked && chk.Tag != null && float.TryParse(chk.Tag.ToString(), out float price))
                    ToppingsTotalPrice += price;
            };

            addPrice(chkExtraChees);
            addPrice(chkOnion);
            addPrice(chkMushrooms);
            addPrice(chkOlives);
            addPrice(chkTomatos);
            // تم تصحيح الخطأ المنطقي: يجب أن تستخدم chkGreenPeppers.Tag
            addPrice(chkGreenPeppers);

            return ToppingsTotalPrice;



        }

        float GetSelectedCrutPrice()
        {
            if (rbThinCrust.Checked)

                return Convert.ToSingle( rbThinCrust.Tag);

            else
                return Convert.ToSingle(rbThickCrust.Tag);

        }
        float GetSelectedPlacePrice()
        {
            RadioButton selectedRb = rbEatIn.Checked ? rbEatIn : rbTakeOut;

            if (selectedRb.Tag != null && float.TryParse(selectedRb.Tag.ToString(), out float price))
                return price;

            return 0;
        }

        float CalculateTotalPrice()
        {
            return GetSelectedSizePrice() + CalculateToppingsPrice() + GetSelectedCrutPrice() + GetSelectedPlacePrice();
        }

        void UpdateTotalPrice()
        {

            lblTotalPrice.Text = "$" + CalculateTotalPrice().ToString("N2");

        }

        void UpdateOrderSummary()
        {
            UpdateSize();
            UpdateToppings();
            UpdateCrust();
            UpdateWhereToEat();
            UpdateTotalPrice();

        }

        void ResetForm()
        {
           
            //reset Groups
            gbSize.Enabled = true;
            gbToppings.Enabled = true;
            gbCrustType.Enabled = true;
            gbWhereToEat.Enabled = true;
           
            //reset Size
            rbMedium.Checked = true;
            
            //reset Toppings.
            chkExtraChees.Checked = false;
            chkOnion.Checked = false;
            chkMushrooms.Checked = false;
            chkOlives.Checked = false;
            chkTomatos.Checked = false; 
            chkGreenPeppers.Checked = false;
            
            //reset CrustType
            rbThinCrust.Checked = true;

            //reset Where to Eat
            rbEatIn.Checked = true;

            //Reset Order Button
            btnOrderPizza.Enabled = true;

        }

        int GetSelectedSizeID()
        {
            RadioButton selectedRb = null;
            if (rbSamll.Checked) // تم التصحيح: rbSamll -> rbSmall
                selectedRb = rbSamll;
            else if (rbMedium.Checked)
                selectedRb = rbMedium;
            else
                selectedRb = rbLarge;

            // التحويل الآمن باستخدام int.TryParse
            if (selectedRb != null && selectedRb.Tag != null && int.TryParse(selectedRb.Tag.ToString(), out int id))
                return id;

            return 0;
        }

        int GetSelectedCrustID()
        {
            RadioButton selectedRb = rbThinCrust.Checked ? rbThinCrust : rbThickCrust;
            if (selectedRb.Tag != null && int.TryParse(selectedRb.Tag.ToString(), out int id))
                return id;
            return 0;
        }

        int GetSelectedPlaceID()
        {
            RadioButton selectedRb = rbEatIn.Checked ? rbEatIn : rbTakeOut;
            if (selectedRb.Tag != null && int.TryParse(selectedRb.Tag.ToString(), out int id))
                return id;
            return 0;
        }

        // دالة جديدة: حفظ الطلب في قاعدة البيانات
        private bool SaveOrder()
        {
            
            pizzaEntities db = new pizzaEntities();
            
               try
                {
                    
                    Ordre newOrder = new Ordre();
                    
                        newOrder.SizeID = GetSelectedSizeID();
                    newOrder.CrustID = GetSelectedCrustID();
                    newOrder.PlaceID = GetSelectedPlaceID();
                    newOrder.CustomerName = "Online Customer";
                    newOrder.OrderDate = DateTime.Now;
                    newOrder.TotalPrice = (decimal)CalculateTotalPrice(); // تحويل إلى decimal
                    

                    db.Ordres.Add(newOrder);
                    db.SaveChanges(); // يجب الحفظ هنا للحصول على OrdreID

                   


                    var selectedToppings = new Dictionary<CheckBox, string>
                    {
                        { chkExtraChees, "Extra Chees" },
                        { chkOnion, "Onion" },
                        { chkMushrooms, "Mushrooms" },
                        { chkOlives, "Olives" },
                        { chkTomatos, "Tomatos" },
                        { chkGreenPeppers, "Green Peppers" }
                    };

                    foreach (var pair in selectedToppings)
                    {
                        if (pair.Key.Checked)
                        {
                           
                            int toppingId = Convert.ToInt32(pair.Key.Tag);
                            float toppingPrice = Convert.ToSingle(pair.Key.Tag);

                            OrderTopping orderTopping = new OrderTopping();

                            orderTopping.OrderID = newOrder.OrdreID; 
                            orderTopping.ToppingID = toppingId;
                            orderTopping.Quantity = 1; 
                            orderTopping.Price = (decimal)toppingPrice;
                            

                            db.OrderToppings.Add(orderTopping);
                        }
                    }

                    // 3. حفظ الإضافات (التفاصيل)
                    db.SaveChanges();

                return true;
                }
               catch (Exception ex)
                {
                   
                    MessageBox.Show("Error saving order to database: " + ex.Message, "Database Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            
        }

        
        private void btnOrderPizza_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Confirm Order", "Confirm",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
               
                if (SaveOrder())
                {
                    MessageBox.Show("Order Placed Successfully", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    btnOrderPizza.Enabled = false;
                    gbSize.Enabled = false;
                    gbToppings.Enabled = false;
                    gbCrustType.Enabled = false;
                    gbWhereToEat.Enabled = false;
                }
               
               
            }
            else
            {
                MessageBox.Show("Update your order", "Update",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void rbMedium_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rbLarge_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rbSamll_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void chkExtraChees_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkOnion_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkMushrooms_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkOlives_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkTomatos_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chckGreenPeppers_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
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
            UpdateWhereToEat();
        }

        private void rbTakeOut_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEat();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            UpdateOrderSummary();

        }

        private void btnResetForm_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void btnoldOrder_Click(object sender, EventArgs e)
        {
            Form2 f = new Form2();
            f.Show();
        }
    }
}
