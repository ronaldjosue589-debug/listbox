namespace Lixbox
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbContinente.Items.Add("America");
            cmbContinente.Items.Add("Europa");
            cmbContinente.Items.Add("Asia");
        }

        private void btAgg_Click(object sender, EventArgs e)
        {
            if (cmbContinente.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar un continente", "Uso de listbox");
                return;
            }
            Lstpais.Items.Clear();
            switch (cmbContinente.SelectedItem.ToString())
            {

                case "America":
                    Lstpais.Items.Add("Honduras");
                    Lstpais.Items.Add("Brasil");
                    Lstpais.Items.Add("Canada");
                    break;

                case "Europa":
                    Lstpais.Items.Add("España");
                    Lstpais.Items.Add("Italia");
                    Lstpais.Items.Add("Suiza");
                    break;

                case "Asia":
                    Lstpais.Items.Add("Japon");
                    Lstpais.Items.Add("China");
                    Lstpais.Items.Add("India");
                    break;
            }
        }

        private void btcargar_Click(object sender, EventArgs e)
        {
            if (Lstpais.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar un pais", "Uso de listbox");
                return;

            }
            string pais = Lstpais.SelectedItem.ToString();
            lstLista.Items.Add(pais);
            Lstpais.Items.Remove(pais);
        }

        private void btBorrar_Click(object sender, EventArgs e)
        {
            if (lstLista.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar un pais", "Uso de listbox");
                return;

            }
            string pais = lstLista.SelectedItem.ToString();
             lstLista.Items.Remove(pais);
        }
    }
}
