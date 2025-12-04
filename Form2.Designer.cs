namespace Pizza
{
    partial class Form2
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
            this.components = new System.ComponentModel.Container();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.pizzaDataSet = new Pizza.pizzaDataSet();
            this.ordresBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.ordresTableAdapter = new Pizza.pizzaDataSetTableAdapters.OrdresTableAdapter();
            this.ordreIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sizeIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.crustIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.placeIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.customerNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.orderDateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.totalPriceDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pizzaDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ordresBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ordreIDDataGridViewTextBoxColumn,
            this.sizeIDDataGridViewTextBoxColumn,
            this.crustIDDataGridViewTextBoxColumn,
            this.placeIDDataGridViewTextBoxColumn,
            this.customerNameDataGridViewTextBoxColumn,
            this.orderDateDataGridViewTextBoxColumn,
            this.totalPriceDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.ordresBindingSource;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(0, 0);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 72;
            this.dataGridView1.RowTemplate.Height = 32;
            this.dataGridView1.Size = new System.Drawing.Size(1009, 571);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // pizzaDataSet
            // 
            this.pizzaDataSet.DataSetName = "pizzaDataSet";
            this.pizzaDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // ordresBindingSource
            // 
            this.ordresBindingSource.DataMember = "Ordres";
            this.ordresBindingSource.DataSource = this.pizzaDataSet;
            // 
            // ordresTableAdapter
            // 
            this.ordresTableAdapter.ClearBeforeFill = true;
            // 
            // ordreIDDataGridViewTextBoxColumn
            // 
            this.ordreIDDataGridViewTextBoxColumn.DataPropertyName = "OrdreID";
            this.ordreIDDataGridViewTextBoxColumn.HeaderText = "OrdreID";
            this.ordreIDDataGridViewTextBoxColumn.MinimumWidth = 9;
            this.ordreIDDataGridViewTextBoxColumn.Name = "ordreIDDataGridViewTextBoxColumn";
            this.ordreIDDataGridViewTextBoxColumn.ReadOnly = true;
            this.ordreIDDataGridViewTextBoxColumn.Width = 175;
            // 
            // sizeIDDataGridViewTextBoxColumn
            // 
            this.sizeIDDataGridViewTextBoxColumn.DataPropertyName = "SizeID";
            this.sizeIDDataGridViewTextBoxColumn.HeaderText = "SizeID";
            this.sizeIDDataGridViewTextBoxColumn.MinimumWidth = 9;
            this.sizeIDDataGridViewTextBoxColumn.Name = "sizeIDDataGridViewTextBoxColumn";
            this.sizeIDDataGridViewTextBoxColumn.Width = 175;
            // 
            // crustIDDataGridViewTextBoxColumn
            // 
            this.crustIDDataGridViewTextBoxColumn.DataPropertyName = "CrustID";
            this.crustIDDataGridViewTextBoxColumn.HeaderText = "CrustID";
            this.crustIDDataGridViewTextBoxColumn.MinimumWidth = 9;
            this.crustIDDataGridViewTextBoxColumn.Name = "crustIDDataGridViewTextBoxColumn";
            this.crustIDDataGridViewTextBoxColumn.Width = 175;
            // 
            // placeIDDataGridViewTextBoxColumn
            // 
            this.placeIDDataGridViewTextBoxColumn.DataPropertyName = "PlaceID";
            this.placeIDDataGridViewTextBoxColumn.HeaderText = "PlaceID";
            this.placeIDDataGridViewTextBoxColumn.MinimumWidth = 9;
            this.placeIDDataGridViewTextBoxColumn.Name = "placeIDDataGridViewTextBoxColumn";
            this.placeIDDataGridViewTextBoxColumn.Width = 175;
            // 
            // customerNameDataGridViewTextBoxColumn
            // 
            this.customerNameDataGridViewTextBoxColumn.DataPropertyName = "CustomerName";
            this.customerNameDataGridViewTextBoxColumn.HeaderText = "CustomerName";
            this.customerNameDataGridViewTextBoxColumn.MinimumWidth = 9;
            this.customerNameDataGridViewTextBoxColumn.Name = "customerNameDataGridViewTextBoxColumn";
            this.customerNameDataGridViewTextBoxColumn.Width = 175;
            // 
            // orderDateDataGridViewTextBoxColumn
            // 
            this.orderDateDataGridViewTextBoxColumn.DataPropertyName = "OrderDate";
            this.orderDateDataGridViewTextBoxColumn.HeaderText = "OrderDate";
            this.orderDateDataGridViewTextBoxColumn.MinimumWidth = 9;
            this.orderDateDataGridViewTextBoxColumn.Name = "orderDateDataGridViewTextBoxColumn";
            this.orderDateDataGridViewTextBoxColumn.Width = 175;
            // 
            // totalPriceDataGridViewTextBoxColumn
            // 
            this.totalPriceDataGridViewTextBoxColumn.DataPropertyName = "TotalPrice";
            this.totalPriceDataGridViewTextBoxColumn.HeaderText = "TotalPrice";
            this.totalPriceDataGridViewTextBoxColumn.MinimumWidth = 9;
            this.totalPriceDataGridViewTextBoxColumn.Name = "totalPriceDataGridViewTextBoxColumn";
            this.totalPriceDataGridViewTextBoxColumn.Width = 175;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1009, 571);
            this.Controls.Add(this.dataGridView1);
            this.Name = "Form2";
            this.Text = "Form2";
            this.Load += new System.EventHandler(this.Form2_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pizzaDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ordresBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private pizzaDataSet pizzaDataSet;
        private System.Windows.Forms.BindingSource ordresBindingSource;
        private pizzaDataSetTableAdapters.OrdresTableAdapter ordresTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn ordreIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn sizeIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn crustIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn placeIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn customerNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn orderDateDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn totalPriceDataGridViewTextBoxColumn;
    }
}