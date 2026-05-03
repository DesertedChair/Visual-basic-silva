Imports System.Reflection

Public Class frmPlaza

    Dim Counter As Integer = 0
    Private Sub frmPlaza_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Counter = 0
        If frmGame_Start.txtNight.Text = 0 Then
            picPlazaBG.Show()
            picPlazaNightBG.Hide()
        End If
        If frmGame_Start.txtNight.Text = 1 Then
            picPlazaNightBG.Show()
            picPlazaBG.Hide()
        End If
        If Counter = 0 Then
            grpChoice.Hide()
        End If
        If frmGame_Start.txtBakerLife.Text = 0 And frmGame_Start.txtSanity.Text <= 30 Or frmGame_Start.txtInnkeeperLife.Text = 0 And frmGame_Start.txtSanity.Text <= 30 Then
            cmdKill.Show()
            btnKill.Show()
        End If
        If frmGame_Start.txtBakerLife.Text > 0 And frmGame_Start.txtInnkeeperLife.Text > 0 Or frmGame_Start.txtMidladyLife.Text > 1 Then
            cmdKill.Hide()
            btnKill.Hide()
        End If
    End Sub

    Private Sub btnNextStart_Click(sender As Object, e As EventArgs) Handles btnNextStart.Click
        Counter += 1
        If Counter = 1 Then
            RandomNumber = RandomValue.Next(1, 11)
            grpChoice.Hide()
        End If

        If RandomNumber = 1 And frmGame_Start.txtNight.Text = 1 Then
            frmRandom_Event_1.Show()
            Me.Close()
        ElseIf RandomNumber = 2 And frmGame_Start.txtNight.Text = 1 Then
            frmRandom_Event_2.Show()
            Me.Close()
        ElseIf RandomNumber = 3 And frmGame_Start.txtNight.Text = 1 Then
            frmRandom_Event_3.Show()
            Me.Close()
        ElseIf RandomNumber = 4 And frmGame_Start.txtNight.Text = 0 Then
            frmRandom_Event_4.Show()
            Me.Close()
        ElseIf RandomNumber = 5 And frmGame_Start.txtNight.Text = 0 Then
            frmRandom_Event_5.Show()
            Me.Close()
        Else
            If Counter = 1 Then
                grpChoice.Show()
            End If

            If frmGame_Start.txtNight.Text = 0 And frmGame_Start.txtMidladyLife.Text > 0 Then
                cmdMiddleLady.Show()
            End If
            If frmGame_Start.txtNight.Text = 0 And frmGame_Start.txtDay.Text < 7 Then
                cmdTraveler.Show()
            End If
            If frmGame_Start.txtNight.Text = 0 And frmGame_Start.txtDay.Text > 2 And frmGame_Start.txtCarpenterLife.Text > 0 Then
                cmdCarpenter.Show()
            End If
            If frmGame_Start.txtNight.Text = 0 And frmGame_Start.txtDay.Text > 3 And frmGame_Start.txtLumberjackLife.Text > 0 Then
                cmdLumberjack.Show()
            End If

            If frmGame_Start.txtNight.Text = 1 Then
                cmdMiddleLady.Hide()
            End If
            If frmGame_Start.txtNight.Text = 1 Or frmGame_Start.txtDay.Text >= 7 Then
                cmdTraveler.Hide()
            End If
            If frmGame_Start.txtNight.Text = 1 Or frmGame_Start.txtDay.Text < 2 Then
                cmdCarpenter.Hide()
            End If
            If frmGame_Start.txtNight.Text = 1 Or frmGame_Start.txtDay.Text < 3 Then
                cmdLumberjack.Hide()
            End If

            If frmGame_Start.txtNight.Text = 0 And frmGame_Start.txtMidladyLife.Text > 0 And frmGame_Start.txtCarpenterLife.Text > 0 And frmGame_Start.txtLumberjackLife.Text > 0 And frmGame_Start.txtBakerLife.Text > 0 And frmGame_Start.txtInnkeeperLife.Text > 0 Then
                cmdPlazaInvestigate.Show()
            End If
            If frmGame_Start.txtNight.Text = 1 Or frmGame_Start.txtMidladyLife.Text = 0 Or frmGame_Start.txtCarpenterLife.Text = 0 Or frmGame_Start.txtLumberjackLife.Text = 0 Or frmGame_Start.txtBakerLife.Text = 0 Or frmGame_Start.txtInnkeeperLife.Text = 0 Then
            End If
        End If

    End Sub

    Private Sub cmdStatScreen_Click(sender As Object, e As EventArgs) Handles cmdStatScreen.Click
        grpStatScreen.Show()
        grpInventory.Hide()

        lblPlayerName.Text = "Name: " + frmGame_Start.txtName.Text
        pbHealthBar.Value = frmGame_Start.txtHealth.Text
        pbHungerBar.Value = frmGame_Start.txtHunger.Text
        pbHydrationBar.Value = frmGame_Start.txtHydration.Text
        pbSanityBar.Value = frmGame_Start.txtSanity.Text

        Dim Time As Integer
        Time = frmGame_Start.txtTime.Text
        Dim Night As Integer
        Night = frmGame_Start.txtNight.Text

        If Time = 0 Then
            lblDay.Text = "Day " + frmGame_Start.txtDay.Text + " - Morning"
        End If
        If Time = 1 Then
            lblDay.Text = "Day " + frmGame_Start.txtDay.Text + " - Afternoon"
        End If
        If Time = 2 Then
            lblDay.Text = "Day " + frmGame_Start.txtDay.Text + " - Evening"
        End If
        If Time >= 3 Then
            lblDay.Text = "Day " + frmGame_Start.txtDay.Text + " - Night"
        End If

        lblLocation.Text = "Location: Village Plaza"
    End Sub

    Private Sub cmdInventory_Click(sender As Object, e As EventArgs) Handles cmdInventory.Click
        grpInventory.Show()
        grpStatScreen.Hide()

        If frmGame_Start.txtFirstAid.Text >= 1 Then
            cmdFirstAid.Show()
            cmdFirstAid.Text = "First Aid (" + frmGame_Start.txtFirstAid.Text + ")"
        End If
        If frmGame_Start.txtFirstAid.Text < 1 Then
            cmdFirstAid.Hide()
        End If

        If frmGame_Start.txtFood.Text >= 1 Then
            cmdFood.Show()
            cmdFood.Text = "Food    (" + frmGame_Start.txtFood.Text + ")"
        End If
        If frmGame_Start.txtFood.Text < 1 Then
            cmdFood.Hide()
        End If

        If frmGame_Start.txtWater.Text >= 1 Then
            cmdWater.Show()
            cmdWater.Text = "Water   (" + frmGame_Start.txtWater.Text + ")"
        End If
        If frmGame_Start.txtWater.Text < 1 Then
            cmdWater.Hide()
        End If

        If frmGame_Start.txtSedative.Text >= 1 Then
            cmdSedative.Show()
            cmdSedative.Text = "Sedative (" + frmGame_Start.txtSedative.Text + ")"
        End If
        If frmGame_Start.txtSedative.Text < 1 Then
            cmdSedative.Hide()
        End If

        If frmGame_Start.txtBackKey.Text >= 1 Then
            picBackKey.Show()
        End If
        If frmGame_Start.txtInnKey.Text >= 1 Then
            picInnKey.Show()
        End If
        If frmGame_Start.txtCellarKey.Text >= 1 Then
            picCellarKey.Show()
        End If
        If frmGame_Start.txtKnife.Text >= 1 Then
            picKnife.Show()
        End If
        If frmGame_Start.txtForestMap.Text >= 1 Then
            picForestMap.Show()
        End If
    End Sub

    Private Sub cmdFirstAid_Click(sender As Object, e As EventArgs) Handles cmdFirstAid.Click
        If frmGame_Start.txtHealth.Text <= 70 Then
            frmGame_Start.txtHealth.Text += 30
        End If
        frmGame_Start.txtFirstAid.Text -= 1
    End Sub

    Private Sub cmdFood_Click(sender As Object, e As EventArgs) Handles cmdFood.Click
        If frmGame_Start.txtHunger.Text <= 70 Then
            frmGame_Start.txtHunger.Text += 30
        End If
        frmGame_Start.txtFood.Text -= 1
    End Sub

    Private Sub cmdWater_Click(sender As Object, e As EventArgs) Handles cmdWater.Click
        If frmGame_Start.txtHydration.Text <= 70 Then
            frmGame_Start.txtHydration.Text += 30
        End If
        frmGame_Start.txtWater.Text -= 1
    End Sub

    Private Sub cmdSedative_Click(sender As Object, e As EventArgs) Handles cmdSedative.Click
        If frmGame_Start.txtSanity.Text <= 70 Then
            frmGame_Start.txtSanity.Text += 30
        End If
        frmGame_Start.txtSedative.Text -= 1
    End Sub

    Private Sub btnStatusClose_Click(sender As Object, e As EventArgs) Handles btnStatusClose.Click
        grpStatScreen.Hide()
    End Sub

    Private Sub btnInventoryClose_Click(sender As Object, e As EventArgs) Handles btnInventoryClose.Click
        grpInventory.Hide()
    End Sub
    'Conversation'
    Private Sub cmdMiddleLady_Click(sender As Object, e As EventArgs) Handles cmdMiddleLady.Click
        Counter = 0
        grpPlazaDialog.Show()
        btnNextMidlady.Show()
        btnNextStart.Hide()
        btnNextCarpenter.Hide()
        btnNextLumberjack.Hide()
        btnNextTraveler.Hide()
        btnNextPlazaInvestigate.Hide()
        grpChoice.Hide()

        RandomNumber = RandomValue.Next(1, 4)
    End Sub

    Private Sub btnNextMidlady_Click(sender As Object, e As EventArgs) Handles btnNextMidlady.Click

        Counter += 1

        'First Conversation'
        If frmGame_Start.txtInteracMidlady.Text = 0 Then
            If Counter = 1 Then
                lblStart1stLine.Show()
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
                lblSpeaker.Show()
                lblSpeaker.Text = "Middle-aged Lady"
                lblStart1stLine.Text = "My my, a new face I have never seen around. What brings you here?"

                picPlazaBG.Hide()
                picPlazaMidlady.Show()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter = 2 Then
                lblSpeaker.Text = frmGame_Start.txtName.Text
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
                lblStart1stLine.Text = "Nice to meet you. I have only just arrived on to this village and decided stay for a while."

                picPlazaBG.Show()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter = 3 Then
                lblSpeaker.Text = "Middle-aged Lady"
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
                lblStart1stLine.Text = "What a polite young fellow we have, feel free to stay as much as you like."

                picPlazaBG.Hide()
                picPlazaMidlady.Show()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter >= 4 Then
                frmGame_Start.txtInteracMidlady.Text += 1
                lblSpeaker.Hide()
                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                btnNextMidlady.Hide()
                grpPlazaDialog.Hide()
                btnNextStart.Show()
                grpChoice.Show()
                picPlazaBG.Show()
            End If
        End If

        'Default Conversation 1'
        If frmGame_Start.txtInteracMidlady.Text >= 1 And RandomNumber = 1 Then
            If Counter = 1 Then
                lblSpeaker.Show()
                lblSpeaker.Text = "Middle-aged Lady"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "We do get the occasional travellers here, but it is odd to see one visiting"

                picPlazaBG.Hide()
                picPlazaMidlady.Show()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter = 2 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "this village right now considering the current events."
            End If
            If Counter >= 3 Then
                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                lblSpeaker.Hide()
                btnNextMidlady.Hide()
                grpPlazaDialog.Hide()
                btnNextStart.Show()
                grpChoice.Show()
                picPlazaBG.Show()
            End If
        End If

        'Default Conversation 2'
        If frmGame_Start.txtInteracMidlady.Text >= 1 And RandomNumber = 2 Then
            If Counter = 1 Then
                lblSpeaker.Show()
                lblSpeaker.Text = "Middle-aged Lady"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "Good morning! Lovely day we're having, isn't it?"

                picPlazaBG.Hide()
                picPlazaMidlady.Show()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter >= 2 Then
                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                lblSpeaker.Hide()
                btnNextMidlady.Hide()
                grpPlazaDialog.Hide()
                btnNextStart.Show()
                grpChoice.Show()
                picPlazaBG.Show()
            End If
        End If

        'Default Conversation 3'
        If frmGame_Start.txtInteracMidlady.Text >= 1 And RandomNumber = 3 Then
            If Counter = 1 Then
                lblSpeaker.Show()
                lblSpeaker.Text = "Middle-aged Lady"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "Isn't it peaceful here in the village?"

                picPlazaBG.Hide()
                picPlazaMidlady.Show()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter >= 2 Then
                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                lblSpeaker.Hide()
                btnNextMidlady.Hide()
                grpPlazaDialog.Hide()
                btnNextStart.Show()
                grpChoice.Show()
                picPlazaBG.Show()
            End If
        End If
    End Sub

    Private Sub cmdCarpenter_Click(sender As Object, e As EventArgs) Handles cmdCarpenter.Click
        Counter = 0
        grpPlazaDialog.Show()
        btnNextMidlady.Hide()
        btnNextStart.Hide()
        btnNextCarpenter.Show()
        btnNextLumberjack.Hide()
        btnNextTraveler.Hide()
        btnNextPlazaInvestigate.Hide()
        btnNextStart.Hide()
        grpChoice.Hide()

        RandomNumber = RandomValue.Next(1, 4)
    End Sub

    Private Sub btnNextCarpenter_Click(sender As Object, e As EventArgs) Handles btnNextCarpenter.Click

        Counter += 1

        'Default Conversation 1'
        If RandomNumber = 1 Then
            If Counter = 1 Then
                lblSpeaker.Show()
                lblSpeaker.Text = "Carpenter"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "If you're interested in seeing some fine woodworking craftsmanship, feel free to stop by my workshop."

                picPlazaBG.Hide()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Show()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter >= 2 Then
                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                lblSpeaker.Hide()
                btnNextCarpenter.Hide()
                grpPlazaDialog.Hide()
                btnNextStart.Show()
                grpChoice.Show()
                picPlazaBG.Show()
            End If
        End If

        'Default Conversation 2'
        If RandomNumber = 2 Then
            If Counter = 1 Then
                lblSpeaker.Show()
                lblSpeaker.Text = "Carpenter"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "I appreciate the beauty of handcrafted woodwork."

                picPlazaBG.Hide()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Show()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter >= 2 Then
                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                lblSpeaker.Hide()
                btnNextCarpenter.Hide()
                grpPlazaDialog.Hide()
                btnNextStart.Show()
                grpChoice.Show()
                picPlazaBG.Show()
            End If
        End If

        'Default Conversation 3'
        If RandomNumber = 3 Then
            If Counter = 1 Then
                lblSpeaker.Show()
                lblSpeaker.Text = "Carpenter"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "Hope you enjoy your time in our little corner of the world."

                picPlazaBG.Hide()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Show()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter >= 2 Then
                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                lblSpeaker.Hide()
                btnNextCarpenter.Hide()
                grpPlazaDialog.Hide()
                btnNextStart.Show()
                grpChoice.Show()
                picPlazaBG.Show()
            End If
        End If
    End Sub

    Private Sub cmdLumberjack_Click(sender As Object, e As EventArgs) Handles cmdLumberjack.Click
        Counter = 0
        grpPlazaDialog.Show()
        btnNextMidlady.Hide()
        btnNextStart.Hide()
        btnNextCarpenter.Hide()
        btnNextLumberjack.Show()
        btnNextTraveler.Hide()
        btnNextPlazaInvestigate.Hide()
        btnNextStart.Hide()
        grpChoice.Hide()

        RandomNumber = RandomValue.Next(1, 4)
    End Sub

    Private Sub btnNextLumberjack_Click(sender As Object, e As EventArgs) Handles btnNextLumberjack.Click

        Counter += 1

        'Default Conversation 1'
        If RandomNumber = 1 Then
            If Counter = 1 Then
                lblSpeaker.Show()
                lblSpeaker.Text = "Lumberjack"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "Hope you're ready to breathe in some fresh forest air."

                picPlazaBG.Hide()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Show()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter >= 2 Then
                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                lblSpeaker.Hide()
                btnNextLumberjack.Hide()
                grpPlazaDialog.Hide()
                btnNextStart.Show()
                grpChoice.Show()
                picPlazaBG.Show()
            End If
        End If

        'Default Conversation 2'
        If RandomNumber = 2 Then
            If Counter = 1 Then
                lblSpeaker.Show()
                lblSpeaker.Text = "Lumberjack"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "I'll never get tired of our little slice of wilderness."

                picPlazaBG.Hide()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Show()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter >= 2 Then
                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                lblSpeaker.Hide()
                btnNextLumberjack.Hide()
                grpPlazaDialog.Hide()
                btnNextStart.Show()
                grpChoice.Show()
                picPlazaBG.Show()
            End If
        End If

        'Default Conversation 3'
        If RandomNumber = 3 Then
            If Counter = 1 Then
                lblSpeaker.Show()
                lblSpeaker.Text = "Lumberjack"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "If you have any questions about the trees or the land, just let me know."

                picPlazaBG.Hide()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Show()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter >= 2 Then
                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                lblSpeaker.Hide()
                btnNextLumberjack.Hide()
                grpPlazaDialog.Hide()
                btnNextStart.Show()
                grpChoice.Show()
                picPlazaBG.Show()
            End If
        End If

    End Sub

    Private Sub cmdTraveler_Click(sender As Object, e As EventArgs) Handles cmdTraveler.Click
        Counter = 0
        grpPlazaDialog.Show()
        btnNextMidlady.Hide()
        btnNextStart.Hide()
        btnNextCarpenter.Hide()
        btnNextLumberjack.Hide()
        btnNextTraveler.Show()
        btnNextPlazaInvestigate.Hide()
        btnNextStart.Hide()
        grpChoice.Hide()

        RandomNumber = RandomValue.Next(1, 4)
    End Sub

    Private Sub btnNextTraveler_Click(sender As Object, e As EventArgs) Handles btnNextTraveler.Click
        Counter += 1

        'First Conversation'
        If frmGame_Start.txtInteracTraveler.Text = 0 Then
            If Counter = 1 Then
                lblStart1stLine.Show()
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
                lblSpeaker.Show()
                lblSpeaker.Text = "Traveler"
                lblStart1stLine.Text = "Oh, its unusual to see a fellow traveler here. You must be on certain level of insane to visit here right now."

                picPlazaBG.Hide()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Show()
            End If
            If Counter = 2 Then
                lblStart2ndLine.Show()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
                lblStart2ndLine.Text = "Though Im not one to talk, since I am also here. To each their own I guess."
            End If
            If Counter >= 3 Then
                frmGame_Start.txtInteracTraveler.Text += 1
                lblSpeaker.Hide()
                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                btnNextTraveler.Hide()
                grpPlazaDialog.Hide()
                btnNextStart.Show()
                grpChoice.Show()
                picPlazaBG.Show()
            End If
        End If

        'Default Conversation 1'
        If frmGame_Start.txtInteracTraveler.Text >= 1 And RandomNumber = 1 Then
            If Counter = 1 Then
                lblSpeaker.Show()
                lblSpeaker.Text = "Traveler"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "I won't ask why you came here."

                picPlazaBG.Hide()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Show()
            End If
            If Counter = 2 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "Me? You can say that this village is interesting in a way, not just the village itself..."
            End If
            If Counter >= 3 Then
                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                lblSpeaker.Hide()
                btnNextTraveler.Hide()
                grpPlazaDialog.Hide()
                btnNextStart.Show()
                grpChoice.Show()
                picPlazaBG.Show()
            End If
        End If

        'Default Conversation 2'
        If frmGame_Start.txtInteracTraveler.Text >= 1 And RandomNumber = 2 Then
            If Counter = 1 Then
                lblSpeaker.Show()
                lblSpeaker.Text = "Traveler"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "Beautiful day, isn't it? Perfect for taking a stroll around this village."

                picPlazaBG.Hide()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Show()
            End If
            If Counter >= 2 Then
                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                lblSpeaker.Hide()
                btnNextTraveler.Hide()
                grpPlazaDialog.Hide()
                btnNextStart.Show()
                grpChoice.Show()
                picPlazaBG.Show()
            End If
        End If

        'Default Conversation 3'
        If frmGame_Start.txtInteracTraveler.Text >= 1 And RandomNumber = 3 Then
            If Counter = 1 Then
                lblSpeaker.Show()
                lblSpeaker.Text = "Traveler"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "Stumbled upon anything interesting in your travels?"

                picPlazaBG.Hide()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Show()
            End If
            If Counter >= 2 Then
                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                lblSpeaker.Hide()
                btnNextTraveler.Hide()
                grpPlazaDialog.Hide()
                btnNextStart.Show()
                grpChoice.Show()
                picPlazaBG.Show()
            End If
        End If
    End Sub

    Private Sub cmdPlazaInvestigate_Click(sender As Object, e As EventArgs) Handles cmdPlazaInvestigate.Click
        Counter = 0
        grpPlazaDialog.Show()
        btnNextMidlady.Hide()
        btnNextStart.Hide()
        btnNextCarpenter.Hide()
        btnNextLumberjack.Hide()
        btnNextTraveler.Hide()
        btnNextPlazaInvestigate.Show()
        btnNextStart.Hide()
        grpChoice.Hide()

        RandomNumber = RandomValue.Next(1, 12) 'Revert 3 back to 12 once finished'
    End Sub

    Private Sub btnPlazaInvestigate_Click(sender As Object, e As EventArgs) Handles btnNextPlazaInvestigate.Click

        Counter += 1

        'Investigation 1'
        If RandomNumber = 1 Then
            If Counter = 1 Then
                lblSpeaker.Show()
                lblSpeaker.Text = "Baker"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "Do you remember the recession we faced a few years back?"
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picPlazaBG.Hide()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Show()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter = 2 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "It was a tough time for everyone in the village."
            End If
            If Counter = 3 Then
                lblSpeaker.Text = "Middle-aged Lady"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "Oh, indeed I do. Everyone was struggling, and many families were struggling to find food."
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picPlazaBG.Hide()
                picPlazaMidlady.Show()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter = 4 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "It was a difficult period for us all."
            End If
            If Counter = 5 Then
                lblSpeaker.Text = "Inn Keeper"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "But look at us now. The village has bounced back stronger than ever,"
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picPlazaBG.Hide()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Show()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter = 6 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "we found ways to hold out and we're thriving once again."
            End If
            If Counter >= 7 Then
                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
                lblSpeaker.Hide()
                btnNextPlazaInvestigate.Hide()
                grpPlazaDialog.Hide()
                btnNextStart.Show()
                grpChoice.Show()
                picPlazaBG.Show()
                frmGame_Start.txtTime.Text += 1
            End If
        End If

        'Investigation 2'
        If RandomNumber = 2 Then
            If Counter = 1 Then
                lblSpeaker.Show()
                lblSpeaker.Text = "Inn Keeper"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "It's coming soon right? The village's anniversary, just like last year."
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picPlazaBG.Hide()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Show()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter = 2 Then
                lblSpeaker.Text = "Middle-aged Lady"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "Oh, how could I forget? It was such a joyous occasion,"
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picPlazaBG.Hide()
                picPlazaMidlady.Show()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter = 3 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "bringing together generations of villagers."
            End If
            If Counter = 4 Then
                lblStart3rdLine.Show()
                lblStart3rdLine.Text = "The square was decorated beautifully. And the music!"
            End If
            If Counter = 5 Then
                lblStart4thLine.Show()
                lblStart4thLine.Text = "It seemed like every corner was reached by the lively tunes played by the band."
            End If
            If Counter = 6 Then
                lblSpeaker.Text = "Baker"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "And the feast! I've never seen so much delicious food in one place."
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picPlazaBG.Hide()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Show()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter = 7 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "It felt like the entire village had come together due to the celebration."
            End If
            If Counter = 8 Then
                lblSpeaker.Text = "Carpenter"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "Right! Here's to many more celebrations in the years to come,"
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picPlazaBG.Hide()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Show()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter = 9 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "each one more joyful than the last."
            End If
            If Counter = 10 Then
                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
                lblSpeaker.Hide()
                btnNextPlazaInvestigate.Hide()
                grpPlazaDialog.Hide()
                btnNextStart.Show()
                grpChoice.Show()
                picPlazaBG.Show()
                frmGame_Start.txtTime.Text += 1
            End If
        End If

        'Investigation 3'
        If RandomNumber = 3 Then
            If Counter = 1 Then
                lblSpeaker.Show()
                lblSpeaker.Text = "Lumberjack"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "Have you heard about the missing people in the village lately?"
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picPlazaBG.Hide()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Show()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter = 2 Then
                lblSpeaker.Text = "Carpenter"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "Yes, it's been causing quite a stir."
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picPlazaBG.Hide()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Show()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter = 3 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "I heard some rumors about sightings of wolves near the forest."
            End If
            If Counter = 4 Then
                lblSpeaker.Text = "Traveler"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "Wolves? That's concerning. Do you think they could be responsible for the disappearances?"
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picPlazaBG.Hide()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Show()
            End If
            If Counter = 5 Then
                lblSpeaker.Text = "Carpenter"
                lblStart1stLine.Show()
                lblStart2ndLine.Text = "It's hard to say for sure, but it's definitely a possibility."
                lblStart3rdLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picPlazaBG.Hide()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Show()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter = 6 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "Wolves have been known to roam the forest, especially during this time of year."
            End If
            If Counter = 7 Then
                lblSpeaker.Text = "Lumberjack"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "We should be cautious when venturing near the forest until we know more "
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picPlazaBG.Hide()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Show()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter = 8 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "Perhaps we should organize a search party to investigate further."
            End If
            If Counter = 9 Then
                lblSpeaker.Text = "Carpenter"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "Agreed. The safety of our village is paramount. "
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picPlazaBG.Hide()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Show()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter = 10 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "We need to find out what's happening and take appropriate measures to protect ourselves."
            End If
            If Counter = 11 Then
                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
                lblSpeaker.Hide()
                btnNextPlazaInvestigate.Hide()
                grpPlazaDialog.Hide()
                btnNextStart.Show()
                grpChoice.Show()
                picPlazaBG.Show()
                frmGame_Start.txtTime.Text += 1
                'forest access here'
            End If
        End If

        'Investigation 4'
        If RandomNumber = 4 Then
            If Counter = 1 Then
                lblSpeaker.Show()
                lblSpeaker.Text = "Carpenter"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "Now that I think about it."
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picPlazaBG.Hide()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Show()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter = 2 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "I already heard from a few villagers that they have seen an unknown figure lurking near the edge of the forest."
            End If
            If Counter = 3 Then
                lblSpeaker.Text = "Middle-aged Lady"
                lblStart1stLine.Show()
                lblStart1stLine.Text = " An unknown figure? That's even more unsettling. "
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picPlazaBG.Hide()
                picPlazaMidlady.Show()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter = 4 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "Do you think it could be connected to the disappearances?"
            End If
            If Counter = 5 Then
                lblSpeaker.Text = "Carpenter"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "It's difficult to say, but we can't rule out any possibilities. "
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picPlazaBG.Hide()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Show()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter = 6 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "Perhaps this mysterious figure is somehow involved."
            End If
            If Counter = 7 Then
                lblSpeaker.Text = "Village Chief"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "We'll need to approach this with caution. "
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picPlazaBG.Hide()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Show()
                picPlazaTraveler.Hide()
            End If
            If Counter = 8 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "If there's someone out there preying on our villagers, "
            End If
            If Counter = 9 Then
                lblStart3rdLine.Show()
                lblStart3rdLine.Text = "we must be prepared to deal with them."
            End If
            If Counter = 10 Then
                lblSpeaker.Text = "Lumberjack"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "Agreed. Maybe we should expand our search to include not just the forest,"
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picPlazaBG.Hide()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Show()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter = 11 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "but also the outskirts of the village."
            End If
            If Counter = 12 Then
                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
                lblSpeaker.Hide()
                btnNextPlazaInvestigate.Hide()
                grpPlazaDialog.Hide()
                btnNextStart.Show()
                grpChoice.Show()
                picPlazaBG.Show()
                frmGame_Start.txtTime.Text = +1
            End If

        End If
        'Investigation 5'
        If RandomNumber = 5 Then
            If Counter = 1 Then
                lblSpeaker.Show()
                lblSpeaker.Text = "Little Girl"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "Why is there an empty house at the edge of the village?"
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picPlazaBG.Hide()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Show()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter = 2 Then
                lblSpeaker.Text = "Middle-Aged Lady "
                lblStart1stLine.Show()
                lblStart1stLine.Text = "It's been quite the long time. But I remember there was a family living there before."
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picPlazaBG.Hide()
                picPlazaMidlady.Show()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter = 3 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "A abomination was born there that was forsaken by the great forest spirit."
            End If
            If Counter = 4 Then
                lblStart3rdLine.Show()
                lblStart3rdLine.Text = "The whole family was banished by the villagers from before deep into the forest"
            End If
            If Counter = 5 Then
                lblStart4thLine.Show()
                lblStart4thLine.Text = "for bringing that child into this world."
            End If
            If Counter = 6 Then
                lblStart1stLine.Text = "So don't go playing near that house ever again."
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
            End If
            If Counter = 7 Then
                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
                lblSpeaker.Hide()
                btnNextPlazaInvestigate.Hide()
                grpPlazaDialog.Hide()
                btnNextStart.Show()
                grpChoice.Show()
                picPlazaBG.Show()
                frmGame_Start.txtTime.Text += 1
            End If
        End If
        'Investigation 6'
        If RandomNumber = 6 Then
            If Counter = 1 Then
                lblSpeaker.Show()
                lblSpeaker.Text = "Traveler"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "It's been some time, I'm surprised you're still here"
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picPlazaBG.Hide()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Show()
            End If
            If Counter = 2 Then
                lblSpeaker.Text = frmGame_Start.txtName.Text
                lblStart1stLine.Show()
                lblStart1stLine.Text = "Right, I noticed that there are noticed that aside from you,"
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picPlazaBG.Show()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter = 2 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "I did not see any other people visiting this place."
            End If
            If Counter = 3 Then
                lblSpeaker.Text = "Traveler"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "That's right about normal. Barely any people come here these days."
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picPlazaBG.Hide()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Show()
            End If
            If Counter = 4 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "You could say I'm just here to pay someone a visit."
            End If
            If Counter = 5 Then
                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
                lblSpeaker.Hide()
                btnNextPlazaInvestigate.Hide()
                grpPlazaDialog.Hide()
                btnNextStart.Show()
                grpChoice.Show()
                picPlazaBG.Show()
                frmGame_Start.txtTime.Text += 1
            End If
        End If
        'Investigation 7'
        If RandomNumber = 7 Then
            If Counter = 1 Then
                lblSpeaker.Show()
                lblSpeaker.Text = "Traveller"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "Y-you're still here?! why are y-"
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picPlazaBG.Hide()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Show()
            End If
            If Counter = 2 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "Nevermind that, I need to leave this village fast."
            End If
            If Counter = 3 Then
                lblSpeaker.Text = frmGame_Start.txtName.Text
                lblStart1stLine.Show()
                lblStart1stLine.Text = "Wait! what happen-"
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picPlazaBG.Show()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter = 4 Then
                lblSpeaker.Text = "Traveller"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "Listen, if you can't leave. At least just be careful about who you trust here."
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picPlazaBG.Hide()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Show()
            End If
            If Counter = 5 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "I'm telling you this as a fellow traveler."
            End If
            If Counter = 6 Then
                lblSpeaker.Text = frmGame_Start.txtName.Text
                lblStart1stLine.Show()
                lblStart1stLine.Text = "(What could he mean by that?)"
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picPlazaBG.Show()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter = 7 Then
                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
                lblSpeaker.Hide()
                btnNextPlazaInvestigate.Hide()
                grpPlazaDialog.Hide()
                btnNextStart.Show()
                grpChoice.Show()
                picPlazaBG.Show()
                frmGame_Start.txtTime.Text += 1
            End If
        End If
        'Investigation 8'
        If RandomNumber = 8 Then
            If Counter = 1 Then
                lblSpeaker.Show()
                lblSpeaker.Text = frmGame_Start.txtName.Text
                lblStart1stLine.Show()
                lblStart1stLine.Text = "Is there someone living in the forest?"
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picPlazaBG.Show()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter = 2 Then
                lblSpeaker.Text = "Lumberjack"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "Hmm... Oh, you mean the Old Hunter? He's the only one that comes to mind. "
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picPlazaBG.Hide()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Show()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter = 3 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "He's been living there for as long as I can remember."
            End If
            If Counter = 4 Then
                lblSpeaker.Text = frmGame_Start.txtName.Text
                lblStart1stLine.Show()
                lblStart1stLine.Text = "What's he like? "
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picPlazaBG.Show()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter = 5 Then
                lblSpeaker.Text = "Lumberjack"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "Well, he's definitely a bit eccentric, that's for sure. "
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picPlazaBG.Hide()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Show()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter = 6 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "Spends most of his days roaming the forest, tracking game and gathering herbs. "
            End If
            If Counter = 7 Then
                lblStart3rdLine.Show()
                lblStart3rdLine.Text = "Some say he's got a sixth sense when it comes to the woods."
            End If
            If Counter = 8 Then
                lblSpeaker.Text = "Carpenter"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "I've never met him directly, but I heard he's quite the character. "
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picPlazaBG.Hide()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Show()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter = 9 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "Sounds like quite the skilled hunter. But I've also heard stories about him being a bit... solitary."
            End If
            If Counter = 10 Then
                lblSpeaker.Text = "Lumberjack"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "Oh, he keeps to himself, all right. Rarely seen in the village except when he needs supplies. "
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picPlazaBG.Hide()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Show()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter = 11 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "But I've never known him to be unkind. Just prefers the company of the trees and the animals, I reckon."
            End If
            If Counter = 12 Then
                lblSpeaker.Text = frmGame_Start.txtName.Text
                lblStart1stLine.Show()
                lblStart1stLine.Text = "Well, I suppose everyone needs their own slice of solitude now and then."
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picPlazaBG.Show()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter = 13 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "But it's good to know we have someone looking out for the forest. "
            End If
            If Counter = 14 Then
                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
                lblSpeaker.Hide()
                btnNextPlazaInvestigate.Hide()
                grpPlazaDialog.Hide()
                btnNextStart.Show()
                grpChoice.Show()
                picPlazaBG.Show()
                frmGame_Start.txtTime.Text += 1
            End If
        End If

        'Investigation 9'
        If RandomNumber = 9 Then
            If Counter = 1 Then
                lblSpeaker.Show()
                lblSpeaker.Text = "Innkeeper"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "Did you hear those howls last night? "
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picPlazaBG.Hide()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Show()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter = 2 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "It sounded like wolves near the edge of the forest."
            End If
            If Counter = 3 Then
                lblSpeaker.Text = "MIddle-aged Lady"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "I did! It sent shivers down my spine. "
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picPlazaBG.Hide()
                picPlazaMidlady.Show()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter = 4 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "I've never heard them so close to the village before."
            End If
            If Counter = 5 Then
                lblSpeaker.Text = "Lumberjack"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "It's got me worried. Wolves don't usually come this close unless they're desperate for food."
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picPlazaBG.Hide()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Show()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter = 6 Then
                lblSpeaker.Text = "Innkeeper"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "That's what I was thinking. Maybe there's been a change in their hunting patterns, "
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picPlazaBG.Hide()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Show()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter = 7 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "or their usual prey has become scarce."
            End If
            If Counter = 8 Then
                lblSpeaker.Text = "Middle-aged Lady"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "Do you think they pose a threat to the village?"
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picPlazaBG.Hide()
                picPlazaMidlady.Show()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter = 9 Then
                lblSpeaker.Text = "Lumberjack"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "It's hard to say. Usually, they avoid human settlements, but hungry wolves can be unpredictable."
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picPlazaBG.Hide()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Show()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter = 10 Then
                lblSpeaker.Text = "Inkeeper"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "Perhaps we should inform the village chief. "
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picPlazaBG.Hide()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Show()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter = 11 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "They might have some ideas on how to handle the situation."
            End If
            If Counter = 12 Then
                lblSpeaker.Text = "Carpenter"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "Agreed. It's better to be safe than sorry, "
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()

                picPlazaBG.Hide()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Show()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter = 13 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "especially when it comes to the safety of our village."
            End If
            If Counter = 14 Then
                lblStart3rdLine.Show()
                lblStart3rdLine.Text = "Let's make sure to keep an ear out for any more howls tonight. "
            End If
            If Counter = 15 Then
                lblStart4thLine.Show()
                lblStart4thLine.Text = "And in the meantime, I'll go speak to the chief about what we heard."
            End If
            If Counter = 16 Then
                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
                lblSpeaker.Hide()
                btnNextPlazaInvestigate.Hide()
                grpPlazaDialog.Hide()
                btnNextStart.Show()
                grpChoice.Show()
                picPlazaBG.Show()
                frmGame_Start.txtTime.Text += 1

            End If

        End If

        'Investigation 10'
        If RandomNumber = 10 Then
            If Counter = 1 Then
                lblSpeaker.Show()
                lblSpeaker.Text = frmGame_Start.txtName.Text
                lblStart1stLine.Show()
                lblStart1stLine.Text = "Are you the only person who frequently visits the woods? "
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picPlazaBG.Show()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter = 2 Then
                lblSpeaker.Text = "Lumberjack"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "Me? Well, I know of only 2 villagers that regularly enter the forest."
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picPlazaBG.Hide()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Show()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter = 2 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "It's been years since we've last checked on them, "
            End If
            If Counter = 3 Then
                lblStart3rdLine.Show()
                lblStart3rdLine.Text = "but I guess you can count on the family living in the woods. "
            End If
            If Counter = 4 Then
                lblSpeaker.Text = frmGame_Start.txtName.Text
                lblStart1stLine.Show()
                lblStart1stLine.Text = "Can you tell me more about them?"

                picPlazaBG.Show()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter = 5 Then
                lblSpeaker.Text = "Lumberjack"
                lblStart1stLine.Show()
                lblStart1stLine.Text = " I was still a young boy at that time. I heard a family was exiled deep into the Forest."
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picPlazaBG.Hide()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Show()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter = 6 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "I don't remember the reasons, but it was unfortunate to force them to live so far away."
            End If
            If Counter = 7 Then
                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
                lblSpeaker.Hide()
                btnNextPlazaInvestigate.Hide()
                grpPlazaDialog.Hide()
                btnNextStart.Show()
                grpChoice.Show()
                picPlazaBG.Show()
                frmGame_Start.txtTime.Text += 1
            End If
        End If

        'Investigation 11'
        If RandomNumber = 11 Then
            If Counter = 1 Then
                lblSpeaker.Show()
                lblSpeaker.Text = frmGame_Start.txtName.Text
                lblStart1stLine.Show()
                lblStart1stLine.Text() = "Excuse me, I couldn't help but notice some peculiar markings and effigies in the forest near the village."
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picPlazaBG.Show()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter = 2 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "Do you know anything about them?"
            End If
            If Counter = 3 Then
                lblSpeaker.Text = "MIddle-aged Lady"
                lblStart1stLine.Show()
                lblStart1stLine.Text = " Ah, you must be talking about the ancient symbols and carvings scattered throughout the woods."
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picPlazaBG.Hide()
                picPlazaMidlady.Show()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter = 4 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "They've been there for as long as anyone can remember."
            End If
            If Counter = 5 Then
                lblSpeaker.Text = frmGame_Start.txtName.Text
                lblStart1stLine.Show()
                lblStart1stLine.Text = "They seem to hold some kind of significance. "
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picPlazaBG.Show()
                picPlazaMidlady.Hide()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter = 6 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "Do they have any cultural or spiritual meaning?"
            End If
            If Counter = 7 Then
                lblSpeaker.Text = "Middle-aged Lady"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "Indeed they do."
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picPlazaBG.Hide()
                picPlazaMidlady.Show()
                picPlazaLittlegirl.Hide()
                picPlazaBaker.Hide()
                picPlazaInnkeeper.Hide()
                picPlazaCarpenter.Hide()
                picPlazaLumberjack.Hide()
                picPlazaVillageChief.Hide()
                picPlazaTraveler.Hide()
            End If
            If Counter = 8 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "Our ancestors believed that the forest was a sacred place, inhabited by the Great Forest Spirit. "
            End If
            If Counter = 9 Then
                lblStart3rdLine.Show()
                lblStart3rdLine.Text = "The markings, effigies, and the occasional sacrifices were meant to honor and appease these beings, "
            End If
            If Counter = 10 Then
                lblStart4thLine.Show()
                lblStart4thLine.Text = "ensuring harmony and protection for the village."
            End If
            If Counter = 11 Then
                lblStart1stLine.Show()
                lblStart1stLine.Text = "Although most villagers I know don't actively go to the forest to worship and maintain"
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
            End If
            If Counter = 12 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "it anymore."
            End If
            If Counter = 13 Then
                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart3rdLine.Hide()
                lblSpeaker.Hide()
                btnNextPlazaInvestigate.Hide()
                grpPlazaDialog.Hide()
                btnNextStart.Show()
                grpChoice.Show()
                picPlazaBG.Show()
                frmGame_Start.txtTime.Text += 1
            End If

        End If

        'This is to change In-game time to night once it reaches 3, or move on to the next day if you investigate at night.'
        If frmGame_Start.txtTime.Text = 3 Then
            frmGame_Start.txtNight.Text += 1
        End If
        If frmGame_Start.txtTime.Text >= 4 Then
            If frmGame_Start.txtSanity.Text >= 10 Then
                frmGame_Start.txtSanity.Text -= 10
            End If
            If frmGame_Start.txtHunger.Text >= 20 Then
                frmGame_Start.txtHunger.Text -= 20
            End If
            If frmGame_Start.txtHydration.Text >= 10 Then
                frmGame_Start.txtHydration.Text -= 10
            End If
            If frmGame_Start.txtHealth.Text >= 5 Then
                frmGame_Start.txtHealth.Text -= 5
            End If
            frmPlayer_s_Room.Show()
            Me.Hide()
            'Goes to Next Day once I'm done working on it.'
        End If
    End Sub

    Private Sub cmdBakery_Click(sender As Object, e As EventArgs) Handles cmdBakery.Click
        frmBakery.Show()
        Me.Close()
    End Sub

    Private Sub cmdInn_Click(sender As Object, e As EventArgs) Handles cmdInn.Click
        frmInn.Show()
        Me.Close()
    End Sub

    Private Sub cmdVCHouse_Click(sender As Object, e As EventArgs) Handles cmdVCHouse.Click
        frmVillage_Chief_s_House.Show()
        Me.Close()
    End Sub

    Private Sub cmdVillageEntrance_Click(sender As Object, e As EventArgs) Handles cmdVillageEntrance.Click
        frmVillage_Entrance.Show()
        Me.Close()
    End Sub

    Private Sub cmdKill_Click(sender As Object, e As EventArgs) Handles cmdKill.Click
        Counter = 0
        grpPlazaDialog.Show()
        btnNextCarpenter.Hide()
        btnNextStart.Hide()
        btnNextLumberjack.Show()
        btnNextPlazaInvestigate.Hide()
        btnNextMidlady.Hide()
        btnNextTraveler.Hide()
        grpChoice.Hide()
    End Sub

    Private Sub btnKill_Click(sender As Object, e As EventArgs) Handles btnKill.Click
        Counter += 1
        If Counter = 1 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "*Snap*"
        ElseIf Counter = 2 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "The sound of a thread finally snapped inside my head."
        ElseIf Counter = 3 Then
            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "Everyone in this village is hiding something, everyone of them are wolves in a sheeps clothing."
        ElseIf Counter = 4 Then
            lblStart4thLine.Show()
            lblStart4thLine.Text = "It's better to start culling them now rather than later."
        ElseIf Counter = 5 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "*Slice*"
            Stab.Play()
        ElseIf Counter = 6 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "As if it was natural, my hand slipped towards her neck."
        ElseIf Counter = 7 Then
            lblStart3rdLine.ForeColor = Color.Red

            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "[Middle-aged Lady has died]"
            frmGame_Start.txtMidladyLife.Text -= 1
        ElseIf Counter = 8 Then
            lblStart3rdLine.ForeColor = Color.Black
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "The other people who witnessed it were in shock, as if they saw something they can't believe."
        ElseIf Counter = 9 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "Come on. Everyone in this village are murderers, don't act like its the first time you saw someone getting killed."
        ElseIf Counter = 10 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "But I won't let this chance slip by."
        ElseIf Counter = 11 Then
            picPlazaBG.Hide()
            picPlazaMidlady.Hide()
            picPlazaLittlegirl.Hide()
            picPlazaBaker.Hide()
            picPlazaInnkeeper.Hide()
            picPlazaCarpenter.Hide()
            picPlazaLumberjack.Show()
            picPlazaVillageChief.Hide()
            picPlazaTraveler.Hide()

            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = "Lumberjack"
            lblStart1stLine.Text = "wait you don't ne-aargh"
            Stab.Play()
        ElseIf Counter = 12 Then
            picPlazaBG.Show()
            picPlazaMidlady.Hide()
            picPlazaLittlegirl.Hide()
            picPlazaBaker.Hide()
            picPlazaInnkeeper.Hide()
            picPlazaCarpenter.Hide()
            picPlazaLumberjack.Hide()
            picPlazaVillageChief.Hide()
            picPlazaTraveler.Hide()

            lblStart2ndLine.ForeColor = Color.Red
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "[Lumberjack has died]"
            frmGame_Start.txtLumberjackLife.Text -= 1
        ElseIf Counter = 13 Then
            lblStart2ndLine.ForeColor = Color.Black

            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "The others who snapped out of it started moving"
        ElseIf Counter = 14 Then
            picPlazaBG.Hide()
            picPlazaMidlady.Hide()
            picPlazaLittlegirl.Hide()
            picPlazaBaker.Hide()
            picPlazaInnkeeper.Hide()
            picPlazaCarpenter.Show()
            picPlazaLumberjack.Hide()
            picPlazaVillageChief.Hide()
            picPlazaTraveler.Hide()

            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = "Carpenter"
            lblStart1stLine.Text = "please spar-aaah"
            Stab.Play()
        ElseIf Counter = 15 Then
            picPlazaBG.Show()
            picPlazaMidlady.Hide()
            picPlazaLittlegirl.Hide()
            picPlazaBaker.Hide()
            picPlazaInnkeeper.Hide()
            picPlazaCarpenter.Hide()
            picPlazaLumberjack.Hide()
            picPlazaVillageChief.Hide()
            picPlazaTraveler.Hide()

            lblStart2ndLine.ForeColor = Color.Red
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "[Carpenter has died]"
            frmGame_Start.txtCarpenterLife.Text -= 1
        ElseIf Counter = 16 Then
            lblStart2ndLine.ForeColor = Color.Black
            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "..."
        ElseIf Counter = 17 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = frmGame_Start.txtName.Text
            lblStart1stLine.Text = "Is that everyone?"
        ElseIf Counter = 18 Then
            picPlazaBG.Hide()
            picPlazaMidlady.Hide()
            picPlazaLittlegirl.Show()
            picPlazaBaker.Hide()
            picPlazaInnkeeper.Hide()
            picPlazaCarpenter.Hide()
            picPlazaLumberjack.Hide()
            picPlazaVillageChief.Hide()
            picPlazaTraveler.Hide()

            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = "Little Girl"
            lblStart1stLine.Text = "...Mama?"
        ElseIf Counter = 19 Then
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = frmGame_Start.txtName.Text
            lblStart1stLine.Text = "There's still someone left"

            btnKillHer.Show()
            btnSpareHer.Show()
        End If
    End Sub

    Private Sub btnKillHer_Click(sender As Object, e As EventArgs) Handles btnKillHer.Click
        Stab.Play()
        frmEND_5.Show()
        Me.Close()
    End Sub

    Private Sub btnSpareHer_Click(sender As Object, e As EventArgs) Handles btnSpareHer.Click
        frmEND_6.Show()
        Me.Close()
    End Sub
End Class