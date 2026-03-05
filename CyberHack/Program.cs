using System;

namespace CyberHack
{
    public class Program
    {
        private static void Main(string[] args)
        {
            bool hacked = false;
            string systemName = Console.ReadLine();
            string hackName = Console.ReadLine();
            
            


            if (systemName == Enum.GetName(SystemType.CorporateServer))
            {
                if((hackName == Enum.GetName(HackTool.Phishing) || hackName == Enum.GetName(HackTool.Backdoor)) && (hackName ==Enum.GetName(HackTool.BruteForce)  || hackName ==Enum.GetName(HackTool.ZeroDay) ) )
                {
                    hacked = true;
                }
            }

            else if (systemName == Enum.GetName(SystemType.BankDatabase))
            {
                if((hackName == Enum.GetName(HackTool.ZeroDay) && hackName == Enum.GetName(HackTool.Backdoor)) || (hackName == Enum.GetName(HackTool.QuantumExploit) && hackName == Enum.GetName(HackTool.Phishing)) )
                {
                    hacked = true;
                }
            }

            else if (systemName == Enum.GetName(SystemType.SmartCityCore))
            {
                if((hackName == Enum.GetName(HackTool.AIOverride) && hackName == Enum.GetName(HackTool.Backdoor)) || (hackName == Enum.GetName(HackTool.ZeroDay) && hackName == Enum.GetName(HackTool.BruteForce))|| (hackName == Enum.GetName(HackTool.QuantumExploit) && hackName == Enum.GetName(HackTool.Phishing)) )
                {
                    hacked = true;
                }
            }

            else if (systemName == Enum.GetName(SystemType.MilitaryAI))
            {
                if(hackName == Enum.GetName(HackTool.ZeroDay) && hackName == Enum.GetName(HackTool.AIOverride) && (hackName == Enum.GetName(HackTool.Backdoor) || hackName == Enum.GetName(HackTool.BruteForce)) && (hackName == Enum.GetName(HackTool.Phishing) || hackName == Enum.GetName(HackTool.QuantumExploit)) )
                {
                    hacked = true;
                }
            }






            if (hacked)
            {
                Console.WriteLine("System Hacked");
            }
            else
            {
                Console.WriteLine("System Secure");
            }
            



        }
    }
}
