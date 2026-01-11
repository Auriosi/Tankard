namespace Tankard.Controllers
{
    public class TankardWorldmapController
    {
        public Gh.Tk.WorldmapController controller;

        public TankardWorldmapController(Gh.Tk.WorldmapController worldmapController)
        {
            controller = worldmapController;
        }
    }
}