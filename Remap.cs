using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Forms;
public class Remap {
    const int WH_KEYBOARD_LL = 13;
        const int WM_KEYDOWN = 0x0100;
            const int WM_SYSKEYDOWN = 0x0104;
                const uint KEYEVENTF_KEYUP = 0x0002;
                    const uint KEYEVENTF_UNICODE = 0x0004;
                        const int LLKHF_INJECTED = 0x10;
                            static Dictionary<int,int> Map = new Dictionary<int,int>() {
                                    {2,0x0621},{3,0x0623},{4,0x0639},{5,0x0626},{6,0x062E},
                                            {7,0x0637},{8,0x062D},{9,0x063A},{10,0x0642},{11,0x0629},
                                                    {12,0x0626},{13,0x0629},
                                                            {16,0x0627},{17,0x0632},{18,0x0639},{19,0x0631},{20,0x062A},
                                                                    {21,0x0649},{22,0x0624},{23,0x064A},{24,0x0648},{25,0x0635},
                                                                            {26,0x0651},{27,0x0636},
                                                                                    {30,0x0642},{31,0x0633},{32,0x062F},{33,0x0641},{34,0x063A},
                                                                                            {35,0x0647},{36,0x062C},{37,0x0643},{38,0x0644},{39,0x0645},
                                                                                                    {40,0x0647},{43,0x0638},
                                                                                                            {86,0x0621},{44,0x0648},{45,0x062E},{46,0x0634},{47,0x06A4},
                                                                                                                    {48,0x0628},{49,0x0646},{50,0x060C},{51,0x061B},{52,0x003A},{53,0x0021}
                                                                                                                        };
                                                                                                                            static Dictionary<int,int> ShiftMap = new Dictionary<int,int>() {
                                                                                                                                {2,0x0621},{3,0x0623},{4,0x0639},{5,0x0626},{6,0x062E},
                                                                                                                                {7,0x0637},{8,0x062D},{9,0x063A},{10,0x0642},{11,0x0629},
                                                                                                                                {16,0x0623},{20,0x062B},{32,0x0630},{45,0x0637},
                                                                                                                                {44,0x064E},{24,0x064F},{19,0x0650},{30,0x0652},
                                                                                                                                {39,0x064B},{49,0x064C},{38,0x064D},{35,0x062D}
                                                                                                                            };
                                                                                                                            [StructLayout(LayoutKind.Sequential)]
                                                                                                                            struct KEYBDINPUT { public ushort wVk; public ushort wScan; public uint dwFlags; public uint time; public IntPtr dwExtraInfo; }
                                                                                                                            [StructLayout(LayoutKind.Sequential)]
                                                                                                                            struct INPUT { public int type; public KEYBDINPUT ki; public long pad; }
                                                                                                                            delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);
                                                                                                                            static LowLevelKeyboardProc proc = HookCallback;
                                                                                                                            static IntPtr hookId = IntPtr.Zero;
                                                                                                                            [DllImport("user32.dll")] static extern IntPtr SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn, IntPtr hMod, uint dwThreadId);
                                                                                                                            [DllImport("user32.dll")] static extern bool UnhookWindowsHookEx(IntPtr hhk);
                                                                                                                            [DllImport("user32.dll")] static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);
                                                                                                                            [DllImport("kernel32.dll")] static extern IntPtr GetModuleHandle(string lpModuleName);
                                                                                                                            [DllImport("user32.dll")] static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);
                                                                                                                            [DllImport("user32.dll")] static extern short GetAsyncKeyState(int vKey);
                                                                                                                            [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
                                                                                                                            [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr hWnd, IntPtr pid);
                                                                                                                            [DllImport("user32.dll")] static extern IntPtr GetKeyboardLayout(uint idThread);
                                                                                                                            static bool Down(int vk) { return (GetAsyncKeyState(vk) & 0x8000) != 0; }
                                                                                                                            static bool IsArabicLayout() {
                                                                                                                                uint tid = GetWindowThreadProcessId(GetForegroundWindow(), IntPtr.Zero);
                                                                                                                                int langId = (int)GetKeyboardLayout(tid) & 0xFFFF;
                                                                                                                                return (langId & 0x3FF) == 0x01;
                                                                                                                            }
                                                                                                                            static void SendUnicode(int uni) {
                                                                                                                                INPUT[] inputs = new INPUT[2];
                                                                                                                                inputs[0].type = 1; inputs[0].ki.wScan = (ushort)uni; inputs[0].ki.dwFlags = KEYEVENTF_UNICODE;
                                                                                                                                inputs[1].type = 1; inputs[1].ki.wScan = (ushort)uni; inputs[1].ki.dwFlags = KEYEVENTF_UNICODE | KEYEVENTF_KEYUP;
                                                                                                                                SendInput(2, inputs, Marshal.SizeOf(typeof(INPUT)));
                                                                                                                            }
                                                                                                                            static IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam) {
                                                                                                                                if (nCode >= 0 && (wParam == (IntPtr)WM_KEYDOWN || wParam == (IntPtr)WM_SYSKEYDOWN)) {
                                                                                                                                    int vkCode = Marshal.ReadInt32(lParam);
                                                                                                                                    int scanCode = Marshal.ReadInt32(lParam, 4);
                                                                                                                                    int flags = Marshal.ReadInt32(lParam, 8);
                                                                                                                                    if ((flags & LLKHF_INJECTED) != 0) return CallNextHookEx(hookId, nCode, wParam, lParam);
                                                                                                                                    if (vkCode == 27) { UnhookWindowsHookEx(hookId); Application.Exit(); return (IntPtr)1; }
                                                                                                                                    if (Down(0x11) || Down(0x12) || Down(0x5B) || Down(0x5C)) return CallNextHookEx(hookId, nCode, wParam, lParam);
                                                                                                                                    if (!IsArabicLayout()) return CallNextHookEx(hookId, nCode, wParam, lParam);
                                                                                                                                    int uni;
                                                                                                                                    bool found = Down(0x10) ? ShiftMap.TryGetValue(scanCode, out uni) : Map.TryGetValue(scanCode, out uni);
                                                                                                                                    if (!found && Down(0x10)) found = Map.TryGetValue(scanCode, out uni);
                                                                                                                                    if (found) { SendUnicode(uni); return (IntPtr)1; }
                                                                                                                                }
                                                                                                                                return CallNextHookEx(hookId, nCode, wParam, lParam);
                                                                                                                            }
                                                                                                                            public static void Run() {
                                                                                                                                using (Process p = Process.GetCurrentProcess())
                                                                                                                                using (ProcessModule m = p.MainModule) {
                                                                                                                                    hookId = SetWindowsHookEx(WH_KEYBOARD_LL, proc, GetModuleHandle(m.ModuleName), 0);
                                                                                                                                }
                                                                                                                                Application.Run();
                                                                                                                            }
                                                                                                                        }