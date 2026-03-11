namespace zadacha3._1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            SayHelloTo("Tom");
            SayHelloTo("Bob");
            SayHelloTo("Alice");
        }
        void SayHelloTo(string name)
        {
            label2.Text = "Hello, " + name + "!";
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string name = textBox1.Text; 
            SayHelloTo(name); 
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
