<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmGame_Start
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmGame_Start))
        Me.picStartBG = New System.Windows.Forms.PictureBox()
        Me.btnNextStart = New System.Windows.Forms.Button()
        Me.lblStart1stLine = New System.Windows.Forms.Label()
        Me.lblStart2ndLine = New System.Windows.Forms.Label()
        Me.lblStart3rdLine = New System.Windows.Forms.Label()
        Me.lblStart4thLine = New System.Windows.Forms.Label()
        Me.lblSpeaker = New System.Windows.Forms.Label()
        Me.txtName = New System.Windows.Forms.TextBox()
        Me.lblName = New System.Windows.Forms.Label()
        Me.btnNameYes = New System.Windows.Forms.Button()
        Me.btnNameNo = New System.Windows.Forms.Button()
        Me.btnNameOk = New System.Windows.Forms.Button()
        Me.picStartDialog = New System.Windows.Forms.PictureBox()
        Me.grpChoice = New System.Windows.Forms.GroupBox()
        Me.txtHealth = New System.Windows.Forms.TextBox()
        Me.grpStoredValues = New System.Windows.Forms.GroupBox()
        Me.txtGameOver = New System.Windows.Forms.TextBox()
        Me.txtForestCounter = New System.Windows.Forms.TextBox()
        Me.txtVillEntCounter = New System.Windows.Forms.TextBox()
        Me.txtNextStart = New System.Windows.Forms.TextBox()
        Me.txtInteracRedHood = New System.Windows.Forms.TextBox()
        Me.txtInteracHunter = New System.Windows.Forms.TextBox()
        Me.txtInteracTraveler = New System.Windows.Forms.TextBox()
        Me.txtInteracMidlady = New System.Windows.Forms.TextBox()
        Me.txtInteracVillageChief = New System.Windows.Forms.TextBox()
        Me.txtInteracInnkeeper = New System.Windows.Forms.TextBox()
        Me.txtInteracBaker = New System.Windows.Forms.TextBox()
        Me.txtLumberjackLife = New System.Windows.Forms.TextBox()
        Me.txtCarpenterLife = New System.Windows.Forms.TextBox()
        Me.txtLittlegirlLife = New System.Windows.Forms.TextBox()
        Me.txtMidladyLife = New System.Windows.Forms.TextBox()
        Me.txtVillagechiefLife = New System.Windows.Forms.TextBox()
        Me.txtInnkeeperLife = New System.Windows.Forms.TextBox()
        Me.txtBakerLife = New System.Windows.Forms.TextBox()
        Me.txtInnAttempt = New System.Windows.Forms.TextBox()
        Me.txtBakeryAttempt = New System.Windows.Forms.TextBox()
        Me.txtWolfCounter = New System.Windows.Forms.TextBox()
        Me.txtInnprog = New System.Windows.Forms.TextBox()
        Me.txtBakeProg = New System.Windows.Forms.TextBox()
        Me.txtForestMap = New System.Windows.Forms.TextBox()
        Me.txtKnife = New System.Windows.Forms.TextBox()
        Me.txtCellarKey = New System.Windows.Forms.TextBox()
        Me.txtInnKey = New System.Windows.Forms.TextBox()
        Me.txtBackKey = New System.Windows.Forms.TextBox()
        Me.txtSedative = New System.Windows.Forms.TextBox()
        Me.txtWater = New System.Windows.Forms.TextBox()
        Me.txtFood = New System.Windows.Forms.TextBox()
        Me.txtFirstAid = New System.Windows.Forms.TextBox()
        Me.txtNight = New System.Windows.Forms.TextBox()
        Me.txtTime = New System.Windows.Forms.TextBox()
        Me.txtDay = New System.Windows.Forms.TextBox()
        Me.txtSanity = New System.Windows.Forms.TextBox()
        Me.txtHydration = New System.Windows.Forms.TextBox()
        Me.txtHunger = New System.Windows.Forms.TextBox()
        CType(Me.picStartBG, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picStartDialog, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpChoice.SuspendLayout()
        Me.grpStoredValues.SuspendLayout()
        Me.SuspendLayout()
        '
        'picStartBG
        '
        Me.picStartBG.BackColor = System.Drawing.Color.White
        Me.picStartBG.BackgroundImage = CType(resources.GetObject("picStartBG.BackgroundImage"), System.Drawing.Image)
        Me.picStartBG.Location = New System.Drawing.Point(-163, -190)
        Me.picStartBG.Name = "picStartBG"
        Me.picStartBG.Size = New System.Drawing.Size(1052, 641)
        Me.picStartBG.TabIndex = 0
        Me.picStartBG.TabStop = False
        '
        'btnNextStart
        '
        Me.btnNextStart.BackColor = System.Drawing.Color.Black
        Me.btnNextStart.BackgroundImage = CType(resources.GetObject("btnNextStart.BackgroundImage"), System.Drawing.Image)
        Me.btnNextStart.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.btnNextStart.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnNextStart.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnNextStart.Location = New System.Drawing.Point(622, 415)
        Me.btnNextStart.Name = "btnNextStart"
        Me.btnNextStart.Size = New System.Drawing.Size(75, 23)
        Me.btnNextStart.TabIndex = 2
        Me.btnNextStart.Text = "&Next"
        Me.btnNextStart.UseVisualStyleBackColor = False
        '
        'lblStart1stLine
        '
        Me.lblStart1stLine.AutoSize = True
        Me.lblStart1stLine.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.lblStart1stLine.Font = New System.Drawing.Font("Rockwell", 9.75!)
        Me.lblStart1stLine.Location = New System.Drawing.Point(110, 366)
        Me.lblStart1stLine.Name = "lblStart1stLine"
        Me.lblStart1stLine.Size = New System.Drawing.Size(507, 16)
        Me.lblStart1stLine.TabIndex = 3
        Me.lblStart1stLine.Text = "An unnamed village have a series of cases where travellers passing have gone miss" &
    "ing."
        Me.lblStart1stLine.Visible = False
        '
        'lblStart2ndLine
        '
        Me.lblStart2ndLine.AutoSize = True
        Me.lblStart2ndLine.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.lblStart2ndLine.Font = New System.Drawing.Font("Rockwell", 9.75!)
        Me.lblStart2ndLine.Location = New System.Drawing.Point(110, 382)
        Me.lblStart2ndLine.Name = "lblStart2ndLine"
        Me.lblStart2ndLine.Size = New System.Drawing.Size(338, 16)
        Me.lblStart2ndLine.TabIndex = 4
        Me.lblStart2ndLine.Text = "Most of the missing peoples bodies were never found but,"
        Me.lblStart2ndLine.Visible = False
        '
        'lblStart3rdLine
        '
        Me.lblStart3rdLine.AutoSize = True
        Me.lblStart3rdLine.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.lblStart3rdLine.Font = New System.Drawing.Font("Rockwell", 9.75!)
        Me.lblStart3rdLine.Location = New System.Drawing.Point(110, 398)
        Me.lblStart3rdLine.Name = "lblStart3rdLine"
        Me.lblStart3rdLine.Size = New System.Drawing.Size(406, 16)
        Me.lblStart3rdLine.TabIndex = 5
        Me.lblStart3rdLine.Text = "there are very few instances where some mangled bodies were found"
        Me.lblStart3rdLine.Visible = False
        '
        'lblStart4thLine
        '
        Me.lblStart4thLine.AutoSize = True
        Me.lblStart4thLine.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.lblStart4thLine.Font = New System.Drawing.Font("Rockwell", 9.75!)
        Me.lblStart4thLine.Location = New System.Drawing.Point(110, 414)
        Me.lblStart4thLine.Name = "lblStart4thLine"
        Me.lblStart4thLine.Size = New System.Drawing.Size(236, 16)
        Me.lblStart4thLine.TabIndex = 6
        Me.lblStart4thLine.Text = "which alarmed the people of the village."
        Me.lblStart4thLine.Visible = False
        '
        'lblSpeaker
        '
        Me.lblSpeaker.AutoSize = True
        Me.lblSpeaker.BackColor = System.Drawing.Color.Gold
        Me.lblSpeaker.Font = New System.Drawing.Font("Arial", 5.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSpeaker.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.lblSpeaker.Location = New System.Drawing.Point(131, 349)
        Me.lblSpeaker.Name = "lblSpeaker"
        Me.lblSpeaker.Size = New System.Drawing.Size(16, 7)
        Me.lblSpeaker.TabIndex = 7
        Me.lblSpeaker.Text = "???"
        Me.lblSpeaker.Visible = False
        '
        'txtName
        '
        Me.txtName.Location = New System.Drawing.Point(44, 34)
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(100, 20)
        Me.txtName.TabIndex = 8
        Me.txtName.Visible = False
        '
        'lblName
        '
        Me.lblName.AutoSize = True
        Me.lblName.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.lblName.Font = New System.Drawing.Font("Palatino Linotype", 8.75!)
        Me.lblName.Location = New System.Drawing.Point(26, 107)
        Me.lblName.Name = "lblName"
        Me.lblName.Size = New System.Drawing.Size(16, 17)
        Me.lblName.TabIndex = 10
        Me.lblName.Text = "--"
        Me.lblName.Visible = False
        '
        'btnNameYes
        '
        Me.btnNameYes.BackColor = System.Drawing.Color.Black
        Me.btnNameYes.BackgroundImage = CType(resources.GetObject("btnNameYes.BackgroundImage"), System.Drawing.Image)
        Me.btnNameYes.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.btnNameYes.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnNameYes.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnNameYes.Location = New System.Drawing.Point(44, 134)
        Me.btnNameYes.Name = "btnNameYes"
        Me.btnNameYes.Size = New System.Drawing.Size(47, 23)
        Me.btnNameYes.TabIndex = 11
        Me.btnNameYes.Text = "&Yes"
        Me.btnNameYes.UseVisualStyleBackColor = False
        Me.btnNameYes.Visible = False
        '
        'btnNameNo
        '
        Me.btnNameNo.BackColor = System.Drawing.Color.Black
        Me.btnNameNo.BackgroundImage = CType(resources.GetObject("btnNameNo.BackgroundImage"), System.Drawing.Image)
        Me.btnNameNo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.btnNameNo.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnNameNo.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnNameNo.Location = New System.Drawing.Point(123, 134)
        Me.btnNameNo.Name = "btnNameNo"
        Me.btnNameNo.Size = New System.Drawing.Size(47, 23)
        Me.btnNameNo.TabIndex = 12
        Me.btnNameNo.Text = "&No"
        Me.btnNameNo.UseVisualStyleBackColor = False
        Me.btnNameNo.Visible = False
        '
        'btnNameOk
        '
        Me.btnNameOk.BackColor = System.Drawing.Color.Black
        Me.btnNameOk.BackgroundImage = CType(resources.GetObject("btnNameOk.BackgroundImage"), System.Drawing.Image)
        Me.btnNameOk.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.btnNameOk.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnNameOk.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnNameOk.Location = New System.Drawing.Point(141, 34)
        Me.btnNameOk.Name = "btnNameOk"
        Me.btnNameOk.Size = New System.Drawing.Size(29, 20)
        Me.btnNameOk.TabIndex = 13
        Me.btnNameOk.Text = "&Ok"
        Me.btnNameOk.UseVisualStyleBackColor = False
        Me.btnNameOk.Visible = False
        '
        'picStartDialog
        '
        Me.picStartDialog.BackgroundImage = CType(resources.GetObject("picStartDialog.BackgroundImage"), System.Drawing.Image)
        Me.picStartDialog.Location = New System.Drawing.Point(69, 344)
        Me.picStartDialog.Name = "picStartDialog"
        Me.picStartDialog.Size = New System.Drawing.Size(659, 107)
        Me.picStartDialog.TabIndex = 1
        Me.picStartDialog.TabStop = False
        Me.picStartDialog.Visible = False
        '
        'grpChoice
        '
        Me.grpChoice.BackgroundImage = CType(resources.GetObject("grpChoice.BackgroundImage"), System.Drawing.Image)
        Me.grpChoice.Controls.Add(Me.txtName)
        Me.grpChoice.Controls.Add(Me.btnNameNo)
        Me.grpChoice.Controls.Add(Me.btnNameOk)
        Me.grpChoice.Controls.Add(Me.lblName)
        Me.grpChoice.Controls.Add(Me.btnNameYes)
        Me.grpChoice.Location = New System.Drawing.Point(513, 45)
        Me.grpChoice.Name = "grpChoice"
        Me.grpChoice.Size = New System.Drawing.Size(217, 181)
        Me.grpChoice.TabIndex = 14
        Me.grpChoice.TabStop = False
        Me.grpChoice.Visible = False
        '
        'txtHealth
        '
        Me.txtHealth.Location = New System.Drawing.Point(6, 19)
        Me.txtHealth.Name = "txtHealth"
        Me.txtHealth.Size = New System.Drawing.Size(33, 20)
        Me.txtHealth.TabIndex = 15
        '
        'grpStoredValues
        '
        Me.grpStoredValues.Controls.Add(Me.txtGameOver)
        Me.grpStoredValues.Controls.Add(Me.txtForestCounter)
        Me.grpStoredValues.Controls.Add(Me.txtVillEntCounter)
        Me.grpStoredValues.Controls.Add(Me.txtNextStart)
        Me.grpStoredValues.Controls.Add(Me.txtInteracRedHood)
        Me.grpStoredValues.Controls.Add(Me.txtInteracHunter)
        Me.grpStoredValues.Controls.Add(Me.txtInteracTraveler)
        Me.grpStoredValues.Controls.Add(Me.txtInteracMidlady)
        Me.grpStoredValues.Controls.Add(Me.txtInteracVillageChief)
        Me.grpStoredValues.Controls.Add(Me.txtInteracInnkeeper)
        Me.grpStoredValues.Controls.Add(Me.txtInteracBaker)
        Me.grpStoredValues.Controls.Add(Me.txtLumberjackLife)
        Me.grpStoredValues.Controls.Add(Me.txtCarpenterLife)
        Me.grpStoredValues.Controls.Add(Me.txtLittlegirlLife)
        Me.grpStoredValues.Controls.Add(Me.txtMidladyLife)
        Me.grpStoredValues.Controls.Add(Me.txtVillagechiefLife)
        Me.grpStoredValues.Controls.Add(Me.txtInnkeeperLife)
        Me.grpStoredValues.Controls.Add(Me.txtBakerLife)
        Me.grpStoredValues.Controls.Add(Me.txtInnAttempt)
        Me.grpStoredValues.Controls.Add(Me.txtBakeryAttempt)
        Me.grpStoredValues.Controls.Add(Me.txtWolfCounter)
        Me.grpStoredValues.Controls.Add(Me.txtInnprog)
        Me.grpStoredValues.Controls.Add(Me.txtBakeProg)
        Me.grpStoredValues.Controls.Add(Me.txtForestMap)
        Me.grpStoredValues.Controls.Add(Me.txtKnife)
        Me.grpStoredValues.Controls.Add(Me.txtCellarKey)
        Me.grpStoredValues.Controls.Add(Me.txtInnKey)
        Me.grpStoredValues.Controls.Add(Me.txtBackKey)
        Me.grpStoredValues.Controls.Add(Me.txtSedative)
        Me.grpStoredValues.Controls.Add(Me.txtWater)
        Me.grpStoredValues.Controls.Add(Me.txtFood)
        Me.grpStoredValues.Controls.Add(Me.txtFirstAid)
        Me.grpStoredValues.Controls.Add(Me.txtNight)
        Me.grpStoredValues.Controls.Add(Me.txtTime)
        Me.grpStoredValues.Controls.Add(Me.txtDay)
        Me.grpStoredValues.Controls.Add(Me.txtSanity)
        Me.grpStoredValues.Controls.Add(Me.txtHydration)
        Me.grpStoredValues.Controls.Add(Me.txtHunger)
        Me.grpStoredValues.Controls.Add(Me.txtHealth)
        Me.grpStoredValues.Location = New System.Drawing.Point(12, 12)
        Me.grpStoredValues.Name = "grpStoredValues"
        Me.grpStoredValues.Size = New System.Drawing.Size(243, 291)
        Me.grpStoredValues.TabIndex = 16
        Me.grpStoredValues.TabStop = False
        Me.grpStoredValues.Text = "Stored Values (Dont Touch)"
        Me.grpStoredValues.Visible = False
        '
        'txtGameOver
        '
        Me.txtGameOver.BackColor = System.Drawing.Color.Black
        Me.txtGameOver.Location = New System.Drawing.Point(162, 253)
        Me.txtGameOver.Name = "txtGameOver"
        Me.txtGameOver.Size = New System.Drawing.Size(33, 20)
        Me.txtGameOver.TabIndex = 54
        '
        'txtForestCounter
        '
        Me.txtForestCounter.BackColor = System.Drawing.Color.DarkGreen
        Me.txtForestCounter.Location = New System.Drawing.Point(123, 253)
        Me.txtForestCounter.Name = "txtForestCounter"
        Me.txtForestCounter.Size = New System.Drawing.Size(33, 20)
        Me.txtForestCounter.TabIndex = 53
        '
        'txtVillEntCounter
        '
        Me.txtVillEntCounter.BackColor = System.Drawing.Color.Red
        Me.txtVillEntCounter.Location = New System.Drawing.Point(84, 253)
        Me.txtVillEntCounter.Name = "txtVillEntCounter"
        Me.txtVillEntCounter.Size = New System.Drawing.Size(33, 20)
        Me.txtVillEntCounter.TabIndex = 52
        '
        'txtNextStart
        '
        Me.txtNextStart.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txtNextStart.Location = New System.Drawing.Point(45, 253)
        Me.txtNextStart.Name = "txtNextStart"
        Me.txtNextStart.Size = New System.Drawing.Size(33, 20)
        Me.txtNextStart.TabIndex = 51
        '
        'txtInteracRedHood
        '
        Me.txtInteracRedHood.Location = New System.Drawing.Point(123, 175)
        Me.txtInteracRedHood.Name = "txtInteracRedHood"
        Me.txtInteracRedHood.Size = New System.Drawing.Size(33, 20)
        Me.txtInteracRedHood.TabIndex = 50
        '
        'txtInteracHunter
        '
        Me.txtInteracHunter.Location = New System.Drawing.Point(123, 149)
        Me.txtInteracHunter.Name = "txtInteracHunter"
        Me.txtInteracHunter.Size = New System.Drawing.Size(33, 20)
        Me.txtInteracHunter.TabIndex = 49
        '
        'txtInteracTraveler
        '
        Me.txtInteracTraveler.Location = New System.Drawing.Point(123, 123)
        Me.txtInteracTraveler.Name = "txtInteracTraveler"
        Me.txtInteracTraveler.Size = New System.Drawing.Size(33, 20)
        Me.txtInteracTraveler.TabIndex = 48
        '
        'txtInteracMidlady
        '
        Me.txtInteracMidlady.Location = New System.Drawing.Point(123, 97)
        Me.txtInteracMidlady.Name = "txtInteracMidlady"
        Me.txtInteracMidlady.Size = New System.Drawing.Size(33, 20)
        Me.txtInteracMidlady.TabIndex = 47
        '
        'txtInteracVillageChief
        '
        Me.txtInteracVillageChief.Location = New System.Drawing.Point(123, 71)
        Me.txtInteracVillageChief.Name = "txtInteracVillageChief"
        Me.txtInteracVillageChief.Size = New System.Drawing.Size(33, 20)
        Me.txtInteracVillageChief.TabIndex = 46
        '
        'txtInteracInnkeeper
        '
        Me.txtInteracInnkeeper.Location = New System.Drawing.Point(123, 45)
        Me.txtInteracInnkeeper.Name = "txtInteracInnkeeper"
        Me.txtInteracInnkeeper.Size = New System.Drawing.Size(33, 20)
        Me.txtInteracInnkeeper.TabIndex = 45
        '
        'txtInteracBaker
        '
        Me.txtInteracBaker.Location = New System.Drawing.Point(123, 19)
        Me.txtInteracBaker.Name = "txtInteracBaker"
        Me.txtInteracBaker.Size = New System.Drawing.Size(33, 20)
        Me.txtInteracBaker.TabIndex = 44
        '
        'txtLumberjackLife
        '
        Me.txtLumberjackLife.Location = New System.Drawing.Point(84, 227)
        Me.txtLumberjackLife.Name = "txtLumberjackLife"
        Me.txtLumberjackLife.Size = New System.Drawing.Size(33, 20)
        Me.txtLumberjackLife.TabIndex = 43
        '
        'txtCarpenterLife
        '
        Me.txtCarpenterLife.Location = New System.Drawing.Point(84, 201)
        Me.txtCarpenterLife.Name = "txtCarpenterLife"
        Me.txtCarpenterLife.Size = New System.Drawing.Size(33, 20)
        Me.txtCarpenterLife.TabIndex = 42
        '
        'txtLittlegirlLife
        '
        Me.txtLittlegirlLife.Location = New System.Drawing.Point(84, 175)
        Me.txtLittlegirlLife.Name = "txtLittlegirlLife"
        Me.txtLittlegirlLife.Size = New System.Drawing.Size(33, 20)
        Me.txtLittlegirlLife.TabIndex = 41
        '
        'txtMidladyLife
        '
        Me.txtMidladyLife.Location = New System.Drawing.Point(84, 149)
        Me.txtMidladyLife.Name = "txtMidladyLife"
        Me.txtMidladyLife.Size = New System.Drawing.Size(33, 20)
        Me.txtMidladyLife.TabIndex = 40
        '
        'txtVillagechiefLife
        '
        Me.txtVillagechiefLife.Location = New System.Drawing.Point(84, 123)
        Me.txtVillagechiefLife.Name = "txtVillagechiefLife"
        Me.txtVillagechiefLife.Size = New System.Drawing.Size(33, 20)
        Me.txtVillagechiefLife.TabIndex = 39
        '
        'txtInnkeeperLife
        '
        Me.txtInnkeeperLife.Location = New System.Drawing.Point(84, 97)
        Me.txtInnkeeperLife.Name = "txtInnkeeperLife"
        Me.txtInnkeeperLife.Size = New System.Drawing.Size(33, 20)
        Me.txtInnkeeperLife.TabIndex = 38
        '
        'txtBakerLife
        '
        Me.txtBakerLife.Location = New System.Drawing.Point(84, 71)
        Me.txtBakerLife.Name = "txtBakerLife"
        Me.txtBakerLife.Size = New System.Drawing.Size(33, 20)
        Me.txtBakerLife.TabIndex = 37
        '
        'txtInnAttempt
        '
        Me.txtInnAttempt.Location = New System.Drawing.Point(84, 45)
        Me.txtInnAttempt.Name = "txtInnAttempt"
        Me.txtInnAttempt.Size = New System.Drawing.Size(33, 20)
        Me.txtInnAttempt.TabIndex = 36
        '
        'txtBakeryAttempt
        '
        Me.txtBakeryAttempt.Location = New System.Drawing.Point(84, 19)
        Me.txtBakeryAttempt.Name = "txtBakeryAttempt"
        Me.txtBakeryAttempt.Size = New System.Drawing.Size(33, 20)
        Me.txtBakeryAttempt.TabIndex = 35
        '
        'txtWolfCounter
        '
        Me.txtWolfCounter.Location = New System.Drawing.Point(6, 253)
        Me.txtWolfCounter.Name = "txtWolfCounter"
        Me.txtWolfCounter.Size = New System.Drawing.Size(33, 20)
        Me.txtWolfCounter.TabIndex = 34
        '
        'txtInnprog
        '
        Me.txtInnprog.Location = New System.Drawing.Point(6, 227)
        Me.txtInnprog.Name = "txtInnprog"
        Me.txtInnprog.Size = New System.Drawing.Size(33, 20)
        Me.txtInnprog.TabIndex = 33
        '
        'txtBakeProg
        '
        Me.txtBakeProg.Location = New System.Drawing.Point(6, 201)
        Me.txtBakeProg.Name = "txtBakeProg"
        Me.txtBakeProg.Size = New System.Drawing.Size(33, 20)
        Me.txtBakeProg.TabIndex = 32
        '
        'txtForestMap
        '
        Me.txtForestMap.Location = New System.Drawing.Point(45, 227)
        Me.txtForestMap.Name = "txtForestMap"
        Me.txtForestMap.Size = New System.Drawing.Size(33, 20)
        Me.txtForestMap.TabIndex = 30
        '
        'txtKnife
        '
        Me.txtKnife.Location = New System.Drawing.Point(45, 201)
        Me.txtKnife.Name = "txtKnife"
        Me.txtKnife.Size = New System.Drawing.Size(33, 20)
        Me.txtKnife.TabIndex = 29
        '
        'txtCellarKey
        '
        Me.txtCellarKey.Location = New System.Drawing.Point(45, 175)
        Me.txtCellarKey.Name = "txtCellarKey"
        Me.txtCellarKey.Size = New System.Drawing.Size(33, 20)
        Me.txtCellarKey.TabIndex = 28
        '
        'txtInnKey
        '
        Me.txtInnKey.Location = New System.Drawing.Point(45, 149)
        Me.txtInnKey.Name = "txtInnKey"
        Me.txtInnKey.Size = New System.Drawing.Size(33, 20)
        Me.txtInnKey.TabIndex = 27
        '
        'txtBackKey
        '
        Me.txtBackKey.Location = New System.Drawing.Point(45, 123)
        Me.txtBackKey.Name = "txtBackKey"
        Me.txtBackKey.Size = New System.Drawing.Size(33, 20)
        Me.txtBackKey.TabIndex = 26
        '
        'txtSedative
        '
        Me.txtSedative.Location = New System.Drawing.Point(45, 97)
        Me.txtSedative.Name = "txtSedative"
        Me.txtSedative.Size = New System.Drawing.Size(33, 20)
        Me.txtSedative.TabIndex = 25
        '
        'txtWater
        '
        Me.txtWater.Location = New System.Drawing.Point(45, 71)
        Me.txtWater.Name = "txtWater"
        Me.txtWater.Size = New System.Drawing.Size(33, 20)
        Me.txtWater.TabIndex = 24
        '
        'txtFood
        '
        Me.txtFood.Location = New System.Drawing.Point(45, 45)
        Me.txtFood.Name = "txtFood"
        Me.txtFood.Size = New System.Drawing.Size(33, 20)
        Me.txtFood.TabIndex = 23
        '
        'txtFirstAid
        '
        Me.txtFirstAid.Location = New System.Drawing.Point(45, 19)
        Me.txtFirstAid.Name = "txtFirstAid"
        Me.txtFirstAid.Size = New System.Drawing.Size(33, 20)
        Me.txtFirstAid.TabIndex = 22
        '
        'txtNight
        '
        Me.txtNight.Location = New System.Drawing.Point(6, 175)
        Me.txtNight.Name = "txtNight"
        Me.txtNight.Size = New System.Drawing.Size(33, 20)
        Me.txtNight.TabIndex = 21
        '
        'txtTime
        '
        Me.txtTime.Location = New System.Drawing.Point(6, 149)
        Me.txtTime.Name = "txtTime"
        Me.txtTime.Size = New System.Drawing.Size(33, 20)
        Me.txtTime.TabIndex = 20
        '
        'txtDay
        '
        Me.txtDay.Location = New System.Drawing.Point(6, 123)
        Me.txtDay.Name = "txtDay"
        Me.txtDay.Size = New System.Drawing.Size(33, 20)
        Me.txtDay.TabIndex = 19
        '
        'txtSanity
        '
        Me.txtSanity.Location = New System.Drawing.Point(6, 97)
        Me.txtSanity.Name = "txtSanity"
        Me.txtSanity.Size = New System.Drawing.Size(33, 20)
        Me.txtSanity.TabIndex = 18
        '
        'txtHydration
        '
        Me.txtHydration.Location = New System.Drawing.Point(6, 71)
        Me.txtHydration.Name = "txtHydration"
        Me.txtHydration.Size = New System.Drawing.Size(33, 20)
        Me.txtHydration.TabIndex = 17
        '
        'txtHunger
        '
        Me.txtHunger.Location = New System.Drawing.Point(6, 45)
        Me.txtHunger.Name = "txtHunger"
        Me.txtHunger.Size = New System.Drawing.Size(33, 20)
        Me.txtHunger.TabIndex = 16
        '
        'frmGame_Start
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.grpChoice)
        Me.Controls.Add(Me.lblSpeaker)
        Me.Controls.Add(Me.lblStart4thLine)
        Me.Controls.Add(Me.lblStart3rdLine)
        Me.Controls.Add(Me.lblStart2ndLine)
        Me.Controls.Add(Me.lblStart1stLine)
        Me.Controls.Add(Me.btnNextStart)
        Me.Controls.Add(Me.picStartDialog)
        Me.Controls.Add(Me.picStartBG)
        Me.Controls.Add(Me.grpStoredValues)
        Me.Name = "frmGame_Start"
        Me.Text = "Game_Start"
        CType(Me.picStartBG, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picStartDialog, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpChoice.ResumeLayout(False)
        Me.grpChoice.PerformLayout()
        Me.grpStoredValues.ResumeLayout(False)
        Me.grpStoredValues.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents picStartBG As PictureBox
    Friend WithEvents btnNextStart As Button
    Friend WithEvents lblStart1stLine As Label
    Friend WithEvents lblStart2ndLine As Label
    Friend WithEvents lblStart3rdLine As Label
    Friend WithEvents lblStart4thLine As Label
    Friend WithEvents lblSpeaker As Label
    Friend WithEvents txtName As TextBox
    Friend WithEvents lblName As Label
    Friend WithEvents btnNameYes As Button
    Friend WithEvents btnNameNo As Button
    Friend WithEvents btnNameOk As Button
    Friend WithEvents picStartDialog As PictureBox
    Friend WithEvents grpChoice As GroupBox
    Friend WithEvents txtHealth As TextBox
    Friend WithEvents grpStoredValues As GroupBox
    Friend WithEvents txtSanity As TextBox
    Friend WithEvents txtHydration As TextBox
    Friend WithEvents txtHunger As TextBox
    Friend WithEvents txtNight As TextBox
    Friend WithEvents txtTime As TextBox
    Friend WithEvents txtDay As TextBox
    Friend WithEvents txtKnife As TextBox
    Friend WithEvents txtCellarKey As TextBox
    Friend WithEvents txtInnKey As TextBox
    Friend WithEvents txtBackKey As TextBox
    Friend WithEvents txtSedative As TextBox
    Friend WithEvents txtWater As TextBox
    Friend WithEvents txtFood As TextBox
    Friend WithEvents txtFirstAid As TextBox
    Friend WithEvents txtForestMap As TextBox
    Friend WithEvents txtWolfCounter As TextBox
    Friend WithEvents txtInnprog As TextBox
    Friend WithEvents txtBakeProg As TextBox
    Friend WithEvents txtLumberjackLife As TextBox
    Friend WithEvents txtCarpenterLife As TextBox
    Friend WithEvents txtLittlegirlLife As TextBox
    Friend WithEvents txtMidladyLife As TextBox
    Friend WithEvents txtVillagechiefLife As TextBox
    Friend WithEvents txtInnkeeperLife As TextBox
    Friend WithEvents txtBakerLife As TextBox
    Friend WithEvents txtInnAttempt As TextBox
    Friend WithEvents txtBakeryAttempt As TextBox
    Friend WithEvents txtInteracRedHood As TextBox
    Friend WithEvents txtInteracHunter As TextBox
    Friend WithEvents txtInteracTraveler As TextBox
    Friend WithEvents txtInteracMidlady As TextBox
    Friend WithEvents txtInteracVillageChief As TextBox
    Friend WithEvents txtInteracInnkeeper As TextBox
    Friend WithEvents txtInteracBaker As TextBox
    Friend WithEvents txtNextStart As TextBox
    Friend WithEvents txtVillEntCounter As TextBox
    Friend WithEvents txtForestCounter As TextBox
    Friend WithEvents txtGameOver As TextBox
End Class
