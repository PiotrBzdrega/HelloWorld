using System;
using System.Runtime.InteropServices;

/* Copy library to */
// /usr/lib/dotnet/shared/Microsoft.NETCore.App/9.0.7/


class Program
{
    // Define the callback delegate (must match C++ signature)
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void CallbackDelegate(string message, int value);

    // Define the callback delegate (must match C++ signature)
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void CallbackDelegate2(IntPtr arr, int size);

    // Import C++ functions
    [DllImport("libc-sharp-lib-handler.so", CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr CreateMyClass();

    [DllImport("libc-sharp-lib-handler.so", CallingConvention = CallingConvention.Cdecl)]
    public static extern void DestroyMyClass(IntPtr handle);

    [DllImport("libc-sharp-lib-handler.so", CallingConvention = CallingConvention.Cdecl)]
    public static extern void SetCallback(IntPtr handle, CallbackDelegate callback);

    [DllImport("libc-sharp-lib-handler.so", CallingConvention = CallingConvention.Cdecl)]
    public static extern void SetCallback2(IntPtr handle, CallbackDelegate2 callback);

    [DllImport("libc-sharp-lib-handler.so", CallingConvention = CallingConvention.Cdecl)]
    public static extern void DoWork(IntPtr handle);

    [DllImport("libc-sharp-lib-handler.so", CallingConvention = CallingConvention.Cdecl)]
    public static extern void DoWork2(IntPtr handle);

    // C# callback implementation
    public static void MyCallback(string message, int value)
    {
        Console.WriteLine($"C# received: {message}, Value: {value}");
    }

    public static void MyCallback2(IntPtr arr, int size)
    {
        int[] result = new int[size];

        for (int i = 0; i < size; i++)
        {
            // Read 4 bytes (size of int) at each offset
            result[i] = Marshal.ReadInt32(arr, i * sizeof(int));
            Console.WriteLine($"C# received: {i}, Value: {result[i]}");
        }
    }

    static void Main()
    {
        // Create the C++ class
        IntPtr handle = CreateMyClass();

        // Set the C# callback
        CallbackDelegate callback = MyCallback;
        SetCallback(handle, callback);
        CallbackDelegate2 callback2 = MyCallback2;
        SetCallback2(handle, callback2);

        // Trigger the C++ class to invoke the callback
        DoWork(handle);
        DoWork2(handle);

        // Clean up
        DestroyMyClass(handle);
    }
}
