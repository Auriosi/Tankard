namespace Tankard.Controllers
{
    public class TankardAudioController
    {
        public Gh.AudioController controller;

        public TankardAudioController(Gh.AudioController audioController)
        {
            controller = audioController;
        }
    }
}