namespace BurgerKiosk
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            // 초기 상태: 아무것도 선택되지 않도록 설정
            rdoHamBurger.Checked = false;
            rdoBulgogiBurger.Checked = false;
            rdoChickenBurger.Checked = false;

            chkPotato.Checked = false;
            chkCola.Checked = false;
            chkCheese.Checked = false;
            chkSauce.Checked = false;

            lstOrder.Items.Clear();
            lblTotalCost.Text = "총 금액 0원";
        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
            int totalCost = 0;
            if (rdoHamBurger.Checked)
            {
                totalCost += 5000;
                lstOrder.Items.Add("HamBurger 5,000원");
            }
            else if (rdoHamBurger.Checked)
            {
                totalCost += 4000;
                lstOrder.Items.Add("CheeseBurger 4,000원");
            }
            else if (rdoHamBurger.Checked)
            {
                totalCost += 3000;
                lstOrder.Items.Add("BulgogiBurger 3,000원");
            }
            if (chkPotato.Checked)
            {
                totalCost += 1500;
            }
            if (chkCola.Checked)
            {
                totalCost += 2500;
            }
            if (chkCheese.Checked)
            {
                totalCost += 1500;
            }
            if (chkSauce.Checked)
            {
                totalCost += 500;
            }

            lblTotalCost.Text = $"총 금액 {totalCost:N0}원";
        }


        private void btnClear_Click(object sender, EventArgs e)
        {
            rdoHamBurger.Checked = false;
            rdoBulgogiBurger.Checked = false;
            rdoChickenBurger.Checked = false;

            chkSauce.Checked = false;
            chkPotato.Checked = false;
            chkCheese.Checked = false;
            chkCola.Checked = false;

            lstOrder.Items.Clear();
            lblTotalCost.Text = "Total Cost: 총 금액 0원";
        }
    }
}
