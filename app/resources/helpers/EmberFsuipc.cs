// Reads aircraft position from XPUIPC (or FSUIPC / WideClient) through the FSUIPC IPC interface.
// Compiled at run time by xpuipc-helper.ps1 inside 32-bit Windows PowerShell, so the classic
// 32-bit request layout (16-byte header) is used.
using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;

public class EmberFsuipc
{
    [DllImport("user32.dll", CharSet = CharSet.Ansi)] static extern IntPtr FindWindow(string cls, string win);
    [DllImport("user32.dll", CharSet = CharSet.Ansi)] static extern uint RegisterWindowMessage(string s);
    [DllImport("user32.dll")] static extern IntPtr SendMessageTimeout(IntPtr h, uint m, IntPtr w, IntPtr l, uint flags, uint timeout, out IntPtr result);
    [DllImport("kernel32.dll", CharSet = CharSet.Ansi)] static extern ushort GlobalAddAtom(string s);
    [DllImport("kernel32.dll")] static extern ushort GlobalDeleteAtom(ushort a);
    [DllImport("kernel32.dll", CharSet = CharSet.Ansi, SetLastError = true)] static extern IntPtr CreateFileMapping(IntPtr file, IntPtr attr, uint protect, uint hi, uint lo, string name);
    [DllImport("kernel32.dll", SetLastError = true)] static extern IntPtr MapViewOfFile(IntPtr h, uint access, uint hi, uint lo, UIntPtr n);
    [DllImport("kernel32.dll")] static extern bool UnmapViewOfFile(IntPtr p);
    [DllImport("kernel32.dll")] static extern bool CloseHandle(IntPtr h);

    const int SIZE = 0x7F00;               // FSUIPC's maximum IPC block
    const uint PAGE_READWRITE = 0x04, FILE_MAP_ALL_ACCESS = 0xF001F, SMTO_BLOCK = 0x0002;
    const int ERROR_ALREADY_EXISTS = 183, READ_STATE_DATA = 1, MESSAGE_SUCCESS = 1;

    IntPtr wnd = IntPtr.Zero, map = IntPtr.Zero, view = IntPtr.Zero;
    ushort atom = 0;
    uint msg = 0;

    // offsets: latitude, longitude, altitude, true heading, ground speed, IAS, vertical speed, on ground, ATC id, G force, pitch, radio altitude, bank
    static readonly int[] OFF = { 0x0560, 0x0568, 0x0570, 0x0580, 0x02B4, 0x02BC, 0x02C8, 0x0366, 0x313C, 0x11BA, 0x0578, 0x31E4, 0x057C, 0x126C, 0x3D00 };
    static readonly int[] LEN = { 8, 8, 8, 4, 4, 4, 4, 2, 12, 2, 4, 4, 4, 4, 256 };

    public bool Open()
    {
        Close();
        wnd = FindWindow("UIPCMAIN", null);
        if (wnd == IntPtr.Zero) wnd = FindWindow("FS98MAIN", null);
        if (wnd == IntPtr.Zero) return false;
        msg = RegisterWindowMessage("FsasmLib:IPC");
        int pid = System.Diagnostics.Process.GetCurrentProcess().Id;
        for (int i = 0; i < 64 && map == IntPtr.Zero; i++)
        {
            string name = String.Format("FsasmLib:IPC:{0:X}:{1:X}", pid, i);
            atom = GlobalAddAtom(name);
            if (atom == 0) continue;
            IntPtr h = CreateFileMapping(new IntPtr(-1), IntPtr.Zero, PAGE_READWRITE, 0, SIZE, name);
            if (h != IntPtr.Zero && Marshal.GetLastWin32Error() != ERROR_ALREADY_EXISTS) { map = h; break; }
            if (h != IntPtr.Zero) CloseHandle(h);
            GlobalDeleteAtom(atom); atom = 0;
        }
        if (map == IntPtr.Zero) { Close(); return false; }
        view = MapViewOfFile(map, FILE_MAP_ALL_ACCESS, 0, 0, UIntPtr.Zero);
        if (view == IntPtr.Zero) { Close(); return false; }
        return true;
    }

    public void Close()
    {
        if (view != IntPtr.Zero) UnmapViewOfFile(view);
        if (map != IntPtr.Zero) CloseHandle(map);
        if (atom != 0) GlobalDeleteAtom(atom);
        view = IntPtr.Zero; map = IntPtr.Zero; atom = 0; wnd = IntPtr.Zero;
    }

