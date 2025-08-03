using System;
using System.Runtime.InteropServices;

/* Copy library to */
// /usr/lib/dotnet/shared/Microsoft.NETCore.App/9.0.7/


class Program
{
    // Define the callback delegate (must match C++ signature)
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void CallbackDelegate(string message, int value);

    // Import C++ functions
    [DllImport("libc-sharp-lib-handler.so", CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr CreateMyClass();

    [DllImport("libc-sharp-lib-handler.so", CallingConvention = CallingConvention.Cdecl)]
    public static extern void DestroyMyClass(IntPtr handle);

    [DllImport("libc-sharp-lib-handler.so", CallingConvention = CallingConvention.Cdecl)]
    public static extern void SetCallback(IntPtr handle, CallbackDelegate callback);

    [DllImport("libc-sharp-lib-handler.so", CallingConvention = CallingConvention.Cdecl)]
    public static extern void DoWork(IntPtr handle);

    // C# callback implementation
    public static void MyCallback(string message, int value)
    {
        Console.WriteLine($"C# received: {message}, Value: {value}");
    }

    static void Main()
    {
        // Create the C++ class
        IntPtr handle = CreateMyClass();

        // Set the C# callback
        CallbackDelegate callback = MyCallback;
        SetCallback(handle, callback);

        // Trigger the C++ class to invoke the callback
        DoWork(handle);

        // Clean up
        DestroyMyClass(handle);
    }
}
