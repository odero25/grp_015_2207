Option Explicit On
Option Strict On

Imports System
Imports System.Windows.Forms

Friend Module Program
    <STAThread()>
    Friend Sub Main()
        Database.ConfigureEnvironment()
        Application.SetHighDpiMode(HighDpiMode.SystemAware)
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        Application.Run(New frmSplash())
    End Sub
End Module
