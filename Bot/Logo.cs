namespace Bot
{
    public class Logo
    {
        public string GetAsciiBot()
        {
            return @"
 _______________
|CYBER AWARENESS| 
 ---------------
      /    \                  
     /      \                
    / LEARN  \               
   /  SECURE  \              
  /   PROTECT  \            
  ~------------~  
";
        }

        public string WelcomeMessage()
        {
            return "WELCOME TO THE CYBERSECURITY AWARENESS BOT!";
        }

        public string AskName()
        {
            return "What is your name?";
        }
    }
}
