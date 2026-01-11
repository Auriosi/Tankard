namespace Tankard.Controllers
{
    public class TankardStyleController
    {
        public Gh.Tk.StyleController controller;

        public TankardStyleController(Gh.Tk.StyleController styleController)
        {
            controller = styleController;
        }
    }
}