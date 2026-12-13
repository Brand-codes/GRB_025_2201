Imports System.Windows.Forms
Imports MySql.Data.MySqlClient

Public Class frmLogin
    Inherits Form

    Private txtUsername As New TextBox()
    Private txtPassword As New TextBox()
    Private btnLogin As New Button()
    Private btnExit As New Button()
    Private lblError As New Label()

    ' Replace with your team's shared connection string or helper method
    Private ReadOnly ConnectionString As String = "Server=localhost;Port=3306;Database=cohort_management;Uid=root;Pwd=;"

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub InitializeComponent()
        Me.Text = "Cohort Management System - Login"
        Me.Size = New Drawing.Size(380, 230)
        Me.StartPosition = FormStartPosition.CenterScreen

        Dim lblUser As New Label() With {.Text = "Username:", .Left = 25, .Top = 25, .Width = 90}
        txtUsername.SetBounds(125, 22, 205, 25)

        Dim lblPass As New Label() With {.Text = "Password:", .Left = 25, .Top = 62, .Width = 90}
        txtPassword.SetBounds(125, 59, 205, 25)
        txtPassword.UseSystemPasswordChar = True

        lblError.SetBounds(25, 95, 305, 35)
        lblError.ForeColor = Drawing.Color.Crimson

        btnLogin.Text = "Login"
        btnLogin.SetBounds(125, 140, 95, 32)
        AddHandler btnLogin.Click, AddressOf btnLogin_Click

        btnExit.Text = "Exit"
        btnExit.SetBounds(235, 140, 95, 32)
        AddHandler btnExit.Click, AddressOf btnExit_Click

        Me.Controls.AddRange(New Control() {lblUser, txtUsername, lblPass, txtPassword, lblError, btnLogin, btnExit})
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs)
        lblError.Text = String.Empty
        Dim usernameInput As String = txtUsername.Text.Trim()
        Dim passwordInput As String = txtPassword.Text

        If String.IsNullOrWhiteSpace(usernameInput) OrElse String.IsNullOrWhiteSpace(passwordInput) Then
            lblError.Text = "Please enter both username and password."
            Return
        End If

        Try
            Using conn As New MySqlConnection(ConnectionString)
                conn.Open()
                Dim sql As String = "SELECT user_id, full_name, role FROM users WHERE username = @username AND password = @password LIMIT 1"
                Using cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@username", usernameInput)
                    cmd.Parameters.AddWithValue("@password", passwordInput)

                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            SessionModule.CurrentUserId = Convert.ToInt32(reader("user_id"))
                            SessionModule.CurrentUserName = reader("full_name").ToString()
                            SessionModule.CurrentUserRole = reader("role").ToString()

                            txtPassword.Clear()
                            lblError.Text = String.Empty

                            Dim mainForm As New frmMain()
                            mainForm.Show()
                            Me.Hide()
                        Else
                            lblError.Text = "Invalid username or password."
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            lblError.Text = "Unable to verify login right now. Check database connection."
        End Try
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs)
        SessionModule.ClearSession()
        Application.Exit()
    End Sub
End Class
