using System.Drawing.Text;

namespace CloneCustomer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private CustomList<IDisplayable> MakeCopiesForDisplay(ICloneable obj, int num)
        {
            CustomList<IDisplayable> list = new();
            for (int i = 0; i < num; i++)
            {
                IDisplayable copy = (IDisplayable)obj.Clone();
                list.Add(copy);
            }
            return list;
        }

        private Customer customer = null!;

        private void Form1_Load(object sender, EventArgs e)
        {
            customer = new("John", "Mendez", "jmendez@msysco.com");
            lblCustomer.Text = customer.GetDisplayText();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClone_Click(object sender, EventArgs e)
        {
            string msg = Validator.IsInt32(txtCopies.Text, "Copies");

            if (msg == "")
            {
                CustomList<IDisplayable> list = MakeCopiesForDisplay(customer, Convert.ToInt32(txtCopies.Text));
                
                lstCustomers.Items.Clear();
                foreach (IDisplayable obj in list)
                {
                    lstCustomers.Items.Add(obj.GetDisplayText());
                }
            }
            else
            {
                MessageBox.Show(msg, "Entry Error");
            }
        }
    }
}