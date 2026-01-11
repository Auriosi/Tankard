namespace Tankard.Controllers
{
    public class TankardPrefabController
    {
        public Gh.Tk.PrefabController controller;

        public TankardPrefabController(Gh.Tk.PrefabController prefabController)
        {
            controller = prefabController;
        }
    }
}