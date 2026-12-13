

Imports System.IO
Imports System.Diagnostics
Imports System.Threading.Tasks
Imports dotenv.net
Imports MySql.Data.MySqlClient

Public Class frmSplash

    Public Sub New()
        InitializeComponent()

        ' Set the form background to deep navy blue
        Me.BackColor = Color.FromArgb(16, 31, 66)
    End Sub

    ' Runs when the splash screen first appears
    Protected Overrides Async Sub OnShown(e As EventArgs)

        MyBase.OnShown(e)

        Await CheckDatabaseConnectionAsync()

    End Sub

    ' Find the .env file in the project directory or its parent folders
    Private Function FindEnvFile() As String

        Dim currentDirectory As DirectoryInfo =
            New DirectoryInfo(AppContext.BaseDirectory)

        While currentDirectory IsNot Nothing

            Dim envPath As String =
                Path.Combine(currentDirectory.FullName, ".env")

            If File.Exists(envPath) Then
                Return envPath
            End If

            currentDirectory = currentDirectory.Parent

        End While

        Return Nothing

    End Function

    ' Connect to MySQL asynchronously
    Private Async Function CheckDatabaseConnectionAsync() As Task

        Try

            lblStatus.Text = "Loading database configuration..."

            ProgressBarLoading.Style = ProgressBarStyle.Marquee
            ProgressBarLoading.MarqueeAnimationSpeed = 30

            ' Locate the .env file
            Dim envPath As String = FindEnvFile()

            If String.IsNullOrWhiteSpace(envPath) Then
                Throw New FileNotFoundException(
                    "The .env configuration file could not be found.")
            End If

            ' Load environment variables
            dotenv.Fluent().
                WithEnvFiles(envPath).
                WithExceptions().
                WithTrimValues().
                Load()

            ' Read database configuration
            Dim host As String =
                Environment.GetEnvironmentVariable("DB_HOST")

            Dim portText As String =
                Environment.GetEnvironmentVariable("DB_PORT")

            Dim database As String =
                Environment.GetEnvironmentVariable("DB_NAME")

            Dim username As String =
                Environment.GetEnvironmentVariable("DB_USER")

            Dim password As String =
                Environment.GetEnvironmentVariable("DB_PASS")

            ' Validate configuration
            Dim port As Integer

            If String.IsNullOrWhiteSpace(host) OrElse
               String.IsNullOrWhiteSpace(database) OrElse
               String.IsNullOrWhiteSpace(username) OrElse
               password Is Nothing OrElse
               Not Integer.TryParse(portText, port) Then

                Throw New Exception(
                    "Some database configuration values are missing or invalid.")

            End If

            ' Build MySQL connection string
            Dim connectionString As String =
                $"Server={host};Port={port};Database={database};Uid={username};Pwd={password};Connection Timeout=5;"

            lblStatus.Text = "Connecting to database..."

            ' Open the connection asynchronously
            Using connection As New MySqlConnection(connectionString)

                Await connection.OpenAsync()

            End Using

            ' Successful connection
            lblStatus.Text = "Database connected successfully!"

            ProgressBarLoading.Style = ProgressBarStyle.Blocks
            ProgressBarLoading.Value = 100

        Catch ex As Exception

            ' Database connection failed
            Debug.WriteLine(ex.ToString())

            lblStatus.Text = "Database unavailable. Continuing in offline mode..."

            ProgressBarLoading.Style = ProgressBarStyle.Blocks
            ProgressBarLoading.Value = 100

            MessageBox.Show(
                "The application could not connect to the database." &
                Environment.NewLine &
                "You can still continue using the application.",
                "Database Connection Warning",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning)

        End Try

    End Function

End Class
