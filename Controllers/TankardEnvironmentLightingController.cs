namespace Tankard.Controllers
{
    public class TankardEnvironmentLightingController
    {
        public Gh.Tk.EnvironmentLightingController controller;

        public TankardEnvironmentLightingController(Gh.Tk.EnvironmentLightingController environmentLightingController)
        {
            controller = environmentLightingController;
        }
    }
}