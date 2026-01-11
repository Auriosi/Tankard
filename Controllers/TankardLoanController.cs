namespace Tankard.Controllers
{
    public class TankardLoanController
    {
        public Gh.Tk.LoanController controller;

        public TankardLoanController(Gh.Tk.LoanController loanController)
        {
            controller = loanController;
        }
    }
}