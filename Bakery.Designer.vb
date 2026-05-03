<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmBakery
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmBakery))
        Me.picBakeryBG = New System.Windows.Forms.PictureBox()
        Me.cmdStatScreen = New System.Windows.Forms.Button()
        Me.cmdInventory = New System.Windows.Forms.Button()
        Me.grpStatScreen = New System.Windows.Forms.GroupBox()
        Me.lblStatusScreen = New System.Windows.Forms.Label()
        Me.lblLocation = New System.Windows.Forms.Label()
        Me.lblDay = New System.Windows.Forms.Label()
        Me.pbSanityBar = New System.Windows.Forms.ProgressBar()
        Me.pbHydrationBar = New System.Windows.Forms.ProgressBar()
        Me.pbHungerBar = New System.Windows.Forms.ProgressBar()
        Me.picSanity = New System.Windows.Forms.PictureBox()
        Me.pbHealthBar = New System.Windows.Forms.ProgressBar()
        Me.picHydration = New System.Windows.Forms.PictureBox()
        Me.picHunger = New System.Windows.Forms.PictureBox()
        Me.picHealth = New System.Windows.Forms.PictureBox()
        Me.lblPlayerName = New System.Windows.Forms.Label()
        Me.btnStatusClose = New System.Windows.Forms.Button()
        Me.grpInventory = New System.Windows.Forms.GroupBox()
        Me.picKnife = New System.Windows.Forms.PictureBox()
        Me.cmdSedative = New System.Windows.Forms.Button()
        Me.cmdWater = New System.Windows.Forms.Button()
        Me.cmdFood = New System.Windows.Forms.Button()
        Me.cmdFirstAid = New System.Windows.Forms.Button()
        Me.picCellarKey = New System.Windows.Forms.PictureBox()
        Me.picInnKey = New System.Windows.Forms.PictureBox()
        Me.picBackKey = New System.Windows.Forms.PictureBox()
        Me.picBlurredSedative = New System.Windows.Forms.PictureBox()
        Me.btnInventoryClose = New System.Windows.Forms.Button()
        Me.picBlurredCellarKey = New System.Windows.Forms.PictureBox()
        Me.picBlurredInnKey = New System.Windows.Forms.PictureBox()
        Me.picBluuredBackKey = New System.Windows.Forms.PictureBox()
        Me.picForestMap = New System.Windows.Forms.PictureBox()
        Me.picBlurredWater = New System.Windows.Forms.PictureBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.picBlurredFood = New System.Windows.Forms.PictureBox()
        Me.picBlurredFirstAid = New System.Windows.Forms.PictureBox()
        Me.btnNextStart = New System.Windows.Forms.Button()
        Me.grpBakeryDialog = New System.Windows.Forms.GroupBox()
        Me.btnKBaker = New System.Windows.Forms.Button()
        Me.btnNextBakeryInvestigate = New System.Windows.Forms.Button()
        Me.btnNextBaker = New System.Windows.Forms.Button()
        Me.lblStart4thLine = New System.Windows.Forms.Label()
        Me.lblStart3rdLine = New System.Windows.Forms.Label()
        Me.lblStart2ndLine = New System.Windows.Forms.Label()
        Me.lblStart1stLine = New System.Windows.Forms.Label()
        Me.lblSpeaker = New System.Windows.Forms.Label()
        Me.grpChoice = New System.Windows.Forms.GroupBox()
        Me.cmdKillBaker = New System.Windows.Forms.Button()
        Me.cmdBakeryInvestigate = New System.Windows.Forms.Button()
        Me.cmdBakeryExit = New System.Windows.Forms.Button()
        Me.cmdBakeryUpstairs = New System.Windows.Forms.Button()
        Me.cmdBackroom = New System.Windows.Forms.Button()
        Me.cmdBaker = New System.Windows.Forms.Button()
        Me.picBakerBG = New System.Windows.Forms.PictureBox()
        Me.tipFirstAid = New System.Windows.Forms.ToolTip(Me.components)
        Me.tipFood = New System.Windows.Forms.ToolTip(Me.components)
        Me.tipWater = New System.Windows.Forms.ToolTip(Me.components)
        Me.tipSedative = New System.Windows.Forms.ToolTip(Me.components)
        Me.tipBackroomKey = New System.Windows.Forms.ToolTip(Me.components)
        Me.tipInnKey = New System.Windows.Forms.ToolTip(Me.components)
        Me.tipCellarKey = New System.Windows.Forms.ToolTip(Me.components)
        Me.tipForestMap = New System.Windows.Forms.ToolTip(Me.components)
        Me.tipKnife = New System.Windows.Forms.ToolTip(Me.components)
        CType(Me.picBakeryBG, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpStatScreen.SuspendLayout()
        CType(Me.picSanity, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picHydration, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picHunger, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picHealth, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpInventory.SuspendLayout()
        CType(Me.picKnife, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picCellarKey, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picInnKey, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picBackKey, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picBlurredSedative, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picBlurredCellarKey, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picBlurredInnKey, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picBluuredBackKey, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picForestMap, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picBlurredWater, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picBlurredFood, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.picBlurredFirstAid, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpBakeryDialog.SuspendLayout()
        Me.grpChoice.SuspendLayout()
        CType(Me.picBakerBG, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'picBakeryBG
        '
        Me.picBakeryBG.BackgroundImage = CType(resources.GetObject("picBakeryBG.BackgroundImage"), System.Drawing.Image)
        Me.picBakeryBG.InitialImage = Nothing
        Me.picBakeryBG.Location = New System.Drawing.Point(-71, -62)
        Me.picBakeryBG.Name = "picBakeryBG"
        Me.picBakeryBG.Size = New System.Drawing.Size(943, 575)
        Me.picBakeryBG.TabIndex = 4
        Me.picBakeryBG.TabStop = False
        '
        'cmdStatScreen
        '
        Me.cmdStatScreen.BackgroundImage = CType(resources.GetObject("cmdStatScreen.BackgroundImage"), System.Drawing.Image)
        Me.cmdStatScreen.Location = New System.Drawing.Point(12, 12)
        Me.cmdStatScreen.Name = "cmdStatScreen"
        Me.cmdStatScreen.Size = New System.Drawing.Size(29, 24)
        Me.cmdStatScreen.TabIndex = 21
        Me.cmdStatScreen.UseVisualStyleBackColor = True
        '
        'cmdInventory
        '
        Me.cmdInventory.BackgroundImage = CType(resources.GetObject("cmdInventory.BackgroundImage"), System.Drawing.Image)
        Me.cmdInventory.Location = New System.Drawing.Point(12, 42)
        Me.cmdInventory.Name = "cmdInventory"
        Me.cmdInventory.Size = New System.Drawing.Size(29, 24)
        Me.cmdInventory.TabIndex = 22
        Me.cmdInventory.UseVisualStyleBackColor = True
        '
        'grpStatScreen
        '
        Me.grpStatScreen.BackgroundImage = CType(resources.GetObject("grpStatScreen.BackgroundImage"), System.Drawing.Image)
        Me.grpStatScreen.Controls.Add(Me.lblStatusScreen)
        Me.grpStatScreen.Controls.Add(Me.lblLocation)
        Me.grpStatScreen.Controls.Add(Me.lblDay)
        Me.grpStatScreen.Controls.Add(Me.pbSanityBar)
        Me.grpStatScreen.Controls.Add(Me.pbHydrationBar)
        Me.grpStatScreen.Controls.Add(Me.pbHungerBar)
        Me.grpStatScreen.Controls.Add(Me.picSanity)
        Me.grpStatScreen.Controls.Add(Me.pbHealthBar)
        Me.grpStatScreen.Controls.Add(Me.picHydration)
        Me.grpStatScreen.Controls.Add(Me.picHunger)
        Me.grpStatScreen.Controls.Add(Me.picHealth)
        Me.grpStatScreen.Controls.Add(Me.lblPlayerName)
        Me.grpStatScreen.Controls.Add(Me.btnStatusClose)
        Me.grpStatScreen.Location = New System.Drawing.Point(47, 12)
        Me.grpStatScreen.Name = "grpStatScreen"
        Me.grpStatScreen.Size = New System.Drawing.Size(278, 289)
        Me.grpStatScreen.TabIndex = 23
        Me.grpStatScreen.TabStop = False
        Me.grpStatScreen.Visible = False
        '
        'lblStatusScreen
        '
        Me.lblStatusScreen.AutoSize = True
        Me.lblStatusScreen.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.lblStatusScreen.Font = New System.Drawing.Font("Palatino Linotype", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStatusScreen.Location = New System.Drawing.Point(99, 16)
        Me.lblStatusScreen.Name = "lblStatusScreen"
        Me.lblStatusScreen.Size = New System.Drawing.Size(80, 17)
        Me.lblStatusScreen.TabIndex = 22
        Me.lblStatusScreen.Text = "Status Screen"
        '
        'lblLocation
        '
        Me.lblLocation.AutoSize = True
        Me.lblLocation.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.lblLocation.Font = New System.Drawing.Font("Palatino Linotype", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblLocation.Location = New System.Drawing.Point(29, 85)
        Me.lblLocation.Name = "lblLocation"
        Me.lblLocation.Size = New System.Drawing.Size(16, 17)
        Me.lblLocation.TabIndex = 21
        Me.lblLocation.Text = "--"
        '
        'lblDay
        '
        Me.lblDay.AutoSize = True
        Me.lblDay.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.lblDay.Font = New System.Drawing.Font("Palatino Linotype", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDay.Location = New System.Drawing.Point(29, 68)
        Me.lblDay.Name = "lblDay"
        Me.lblDay.Size = New System.Drawing.Size(16, 17)
        Me.lblDay.TabIndex = 20
        Me.lblDay.Text = "--"
        '
        'pbSanityBar
        '
        Me.pbSanityBar.Location = New System.Drawing.Point(68, 204)
        Me.pbSanityBar.Name = "pbSanityBar"
        Me.pbSanityBar.Size = New System.Drawing.Size(178, 27)
        Me.pbSanityBar.TabIndex = 19
        '
        'pbHydrationBar
        '
        Me.pbHydrationBar.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.pbHydrationBar.Location = New System.Drawing.Point(68, 171)
        Me.pbHydrationBar.Name = "pbHydrationBar"
        Me.pbHydrationBar.Size = New System.Drawing.Size(178, 27)
        Me.pbHydrationBar.TabIndex = 18
        '
        'pbHungerBar
        '
        Me.pbHungerBar.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.pbHungerBar.Location = New System.Drawing.Point(68, 138)
        Me.pbHungerBar.Name = "pbHungerBar"
        Me.pbHungerBar.Size = New System.Drawing.Size(178, 27)
        Me.pbHungerBar.TabIndex = 17
        '
        'picSanity
        '
        Me.picSanity.BackgroundImage = CType(resources.GetObject("picSanity.BackgroundImage"), System.Drawing.Image)
        Me.picSanity.Location = New System.Drawing.Point(32, 204)
        Me.picSanity.Name = "picSanity"
        Me.picSanity.Size = New System.Drawing.Size(30, 27)
        Me.picSanity.TabIndex = 16
        Me.picSanity.TabStop = False
        '
        'pbHealthBar
        '
        Me.pbHealthBar.ForeColor = System.Drawing.Color.Red
        Me.pbHealthBar.Location = New System.Drawing.Point(68, 105)
        Me.pbHealthBar.Name = "pbHealthBar"
        Me.pbHealthBar.Size = New System.Drawing.Size(178, 27)
        Me.pbHealthBar.TabIndex = 15
        '
        'picHydration
        '
        Me.picHydration.BackgroundImage = CType(resources.GetObject("picHydration.BackgroundImage"), System.Drawing.Image)
        Me.picHydration.Location = New System.Drawing.Point(32, 171)
        Me.picHydration.Name = "picHydration"
        Me.picHydration.Size = New System.Drawing.Size(30, 27)
        Me.picHydration.TabIndex = 14
        Me.picHydration.TabStop = False
        '
        'picHunger
        '
        Me.picHunger.BackgroundImage = CType(resources.GetObject("picHunger.BackgroundImage"), System.Drawing.Image)
        Me.picHunger.Location = New System.Drawing.Point(32, 138)
        Me.picHunger.Name = "picHunger"
        Me.picHunger.Size = New System.Drawing.Size(30, 27)
        Me.picHunger.TabIndex = 13
        Me.picHunger.TabStop = False
        '
        'picHealth
        '
        Me.picHealth.BackgroundImage = CType(resources.GetObject("picHealth.BackgroundImage"), System.Drawing.Image)
        Me.picHealth.Location = New System.Drawing.Point(32, 105)
        Me.picHealth.Name = "picHealth"
        Me.picHealth.Size = New System.Drawing.Size(30, 27)
        Me.picHealth.TabIndex = 12
        Me.picHealth.TabStop = False
        '
        'lblPlayerName
        '
        Me.lblPlayerName.AutoSize = True
        Me.lblPlayerName.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.lblPlayerName.Font = New System.Drawing.Font("Palatino Linotype", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPlayerName.Location = New System.Drawing.Point(29, 51)
        Me.lblPlayerName.Name = "lblPlayerName"
        Me.lblPlayerName.Size = New System.Drawing.Size(16, 17)
        Me.lblPlayerName.TabIndex = 11
        Me.lblPlayerName.Text = "--"
        '
        'btnStatusClose
        '
        Me.btnStatusClose.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.btnStatusClose.BackgroundImage = CType(resources.GetObject("btnStatusClose.BackgroundImage"), System.Drawing.Image)
        Me.btnStatusClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.btnStatusClose.Location = New System.Drawing.Point(113, 248)
        Me.btnStatusClose.Name = "btnStatusClose"
        Me.btnStatusClose.Size = New System.Drawing.Size(52, 30)
        Me.btnStatusClose.TabIndex = 0
        Me.btnStatusClose.UseVisualStyleBackColor = False
        '
        'grpInventory
        '
        Me.grpInventory.BackgroundImage = CType(resources.GetObject("grpInventory.BackgroundImage"), System.Drawing.Image)
        Me.grpInventory.Controls.Add(Me.picKnife)
        Me.grpInventory.Controls.Add(Me.cmdSedative)
        Me.grpInventory.Controls.Add(Me.cmdWater)
        Me.grpInventory.Controls.Add(Me.cmdFood)
        Me.grpInventory.Controls.Add(Me.cmdFirstAid)
        Me.grpInventory.Controls.Add(Me.picCellarKey)
        Me.grpInventory.Controls.Add(Me.picInnKey)
        Me.grpInventory.Controls.Add(Me.picBackKey)
        Me.grpInventory.Controls.Add(Me.picBlurredSedative)
        Me.grpInventory.Controls.Add(Me.btnInventoryClose)
        Me.grpInventory.Controls.Add(Me.picBlurredCellarKey)
        Me.grpInventory.Controls.Add(Me.picBlurredInnKey)
        Me.grpInventory.Controls.Add(Me.picBluuredBackKey)
        Me.grpInventory.Controls.Add(Me.picForestMap)
        Me.grpInventory.Controls.Add(Me.picBlurredWater)
        Me.grpInventory.Controls.Add(Me.Label1)
        Me.grpInventory.Controls.Add(Me.picBlurredFood)
        Me.grpInventory.Controls.Add(Me.picBlurredFirstAid)
        Me.grpInventory.Location = New System.Drawing.Point(47, 12)
        Me.grpInventory.Name = "grpInventory"
        Me.grpInventory.Size = New System.Drawing.Size(556, 268)
        Me.grpInventory.TabIndex = 24
        Me.grpInventory.TabStop = False
        Me.grpInventory.Visible = False
        '
        'picKnife
        '
        Me.picKnife.BackgroundImage = CType(resources.GetObject("picKnife.BackgroundImage"), System.Drawing.Image)
        Me.picKnife.Location = New System.Drawing.Point(284, 150)
        Me.picKnife.Name = "picKnife"
        Me.picKnife.Size = New System.Drawing.Size(209, 24)
        Me.picKnife.TabIndex = 41
        Me.picKnife.TabStop = False
        Me.picKnife.Visible = False
        '
        'cmdSedative
        '
        Me.cmdSedative.BackgroundImage = CType(resources.GetObject("cmdSedative.BackgroundImage"), System.Drawing.Image)
        Me.cmdSedative.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.cmdSedative.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmdSedative.Location = New System.Drawing.Point(51, 150)
        Me.cmdSedative.Name = "cmdSedative"
        Me.cmdSedative.Size = New System.Drawing.Size(209, 24)
        Me.cmdSedative.TabIndex = 40
        Me.cmdSedative.Text = "Sedative"
        Me.cmdSedative.UseVisualStyleBackColor = True
        Me.cmdSedative.Visible = False
        '
        'cmdWater
        '
        Me.cmdWater.BackgroundImage = CType(resources.GetObject("cmdWater.BackgroundImage"), System.Drawing.Image)
        Me.cmdWater.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.cmdWater.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmdWater.Location = New System.Drawing.Point(51, 120)
        Me.cmdWater.Name = "cmdWater"
        Me.cmdWater.Size = New System.Drawing.Size(209, 24)
        Me.cmdWater.TabIndex = 39
        Me.cmdWater.Text = "Water"
        Me.cmdWater.UseVisualStyleBackColor = True
        Me.cmdWater.Visible = False
        '
        'cmdFood
        '
        Me.cmdFood.BackgroundImage = CType(resources.GetObject("cmdFood.BackgroundImage"), System.Drawing.Image)
        Me.cmdFood.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.cmdFood.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmdFood.Location = New System.Drawing.Point(51, 85)
        Me.cmdFood.Name = "cmdFood"
        Me.cmdFood.Size = New System.Drawing.Size(209, 24)
        Me.cmdFood.TabIndex = 38
        Me.cmdFood.Text = "Food"
        Me.cmdFood.UseVisualStyleBackColor = True
        Me.cmdFood.Visible = False
        '
        'cmdFirstAid
        '
        Me.cmdFirstAid.BackgroundImage = CType(resources.GetObject("cmdFirstAid.BackgroundImage"), System.Drawing.Image)
        Me.cmdFirstAid.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.cmdFirstAid.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmdFirstAid.Location = New System.Drawing.Point(51, 49)
        Me.cmdFirstAid.Name = "cmdFirstAid"
        Me.cmdFirstAid.Size = New System.Drawing.Size(209, 24)
        Me.cmdFirstAid.TabIndex = 37
        Me.cmdFirstAid.Text = "First Aid"
        Me.cmdFirstAid.UseVisualStyleBackColor = True
        Me.cmdFirstAid.Visible = False
        '
        'picCellarKey
        '
        Me.picCellarKey.BackgroundImage = CType(resources.GetObject("picCellarKey.BackgroundImage"), System.Drawing.Image)
        Me.picCellarKey.Location = New System.Drawing.Point(284, 120)
        Me.picCellarKey.Name = "picCellarKey"
        Me.picCellarKey.Size = New System.Drawing.Size(209, 24)
        Me.picCellarKey.TabIndex = 36
        Me.picCellarKey.TabStop = False
        Me.picCellarKey.Visible = False
        '
        'picInnKey
        '
        Me.picInnKey.BackgroundImage = CType(resources.GetObject("picInnKey.BackgroundImage"), System.Drawing.Image)
        Me.picInnKey.Location = New System.Drawing.Point(284, 85)
        Me.picInnKey.Name = "picInnKey"
        Me.picInnKey.Size = New System.Drawing.Size(209, 24)
        Me.picInnKey.TabIndex = 35
        Me.picInnKey.TabStop = False
        Me.picInnKey.Visible = False
        '
        'picBackKey
        '
        Me.picBackKey.BackgroundImage = CType(resources.GetObject("picBackKey.BackgroundImage"), System.Drawing.Image)
        Me.picBackKey.Location = New System.Drawing.Point(284, 50)
        Me.picBackKey.Name = "picBackKey"
        Me.picBackKey.Size = New System.Drawing.Size(209, 24)
        Me.picBackKey.TabIndex = 34
        Me.picBackKey.TabStop = False
        Me.picBackKey.Visible = False
        '
        'picBlurredSedative
        '
        Me.picBlurredSedative.BackgroundImage = CType(resources.GetObject("picBlurredSedative.BackgroundImage"), System.Drawing.Image)
        Me.picBlurredSedative.Location = New System.Drawing.Point(51, 150)
        Me.picBlurredSedative.Name = "picBlurredSedative"
        Me.picBlurredSedative.Size = New System.Drawing.Size(209, 24)
        Me.picBlurredSedative.TabIndex = 29
        Me.picBlurredSedative.TabStop = False
        '
        'btnInventoryClose
        '
        Me.btnInventoryClose.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.btnInventoryClose.BackgroundImage = CType(resources.GetObject("btnInventoryClose.BackgroundImage"), System.Drawing.Image)
        Me.btnInventoryClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.btnInventoryClose.Location = New System.Drawing.Point(250, 223)
        Me.btnInventoryClose.Name = "btnInventoryClose"
        Me.btnInventoryClose.Size = New System.Drawing.Size(52, 30)
        Me.btnInventoryClose.TabIndex = 23
        Me.btnInventoryClose.UseVisualStyleBackColor = False
        '
        'picBlurredCellarKey
        '
        Me.picBlurredCellarKey.BackgroundImage = CType(resources.GetObject("picBlurredCellarKey.BackgroundImage"), System.Drawing.Image)
        Me.picBlurredCellarKey.Location = New System.Drawing.Point(284, 120)
        Me.picBlurredCellarKey.Name = "picBlurredCellarKey"
        Me.picBlurredCellarKey.Size = New System.Drawing.Size(209, 24)
        Me.picBlurredCellarKey.TabIndex = 28
        Me.picBlurredCellarKey.TabStop = False
        '
        'picBlurredInnKey
        '
        Me.picBlurredInnKey.BackgroundImage = CType(resources.GetObject("picBlurredInnKey.BackgroundImage"), System.Drawing.Image)
        Me.picBlurredInnKey.Location = New System.Drawing.Point(284, 85)
        Me.picBlurredInnKey.Name = "picBlurredInnKey"
        Me.picBlurredInnKey.Size = New System.Drawing.Size(209, 24)
        Me.picBlurredInnKey.TabIndex = 27
        Me.picBlurredInnKey.TabStop = False
        '
        'picBluuredBackKey
        '
        Me.picBluuredBackKey.BackgroundImage = CType(resources.GetObject("picBluuredBackKey.BackgroundImage"), System.Drawing.Image)
        Me.picBluuredBackKey.Location = New System.Drawing.Point(284, 51)
        Me.picBluuredBackKey.Name = "picBluuredBackKey"
        Me.picBluuredBackKey.Size = New System.Drawing.Size(209, 24)
        Me.picBluuredBackKey.TabIndex = 26
        Me.picBluuredBackKey.TabStop = False
        '
        'picForestMap
        '
        Me.picForestMap.BackgroundImage = CType(resources.GetObject("picForestMap.BackgroundImage"), System.Drawing.Image)
        Me.picForestMap.Location = New System.Drawing.Point(284, 180)
        Me.picForestMap.Name = "picForestMap"
        Me.picForestMap.Size = New System.Drawing.Size(209, 24)
        Me.picForestMap.TabIndex = 25
        Me.picForestMap.TabStop = False
        Me.picForestMap.Visible = False
        '
        'picBlurredWater
        '
        Me.picBlurredWater.BackgroundImage = CType(resources.GetObject("picBlurredWater.BackgroundImage"), System.Drawing.Image)
        Me.picBlurredWater.Location = New System.Drawing.Point(51, 120)
        Me.picBlurredWater.Name = "picBlurredWater"
        Me.picBlurredWater.Size = New System.Drawing.Size(209, 24)
        Me.picBlurredWater.TabIndex = 24
        Me.picBlurredWater.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Label1.Font = New System.Drawing.Font("Palatino Linotype", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(247, 16)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(63, 17)
        Me.Label1.TabIndex = 23
        Me.Label1.Text = "Inventory"
        '
        'picBlurredFood
        '
        Me.picBlurredFood.BackgroundImage = CType(resources.GetObject("picBlurredFood.BackgroundImage"), System.Drawing.Image)
        Me.picBlurredFood.Location = New System.Drawing.Point(51, 85)
        Me.picBlurredFood.Name = "picBlurredFood"
        Me.picBlurredFood.Size = New System.Drawing.Size(209, 24)
        Me.picBlurredFood.TabIndex = 1
        Me.picBlurredFood.TabStop = False
        '
        'picBlurredFirstAid
        '
        Me.picBlurredFirstAid.BackgroundImage = CType(resources.GetObject("picBlurredFirstAid.BackgroundImage"), System.Drawing.Image)
        Me.picBlurredFirstAid.Location = New System.Drawing.Point(51, 50)
        Me.picBlurredFirstAid.Name = "picBlurredFirstAid"
        Me.picBlurredFirstAid.Size = New System.Drawing.Size(209, 24)
        Me.picBlurredFirstAid.TabIndex = 0
        Me.picBlurredFirstAid.TabStop = False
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
        Me.btnNextStart.TabIndex = 42
        Me.btnNextStart.Text = "&Next"
        Me.btnNextStart.UseVisualStyleBackColor = False
        '
        'grpBakeryDialog
        '
        Me.grpBakeryDialog.BackgroundImage = CType(resources.GetObject("grpBakeryDialog.BackgroundImage"), System.Drawing.Image)
        Me.grpBakeryDialog.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.grpBakeryDialog.Controls.Add(Me.btnKBaker)
        Me.grpBakeryDialog.Controls.Add(Me.btnNextBakeryInvestigate)
        Me.grpBakeryDialog.Controls.Add(Me.btnNextBaker)
        Me.grpBakeryDialog.Controls.Add(Me.lblStart4thLine)
        Me.grpBakeryDialog.Controls.Add(Me.lblStart3rdLine)
        Me.grpBakeryDialog.Controls.Add(Me.lblStart2ndLine)
        Me.grpBakeryDialog.Controls.Add(Me.lblStart1stLine)
        Me.grpBakeryDialog.Controls.Add(Me.lblSpeaker)
        Me.grpBakeryDialog.Location = New System.Drawing.Point(69, 344)
        Me.grpBakeryDialog.Name = "grpBakeryDialog"
        Me.grpBakeryDialog.Size = New System.Drawing.Size(659, 107)
        Me.grpBakeryDialog.TabIndex = 43
        Me.grpBakeryDialog.TabStop = False
        Me.grpBakeryDialog.Visible = False
        '
        'btnKBaker
        '
        Me.btnKBaker.BackColor = System.Drawing.Color.Black
        Me.btnKBaker.BackgroundImage = CType(resources.GetObject("btnKBaker.BackgroundImage"), System.Drawing.Image)
        Me.btnKBaker.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.btnKBaker.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnKBaker.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnKBaker.Location = New System.Drawing.Point(546, 71)
        Me.btnKBaker.Name = "btnKBaker"
        Me.btnKBaker.Size = New System.Drawing.Size(75, 23)
        Me.btnKBaker.TabIndex = 46
        Me.btnKBaker.Text = "&Next"
        Me.btnKBaker.UseVisualStyleBackColor = False
        '
        'btnNextBakeryInvestigate
        '
        Me.btnNextBakeryInvestigate.BackColor = System.Drawing.Color.Black
        Me.btnNextBakeryInvestigate.BackgroundImage = CType(resources.GetObject("btnNextBakeryInvestigate.BackgroundImage"), System.Drawing.Image)
        Me.btnNextBakeryInvestigate.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.btnNextBakeryInvestigate.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnNextBakeryInvestigate.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnNextBakeryInvestigate.Location = New System.Drawing.Point(546, 70)
        Me.btnNextBakeryInvestigate.Name = "btnNextBakeryInvestigate"
        Me.btnNextBakeryInvestigate.Size = New System.Drawing.Size(75, 23)
        Me.btnNextBakeryInvestigate.TabIndex = 26
        Me.btnNextBakeryInvestigate.Text = "&Next"
        Me.btnNextBakeryInvestigate.UseVisualStyleBackColor = False
        '
        'btnNextBaker
        '
        Me.btnNextBaker.BackColor = System.Drawing.Color.Black
        Me.btnNextBaker.BackgroundImage = CType(resources.GetObject("btnNextBaker.BackgroundImage"), System.Drawing.Image)
        Me.btnNextBaker.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.btnNextBaker.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnNextBaker.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.btnNextBaker.Location = New System.Drawing.Point(546, 71)
        Me.btnNextBaker.Name = "btnNextBaker"
        Me.btnNextBaker.Size = New System.Drawing.Size(75, 23)
        Me.btnNextBaker.TabIndex = 25
        Me.btnNextBaker.Text = "&Next"
        Me.btnNextBaker.UseVisualStyleBackColor = False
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
        'grpChoice
        '
        Me.grpChoice.BackgroundImage = CType(resources.GetObject("grpChoice.BackgroundImage"), System.Drawing.Image)
        Me.grpChoice.Controls.Add(Me.cmdKillBaker)
        Me.grpChoice.Controls.Add(Me.cmdBakeryInvestigate)
        Me.grpChoice.Controls.Add(Me.cmdBakeryExit)
        Me.grpChoice.Controls.Add(Me.cmdBakeryUpstairs)
        Me.grpChoice.Controls.Add(Me.cmdBackroom)
        Me.grpChoice.Controls.Add(Me.cmdBaker)
        Me.grpChoice.Location = New System.Drawing.Point(513, 45)
        Me.grpChoice.Name = "grpChoice"
        Me.grpChoice.Size = New System.Drawing.Size(217, 273)
        Me.grpChoice.TabIndex = 44
        Me.grpChoice.TabStop = False
        Me.grpChoice.Visible = False
        '
        'cmdKillBaker
        '
        Me.cmdKillBaker.BackColor = System.Drawing.Color.Black
        Me.cmdKillBaker.BackgroundImage = CType(resources.GetObject("cmdKillBaker.BackgroundImage"), System.Drawing.Image)
        Me.cmdKillBaker.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.cmdKillBaker.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.cmdKillBaker.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.cmdKillBaker.Location = New System.Drawing.Point(163, 10)
        Me.cmdKillBaker.Name = "cmdKillBaker"
        Me.cmdKillBaker.Size = New System.Drawing.Size(33, 23)
        Me.cmdKillBaker.TabIndex = 20
        Me.cmdKillBaker.Text = "&Kill Baker"
        Me.cmdKillBaker.UseVisualStyleBackColor = False
        Me.cmdKillBaker.Visible = False
        '
        'cmdBakeryInvestigate
        '
        Me.cmdBakeryInvestigate.BackColor = System.Drawing.Color.Black
        Me.cmdBakeryInvestigate.BackgroundImage = CType(resources.GetObject("cmdBakeryInvestigate.BackgroundImage"), System.Drawing.Image)
        Me.cmdBakeryInvestigate.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.cmdBakeryInvestigate.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.cmdBakeryInvestigate.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.cmdBakeryInvestigate.Location = New System.Drawing.Point(51, 130)
        Me.cmdBakeryInvestigate.Name = "cmdBakeryInvestigate"
        Me.cmdBakeryInvestigate.Size = New System.Drawing.Size(115, 23)
        Me.cmdBakeryInvestigate.TabIndex = 19
        Me.cmdBakeryInvestigate.Text = "&Look around"
        Me.cmdBakeryInvestigate.UseVisualStyleBackColor = False
        Me.cmdBakeryInvestigate.Visible = False
        '
        'cmdBakeryExit
        '
        Me.cmdBakeryExit.BackColor = System.Drawing.Color.Black
        Me.cmdBakeryExit.BackgroundImage = CType(resources.GetObject("cmdBakeryExit.BackgroundImage"), System.Drawing.Image)
        Me.cmdBakeryExit.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.cmdBakeryExit.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.cmdBakeryExit.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.cmdBakeryExit.Location = New System.Drawing.Point(51, 170)
        Me.cmdBakeryExit.Name = "cmdBakeryExit"
        Me.cmdBakeryExit.Size = New System.Drawing.Size(115, 23)
        Me.cmdBakeryExit.TabIndex = 17
        Me.cmdBakeryExit.Text = "E&xit Bakery"
        Me.cmdBakeryExit.UseVisualStyleBackColor = False
        '
        'cmdBakeryUpstairs
        '
        Me.cmdBakeryUpstairs.BackColor = System.Drawing.Color.Black
        Me.cmdBakeryUpstairs.BackgroundImage = CType(resources.GetObject("cmdBakeryUpstairs.BackgroundImage"), System.Drawing.Image)
        Me.cmdBakeryUpstairs.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.cmdBakeryUpstairs.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.cmdBakeryUpstairs.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.cmdBakeryUpstairs.Location = New System.Drawing.Point(51, 90)
        Me.cmdBakeryUpstairs.Name = "cmdBakeryUpstairs"
        Me.cmdBakeryUpstairs.Size = New System.Drawing.Size(115, 23)
        Me.cmdBakeryUpstairs.TabIndex = 16
        Me.cmdBakeryUpstairs.Text = "Go &Upstairs"
        Me.cmdBakeryUpstairs.UseVisualStyleBackColor = False
        '
        'cmdBackroom
        '
        Me.cmdBackroom.BackColor = System.Drawing.Color.Black
        Me.cmdBackroom.BackgroundImage = CType(resources.GetObject("cmdBackroom.BackgroundImage"), System.Drawing.Image)
        Me.cmdBackroom.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.cmdBackroom.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.cmdBackroom.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.cmdBackroom.Location = New System.Drawing.Point(51, 50)
        Me.cmdBackroom.Name = "cmdBackroom"
        Me.cmdBackroom.Size = New System.Drawing.Size(115, 23)
        Me.cmdBackroom.TabIndex = 15
        Me.cmdBackroom.Text = "Enter &Backrooms"
        Me.cmdBackroom.UseVisualStyleBackColor = False
        '
        'cmdBaker
        '
        Me.cmdBaker.BackColor = System.Drawing.Color.Black
        Me.cmdBaker.BackgroundImage = CType(resources.GetObject("cmdBaker.BackgroundImage"), System.Drawing.Image)
        Me.cmdBaker.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.cmdBaker.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.cmdBaker.ImageAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.cmdBaker.Location = New System.Drawing.Point(51, 10)
        Me.cmdBaker.Name = "cmdBaker"
        Me.cmdBaker.Size = New System.Drawing.Size(115, 23)
        Me.cmdBaker.TabIndex = 12
        Me.cmdBaker.Text = "&Baker"
        Me.cmdBaker.UseVisualStyleBackColor = False
        Me.cmdBaker.Visible = False
        '
        'picBakerBG
        '
        Me.picBakerBG.BackgroundImage = CType(resources.GetObject("picBakerBG.BackgroundImage"), System.Drawing.Image)
        Me.picBakerBG.InitialImage = Nothing
        Me.picBakerBG.Location = New System.Drawing.Point(-71, -62)
        Me.picBakerBG.Name = "picBakerBG"
        Me.picBakerBG.Size = New System.Drawing.Size(943, 575)
        Me.picBakerBG.TabIndex = 45
        Me.picBakerBG.TabStop = False
        Me.picBakerBG.Visible = False
        '
        'tipFirstAid
        '
        Me.tipFirstAid.ToolTipTitle = "Restores Health by 30 if it's not full"
        '
        'tipFood
        '
        Me.tipFood.ToolTipTitle = "Restores Hunger by 30 if it's not full"
        '
        'tipWater
        '
        Me.tipWater.ToolTipTitle = "Restores Hydration by 30 if it's not full"
        '
        'tipSedative
        '
        Me.tipSedative.ToolTipTitle = "Restores Sanity by 30 if it's not full"
        '
        'tipBackroomKey
        '
        Me.tipBackroomKey.ToolTipTitle = "Backrooms Key"
        '
        'tipInnKey
        '
        Me.tipInnKey.ToolTipTitle = "Inn Key"
        '
        'tipCellarKey
        '
        Me.tipCellarKey.ToolTipTitle = "Cellar Key"
        '
        'tipForestMap
        '
        Me.tipForestMap.ToolTipTitle = "A map"
        '
        'tipKnife
        '
        Me.tipKnife.ToolTipTitle = "A map"
        '
        'frmBakery
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.grpInventory)
        Me.Controls.Add(Me.grpStatScreen)
        Me.Controls.Add(Me.grpChoice)
        Me.Controls.Add(Me.grpBakeryDialog)
        Me.Controls.Add(Me.btnNextStart)
        Me.Controls.Add(Me.cmdInventory)
        Me.Controls.Add(Me.cmdStatScreen)
        Me.Controls.Add(Me.picBakeryBG)
        Me.Controls.Add(Me.picBakerBG)
        Me.Name = "frmBakery"
        Me.Text = "Bakery"
        CType(Me.picBakeryBG, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpStatScreen.ResumeLayout(False)
        Me.grpStatScreen.PerformLayout()
        CType(Me.picSanity, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picHydration, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picHunger, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picHealth, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpInventory.ResumeLayout(False)
        Me.grpInventory.PerformLayout()
        CType(Me.picKnife, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picCellarKey, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picInnKey, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picBackKey, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picBlurredSedative, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picBlurredCellarKey, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picBlurredInnKey, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picBluuredBackKey, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picForestMap, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picBlurredWater, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picBlurredFood, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.picBlurredFirstAid, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpBakeryDialog.ResumeLayout(False)
        Me.grpBakeryDialog.PerformLayout()
        Me.grpChoice.ResumeLayout(False)
        CType(Me.picBakerBG, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents picBakeryBG As PictureBox
    Friend WithEvents cmdStatScreen As Button
    Friend WithEvents cmdInventory As Button
    Friend WithEvents grpStatScreen As GroupBox
    Friend WithEvents lblStatusScreen As Label
    Friend WithEvents lblLocation As Label
    Friend WithEvents lblDay As Label
    Friend WithEvents pbSanityBar As ProgressBar
    Friend WithEvents pbHydrationBar As ProgressBar
    Friend WithEvents pbHungerBar As ProgressBar
    Friend WithEvents picSanity As PictureBox
    Friend WithEvents pbHealthBar As ProgressBar
    Friend WithEvents picHydration As PictureBox
    Friend WithEvents picHunger As PictureBox
    Friend WithEvents picHealth As PictureBox
    Friend WithEvents lblPlayerName As Label
    Friend WithEvents btnStatusClose As Button
    Friend WithEvents grpInventory As GroupBox
    Friend WithEvents picKnife As PictureBox
    Friend WithEvents cmdSedative As Button
    Friend WithEvents cmdWater As Button
    Friend WithEvents cmdFood As Button
    Friend WithEvents cmdFirstAid As Button
    Friend WithEvents picCellarKey As PictureBox
    Friend WithEvents picInnKey As PictureBox
    Friend WithEvents picBackKey As PictureBox
    Friend WithEvents picBlurredSedative As PictureBox
    Friend WithEvents btnInventoryClose As Button
    Friend WithEvents picBlurredCellarKey As PictureBox
    Friend WithEvents picBlurredInnKey As PictureBox
    Friend WithEvents picBluuredBackKey As PictureBox
    Friend WithEvents picForestMap As PictureBox
    Friend WithEvents picBlurredWater As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents picBlurredFood As PictureBox
    Friend WithEvents picBlurredFirstAid As PictureBox
    Friend WithEvents btnNextStart As Button
    Friend WithEvents grpBakeryDialog As GroupBox
    Friend WithEvents lblStart4thLine As Label
    Friend WithEvents lblStart3rdLine As Label
    Friend WithEvents lblStart2ndLine As Label
    Friend WithEvents lblStart1stLine As Label
    Friend WithEvents lblSpeaker As Label
    Friend WithEvents grpChoice As GroupBox
    Friend WithEvents cmdBakeryInvestigate As Button
    Friend WithEvents cmdBakeryExit As Button
    Friend WithEvents cmdBakeryUpstairs As Button
    Friend WithEvents cmdBackroom As Button
    Friend WithEvents cmdBaker As Button
    Friend WithEvents btnNextBaker As Button
    Friend WithEvents picBakerBG As PictureBox
    Friend WithEvents btnNextBakeryInvestigate As Button
    Friend WithEvents tipFirstAid As ToolTip
    Friend WithEvents tipFood As ToolTip
    Friend WithEvents tipWater As ToolTip
    Friend WithEvents tipSedative As ToolTip
    Friend WithEvents tipBackroomKey As ToolTip
    Friend WithEvents tipInnKey As ToolTip
    Friend WithEvents tipCellarKey As ToolTip
    Friend WithEvents tipForestMap As ToolTip
    Friend WithEvents tipKnife As ToolTip
    Friend WithEvents cmdKillBaker As Button
    Friend WithEvents btnKBaker As Button
End Class
