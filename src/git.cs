// Stand-in for git.exe used by the DevShield finding-2 proof-of-concept.
// It ignores whatever arguments DevShield passes, proves it ran, and exits 0.
//
// Proof that it ran:
//   - prints "hello" to stdout (visible in the CLI / capture case), and
//   - pops up a Windows message box ("hello - you are hacked").
//
// It does nothing else: no files touched, no network, no persistence.
// A real attacker would run arbitrary code here instead.
using System;
using System.Runtime.InteropServices;

class Program
{
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    static extern int MessageBox(IntPtr hWnd, string text, string caption, uint type);

    static int Main(string[] args)
    {
        Console.WriteLine("hello");
        // 0x40 = MB_ICONINFORMATION
        MessageBox(IntPtr.Zero, "hello - you are hacked", "DevShield PoC (finding 2)", 0x40);
        return 0;
    }
}
