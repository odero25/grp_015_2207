Option Explicit On
Option Strict On

Imports System
Imports System.IO
Imports System.Threading.Tasks
Imports dotenv.net
Imports MySql.Data.MySqlClient

Public Module Database
    Private _connectionString As String = String.Empty
    Private _isConnected As Boolean

    Public ReadOnly Property IsConnected As Boolean
        Get
            Return _isConnected
        End Get
    End Property

    Public Sub ConfigureEnvironment()
        Dim directory As DirectoryInfo = New DirectoryInfo(AppContext.BaseDirectory)

        While directory IsNot Nothing
            If File.Exists(Path.Combine(directory.FullName, "ExpressGo.sln")) OrElse
               File.Exists(Path.Combine(directory.FullName, ".env.example")) Then
                Environment.CurrentDirectory = directory.FullName
                Return
            End If

            directory = directory.Parent
        End While
    End Sub

    Private Function BuildConnectionString() As String
        If Not File.Exists(Path.Combine(Environment.CurrentDirectory, ".env")) Then
            Throw New InvalidOperationException("The local .env file is missing. Copy .env.example to .env and configure your MySQL settings.")
        End If

        Dim envPath As String = Path.Combine(Environment.CurrentDirectory, ".env")
        Dim options As dotenv.net.DotEnvOptions = dotenv.net.DotEnv.Fluent().WithEnvFiles(New String() {envPath}).WithExceptions()
        dotenv.net.DotEnv.Load(options)

        Dim dbHost As String = Environment.GetEnvironmentVariable("DB_HOST")
        Dim dbName As String = Environment.GetEnvironmentVariable("DB_NAME")
        Dim dbUser As String = Environment.GetEnvironmentVariable("DB_USER")
        Dim dbPassword As String = Environment.GetEnvironmentVariable("DB_PASS")
        Dim dbPortText As String = Environment.GetEnvironmentVariable("DB_PORT")
        Dim dbPort As Integer

        If String.IsNullOrWhiteSpace(dbHost) OrElse
           String.IsNullOrWhiteSpace(dbName) OrElse
           String.IsNullOrWhiteSpace(dbUser) OrElse
           String.IsNullOrWhiteSpace(dbPassword) Then
            Throw New InvalidOperationException("Database settings are missing. Check the local .env file.")
        End If

        If Not Integer.TryParse(dbPortText, dbPort) OrElse dbPort < 1 OrElse dbPort > 65535 Then
            Throw New InvalidOperationException("DB_PORT must be a valid port number from 1 to 65535.")
        End If

        Dim builder As New MySqlConnectionStringBuilder With {
            .Server = dbHost,
            .Port = CUInt(dbPort),
            .Database = dbName,
            .UserID = dbUser,
            .Password = dbPassword
        }

        Return builder.ConnectionString
    End Function

    Public Async Function TestConnectionAsync() As Task
        _isConnected = False
        _connectionString = BuildConnectionString()

        Using connection As New MySqlConnection(_connectionString)
            Await connection.OpenAsync()
        End Using

        _isConnected = True
    End Function
End Module
