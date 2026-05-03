<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmLoading
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmLoading))
        Me.pbLoading = New System.Windows.Forms.ProgressBar()
        Me.lblLoadText = New System.Windows.Forms.Label()
        Me.lblProgress = New System.Windows.Forms.Label()
        Me.timMenu = New System.Windows.Forms.Timer(Me.components)
        Me.SuspendLayout()
        '
        'pbLoading
        '
        Me.pbLoading.BackColor = System.Drawing.Color.DarkOliveGreen
        Me.pbLoading.ForeColor = System.Drawing.Color.Green
        Me.pbLoading.Location = New System.Drawing.Point(152, 314)
        Me.pbLoading.Name = "pbLoading"
        Me.pbLoading.Size = New System.Drawing.Size(497, 23)
        Me.pbLoading.TabIndex = 1
        '
        'lblLoadText
        '
        Me.lblLoadText.AutoSize = True
        Me.lblLoadText.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.lblLoadText.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.25!)
        Me.lblLoadText.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblLoadText.Image = CType(resources.GetObject("lblLoadText.Image"), System.Drawing.Image)
        Me.lblLoadText.Location = New System.Drawing.Point(151, 349)
        Me.lblLoadText.Name = "lblLoadText"
        Me.lblLoadText.Size = New System.Drawing.Size(193, 20)
        Me.lblLoadText.TabIndex = 2
        Me.lblLoadText.Text = "Launching the program..."
        '
        'lblProgress
        '
        Me.lblProgress.AutoSize = True
        Me.lblProgress.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lblProgress.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.25!)
        Me.lblProgress.Image = CType(resources.GetObject("lblProgress.Image"), System.Drawing.Image)
        Me.lblProgress.ImageAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblProgress.Location = New System.Drawing.Point(607, 349)
        Me.lblProgress.Name = "lblProgress"
        Me.lblProgress.Size = New System.Drawing.Size(42, 20)
        Me.lblProgress.TabIndex = 3
        Me.lblProgress.Text = "00%"
        '
        'timMenu
        '
        Me.timMenu.Enabled = True
        Me.timMenu.Interval = 10
        '
        'frmLoading
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), System.Drawing.Image)
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.lblProgress)
        Me.Controls.Add(Me.lblLoadText)
        Me.Controls.Add(Me.pbLoading)
        Me.Name = "frmLoading"
        Me.Text = "Loading"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents pbLoading As ProgressBar
    Friend WithEvents lblLoadText As Label
    Friend WithEvents lblProgress As Label
    Friend WithEvents timMenu As Timer
End Class
