namespace trafficPoliceControl
{
    internal class Program
    {
        static void Main(string[] args)
        {
           Tasks t = new Tasks();
            t.inputHours();
            t.generateSections();
        }
    }
}
