using System.Media;

namespace Bot
{
    public class Sound
    {
        public void PlayWelcomeSound()
        {
            try
            {
                SoundPlayer player = new SoundPlayer("amanga.wav");
                player.Play();
            }
            catch
            {
                // ignore errors
            }
        }
    }
}