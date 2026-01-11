namespace Tankard.Controllers
{
    public class TankardRoutesController
    {
        public Gh.Tk.RoutesController controller;

        public TankardRoutesController(Gh.Tk.RoutesController routesController)
        {
            controller = routesController;
        }
    }
}