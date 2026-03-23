//Kyson Hensley
//RCET2265
//Spring 2026
//DinnerMenu Program
//https://github.com/kysonhensley/DinnerMenu.git

namespace DinnerMenu
{
    public partial class DinnerMenuForm : Form
    {
        public DinnerMenuForm()
        {
            InitializeComponent();
            TitleLabel.Text = "Kyson's Diner";
        }

        private void ExitButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void PizzaButton_Click(object sender, EventArgs e)
        {
            InfoLabel.Text = "Hand-tossed crust topped with savory tomato sauce, gooey mozzarella cheese,\n and a selection of fresh toppings like pepperoni, veggies, or sausage.";
        }

        private void CheeseburgerButton_Click(object sender, EventArgs e)
        {
            InfoLabel.Text = "Premium grilled beef patty layered with aged cheddar, crisp lettuce, vine-ripened\n tomato, and house sauce on a toasted brioche bun.";
        }

        private void AlfredoPastaButton_Click(object sender, EventArgs e)
        {
            InfoLabel.Text = "Tender fettuccine enveloped in a velvety Alfredo sauce crafted with butter, cream,\n and aged parmesan.";
        }
    }
}
