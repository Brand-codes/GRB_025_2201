Imports System.Windows.Forms
Imports MySql.Data.MySqlClient

Public Class frmMain
    Inherits Form

    Private menuMain As New MenuStrip()
    Private mnuModules As New ToolStripMenuItem("Modules")
    Private mnuStudents As New ToolStripMenuItem("Students")
    Private mnuCohorts As New ToolStripMenuItem("Cohorts")
    Private mnuSchedules As New ToolStripMenuItem("Daily Schedules")
    Private mnuAttendance As New ToolStripMenuItem("Attendance")
    Private mnuAdminReports As New ToolStripMenuItem("Admin Reports")
    Private mnuLogout As New ToolStripMenuItem("Logout")

    Private lblWelcome As New Label()
    Private lblSummary As New Label()
    Private statusMain As New StatusStrip()
    Private lblStatusUser As New ToolStripStatusLabel()
    Private lblStatusRole As New ToolStripStatusLabel()

    Private ReadOnly ConnectionString As String = "Server=localhost;Port=3306;Database=cohort_management;Uid=root;Pwd=;"

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub InitializeComponent()
        Me.Text = "Cohort Management System - Dashboard"
        Me.Size = New Drawing.Size(720, 440)
        Me.StartPosition = FormStartPosition.CenterScreen

        mnuModules.DropDownItems.AddRange(New ToolStripItem() {
            mnuStudents, mnuCohorts, mnuSchedules, mnuAttendance, mnuAdminReports
        })
        menuMain.Items.Add(mnuModules)
        menuMain.Items.Add(mnuLogout)
        Me.MainMenuStrip = menuMain

        AddHandler mnuAdminReports.Click, AddressOf mnuAdminReports_Click
        AddHandler mnuLogout.Click, AddressOf mnuLogout_Click
        AddHandler Me.Load, AddressOf frmMain_Load

        lblWelcome.SetBounds(30, 50, 640, 30)
        lblWelcome.Font = New Drawing.Font("Segoe UI", 13, Drawing.FontStyle.Bold)

        lblSummary.SetBounds(30, 95, 640, 180)
        lblSummary.Font = New Drawing.Font("Segoe UI", 10)

        statusMain.Items.AddRange(New ToolStripItem() {lblStatusUser, New ToolStripSeparator(), lblStatusRole})

        Me.Controls.AddRange(New Control() {lblWelcome, lblSummary, statusMain, menuMain})
    End Sub

    Private Sub frmMain_Load(sender As Object, e As EventArgs)
        Dim userName As String = If(String.IsNullOrWhiteSpace(SessionModule.CurrentUserName), "Guest", SessionModule.CurrentUserName)
        Dim userRole As String = If(String.IsNullOrWhiteSpace(SessionModule.CurrentUserRole), "Trainer", SessionModule.CurrentUserRole)

        lblWelcome.Text = $"Welcome, {userName}"
        lblStatusUser.Text = $"User: {userName}"
        lblStatusRole.Text = $"Role: {userRole}"

        ' Role-based navigation permissions (at least two roles: Admin vs. Trainer)
        Dim isAdmin As Boolean = String.Equals(userRole, "Admin", StringComparison.OrdinalIgnoreCase)
        mnuAdminReports.Visible = isAdmin
        mnuAdminReports.Enabled = isAdmin

        LoadRoleSummary(userRole)
    End Sub

    Private Sub LoadRoleSummary(roleName As String)
        Try
            Using conn As New MySqlConnection(ConnectionString)
                conn.Open()
                Dim sql As String = "SELECT COUNT(*) FROM cohorts"
                Using cmd As New MySqlCommand(sql, conn)
                    Dim cohortCount As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                    If String.Equals(roleName, "Admin", StringComparison.OrdinalIgnoreCase) Then
                        lblSummary.Text = $"Role Overview (Admin): Full access enabled. Active cohorts in database: {cohortCount}."
                    Else
                        lblSummary.Text = $"Role Overview (Trainer): Schedule, student, and attendance modules ready. Active cohorts: {cohortCount}."
                    End If
                End Using
            End Using
        Catch ex As Exception
            lblSummary.Text = $"Role Overview ({roleName}): Dashboard loaded (connect MySQL schema to view live counts)."
        End Try
    End Sub

    Private Sub mnuAdminReports_Click(sender As Object, e As EventArgs)
        MessageBox.Show("Opening Admin Cohort & Training Reports...", "Admin Access", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub mnuLogout_Click(sender As Object, e As EventArgs)
        SessionModule.ClearSession()
        Dim loginForm As New frmLogin()
        loginForm.Show()
        Me.Close()
    End Sub
End Class
