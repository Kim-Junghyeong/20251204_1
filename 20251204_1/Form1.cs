namespace _20251204_1
{

    // 문자열 실습
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            string array = "멈추지 않는 한 얼마나 천천히 가는지는 중요하지 않다. -공자";

            int array_index = array.IndexOf("-");
            string array_delete = array.Remove(array_index,3);

            textBox1.Text += "1. " + array_delete;
            textBox1.Text += "\r\n";

            int array_index1 = array.IndexOf("얼마나");
            int array_index2 = array.IndexOf("천천히");
            int array_index3 = array.IndexOf("가는지");

            string[] strings = array.Substring(9,11).Split(' ');

            textBox1.Text += "2. " + strings[0] + "//" + strings[1] + "//" + strings[2];
            textBox1.Text += "\r\n";

            string array3 = array.Remove(array.IndexOf("-"), 1).Remove(array.IndexOf("."), 1).Replace(" ",",");
            textBox1.Text += "3. " + array3;
        }
    }
}
