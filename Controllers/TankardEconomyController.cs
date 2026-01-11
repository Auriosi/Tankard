namespace Tankard.Controllers
{
    public class TankardEconomyController
    {
        public Gh.Tk.EconomyController controller;

        public TankardEconomyController(Gh.Tk.EconomyController economyController)
        {
            controller = economyController;
        }
    }
}