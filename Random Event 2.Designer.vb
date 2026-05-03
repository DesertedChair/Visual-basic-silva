<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmRandom_Event_2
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmRandom_Event_2))
        Me.grpEvent2Dialog = New System.Windows.Forms.GroupBox()
        Me.btnNextEvent2 = New System.Windows.Forms.Button()
        Me.lblStart4thLine = New System.Windows.Forms.Label()
        Me.lblStart3rdLine = New System.Windows.Forms.Label()
        Me.lblStart2ndLine = New System.Windows.Forms.Label()
        Me.lblStart1stLine = New System.Windows.Forms.Label()
        Me.lblSpeaker = New System.Windows.Forms.Label()
        Me.btnNextStart = New System.Windows.Forms.Button()
        Me.grpChoice = New System.Windows.Forms.GroupBox()
        Me.cmdLookBack = New System.Windows.Forms.Button()
        Me.cmdDontLookBack = New System.Windows.Forms.Button()
        Me.TimerEvent2 = New System.Windows.Forms.Timer(Me.components)
        Me.picEvent2ScareBG = New System.Windows.Forms.PictureBox()
        Me.picEvent2BG = New System.Windows.Forms.PictureBox()
        Me.picBlackBG = New System.Windows.Forms.PictureBox()
        Me.TimerExit = New System.Windows.Forms.Timer(Me.components)
        Me.txtEvent2Timer = New System.Windows.Forms.TextBox()
        Me.txtTimerExit = New System.Windows.Forms.TextBox()
        Me.picEvent2PlainBG = New System.Windows.Forms.PictureBox()
        Me.Timer2Event2 = New System.Windows.Forms.Timer(Me.components)
        Me.txtEvent2Timer2 = New System.Windows.Forms.TextBox()
        Me.grpEvent2Dialog.SuspendLayout()
        Me.grpChoice.SuspendLayout()
        CType(Me.picEvent2ScareBG, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picEvent2BG, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picBlackBG, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picEvent2PlainBG, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'grpEvent2Dialog
        '
        Me.grpEvent2Dialog.BackgroundImage = CType(resources.GetObject("grpEvent2Dialog.BackgroundImage"), System.Drawing.Image)
        Me.grpEvent2Dialog.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.grpEvent2Dialog.Controls.Add(Me.btnNextEvent2)
        Me.grpEvent2Dialog.Controls.Add(Me.lblStart4thLine)
        Me.grpEvent2Dialog.Controls.Add(Me.lblStart3rdLine)
        Me.grpEvent2Dialog.Controls.Add(Me.lblStart2ndLine)
        Me.grpEvent2Dialog.Controls.Add(Me.lblStart1stLine)
        Me.grpEvent2Dialog.Controls.Add(Me.lblSpeaker)
        Me.grpEvent2Dialog.Location = New System.Drawing.Point(69, 344)
        Me.grpEvent2Dialog.Name = "grpEvent2Dialog"
        Me.grpEvent2Dialog.Size = New System.Drawing.Size(659, 107)
        Me.grpEvent2Dialog.TabIndex = 50
        Me.grpEvent2Dialog.TabStop = False
        Me.grpEvent2Dialog.Visible = False
        '
        'btnNextEvent2
        '
        Me.btnNextEvent2.BackColor = System.Drawing.Color.Black
        Me.btnNextEvent2.BackgroundImage = CType(resources.GetObject("btnNextEvent2.BackgroundImage"), System.Drawing.Image)
        Me.btnNextEvent2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.btnNextEvent2.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnNextEvent2.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnNextEvent2.Location = New System.Drawing.Point(546, 61)
        Me.btnNextEvent2.Name = "btnNextEvent2"
        Me.btnNextEvent2.Size = New System.Drawing.Size(75, 23)
        Me.btnNextEvent2.TabIndex = 48
        Me.btnNextEvent2.Text = "&Next"
        Me.btnNextEvent2.UseVisualStyleBackColor = False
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
        'grpChoice
        '
        Me.grpChoice.BackgroundImage = CType(resources.GetObject("grpChoice.BackgroundImage"), System.Drawing.Image)
        Me.grpChoice.Controls.Add(Me.txtEvent2Timer2)
        Me.grpChoice.Controls.Add(Me.txtTimerExit)
        Me.grpChoice.Controls.Add(Me.txtEvent2Timer)
        Me.grpChoice.Controls.Add(Me.cmdLookBack)
        Me.grpChoice.Controls.Add(Me.cmdDontLookBack)
        Me.grpChoice.Location = New System.Drawing.Point(513, 45)
        Me.grpChoice.Name = "grpChoice"
        Me.grpChoice.Size = New System.Drawing.Size(217, 273)
        Me.grpChoice.TabIndex = 52
        Me.grpChoice.TabStop = False
        Me.grpChoice.Visible = False
        '
        'cmdLookBack
        '
        Me.cmdLookBack.BackColor = System.Drawing.Color.Black
        Me.cmdLookBack.BackgroundImage = CType(resources.GetObject("cmdLookBack.BackgroundImage"), System.Drawing.Image)
        Me.cmdLookBack.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.cmdLookBack.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.cmdLookBack.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.cmdLookBack.Location = New System.Drawing.Point(51, 30)
        Me.cmdLookBack.Name = "cmdLookBack"
        Me.cmdLookBack.Size = New System.Drawing.Size(115, 23)
        Me.cmdLookBack.TabIndex = 23
        Me.cmdLookBack.Text = "Look &Back"
        Me.cmdLookBack.UseVisualStyleBackColor = False
        '
        'cmdDontLookBack
        '
        Me.cmdDontLookBack.BackColor = System.Drawing.Color.Black
        Me.cmdDontLookBack.BackgroundImage = CType(resources.GetObject("cmdDontLookBack.BackgroundImage"), System.Drawing.Image)
        Me.cmdDontLookBack.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.cmdDontLookBack.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.cmdDontLookBack.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.cmdDontLookBack.Location = New System.Drawing.Point(51, 70)
        Me.cmdDontLookBack.Name = "cmdDontLookBack"
        Me.cmdDontLookBack.Size = New System.Drawing.Size(115, 23)
        Me.cmdDontLookBack.TabIndex = 20
        Me.cmdDontLookBack.Text = "&Don't Look Back"
        Me.cmdDontLookBack.UseVisualStyleBackColor = False
        '
        'TimerEvent2
        '
        Me.TimerEvent2.Interval = 1000
        '
        'picEvent2ScareBG
        '
        Me.picEvent2ScareBG.BackgroundImage = CType(resources.GetObject("picEvent2ScareBG.BackgroundImage"), System.Drawing.Image)
        Me.picEvent2ScareBG.InitialImage = Nothing
        Me.picEvent2ScareBG.Location = New System.Drawing.Point(-63, -62)
        Me.picEvent2ScareBG.Name = "picEvent2ScareBG"
        Me.picEvent2ScareBG.Size = New System.Drawing.Size(943, 575)
        Me.picEvent2ScareBG.TabIndex = 53
        Me.picEvent2ScareBG.TabStop = False
        '
        'picEvent2BG
        '
        Me.picEvent2BG.BackgroundImage = CType(resources.GetObject("picEvent2BG.BackgroundImage"), System.Drawing.Image)
        Me.picEvent2BG.InitialImage = Nothing
        Me.picEvent2BG.Location = New System.Drawing.Point(-63, -62)
        Me.picEvent2BG.Name = "picEvent2BG"
        Me.picEvent2BG.Size = New System.Drawing.Size(943, 575)
        Me.picEvent2BG.TabIndex = 9
        Me.picEvent2BG.TabStop = False
        '
        'picBlackBG
        '
        Me.picBlackBG.BackgroundImage = CType(resources.GetObject("picBlackBG.BackgroundImage"), System.Drawing.Image)
        Me.picBlackBG.InitialImage = Nothing
        Me.picBlackBG.Location = New System.Drawing.Point(-63, -62)
        Me.picBlackBG.Name = "picBlackBG"
        Me.picBlackBG.Size = New System.Drawing.Size(943, 575)
        Me.picBlackBG.TabIndex = 54
        Me.picBlackBG.TabStop = False
        '
        'TimerExit
        '
        Me.TimerExit.Interval = 1000
        '
        'txtEvent2Timer
        '
        Me.txtEvent2Timer.Location = New System.Drawing.Point(51, 100)
        Me.txtEvent2Timer.Name = "txtEvent2Timer"
        Me.txtEvent2Timer.Size = New System.Drawing.Size(100, 20)
        Me.txtEvent2Timer.TabIndex = 24
        Me.txtEvent2Timer.Text = "0"
        Me.txtEvent2Timer.Visible = False
        '
        'txtTimerExit
        '
        Me.txtTimerExit.Location = New System.Drawing.Point(51, 126)
        Me.txtTimerExit.Name = "txtTimerExit"
        Me.txtTimerExit.Size = New System.Drawing.Size(100, 20)
        Me.txtTimerExit.TabIndex = 25
        Me.txtTimerExit.Text = "0"
        Me.txtTimerExit.Visible = False
        '
        'picEvent2PlainBG
        '
        Me.picEvent2PlainBG.BackgroundImage = CType(resources.GetObject("picEvent2PlainBG.BackgroundImage"), System.Drawing.Image)
        Me.picEvent2PlainBG.InitialImage = Nothing
        Me.picEvent2PlainBG.Location = New System.Drawing.Point(-63, -62)
        Me.picEvent2PlainBG.Name = "picEvent2PlainBG"
        Me.picEvent2PlainBG.Size = New System.Drawing.Size(943, 575)
        Me.picEvent2PlainBG.TabIndex = 55
        Me.picEvent2PlainBG.TabStop = False
        '
        'Timer2Event2
        '
        Me.Timer2Event2.Interval = 1000
        '
        'txtEvent2Timer2
        '
        Me.txtEvent2Timer2.Location = New System.Drawing.Point(51, 152)
        Me.txtEvent2Timer2.Name = "txtEvent2Timer2"
        Me.txtEvent2Timer2.Size = New System.Drawing.Size(100, 20)
        Me.txtEvent2Timer2.TabIndex = 26
        Me.txtEvent2Timer2.Text = "0"
        Me.txtEvent2Timer2.Visible = False
        '
        'frmRandom_Event_2
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.grpChoice)
        Me.Controls.Add(Me.btnNextStart)
        Me.Controls.Add(Me.grpEvent2Dialog)
        Me.Controls.Add(Me.picEvent2BG)
        Me.Controls.Add(Me.picEvent2ScareBG)
        Me.Controls.Add(Me.picBlackBG)
        Me.Controls.Add(Me.picEvent2PlainBG)
        Me.Name = "frmRandom_Event_2"
        Me.Text = "Random_Event_2"
        Me.grpEvent2Dialog.ResumeLayout(False)
        Me.grpEvent2Dialog.PerformLayout()
        Me.grpChoice.ResumeLayout(False)
        Me.grpChoice.PerformLayout()
        CType(Me.picEvent2ScareBG, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picEvent2BG, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picBlackBG, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picEvent2PlainBG, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents grpEvent2Dialog As GroupBox
    Friend WithEvents btnNextEvent2 As Button
    Friend WithEvents lblStart4thLine As Label
    Friend WithEvents lblStart3rdLine As Label
    Friend WithEvents lblStart2ndLine As Label
    Friend WithEvents lblStart1stLine As Label
    Friend WithEvents lblSpeaker As Label
    Friend WithEvents btnNextStart As Button
    Friend WithEvents grpChoice As GroupBox
    Friend WithEvents cmdLookBack As Button
    Friend WithEvents cmdDontLookBack As Button
    Friend WithEvents TimerEvent2 As Timer
    Friend WithEvents picEvent2ScareBG As PictureBox
    Friend WithEvents picEvent2BG As PictureBox
    Friend WithEvents picBlackBG As PictureBox
    Friend WithEvents TimerExit As Timer
    Friend WithEvents txtEvent2Timer As TextBox
    Friend WithEvents txtTimerExit As TextBox
    Friend WithEvents picEvent2PlainBG As PictureBox
    Friend WithEvents Timer2Event2 As Timer
    Friend WithEvents txtEvent2Timer2 As TextBox
End Class
