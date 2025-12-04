using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pizza
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            dataGridView1.AutoGenerateColumns = true;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'pizzaDataSet.Ordres' table. You can move, or remove it, as needed.
           // this.ordresTableAdapter.Fill(this.pizzaDataSet.Ordres);
            loadOrder();

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void loadOrder()
        {
            try
            {
                // يجب أن يكون PizzaContext موجودًا في ملف آخر (PizzaContext.cs)
                using (var context = new pizzaEntities())
                {
                    dataGridView1.DataSource = null;
                    // 1. جلب البيانات مع الربط (JOIN) باستخدام .Include()
                    // نضمن تحميل بيانات الحجم، نوع العجين، ومكان الأكل
                    var orders = context.Ordres
                        .Include("Size")
                        .Include("CrustType")
                        .Include("WhereToEat")
                        .OrderByDescending(o => o.OrderDate) // ترتيب أحدث الطلبات
                        .ToList();

                   
                    var displayList = orders.Select(o => new
                    {
                        OrdreID = o.OrdreID,
                        CustomerName= o.CustomerName,
                        Size = o.Size.SizeName,        // عرض الاسم
                        CrustType = o.CrustType.CrustName,    // عرض الاسم
                        WhereToEat = o.WhereToEat.PlaceName, // عرض الاسم
                        Date = Convert.ToString( o.OrderDate),
                        TotalPrice = o.TotalPrice
                    }).ToList();

                    // 3. ربط البيانات بـ DataGridView (افترضنا أن اسمه dataGridView1)
                    // تأكد من استبدال 'dataGridView1' بالاسم الفعلي للجرد افيو إذا كان مختلفًا
                    dataGridView1.DataSource = displayList;

                    // ضبط الأعمدة لتبدو أفضل
                    dataGridView1.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("فشل تحميل الطلبات. تحقق من الاتصال وقاعدة البيانات. الخطأ: " + ex.Message, "خطأ في الاتصال");
            }
        }

    }
}


