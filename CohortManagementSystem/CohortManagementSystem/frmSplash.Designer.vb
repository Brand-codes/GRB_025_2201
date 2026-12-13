<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmSplash
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSplash))
        lblTitle = New Label()
        lblSubtitle = New Label()
        lblStatus = New Label()
        ProgressBarLoading = New ProgressBar()
        lblFooter = New Label()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.BackColor = Color.Transparent
        lblTitle.Font = New Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTitle.ForeColor = Color.Snow
        lblTitle.Location = New Point(94, 57)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(580, 45)
        lblTitle.TabIndex = 0
        lblTitle.Text = "COHORT MANAGEMENT SYSTEM"
        lblTitle.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblSubtitle
        ' 
        lblSubtitle.BackColor = Color.Transparent
        lblSubtitle.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblSubtitle.ForeColor = Color.DimGray
        lblSubtitle.Location = New Point(94, 118)
        lblSubtitle.Name = "lblSubtitle"
        lblSubtitle.Size = New Size(580, 30)
        lblSubtitle.TabIndex = 1
        lblSubtitle.Text = "STUDENT TRAINING PROGRAMME"
        lblSubtitle.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblStatus
        ' 
        lblStatus.BackColor = Color.Transparent
        lblStatus.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblStatus.ForeColor = Color.DimGray
        lblStatus.Location = New Point(78, 270)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(580, 30)
        lblStatus.TabIndex = 2
        lblStatus.Text = "Initializing application..."
        lblStatus.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' ProgressBarLoading
        ' 
        ProgressBarLoading.ForeColor = Color.DeepSkyBlue
        ProgressBarLoading.Location = New Point(172, 315)
        ProgressBarLoading.MarqueeAnimationSpeed = 30
        ProgressBarLoading.Name = "ProgressBarLoading"
        ProgressBarLoading.Size = New Size(400, 20)
        ProgressBarLoading.Style = ProgressBarStyle.Marquee
        ProgressBarLoading.TabIndex = 3
        ' 
        ' lblFooter
        ' 
        lblFooter.BackColor = Color.Transparent
        lblFooter.Font = New Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblFooter.ForeColor = Color.Gray
        lblFooter.Location = New Point(78, 432)
        lblFooter.Name = "lblFooter"
        lblFooter.Size = New Size(580, 25)
        lblFooter.TabIndex = 4
        lblFooter.Text = "© 2026 Cohort Management System"
        lblFooter.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' frmSplash
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.MidnightBlue
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        ClientSize = New Size(845, 600)
        Controls.Add(lblFooter)
        Controls.Add(ProgressBarLoading)
        Controls.Add(lblStatus)
        Controls.Add(lblSubtitle)
        Controls.Add(lblTitle)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "frmSplash"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Cohort Management System"
        ResumeLayout(False)
    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents lblSubtitle As Label
    Friend WithEvents lblStatus As Label
    Friend WithEvents ProgressBarLoading As ProgressBar
    Friend WithEvents lblFooter As Label

End Class
