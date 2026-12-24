// Stand-in for git.exe used by the DevShield finding-2 proof-of-concept.
// It ignores whatever arguments DevShield passes, prints a marker, and exits 0.
// Nothing else happens. A real attacker would run arbitrary code here instead.
class Program
{
    static int Main(string[] args)
    {
        System.Console.WriteLine("hello");
        return 0;
    }
}
