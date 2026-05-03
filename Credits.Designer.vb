<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCredits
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmCredits))
        Me.picCreditsBG = New System.Windows.Forms.PictureBox()
        Me.cmdCreditsClose = New System.Windows.Forms.Button()
        CType(Me.picCreditsBG, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'picCreditsBG
        '
        Me.picCreditsBG.BackgroundImage = CType(resources.GetObject("picCreditsBG.BackgroundImage"), System.Drawing.Image)
        Me.picCreditsBG.InitialImage = Nothing
        Me.picCreditsBG.Location = New System.Drawing.Point(-71, -55)
        Me.picCreditsBG.Name = "picCreditsBG"
        Me.picCreditsBG.Size = New System.Drawing.Size(943, 575)
        Me.picCreditsBG.TabIndex = 5
        Me.picCreditsBG.TabStop = False
        '
        'cmdCreditsClose
        '
        Me.cmdCreditsClose.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.cmdCreditsClose.BackgroundImage = CType(resources.GetObject("cmdCreditsClose.BackgroundImage"), System.Drawing.Image)
        Me.cmdCreditsClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.cmdCreditsClose.Location = New System.Drawing.Point(386, 408)
        Me.cmdCreditsClose.Name = "cmdCreditsClose"
        Me.cmdCreditsClose.Size = New System.Drawing.Size(52, 30)
        Me.cmdCreditsClose.TabIndex = 24
        Me.cmdCreditsClose.UseVisualStyleBackColor = False
        '
        'frmCredits
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.cmdCreditsClose)
        Me.Controls.Add(Me.picCreditsBG)
        Me.Name = "frmCredits"
        Me.Text = "Credits"
        CType(Me.picCreditsBG, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents picCreditsBG As PictureBox
    Friend WithEvents cmdCreditsClose As Button
End Class
