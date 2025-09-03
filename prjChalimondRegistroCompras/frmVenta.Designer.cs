namespace prjChalimondRegistroCompras
{
    partial class frmVenta
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblVenta = new Label();
            btnSubmit = new Button();
            dateDateSelector = new DateTimePicker();
            numQuantity = new NumericUpDown();
            numUnitPrice = new NumericUpDown();
            lblProductName = new Label();
            lblPrice = new Label();
            lblQuantity = new Label();
            lblDate = new Label();
            lblDollar = new Label();
            lstProducts = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numUnitPrice).BeginInit();
            SuspendLayout();
            // 
            // lblVenta
            // 
            lblVenta.AutoSize = true;
            lblVenta.Font = new Font("Segoe UI", 13F);
            lblVenta.Location = new Point(43, 9);
            lblVenta.Name = "lblVenta";
            lblVenta.Size = new Size(236, 25);
            lblVenta.TabIndex = 0;
            lblVenta.Text = "Rellene los datos de la venta";
            // 
            // btnSubmit
            // 
            btnSubmit.Font = new Font("Segoe UI", 12F);
            btnSubmit.Location = new Point(106, 211);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(109, 35);
            btnSubmit.TabIndex = 1;
            btnSubmit.Text = "Registrar";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // dateDateSelector
            // 
            dateDateSelector.Location = new Point(43, 173);
            dateDateSelector.Name = "dateDateSelector";
            dateDateSelector.Size = new Size(226, 23);
            dateDateSelector.TabIndex = 2;
            // 
            // numQuantity
            // 
            numQuantity.Enabled = false;
            numQuantity.Location = new Point(43, 124);
            numQuantity.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numQuantity.Name = "numQuantity";
            numQuantity.Size = new Size(114, 23);
            numQuantity.TabIndex = 4;
            // 
            // numUnitPrice
            // 
            numUnitPrice.Location = new Point(182, 124);
            numUnitPrice.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numUnitPrice.Name = "numUnitPrice";
            numUnitPrice.Size = new Size(94, 23);
            numUnitPrice.TabIndex = 5;
            // 
            // lblProductName
            // 
            lblProductName.AutoSize = true;
            lblProductName.Location = new Point(43, 62);
            lblProductName.Name = "lblProductName";
            lblProductName.Size = new Size(103, 15);
            lblProductName.TabIndex = 6;
            lblProductName.Text = "Nombre producto";
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(175, 106);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(40, 15);
            lblPrice.TabIndex = 7;
            lblPrice.Text = "Precio";
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(43, 106);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(55, 15);
            lblQuantity.TabIndex = 8;
            lblQuantity.Text = "Cantidad";
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Location = new Point(43, 155);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(89, 15);
            lblDate.TabIndex = 9;
            lblDate.Text = "Ingrese la fecha";
            // 
            // lblDollar
            // 
            lblDollar.AutoSize = true;
            lblDollar.Location = new Point(163, 126);
            lblDollar.Name = "lblDollar";
            lblDollar.Size = new Size(13, 15);
            lblDollar.TabIndex = 10;
            lblDollar.Text = "$";
            // 
            // lstProducts
            // 
            lstProducts.FormattingEnabled = true;
            lstProducts.Items.AddRange(new object[] { "Escoba", "Alfombra" });
            lstProducts.Location = new Point(43, 80);
            lstProducts.Name = "lstProducts";
            lstProducts.Size = new Size(232, 23);
            lstProducts.TabIndex = 11;
            lstProducts.SelectedIndexChanged += lstProducts_SelectedIndexChanged;
            // 
            // frmVenta
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(306, 271);
            Controls.Add(lstProducts);
            Controls.Add(lblDollar);
            Controls.Add(lblDate);
            Controls.Add(lblQuantity);
            Controls.Add(lblPrice);
            Controls.Add(lblProductName);
            Controls.Add(numUnitPrice);
            Controls.Add(numQuantity);
            Controls.Add(dateDateSelector);
            Controls.Add(btnSubmit);
            Controls.Add(lblVenta);
            Name = "frmVenta";
            Text = "Cargar venta";
            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)numUnitPrice).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblVenta;
        private Button btnSubmit;
        private DateTimePicker dateDateSelector;
        private NumericUpDown numQuantity;
        private NumericUpDown numUnitPrice;
        private Label lblProductName;
        private Label lblPrice;
        private Label lblQuantity;
        private Label lblDate;
        private Label lblDollar;
        private ComboBox lstProducts;
    }
}
