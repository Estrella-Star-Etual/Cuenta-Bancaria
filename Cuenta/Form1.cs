namespace Cuenta
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CuentaTrajetaCreditooro miTarjeta= new CuentaTrajetaCreditooro();
            miTarjeta.NumCuenta = textBox1.Text;
            miTarjeta.Saldo = float.Parse(textBox2.Text);
            miTarjeta.LimiteCredito=int.Parse(textBox3.Text);
            miTarjeta.TasaInteresAnual=double.Parse(textBox4.Text);
            miTarjeta.TasaInteresMensual= float.Parse(textBox5.Text);
            miTarjeta.TasaComisionRetiro= float.Parse(textBox6.Text);
            richTextBox1.Text= "Aqui se muestran los datos:\r\n"+ $"Numero de cuenta {miTarjeta.NumCuenta}\r\n"+ $"Saldo {miTarjeta.Saldo}\r\n"+
            $"Limite de credito {miTarjeta.LimiteCredito}\r\n"+ $"Tasa de interes anual {miTarjeta.TasaInteresAnual}\r\n" +
            $"Tasa de interes mensual {miTarjeta.TasaInteresMensual}\r\n"+ $"Tasa de comision por retiro {miTarjeta.TasaComisionRetiro}";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            richTextBox1.Clear();
        }
    }
}
