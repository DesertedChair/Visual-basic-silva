<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmRandom_Event_3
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmRandom_Event_3))
        Me.picEvent3BG = New System.Windows.Forms.PictureBox()
        Me.grpEvent3Dialog = New System.Windows.Forms.GroupBox()
        Me.btnNextEvent3 = New System.Windows.Forms.Button()
        Me.lblStart4thLine = New System.Windows.Forms.Label()
        Me.lblStart3rdLine = New System.Windows.Forms.Label()
        Me.lblStart2ndLine = New System.Windows.Forms.Label()
        Me.lblStart1stLine = New System.Windows.Forms.Label()
        Me.lblSpeaker = New System.Windows.Forms.Label()
        Me.btnHouse = New System.Windows.Forms.Button()
        Me.grpChoice = New System.Windows.Forms.GroupBox()
        Me.cmdLookShops = New System.Windows.Forms.Button()
        Me.cmdLookHouse = New System.Windows.Forms.Button()
        Me.btnNextStart = New System.Windows.Forms.Button()
        Me.btnShops = New System.Windows.Forms.Button()
        Me.picButcheryBG = New System.Windows.Forms.PictureBox()
        Me.TimerEvent3 = New System.Windows.Forms.Timer(Me.components)
        Me.txtTimerEvent3 = New System.Windows.Forms.TextBox()
        Me.TimerExit = New System.Windows.Forms.Timer(Me.components)
        Me.txtTimerExit = New System.Windows.Forms.TextBox()
        CType(Me.picEvent3BG, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpEvent3Dialog.SuspendLayout()
        Me.grpChoice.SuspendLayout()
        CType(Me.picButcheryBG, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'picEvent3BG
        '
        Me.picEvent3BG.BackgroundImage = CType(resources.GetObject("picEvent3BG.BackgroundImage"), System.Drawing.Image)
        Me.picEvent3BG.ErrorImage = Nothing
        Me.picEvent3BG.InitialImage = Nothing
        Me.picEvent3BG.Location = New System.Drawing.Point(-71, -62)
        Me.picEvent3BG.Name = "picEvent3BG"
        Me.picEvent3BG.Size = New System.Drawing.Size(943, 575)
        Me.picEvent3BG.TabIndex = 11
        Me.picEvent3BG.TabStop = False
        '
        'grpEvent3Dialog
        '
        Me.grpEvent3Dialog.BackgroundImage = CType(resources.GetObject("grpEvent3Dialog.BackgroundImage"), System.Drawing.Image)
        Me.grpEvent3Dialog.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.grpEvent3Dialog.Controls.Add(Me.btnShops)
        Me.grpEvent3Dialog.Controls.Add(Me.btnNextEvent3)
        Me.grpEvent3Dialog.Controls.Add(Me.btnHouse)
        Me.grpEvent3Dialog.Controls.Add(Me.lblStart4thLine)
        Me.grpEvent3Dialog.Controls.Add(Me.lblStart3rdLine)
        Me.grpEvent3Dialog.Controls.Add(Me.lblStart2ndLine)
        Me.grpEvent3Dialog.Controls.Add(Me.lblStart1stLine)
        Me.grpEvent3Dialog.Controls.Add(Me.lblSpeaker)
        Me.grpEvent3Dialog.Location = New System.Drawing.Point(69, 344)
        Me.grpEvent3Dialog.Name = "grpEvent3Dialog"
        Me.grpEvent3Dialog.Size = New System.Drawing.Size(659, 107)
        Me.grpEvent3Dialog.TabIndex = 52
        Me.grpEvent3Dialog.TabStop = False
        Me.grpEvent3Dialog.Visible = False
        '
        'btnNextEvent3
        '
        Me.btnNextEvent3.BackColor = System.Drawing.Color.Black
        Me.btnNextEvent3.BackgroundImage = CType(resources.GetObject("btnNextEvent3.BackgroundImage"), System.Drawing.Image)
        Me.btnNextEvent3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.btnNextEvent3.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnNextEvent3.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnNextEvent3.Location = New System.Drawing.Point(546, 61)
        Me.btnNextEvent3.Name = "btnNextEvent3"
        Me.btnNextEvent3.Size = New System.Drawing.Size(75, 23)
        Me.btnNextEvent3.TabIndex = 48
        Me.btnNextEvent3.Text = "&Next"
        Me.btnNextEvent3.UseVisualStyleBackColor = False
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
        'btnHouse
        '
        Me.btnHouse.BackColor = System.Drawing.Color.Black
        Me.btnHouse.BackgroundImage = CType(resources.GetObject("btnHouse.BackgroundImage"), System.Drawing.Image)
        Me.btnHouse.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.btnHouse.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnHouse.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnHouse.Location = New System.Drawing.Point(546, 61)
        Me.btnHouse.Name = "btnHouse"
        Me.btnHouse.Size = New System.Drawing.Size(75, 23)
        Me.btnHouse.TabIndex = 55
        Me.btnHouse.Text = "&Next"
        Me.btnHouse.UseVisualStyleBackColor = False
        '
        'grpChoice
        '
        Me.grpChoice.BackgroundImage = CType(resources.GetObject("grpChoice.BackgroundImage"), System.Drawing.Image)
        Me.grpChoice.Controls.Add(Me.txtTimerExit)
        Me.grpChoice.Controls.Add(Me.txtTimerEvent3)
        Me.grpChoice.Controls.Add(Me.cmdLookShops)
        Me.grpChoice.Controls.Add(Me.cmdLookHouse)
        Me.grpChoice.Location = New System.Drawing.Point(513, 45)
        Me.grpChoice.Name = "grpChoice"
        Me.grpChoice.Size = New System.Drawing.Size(217, 273)
        Me.grpChoice.TabIndex = 54
        Me.grpChoice.TabStop = False
        Me.grpChoice.Visible = False
        '
        'cmdLookShops
        '
        Me.cmdLookShops.BackColor = System.Drawing.Color.Black
        Me.cmdLookShops.BackgroundImage = CType(resources.GetObject("cmdLookShops.BackgroundImage"), System.Drawing.Image)
        Me.cmdLookShops.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.cmdLookShops.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.cmdLookShops.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.cmdLookShops.Location = New System.Drawing.Point(51, 90)
        Me.cmdLookShops.Name = "cmdLookShops"
        Me.cmdLookShops.Size = New System.Drawing.Size(115, 34)
        Me.cmdLookShops.TabIndex = 23
        Me.cmdLookShops.Text = "Look around the &shops"
        Me.cmdLookShops.UseVisualStyleBackColor = False
        '
        'cmdLookHouse
        '
        Me.cmdLookHouse.BackColor = System.Drawing.Color.Black
        Me.cmdLookHouse.BackgroundImage = CType(resources.GetObject("cmdLookHouse.BackgroundImage"), System.Drawing.Image)
        Me.cmdLookHouse.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.cmdLookHouse.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.cmdLookHouse.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.cmdLookHouse.Location = New System.Drawing.Point(51, 30)
        Me.cmdLookHouse.Name = "cmdLookHouse"
        Me.cmdLookHouse.Size = New System.Drawing.Size(115, 34)
        Me.cmdLookHouse.TabIndex = 20
        Me.cmdLookHouse.Text = "Look around the &houses"
        Me.cmdLookHouse.UseVisualStyleBackColor = False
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
        Me.btnNextStart.TabIndex = 55
        Me.btnNextStart.Text = "&Next"
        Me.btnNextStart.UseVisualStyleBackColor = False
        '
        'btnShops
        '
        Me.btnShops.BackColor = System.Drawing.Color.Black
        Me.btnShops.BackgroundImage = CType(resources.GetObject("btnShops.BackgroundImage"), System.Drawing.Image)
        Me.btnShops.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.btnShops.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnShops.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnShops.Location = New System.Drawing.Point(546, 61)
        Me.btnShops.Name = "btnShops"
        Me.btnShops.Size = New System.Drawing.Size(75, 23)
        Me.btnShops.TabIndex = 56
        Me.btnShops.Text = "&Next"
        Me.btnShops.UseVisualStyleBackColor = False
        '
        'picButcheryBG
        '
        Me.picButcheryBG.BackgroundImage = CType(resources.GetObject("picButcheryBG.BackgroundImage"), System.Drawing.Image)
        Me.picButcheryBG.ErrorImage = Nothing
        Me.picButcheryBG.InitialImage = Nothing
        Me.picButcheryBG.Location = New System.Drawing.Point(-71, -62)
        Me.picButcheryBG.Name = "picButcheryBG"
        Me.picButcheryBG.Size = New System.Drawing.Size(943, 575)
        Me.picButcheryBG.TabIndex = 57
        Me.picButcheryBG.TabStop = False
        '
        'TimerEvent3
        '
        Me.TimerEvent3.Interval = 1000
        '
        'txtTimerEvent3
        '
        Me.txtTimerEvent3.Location = New System.Drawing.Point(51, 140)
        Me.txtTimerEvent3.Name = "txtTimerEvent3"
        Me.txtTimerEvent3.Size = New System.Drawing.Size(100, 20)
        Me.txtTimerEvent3.TabIndex = 24
        Me.txtTimerEvent3.Visible = False
        '
        'TimerExit
        '
        Me.TimerExit.Interval = 1000
        '
        'txtTimerExit
        '
        Me.txtTimerExit.Location = New System.Drawing.Point(51, 166)
        Me.txtTimerExit.Name = "txtTimerExit"
        Me.txtTimerExit.Size = New System.Drawing.Size(100, 20)
        Me.txtTimerExit.TabIndex = 25
        Me.txtTimerExit.Visible = False
        '
        'frmRandom_Event_3
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.btnNextStart)
        Me.Controls.Add(Me.grpChoice)
        Me.Controls.Add(Me.grpEvent3Dialog)
        Me.Controls.Add(Me.picEvent3BG)
        Me.Controls.Add(Me.picButcheryBG)
        Me.Name = "frmRandom_Event_3"
        Me.Text = "Random_Event_3"
        CType(Me.picEvent3BG, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpEvent3Dialog.ResumeLayout(False)
        Me.grpEvent3Dialog.PerformLayout()
        Me.grpChoice.ResumeLayout(False)
        Me.grpChoice.PerformLayout()
        CType(Me.picButcheryBG, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents picEvent3BG As PictureBox
    Friend WithEvents grpEvent3Dialog As GroupBox
    Friend WithEvents btnHouse As Button
    Friend WithEvents btnNextEvent3 As Button
    Friend WithEvents lblStart4thLine As Label
    Friend WithEvents lblStart3rdLine As Label
    Friend WithEvents lblStart2ndLine As Label
    Friend WithEvents lblStart1stLine As Label
    Friend WithEvents lblSpeaker As Label
    Friend WithEvents grpChoice As GroupBox
    Friend WithEvents cmdLookShops As Button
    Friend WithEvents cmdLookHouse As Button
    Friend WithEvents btnNextStart As Button
    Friend WithEvents btnShops As Button
    Friend WithEvents picButcheryBG As PictureBox
    Friend WithEvents TimerEvent3 As Timer
    Friend WithEvents txtTimerEvent3 As TextBox
    Friend WithEvents txtTimerExit As TextBox
    Friend WithEvents TimerExit As Timer
End Class
