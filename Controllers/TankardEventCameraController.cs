namespace Tankard.Controllers
{
    public class TankardEventCameraController
    {
        public Gh.Tk.EventCameraController controller;

        public TankardEventCameraController(Gh.Tk.EventCameraController eventCameraController)
        {
            controller = eventCameraController;
        }
    }
}