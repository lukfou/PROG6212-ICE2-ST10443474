using System;
using System.Diagnostics;

namespace StopTheProcesses
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Stop The Processes";

            Console.WriteLine("=======================================");
            Console.WriteLine("       STOP THE PROCESSES");
            Console.WriteLine("=======================================");
            Console.WriteLine();

            Console.WriteLine("Applications currently running:");
            Console.WriteLine();

            // Get all running processes
            Process[] processes = Process.GetProcesses();

            // Display applications that have a user interface
            foreach (Process process in processes)
            {
                try
                {
                    // A non-zero MainWindowHandle means the process
                    // has a visible user interface.
                    if (process.MainWindowHandle != IntPtr.Zero)
                    {
                        Console.WriteLine(
                            $"Process Name: {process.ProcessName} | " +
                            $"Process ID: {process.Id}");
                    }
                }
                catch
                {
                    // Some processes may not allow access to their information.
                    // These processes are simply skipped.
                }
            }

            Console.WriteLine();
            Console.WriteLine("---------------------------------------");
            Console.Write("Enter the Process ID of the application to terminate: ");

            string input = Console.ReadLine();

            // Check that the user entered a valid number
            if (int.TryParse(input, out int processId))
            {
                try
                {
                    // Find the process using its Process ID
                    Process processToTerminate = Process.GetProcessById(processId);

                    Console.WriteLine();
                    Console.WriteLine(
                        $"Selected process: {processToTerminate.ProcessName}");

                    // Terminate the process
                    processToTerminate.Kill();

                    // Wait until the process has actually terminated
                    processToTerminate.WaitForExit();

                    Console.WriteLine();
                    Console.WriteLine("Process terminated successfully.");
                }
                catch (ArgumentException)
                {
                    Console.WriteLine();
                    Console.WriteLine("The specified Process ID does not exist.");
                }
                catch (System.ComponentModel.Win32Exception)
                {
                    Console.WriteLine();
                    Console.WriteLine(
                        "Windows denied access to this process.");
                }
                catch (InvalidOperationException)
                {
                    Console.WriteLine();
                    Console.WriteLine(
                        "The process could not be terminated.");
                }
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("Invalid Process ID.");
                Console.WriteLine("Please enter a numeric Process ID.");
            }

            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}