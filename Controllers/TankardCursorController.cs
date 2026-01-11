namespace Tankard.Controllers
{
    public class TankardCursorController
    {
        public Gh.Tk.CursorController controller;

        public TankardCursorController(Gh.Tk.CursorController cursorController)
        {
            controller = cursorController;
        }
    }
}