    // One JSON line: {"s":"ok",...} with values in the same units as X-Plane's datarefs,
    // or {"s":"nosim"} when no XPUIPC/FSUIPC window is found, {"s":"lost"} when a read fails.
    public string Poll()
    {
        if (view == IntPtr.Zero && !Open()) return "{\"s\":\"nosim\"}";
        int p = 0;
        int[] at = new int[OFF.Length];
        for (int i = 0; i < OFF.Length; i++)
        {
            Marshal.WriteInt32(view, p, READ_STATE_DATA);
            Marshal.WriteInt32(view, p + 4, OFF[i]);
            Marshal.WriteInt32(view, p + 8, LEN[i]);
            Marshal.WriteInt32(view, p + 12, 0);
            at[i] = p + 16;
            p += 16 + LEN[i];
        }
        Marshal.WriteInt32(view, p, 0);
        IntPtr res;
        IntPtr sent = SendMessageTimeout(wnd, msg, new IntPtr(atom), IntPtr.Zero, SMTO_BLOCK, 3000, out res);
        if (sent == IntPtr.Zero || res.ToInt64() != MESSAGE_SUCCESS) { Close(); return "{\"s\":\"lost\"}"; }

        long lat = Marshal.ReadInt64(view, at[0]), lon = Marshal.ReadInt64(view, at[1]), alt = Marshal.ReadInt64(view, at[2]);
        uint hdg = (uint)Marshal.ReadInt32(view, at[3]);
        int gs = Marshal.ReadInt32(view, at[4]), ias = Marshal.ReadInt32(view, at[5]), vs = Marshal.ReadInt32(view, at[6]);
        short gnd = Marshal.ReadInt16(view, at[7]);
        short gf = Marshal.ReadInt16(view, at[9]);
        int pit = Marshal.ReadInt32(view, at[10]);
        int ra = Marshal.ReadInt32(view, at[11]), bank = Marshal.ReadInt32(view, at[12]), fuelLb = Marshal.ReadInt32(view, at[13]);
        byte[] tb = new byte[256];
        Marshal.Copy(new IntPtr(view.ToInt64() + at[14]), tb, 0, 256);
        string title = Encoding.ASCII.GetString(tb); int tz = title.IndexOf('\0'); if (tz >= 0) title = title.Substring(0, tz);
        StringBuilder tsb = new StringBuilder();
        foreach (char ch in title) if (char.IsLetterOrDigit(ch) || ch == '-' || ch == ' ' || ch == '_') tsb.Append(ch);
        byte[] t = new byte[12];
        Marshal.Copy(new IntPtr(view.ToInt64() + at[8]), t, 0, 12);
        string tail = Encoding.ASCII.GetString(t);
        int z = tail.IndexOf('\0'); if (z >= 0) tail = tail.Substring(0, z);
        StringBuilder sb = new StringBuilder();
        foreach (char ch in tail.Trim()) if (char.IsLetterOrDigit(ch) || ch == '-' || ch == ' ') sb.Append(ch);

        const double F32 = 4294967296.0;
        return String.Format(CultureInfo.InvariantCulture,
            "{{\"s\":\"ok\",\"lat\":{0:R},\"lon\":{1:R},\"alt\":{2:R},\"hdg\":{3:R},\"gs\":{4:R},\"ias\":{5:R},\"vs\":{6:R},\"gnd\":{7},\"tail\":\"{8}\",\"g\":{9:R},\"pitch\":{10:R},\"agl\":{11:R},\"roll\":{12:R},\"fuel\":{13:R},\"title\":\"{14}\"}}",
            lat * 90.0 / (10001750.0 * F32),      // degrees
            lon * 360.0 / (F32 * F32),            // degrees
            alt / F32,                            // metres
            hdg * 360.0 / F32,                    // degrees true
            gs / 65536.0,                         // metres per second
            ias / 128.0,                          // knots
            vs * 60.0 * 3.28084 / 256.0,          // feet per minute
            gnd != 0 ? 1 : 0, sb.ToString(),
            gf / 625.0,                           // G (625 = 1 G)
            -pit * 360.0 / F32,                   // degrees, nose up positive (FSUIPC uses nose up negative)
            ra / 65536.0,                         // radio altitude, metres
            -bank * 360.0 / F32,                  // degrees, right wing down positive (FSUIPC uses right negative)
            fuelLb * 0.45359237,                  // total fuel, kg
            tsb.ToString());                      // aircraft title (MSFS livery name)
    }
}
