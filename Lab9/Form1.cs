using System;
using System.IO;
using System.Windows.Forms;

namespace Lab9
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int price = 0;
            string food = "";
            bool drink = false;

            if (checkFile.Checked)
            {
                
                string[] data = File.ReadAllLines("input.txt");

                food = data[0].ToLower();
                drink = data[1].ToLower() == "drink";
            }
            else if(radioPizza.Checked || radioSushi.Checked || radioBurger.Checked) 
            {
                

                if (radioPizza.Checked)
                    food = "pizza";
                else if (radioSushi.Checked)
                    food = "sushi";
                else if (radioBurger.Checked)
                    food = "burger";
                else
                {
                    MessageBox.Show("Оберіть страву");
                    return;
                }

                drink = checkDrink.Checked;
                
                File.WriteAllText("input.txt",
                    food + "\n" + (drink ? "drink" : "nodrink"));
            }
            else
            {
                

                food = textFood.Text.ToLower();

                if (textDrink.Text.ToLower() == "drink")
                    drink = true;
                else
                    drink = false;

                if (food == "")
                {
                    MessageBox.Show("Введіть страву");
                    return;
                }

                
                File.WriteAllText("input.txt",
                    food + "\n" + (drink ? "drink" : "nodrink"));
            }


           
            if (food == "pizza")
            {
                price = 150;
                food = "Піца";
            }
            else if (food == "sushi")
            {
                price = 200;
                food = "Суші";
            }
            else if (food == "burger")
            {
                price = 120;
                food = "Бургер";
            }
            else
            {
                MessageBox.Show("Невірна страва");
                return;
            }

            if (drink)
                price += 40;

            string result = Convert.ToString(price);
               
            labelResult.Text = result;

            File.WriteAllText("output.txt", result);
        }

        private void checkFile_CheckedChanged(object sender, EventArgs e)
        {
           
            textFood.Visible = !checkFile.Checked;
            textDrink.Visible = !checkFile.Checked;
        }
    }
}