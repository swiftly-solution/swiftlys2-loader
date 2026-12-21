using System.Runtime.InteropServices;

namespace SwiftlyS2.Loader;

public static class GameEntrypoint
{
    [UnmanagedCallersOnly(EntryPoint = "CreateInterface")]
    private unsafe static nint CreateInterface(nint name, int* returnCode)
    {
        if (returnCode != null)
            *returnCode = 0;

        return 0;
    }
}
