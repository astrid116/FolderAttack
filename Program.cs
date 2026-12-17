namespace FolderAttack
{
    internal class Program
    {
        static void CreateDir(string dirName)
        {
            string desktopPath = "\\\\?\\" + Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

            Directory.CreateDirectory(Path.Combine(desktopPath, dirName));
        }

        static void Main(string[] args)
        {
            // CON PRN AUX NUL COM1-COM9 LPT1-9
            // \\?\C:\nul

            CreateDir("con");
            CreateDir("prn");
            CreateDir("aux");
            CreateDir("nul");
            CreateDir("com1");
            CreateDir("com2");
            CreateDir("com3");
            CreateDir("com4");
            CreateDir("com5");
            CreateDir("com6");
            CreateDir("com7");
            CreateDir("com8");
            CreateDir("com9");
            CreateDir("lpt1");
            CreateDir("lpt2");
            CreateDir("lpt3");
            CreateDir("lpt4");
            CreateDir("lpt5");
            CreateDir("lpt6");
            CreateDir("lpt7");
            CreateDir("lpt8");
            CreateDir("lpt9");

            Console.WriteLine("Done. Press any key to exit.");
            Console.ReadKey();
        }
    }
}
