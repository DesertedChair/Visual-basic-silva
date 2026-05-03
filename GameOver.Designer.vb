<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmGameOver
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmGameOver))
        Me.picGameOverBG = New System.Windows.Forms.PictureBox()
        Me.grpGameOverDialog = New System.Windows.Forms.GroupBox()
        Me.btnGameOver = New System.Windows.Forms.Button()
        Me.btnNextDig = New System.Windows.Forms.Button()
        Me.lblStart2ndLine = New System.Windows.Forms.Label()
        Me.lblStart1stLine = New System.Windows.Forms.Label()
        Me.lblSpeaker = New System.Windows.Forms.Label()
        Me.cmdYes = New System.Windows.Forms.Button()
        Me.cmdNo = New System.Windows.Forms.Button()
        CType(Me.picGameOverBG, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpGameOverDialog.SuspendLayout()
        Me.SuspendLayout()
        '
        'picGameOverBG
        '
        Me.picGameOverBG.BackgroundImage = CType(resources.GetObject("picGameOverBG.BackgroundImage"), System.Drawing.Image)
        Me.picGameOverBG.InitialImage = Nothing
        Me.picGameOverBG.Location = New System.Drawing.Point(-71, -62)
        Me.picGameOverBG.Name = "picGameOverBG"
        Me.picGameOverBG.Size = New System.Drawing.Size(943, 575)
        Me.picGameOverBG.TabIndex = 10
        Me.picGameOverBG.TabStop = False
        '
        'grpGameOverDialog
        '
        Me.grpGameOverDialog.BackgroundImage = CType(resources.GetObject("grpGameOverDialog.BackgroundImage"), System.Drawing.Image)
        Me.grpGameOverDialog.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.grpGameOverDialog.Controls.Add(Me.cmdNo)
        Me.grpGameOverDialog.Controls.Add(Me.cmdYes)
        Me.grpGameOverDialog.Controls.Add(Me.btnGameOver)
        Me.grpGameOverDialog.Controls.Add(Me.btnNextDig)
        Me.grpGameOverDialog.Controls.Add(Me.lblStart2ndLine)
        Me.grpGameOverDialog.Controls.Add(Me.lblStart1stLine)
        Me.grpGameOverDialog.Controls.Add(Me.lblSpeaker)
        Me.grpGameOverDialog.Location = New System.Drawing.Point(69, 344)
        Me.grpGameOverDialog.Name = "grpGameOverDialog"
        Me.grpGameOverDialog.Size = New System.Drawing.Size(659, 107)
        Me.grpGameOverDialog.TabIndex = 50
        Me.grpGameOverDialog.TabStop = False
        '
        'btnGameOver
        '
        Me.btnGameOver.BackColor = System.Drawing.Color.Black
        Me.btnGameOver.BackgroundImage = CType(resources.GetObject("btnGameOver.BackgroundImage"), System.Drawing.Image)
        Me.btnGameOver.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.btnGameOver.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnGameOver.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnGameOver.Location = New System.Drawing.Point(546, 61)
        Me.btnGameOver.Name = "btnGameOver"
        Me.btnGameOver.Size = New System.Drawing.Size(75, 23)
        Me.btnGameOver.TabIndex = 61
        Me.btnGameOver.Text = "&Next"
        Me.btnGameOver.UseVisualStyleBackColor = False
        '
        'btnNextDig
        '
        Me.btnNextDig.BackColor = System.Drawing.Color.Black
        Me.btnNextDig.BackgroundImage = CType(resources.GetObject("btnNextDig.BackgroundImage"), System.Drawing.Image)
        Me.btnNextDig.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.btnNextDig.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnNextDig.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnNextDig.Location = New System.Drawing.Point(546, 61)
        Me.btnNextDig.Name = "btnNextDig"
        Me.btnNextDig.Size = New System.Drawing.Size(75, 23)
        Me.btnNextDig.TabIndex = 48
        Me.btnNextDig.Text = "&Next"
        Me.btnNextDig.UseVisualStyleBackColor = False
        '
        'lblStart2ndLine
        '
        Me.lblStart2ndLine.AutoSize = True
        Me.lblStart2ndLine.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.lblStart2ndLine.Font = New System.Drawing.Font("Rockwell", 7.75!)
        Me.lblStart2ndLine.Location = New System.Drawing.Point(45, 40)
        Me.lblStart2ndLine.Name = "lblStart2ndLine"
        Me.lblStart2ndLine.Size = New System.Drawing.Size(323, 13)
        Me.lblStart2ndLine.TabIndex = 11
        Me.lblStart2ndLine.Text = "capital going to this place. The mountains sure are unforgiving."
        Me.lblStart2ndLine.Visible = False
        '
        'lblStart1stLine
        '
        Me.lblStart1stLine.AutoSize = True
        Me.lblStart1stLine.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.lblStart1stLine.Font = New System.Drawing.Font("Rockwell", 7.75!)
        Me.lblStart1stLine.Location = New System.Drawing.Point(45, 25)
        Me.lblStart1stLine.Name = "lblStart1stLine"
        Me.lblStart1stLine.Size = New System.Drawing.Size(289, 13)
        Me.lblStart1stLine.TabIndex = 5
        Me.lblStart1stLine.Text = "I finally arrived at this village. It was a long trek from the"
        Me.lblStart1stLine.Visible = False
        '
        'lblSpeaker
        '
        Me.lblSpeaker.AutoSize = True
        Me.lblSpeaker.BackColor = System.Drawing.Color.Gold
        Me.lblSpeaker.Font = New System.Drawing.Font("Arial", 5.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSpeaker.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.lblSpeaker.Location = New System.Drawing.Point(65, 6)
        Me.lblSpeaker.Name = "lblSpeaker"
        Me.lblSpeaker.Size = New System.Drawing.Size(16, 7)
        Me.lblSpeaker.TabIndex = 10
        Me.lblSpeaker.Text = "???"
        Me.lblSpeaker.Visible = False
        '
        'cmdYes
        '
        Me.cmdYes.BackColor = System.Drawing.Color.Black
        Me.cmdYes.BackgroundImage = CType(resources.GetObject("cmdYes.BackgroundImage"), System.Drawing.Image)
        Me.cmdYes.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.cmdYes.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.cmdYes.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.cmdYes.Location = New System.Drawing.Point(48, 61)
        Me.cmdYes.Name = "cmdYes"
        Me.cmdYes.Size = New System.Drawing.Size(75, 23)
        Me.cmdYes.TabIndex = 62
        Me.cmdYes.Text = "&Yes"
        Me.cmdYes.UseVisualStyleBackColor = False
        '
        'cmdNo
        '
        Me.cmdNo.BackColor = System.Drawing.Color.Black
        Me.cmdNo.BackgroundImage = CType(resources.GetObject("cmdNo.BackgroundImage"), System.Drawing.Image)
        Me.cmdNo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.cmdNo.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.cmdNo.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.cmdNo.Location = New System.Drawing.Point(138, 61)
        Me.cmdNo.Name = "cmdNo"
        Me.cmdNo.Size = New System.Drawing.Size(75, 23)
        Me.cmdNo.TabIndex = 63
        Me.cmdNo.Text = "&No"
        Me.cmdNo.UseVisualStyleBackColor = False
        '
        'frmGameOver
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.grpGameOverDialog)
        Me.Controls.Add(Me.picGameOverBG)
        Me.Name = "frmGameOver"
        Me.Text = "GameOver"
        CType(Me.picGameOverBG, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpGameOverDialog.ResumeLayout(False)
        Me.grpGameOverDialog.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents picGameOverBG As PictureBox
    Friend WithEvents grpGameOverDialog As GroupBox
    Friend WithEvents btnGameOver As Button
    Friend WithEvents btnNextDig As Button
    Friend WithEvents lblStart2ndLine As Label
    Friend WithEvents lblStart1stLine As Label
    Friend WithEvents lblSpeaker As Label
    Friend WithEvents cmdNo As Button
    Friend WithEvents cmdYes As Button
End Class
