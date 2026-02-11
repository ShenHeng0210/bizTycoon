using System.Linq;
using BizTycoon.Core.Domain;
using UnityEngine;
using UnityEngine.UI;

namespace BizTycoon.Unity.UI
{
    public class FinanceScreenController : ScreenBase
    {
        [SerializeField] private Text summaryText;
        [SerializeField] private string selectedLoanProductId = "short_loan";
        [SerializeField] private string selectedLoanId = string.Empty;
        [SerializeField] private float repaymentAmount = 500f;

        protected override void OnSnapshotUpdated(EconomySnapshot snapshot)
        {
            var activeLoans = Controller.SaveState.Loans.Count;
            var totalDebt = Controller.SaveState.Loans.Sum(x => x.RemainingPrincipal);
            SetText(summaryText, $"Loans: {activeLoans} | Debt: {UiFormat.Money(totalDebt)}");

            if (string.IsNullOrWhiteSpace(selectedLoanId) && Controller.SaveState.Loans.Count > 0)
            {
                selectedLoanId = Controller.SaveState.Loans[0].LoanId;
            }
        }

        public void SelectLoanProduct(string loanProductId)
        {
            selectedLoanProductId = loanProductId;
        }

        public void SelectLoan(string loanId)
        {
            selectedLoanId = loanId;
        }

        public void SetRepaymentAmount(float amount)
        {
            repaymentAmount = Mathf.Max(1f, amount);
        }

        public void OnTakeLoan()
        {
            Controller.TakeLoan(selectedLoanProductId);
        }

        public void OnRepayLoan()
        {
            if (string.IsNullOrWhiteSpace(selectedLoanId))
            {
                return;
            }

            Controller.RepayLoan(selectedLoanId, (decimal)repaymentAmount);
        }

        private static void SetText(Text label, string value)
        {
            if (label != null)
            {
                label.text = value;
            }
        }
    }
}

