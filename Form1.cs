using System.Collections.Generic;

namespace BurgerKiosk
{
    public partial class Form1 : Form
    {
        private List<Control> selectableControls;
        private int currentSelectableIndex = -1;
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

            // 키보드 입력을 폼에서 먼저 받도록 설정
            this.KeyPreview = true;
            // 선택 가능한 컨트롤 순서 지정 (화살표로 이동)
            selectableControls = new List<Control>
            {
                rdoHamBurger,
                rdoBulgogiBurger,
                rdoChickenBurger,
                chkPotato,
                chkCola,
                chkCheese,
                chkSauce,
                btnOrder,
                btnClear
            };
            this.KeyDown += Form1_KeyDown;
        }

        private void Form1_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down || e.KeyCode == Keys.Right)
            {
                MoveToNextSelectable();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Up || e.KeyCode == Keys.Left)
            {
                MoveToPreviousSelectable();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Space)
            {
                if (currentSelectableIndex >= 0 && currentSelectableIndex < selectableControls.Count)
                {
                    var ctrl = selectableControls[currentSelectableIndex];
                    if (ctrl is RadioButton rb)
                    {
                        rb.Checked = true;
                    }
                    else if (ctrl is CheckBox cb)
                    {
                        cb.Checked = !cb.Checked;
                    }
                    else if (ctrl is Button btn)
                    {
                        btn.PerformClick();
                    }
                    e.Handled = true;
                }
            }
            else if (e.KeyCode == Keys.Enter)
            {
                // Enter키는 포커스된 버튼을 실행하거나, 현재 선택 인덱스가 버튼이면 실행
                var focused = this.ActiveControl;
                if (focused is Button focusedBtn)
                {
                    focusedBtn.PerformClick();
                    e.Handled = true;
                    return;
                }

                if (currentSelectableIndex >= 0 && currentSelectableIndex < selectableControls.Count)
                {
                    var ctrl = selectableControls[currentSelectableIndex];
                    if (ctrl is Button btn)
                    {
                        btn.PerformClick();
                        e.Handled = true;
                    }
                }
            }
        }

        private void MoveToNextSelectable()
        {
            if (selectableControls == null || selectableControls.Count == 0) return;
            currentSelectableIndex = (currentSelectableIndex + 1) % selectableControls.Count;
            selectableControls[currentSelectableIndex].Focus();
            this.ActiveControl = selectableControls[currentSelectableIndex];
        }

        private void MoveToPreviousSelectable()
        {
            if (selectableControls == null || selectableControls.Count == 0) return;
            currentSelectableIndex = (currentSelectableIndex - 1 + selectableControls.Count) % selectableControls.Count;
            selectableControls[currentSelectableIndex].Focus();
            this.ActiveControl = selectableControls[currentSelectableIndex];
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
