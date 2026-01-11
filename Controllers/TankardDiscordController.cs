namespace Tankard.Controllers
{
    public class TankardDiscordController
    {
        public Gh.Tk.DiscordController controller;

        public TankardDiscordController(Gh.Tk.DiscordController discordController)
        {
            controller = discordController;
        }
    }
}