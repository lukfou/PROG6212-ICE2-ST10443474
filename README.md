# StopTheProcesses

## Overview
StopTheProcesses is a C# Console Application developed in Visual Studio. The purpose of the application is to demonstrate how Windows processes can be viewed and terminated using C#.
The application displays running processes that have a user interface, shows their process names and Process IDs, and allows the user to enter a Process ID to terminate the selected process.

## Features
* Displays currently running application processes.
* Filters processes to show applications with a user interface.
* Displays the process name and Process ID.
* Allows the user to enter a Process ID.
* Terminates the selected process.
* Handles common process-related errors.
* Provides confirmation when a process has been successfully terminated.

## Technologies Used
* C#
* .NET
* Visual Studio
* `System.Diagnostics`
* `Process` class

## How It Works

The application uses the `System.Diagnostics.Process` class to access Windows processes.

First, all currently running processes are retrieved:

```csharp
Process[] processes = Process.GetProcesses();
```

The application then checks whether each process has a user interface by checking its `MainWindowHandle`:

```csharp
if (process.MainWindowHandle != IntPtr.Zero)
```

Processes that have a user interface are displayed together with their Process IDs:

```csharp
Console.WriteLine(
    $"Process Name: {process.ProcessName} | Process ID: {process.Id}");
```

The user is then asked to enter the Process ID of the application they want to terminate.

The selected process is retrieved using:

```csharp
Process processToTerminate = Process.GetProcessById(processId);
```

Finally, the process is terminated using:

```csharp
processToTerminate.Kill();
```

## Requirements
To run this project, you will need:
* Windows operating system
* Visual Studio
* .NET SDK
* A C# Console App environment

## How to Run
1. Open the project in Visual Studio.
2. Open `Program.cs`.
3. Build the project by selecting Build > Build Solution.
4. Run the application using Ctrl + F5 or the Start button.
5. The console will display running applications and their Process IDs.
6. Open Notepad for testing.
7. Run the program again so that Notepad appears in the process list.
8. Find the Process ID for Notepad.
9. Enter the Process ID into the console.
10. The application will terminate Notepad.
11. A confirmation message will be displayed.

## Example Output

```text
=======================================
       STOP THE PROCESSES
=======================================

Applications currently running:

Process Name: explorer | Process ID: 4236
Process Name: chrome | Process ID: 10240
Process Name: devenv | Process ID: 15320
Process Name: Notepad | Process ID: 18456

---------------------------------------
Enter the Process ID of the application to terminate: 18456

Selected process: Notepad

Process terminated successfully.

Press any key to exit...
```
The Process IDs shown above are examples. The actual IDs will be different each time the application runs.

## Error Handling
The application includes error handling for common problems.
For example:
* An invalid Process ID.
* A Process ID that does not exist.
* Windows denying access to a protected process.
* A process that cannot be terminated.
This prevents the application from unexpectedly crashing when a process cannot be accessed or terminated.

## Testing
The application was tested by opening Notepad and using its Process ID as the input.
Expected result:
1. Notepad appears in the list of applications.
2. Its Process ID is displayed.
3. The user enters the Process ID.
4. The application finds the Notepad process.
5. Notepad is terminated.
6. The console displays "Process terminated successfully."

## Project Structure
```text
StopTheProcesses
│
├── Dependencies
│
├── Program.cs
│
└── StopTheProcesses.csproj
```
