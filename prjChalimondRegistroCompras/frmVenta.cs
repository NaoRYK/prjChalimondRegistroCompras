namespace prjChalimondRegistroCompras
{
    public partial class frmVenta : Form
    {

        
        public frmVenta()
        {
            InitializeComponent();
        }

        DateTime date;
        string productName;
        int quantity;
        int unitPrice;
        int totalPrice;


        private void lstProducts_SelectedIndexChanged(object sender, EventArgs e)
        {
            numQuantity.Enabled = lstProducts.Text != "";



        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            productName = lstProducts.Text;
            quantity = (int)numQuantity.Value;
            unitPrice = (int)numUnitPrice.Value;
            totalPrice = quantity * unitPrice;
            date = dateDateSelector.Value;



            if (lstProducts.SelectedIndex > 0 && quantity > 0 && unitPrice > 0)
                {
                MessageBox.Show($"Venta registrada con éxito a la fecha de {date}. Se vendió {productName}, {quantity} unidades a {totalPrice} pesos");
            }
            else
            {
                MessageBox.Show("Rellene el formulario correctamente");
            }
            
        }
    }
}
