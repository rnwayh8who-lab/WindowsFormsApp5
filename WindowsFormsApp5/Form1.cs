using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp5
{
    public partial class Form1 : Form
    {
        private string correct1 = "темнота";
        private string correct2 = "время";



        public Form1()
        {
            InitializeComponent();


            label1.Text =
                "✦ Задача 1 ✦\n" +
                "\n" +
                "\"Странник… В одной забытой шкатулке хранится нечто.\n" +
                "То, что не узреть даже при ярчайшем свете.\n" +
                "То, чего не коснуться ни рукой, ни сталью.\n" +
                "То, что безмолвно и непостижимо… но всегда присутствует.\n" +
                "\n" +
                "Однако стоит лишь раскрыть шкатулку — и сущность исчезнет,\n" +
                "словно её никогда и не было.\n" +
                "\n" +
                "Скажи же, путник: что скрывает шкатулка?\"";

            label2.Text =
                "✦ Задача 2 ✦\n" +
                "\n" +
                "\"Есть сила, что движется вечно.\n" +
                "Она идёт, но никогда не достигнет конца пути.\n" +
                "Она вечна, но её нельзя ни остановить, ни удержать.\n" +
                "\n" +
                "Ответь, странник… что это за течение, вечное и недостижимое?\"";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int score = 0;

            if (textBox1.Text.Trim().ToLower() == correct1)
                score++;

            if (textBox2.Text.Trim().ToLower() == correct2)
                score++;


            if (score == 0)
            {
                Form2 f = new Form2();
                f.Show();
                this.Hide();
            }
            else if (score == 1)
            {
                Form3 f = new Form3();
                f.Show();
                this.Hide();
            }
            else if (score == 2)
            {
                Form4 f = new Form4();
                f.Show();
                this.Hide();
            }
        }
    }
}
