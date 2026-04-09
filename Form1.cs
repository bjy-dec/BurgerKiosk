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
            // 라디오 버튼들이 자동으로 포커스를 가져 첫 항목이 선택되는 것을 방지
            rdoHamBurger.TabStop = false;
            rdoBulgogiBurger.TabStop = false;
            rdoChickenBurger.TabStop = false;
            // 폼의 활성 컨트롤을 제거하여 시작 시 어떤 항목도 선택되지 않도록 함
            this.ActiveControl = null;
        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
            int totalCost = 0;
            // 메뉴가 선택되지 않았을 경우 경고를 표시
            if (!rdoHamBurger.Checked && !rdoBulgogiBurger.Checked && !rdoChickenBurger.Checked)
            {
                lblTotalCost.ForeColor = System.Drawing.Color.Red;
                lblTotalCost.Text = "메뉴를 선택해주세요";
                return;
            }
            if (rdoHamBurger.Checked)
            {
                totalCost += 5000;
                lstOrder.Items.Add("HamBurger 5,000원");
            }
            else if (rdoBulgogiBurger.Checked)
            {
                totalCost += 4000;
                lstOrder.Items.Add("BulgogiBurger 4,000원");
            }
            else if (rdoChickenBurger.Checked)
            {
                totalCost += 3000;
                lstOrder.Items.Add("ChickenBurger 3,000원");
            }
            // 추가 옵션을 주문 내역에 추가
            if (chkPotato.Checked)
            {
                totalCost += 1500;
                lstOrder.Items.Add("감자튀김 1,500원");
            }
            if (chkCola.Checked)
            {
                totalCost += 2500;
                lstOrder.Items.Add("콜라 2,500원");
            }
            if (chkCheese.Checked)
            {
                totalCost += 1500;
                lstOrder.Items.Add("치즈 추가 1,500원");
            }
            if (chkSauce.Checked)
            {
                totalCost += 500;
                lstOrder.Items.Add("소스 추가 500원");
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

            // 정상 표시로 색상 복원
            lblTotalCost.ForeColor = System.Drawing.SystemColors.ControlText;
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
            lblTotalCost.ForeColor = System.Drawing.SystemColors.ControlText;
            lblTotalCost.Text = "총 금액 0원";
        }
    }
}
