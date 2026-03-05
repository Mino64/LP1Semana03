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
            
            string [] hackNameSplit = hackName.Split(' ');

            for(int i = 0; i < hackNameSplit.GetLength(0); i++)
            {
             if (systemName == Enum.GetName(SystemType.CorporateServer))
            {
                if((hackNameSplit[i] == Enum.GetName(HackTool.Phishing) || hackNameSplit[i] == Enum.GetName(HackTool.Backdoor)) && (hackNameSplit[i] ==Enum.GetName(HackTool.BruteForce)  || hackNameSplit[i] ==Enum.GetName(HackTool.ZeroDay) ) )
                {
                    hacked = true;
                }
            }

            else if (systemName == Enum.GetName(SystemType.BankDatabase))
            {
                if((hackNameSplit[i] == Enum.GetName(HackTool.ZeroDay) && hackNameSplit[i] == Enum.GetName(HackTool.Backdoor)) || (hackNameSplit[i] == Enum.GetName(HackTool.QuantumExploit) && hackNameSplit[i] == Enum.GetName(HackTool.Phishing)) )
                {
                    hacked = true;
                }
            }

            else if (systemName == Enum.GetName(SystemType.SmartCityCore))
            {
                if((hackNameSplit[i] == Enum.GetName(HackTool.AIOverride) && hackNameSplit[i] == Enum.GetName(HackTool.Backdoor)) || (hackNameSplit[i] == Enum.GetName(HackTool.ZeroDay) && hackNameSplit[i] == Enum.GetName(HackTool.BruteForce))|| (hackNameSplit[i] == Enum.GetName(HackTool.QuantumExploit) && hackNameSplit[i] == Enum.GetName(HackTool.Phishing)) )
                {
                    hacked = true;
                }
            }
                        else if (systemName == Enum.GetName(SystemType.MilitaryAI))
            {
                if(hackNameSplit[i] == Enum.GetName(HackTool.ZeroDay) && hackNameSplit[i] == Enum.GetName(HackTool.AIOverride) && (hackNameSplit[i] == Enum.GetName(HackTool.Backdoor) || hackNameSplit[i] == Enum.GetName(HackTool.BruteForce)) && (hackNameSplit[i] == Enum.GetName(HackTool.Phishing) || hackNameSplit[i] == Enum.GetName(HackTool.QuantumExploit)) )
                {
                    hacked = true;
                }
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
