using System.Runtime.InteropServices;

namespace UnityExplorer.Helpers
{
    public class CrossOSHelpers
    {
        [DllImport("kernel32.dll", EntryPoint = "wine_get_unix_file_name", CharSet = CharSet.Unicode)]
        static extern IntPtr wine_get_unix_file_name(string dosPath);

        [DllImport("kernel32", CharSet = CharSet.Unicode)]
        internal static extern IntPtr LoadLibrary(string lpLibFileName);

        [DllImport("kernel32")]
        internal static extern IntPtr GetProcAddress(IntPtr hModule, string lpProcName);

        [DllImport("kernel32")]
        internal static extern IntPtr FreeLibrary(IntPtr hModule);

        static StringDelegate GetWineVersion;

        static CrossOSHelpers()
        {
            SetupWineCheck();
        }
        
        public static string ToUnixPath(string path)
        {
            if (string.IsNullOrEmpty(path)) return null;
            if (path[0] == '/') return path;

            try
            {
                IntPtr ptr = wine_get_unix_file_name(path);
                if (ptr != IntPtr.Zero) return Marshal.PtrToStringAnsi(ptr);
            }
            catch
            {
            }

            return path.Length > 2 && char.ToUpperInvariant(path[0]) == 'Z' && path[1] == ':'
                ? path.Substring(2).Replace('\\', '/')
                : null;
        }

        public static bool isWin32(string path) => path.Length > 0 && path[1] == ':';
        public static bool isUnix(string path) => path.Length > 0 && path.StartsWith("/");

        /* Just taken from ML NativeLibrary */
        private static void SetupWineCheck()
        {
            IntPtr procAddress = GetProcAddress(LoadLibrary("ntdll.dll"), "wine_get_version");
            if (procAddress == IntPtr.Zero)
                return;
            GetWineVersion = (StringDelegate)Marshal.GetDelegateForFunctionPointer(procAddress, typeof(StringDelegate));
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        [return: MarshalAs((UnmanagedType)20)]
        private delegate string StringDelegate();

        public static bool IsCompatibilityLayer()
        {
            return GetWineVersion != null;
        }
    }
}