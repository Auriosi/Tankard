namespace Tankard.Controllers
{
    public class TankardAchievementController
    {
        public Gh.Tk.AchievementController controller;

        public TankardAchievementController(Gh.Tk.AchievementController achievementController)
        {
            controller = achievementController;
        }
    }
}