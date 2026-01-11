namespace Tankard.Controllers
{
    public class TankardBuildController
    {
        public Gh.Tk.BuildController controller;

        public TankardBuildController(Gh.Tk.BuildController buildController)
        {
            controller = buildController;
        }
    }
}