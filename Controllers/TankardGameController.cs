namespace Tankard.Controllers
{
    public class TankardGameController
    {
        public Gh.Tk.GameController controller;

        public TankardGameController(Gh.Tk.GameController gameController)
        {
            controller = gameController;
        }
    }
}