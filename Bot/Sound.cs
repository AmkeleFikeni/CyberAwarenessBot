using System.Media;

namespace Bot
{
    public class Sound
    {
        public void PlayWelcomeSound()
        {
           try
                {
                    SoundPlayer player = new SoundPlayer(Bot.Properties.Resources.amanga);
                    player.Play();
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"(Audio failed to play: {ex.Message})");
                }
            }

    }
    }