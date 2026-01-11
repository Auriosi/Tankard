namespace Tankard.Controllers
{
    public class TankardInputController
    {
        public Gh.InputController controller;

        public TankardInputController(Gh.InputController inputController)
        {
            controller = inputController;
        }
    }
}