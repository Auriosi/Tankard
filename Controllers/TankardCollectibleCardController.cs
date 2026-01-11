namespace Tankard.Controllers
{
    public class TankardCollectibleCardController
    {
        public Gh.Tk.CollectibleCardController controller;

        public TankardCollectibleCardController(Gh.Tk.CollectibleCardController collectibleCardController)
        {
            controller = collectibleCardController;
        }
    }
}