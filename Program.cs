using System;
using System.Runtime.InteropServices.WindowsRuntime;

namespace RPN
{
    internal class Program
    {
        static double[] reg = new double[4]
        {
            0,
            0,
            0,
            0
        };
        static ConsoleColor[] color = new ConsoleColor[4]
        {
            ConsoleColor.DarkGreen,
            Console.ForegroundColor,
            Console.ForegroundColor,
            Console.ForegroundColor
        };
        static ConsoleColor consoleColor = Console.ForegroundColor;
        static string entry = "";
        static bool push = false;
        static bool clear = false;
        static bool replace = false;
        static int fix = 4;
        static string template;
        static int baseLine;

        static void Main(string[] args)
        {
            try
            {
                Console.CursorVisible = false;
                for (int i = 1; i < reg.Length + 1; i++)
                    Console.WriteLine();
                template = " {0,15:#,##0." + "000000000".Substring(0, fix) + "}";
                baseLine = Console.CursorTop;
                UpdateScreen();
                while (true)
                {
                    string key = "";
                    ConsoleKeyInfo cki = Console.ReadKey(true);
                    ConsoleKey k = cki.Key;
                    if (k == ConsoleKey.Q)
                        break;
                    key = cki.KeyChar.ToString().ToUpper();
                    if (k == ConsoleKey.Insert || k == ConsoleKey.NumPad0) key = "0";
                    if (k == ConsoleKey.End || k == ConsoleKey.NumPad1) key = "1";
                    if (k == ConsoleKey.DownArrow || k == ConsoleKey.NumPad2) key = "2";
                    if (k == ConsoleKey.PageDown || k == ConsoleKey.NumPad3) key = "3";
                    if (k == ConsoleKey.LeftArrow || k == ConsoleKey.NumPad4) key = "4";
                    if (k == ConsoleKey.Clear || k == ConsoleKey.NumPad5) key = "5";
                    if (k == ConsoleKey.RightArrow || k == ConsoleKey.NumPad6) key = "6";
                    if (k == ConsoleKey.Home || k == ConsoleKey.NumPad7) key = "7";
                    if (k == ConsoleKey.UpArrow || k == ConsoleKey.NumPad8) key = "8";
                    if (k == ConsoleKey.PageUp || k == ConsoleKey.NumPad9) key = "9";
                    if (k == ConsoleKey.Delete || k == ConsoleKey.Decimal) key = ".";
                    if (k == ConsoleKey.Enter) key = "ENTER";
                    if (k == ConsoleKey.Backspace) key = "BACKSPACE";
                    if (k == ConsoleKey.Escape) key = "ESCAPE";
                    ProcessKey(key);
                }
            }
            catch (Exception)
            {
            }
            finally
            {
                int t = baseLine;
                for (int i = 0; i < reg.Length; i++)
                    "".PadRight(Console.WindowWidth, ' ').WriteAt(0, t--, consoleColor);
                string.Format(template, reg[0]).WriteAt(0, ++t, color[0]);
                Console.SetCursorPosition(0, baseLine - (reg.Length - 2));
                Console.ForegroundColor = consoleColor;
                Console.CursorVisible = true;
            }
        }

        private static void ProcessKey(string key)
        {
            switch (key)
            {
                case "0":
                case "1":
                case "2":
                case "3":
                case "4":
                case "5":
                case "6":
                case "7":
                case "8":
                case "9":
                case ".":
                    if (replace)
                    {
                        reg[0] = 0;
                        entry = "";
                    }
                    if (push)
                    {
                        reg[3] = reg[2];
                        reg[2] = reg[1];
                        reg[1] = reg[0];
                        entry = "";
                    }
                    if (key == ".")
                    {
                        if (entry.Length == 0)
                            entry = "0.";
                        else if (entry.IndexOf('.') < 0)
                            entry += '.';
                    }
                    else
                    {
                        entry += (char)key[0];
                    }
                    SetStatus(clear: false, push: false, replace: false);
                    break;
                case "BACKSPACE":
                    if (entry.Length == 1 && entry[0] == '-')
                        entry = "";
                    if (entry.Length > 0)
                        entry = entry.Substring(0, entry.Length - 1);
                    SetStatus(clear: false, push: false, replace: false);
                    break;
                case "ESCAPE":
                    reg[3] = clear ? 0 : reg[3];
                    reg[2] = clear ? 0 : reg[2];
                    reg[1] = clear ? 0 : reg[1];
                    reg[0] = 0;
                    entry = "";
                    clear = !clear;
                    SetStatus(clear: clear, push: false, replace: false);
                    break;
                case "ENTER":
                    Push();
                    SetStatus(clear: false, push: false, replace: true);
                    break;
                case "+":
                    reg[0] = reg[1] + reg[0];
                    Pop();
                    entry = $"{reg[0]}";
                    SetStatus(clear: false, push: true, replace: false);
                    break;
                case "-":
                    reg[0] = reg[1] - reg[0];
                    Pop();
                    entry = $"{reg[0]}";
                    SetStatus(clear: false, push: true, replace: false);
                    break;
                case "*":
                    reg[0] = reg[1] * reg[0];
                    Pop();
                    entry = $"{reg[0]}";
                    SetStatus(clear: false, push: true, replace: false);
                    break;
                case "/":
                    reg[0] = reg[1] / reg[0];
                    Pop();
                    entry = $"{reg[0]}";
                    SetStatus(clear: false, push: true, replace: false);
                    break;
                case "R":
                    reg[0] = Math.Round(reg[0], 0);
                    SetStatus(clear: false, push: false, replace: false);
                    break;
                case "I":
                    entry = (entry.IndexOf('.') >= 0) ? entry.Substring(0, entry.IndexOf('.')) : entry;
                    SetStatus(clear: false, push: push, replace: replace);
                    break;
                case "F":
                    entry = (entry.IndexOf('.') >= 0) ? entry.Substring(entry.IndexOf('.')) : "0";
                    SetStatus(clear: false, push: push, replace: replace);
                    break;
                case "S":
                    entry = (reg[0] != 0) ? (entry[0] == '-' ? entry.Substring(1) : '-' + entry) : entry;
                    SetStatus(clear: false, push: push, replace: false);
                    break;
                case "X":
                    double x = reg[0];
                    reg[0] = reg[1];
                    reg[1] = x;
                    entry = $"{reg[0]}";
                    SetStatus(clear: false, push: false, replace: false);
                    break;
                case "^":
                    reg[0] = Math.Pow(reg[1], reg[0]);
                    Pop();
                    entry = $"{reg[0]}";
                    SetStatus(clear: false, push: true, replace: false);
                    break;
                default:
                    break;
            }
            reg[0] = (entry.Length > 0) ? double.Parse(entry) : 0;
            UpdateScreen();
        }

        private static void SetStatus(bool clear, bool push, bool replace)
        {
            Program.clear = clear;
            Program.push = push;
            Program.replace = replace;
        }

        private static void Pop()
        {
            reg[1] = reg[2];
            reg[2] = reg[3];
        }

        private static void Push()
        {
            reg[3] = reg[2];
            reg[2] = reg[1];
            reg[1] = reg[0];
        }

        private static void UpdateScreen()
        {
            int t = baseLine;
            for (int i = 0; i < reg.Length; i++)
                string.Format(template, reg[i]).PadRight(Console.WindowWidth, ' ').WriteAt(0, t--, color[i]);
        }
    }

    static class Extensions
    {
        public static void WriteAt(this string str, int left, int top, ConsoleColor color)
        {
            Console.SetCursorPosition(left, top);
            Console.ForegroundColor = color;
            Console.Write(str);
        }
    }
}
