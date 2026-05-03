<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmChoice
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmChoice))
        Me.picVillageEntranceBG = New System.Windows.Forms.PictureBox()
        Me.picVillageEntranceNightBG = New System.Windows.Forms.PictureBox()
        Me.grpChoiceDialog = New System.Windows.Forms.GroupBox()
        Me.btnNextChoice = New System.Windows.Forms.Button()
        Me.lblStart4thLine = New System.Windows.Forms.Label()
        Me.lblStart3rdLine = New System.Windows.Forms.Label()
        Me.lblStart2ndLine = New System.Windows.Forms.Label()
        Me.lblStart1stLine = New System.Windows.Forms.Label()
        Me.lblSpeaker = New System.Windows.Forms.Label()
        Me.btnNextStart = New System.Windows.Forms.Button()
        Me.btnAgree = New System.Windows.Forms.Button()
        Me.btnRefuse = New System.Windows.Forms.Button()
        CType(Me.picVillageEntranceBG, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picVillageEntranceNightBG, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpChoiceDialog.SuspendLayout()
        Me.SuspendLayout()
        '
        'picVillageEntranceBG
        '
        Me.picVillageEntranceBG.BackgroundImage = CType(resources.GetObject("picVillageEntranceBG.BackgroundImage"), System.Drawing.Image)
        Me.picVillageEntranceBG.Location = New System.Drawing.Point(-71, -62)
        Me.picVillageEntranceBG.Name = "picVillageEntranceBG"
        Me.picVillageEntranceBG.Size = New System.Drawing.Size(943, 575)
        Me.picVillageEntranceBG.TabIndex = 1
        Me.picVillageEntranceBG.TabStop = False
        '
        'picVillageEntranceNightBG
        '
        Me.picVillageEntranceNightBG.BackgroundImage = CType(resources.GetObject("picVillageEntranceNightBG.BackgroundImage"), System.Drawing.Image)
        Me.picVillageEntranceNightBG.Location = New System.Drawing.Point(-71, -62)
        Me.picVillageEntranceNightBG.Name = "picVillageEntranceNightBG"
        Me.picVillageEntranceNightBG.Size = New System.Drawing.Size(943, 575)
        Me.picVillageEntranceNightBG.TabIndex = 43
        Me.picVillageEntranceNightBG.TabStop = False
        '
        'grpChoiceDialog
        '
        Me.grpChoiceDialog.BackgroundImage = CType(resources.GetObject("grpChoiceDialog.BackgroundImage"), System.Drawing.Image)
        Me.grpChoiceDialog.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.grpChoiceDialog.Controls.Add(Me.btnRefuse)
        Me.grpChoiceDialog.Controls.Add(Me.btnAgree)
        Me.grpChoiceDialog.Controls.Add(Me.btnNextChoice)
        Me.grpChoiceDialog.Controls.Add(Me.lblStart4thLine)
        Me.grpChoiceDialog.Controls.Add(Me.lblStart3rdLine)
        Me.grpChoiceDialog.Controls.Add(Me.lblStart2ndLine)
        Me.grpChoiceDialog.Controls.Add(Me.lblStart1stLine)
        Me.grpChoiceDialog.Controls.Add(Me.lblSpeaker)
        Me.grpChoiceDialog.Location = New System.Drawing.Point(69, 344)
        Me.grpChoiceDialog.Name = "grpChoiceDialog"
        Me.grpChoiceDialog.Size = New System.Drawing.Size(659, 107)
        Me.grpChoiceDialog.TabIndex = 45
        Me.grpChoiceDialog.TabStop = False
        Me.grpChoiceDialog.Visible = False
        '
        'btnNextChoice
        '
        Me.btnNextChoice.BackColor = System.Drawing.Color.Black
        Me.btnNextChoice.BackgroundImage = CType(resources.GetObject("btnNextChoice.BackgroundImage"), System.Drawing.Image)
        Me.btnNextChoice.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.btnNextChoice.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnNextChoice.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnNextChoice.Location = New System.Drawing.Point(546, 61)
        Me.btnNextChoice.Name = "btnNextChoice"
        Me.btnNextChoice.Size = New System.Drawing.Size(75, 23)
        Me.btnNextChoice.TabIndex = 25
        Me.btnNextChoice.Text = "&Next"
        Me.btnNextChoice.UseVisualStyleBackColor = False
        '
        'lblStart4thLine
        '
        Me.lblStart4thLine.AutoSize = True
        Me.lblStart4thLine.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.lblStart4thLine.Font = New System.Drawing.Font("Palatino Linotype", 7.25!)
        Me.lblStart4thLine.Location = New System.Drawing.Point(45, 70)
        Me.lblStart4thLine.Name = "lblStart4thLine"
        Me.lblStart4thLine.Size = New System.Drawing.Size(377, 14)
        Me.lblStart4thLine.TabIndex = 13
        Me.lblStart4thLine.Text = "Though I had no obligation to help. I'm sure being able to catch, or at the very"
        Me.lblStart4thLine.Visible = False
        '
        'lblStart3rdLine
        '
        Me.lblStart3rdLine.AutoSize = True
        Me.lblStart3rdLine.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.lblStart3rdLine.Font = New System.Drawing.Font("Palatino Linotype", 7.25!)
        Me.lblStart3rdLine.Location = New System.Drawing.Point(45, 55)
        Me.lblStart3rdLine.Name = "lblStart3rdLine"
        Me.lblStart3rdLine.Size = New System.Drawing.Size(274, 14)
        Me.lblStart3rdLine.TabIndex = 12
        Me.lblStart3rdLine.Text = "I did came here to investigate the missing person cases."
        Me.lblStart3rdLine.Visible = False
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
        'btnNextStart
        '
        Me.btnNextStart.BackColor = System.Drawing.Color.Black
        Me.btnNextStart.BackgroundImage = CType(resources.GetObject("btnNextStart.BackgroundImage"), System.Drawing.Image)
        Me.btnNextStart.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.btnNextStart.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnNextStart.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnNextStart.Location = New System.Drawing.Point(615, 405)
        Me.btnNextStart.Name = "btnNextStart"
        Me.btnNextStart.Size = New System.Drawing.Size(75, 23)
        Me.btnNextStart.TabIndex = 51
        Me.btnNextStart.Text = "&Next"
        Me.btnNextStart.UseVisualStyleBackColor = False
        '
        'btnAgree
        '
        Me.btnAgree.BackColor = System.Drawing.Color.Black
        Me.btnAgree.BackgroundImage = CType(resources.GetObject("btnAgree.BackgroundImage"), System.Drawing.Image)
        Me.btnAgree.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.btnAgree.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnAgree.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnAgree.Location = New System.Drawing.Point(546, 6)
        Me.btnAgree.Name = "btnAgree"
        Me.btnAgree.Size = New System.Drawing.Size(75, 23)
        Me.btnAgree.TabIndex = 27
        Me.btnAgree.Text = "&Agree"
        Me.btnAgree.UseVisualStyleBackColor = False
        Me.btnAgree.Visible = False
        '
        'btnRefuse
        '
        Me.btnRefuse.BackColor = System.Drawing.Color.Black
        Me.btnRefuse.BackgroundImage = CType(resources.GetObject("btnRefuse.BackgroundImage"), System.Drawing.Image)
        Me.btnRefuse.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.btnRefuse.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnRefuse.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnRefuse.Location = New System.Drawing.Point(546, 32)
        Me.btnRefuse.Name = "btnRefuse"
        Me.btnRefuse.Size = New System.Drawing.Size(75, 23)
        Me.btnRefuse.TabIndex = 28
        Me.btnRefuse.Text = "&Refuse"
        Me.btnRefuse.UseVisualStyleBackColor = False
        Me.btnRefuse.Visible = False
        '
        'frmChoice
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.btnNextStart)
        Me.Controls.Add(Me.grpChoiceDialog)
        Me.Controls.Add(Me.picVillageEntranceBG)
        Me.Controls.Add(Me.picVillageEntranceNightBG)
        Me.Name = "frmChoice"
        Me.Text = "Choice"
        CType(Me.picVillageEntranceBG, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picVillageEntranceNightBG, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpChoiceDialog.ResumeLayout(False)
        Me.grpChoiceDialog.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents picVillageEntranceBG As PictureBox
    Friend WithEvents picVillageEntranceNightBG As PictureBox
    Friend WithEvents grpChoiceDialog As GroupBox
    Friend WithEvents btnNextChoice As Button
    Friend WithEvents lblStart4thLine As Label
    Friend WithEvents lblStart3rdLine As Label
    Friend WithEvents lblStart2ndLine As Label
    Friend WithEvents lblStart1stLine As Label
    Friend WithEvents lblSpeaker As Label
    Friend WithEvents btnNextStart As Button
    Friend WithEvents btnRefuse As Button
    Friend WithEvents btnAgree As Button
End Class
