Imports System.IO

Public Class frmPlayer_s_Room
    Dim Counter As Integer = 0

    Private Sub btnNextStart_Click(sender As Object, e As EventArgs) Handles btnNextStart.Click
        Counter += 1
        txtMidnightJump.Text = 0

        If Counter = 1 Then
            grpChoice.Show()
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

        lblLocation.Text = "Location: Inn"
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

    Private Sub cmdSleep_Click(sender As Object, e As EventArgs) Handles cmdSleep.Click
        Counter = 0

        grpPlyrRoomDialog.Show()
        btnNextStart.Hide()
        btnNextPlyrSleep.Show()
    End Sub

    Private Sub btnNextPlyrSleep_Click(sender As Object, e As EventArgs) Handles btnNextPlyrSleep.Click
        Counter += 1
        txtMidnightJump.Text = 0

        If frmGame_Start.txtTime.Text <= 3 Then
            If Counter = 1 Then
                lblStart1stLine.Show()
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
                lblSpeaker.Show()
                lblSpeaker.Text = ""
                lblStart1stLine.Text = "The first rays of dawn passes through the curtains, urging you to wake from your slumber."

                If frmGame_Start.txtDay.Text > 7 And frmGame_Start.txtKnife.Text = 0 Then
                    lblStart2ndLine.ForeColor = Color.Green

                    lblStart2ndLine.Show()
                    lblStart2ndLine.Text = "[Obtained Knife]"
                    frmGame_Start.txtKnife.Text += 1
                End If
            End If
            If Counter >= 2 Then
                lblStart2ndLine.ForeColor = Color.Black

                frmGame_Start.txtTime.Text = 0
                frmGame_Start.txtNight.Text = 0
                frmGame_Start.txtBakeryAttempt.Text = 0
                frmGame_Start.txtInnAttempt.Text = 0
                frmGame_Start.txtDay.Text += 1
                frmGame_Start.txtForestCounter.Text = 0

                If frmGame_Start.txtSanity.Text <= 95 Then
                    frmGame_Start.txtSanity.Text += 5
                End If
                If frmGame_Start.txtHunger.Text >= 4 Then
                    frmGame_Start.txtHunger.Text -= 4
                End If
                If frmGame_Start.txtHydration.Text >= 8 Then
                    frmGame_Start.txtHydration.Text -= 8
                End If
                If frmGame_Start.txtHealth.Text <= 95 Then
                    frmGame_Start.txtHealth.Text += 5
                End If

                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                lblSpeaker.Hide()
                grpPlyrRoomDialog.Hide()
                btnNextStart.Show()
                grpChoice.Show()
            End If
        End If

        If frmGame_Start.txtTime.Text >= 4 Then
            If Counter = 1 Then
                TimerPlyrRoom.Start()
                grpPlyrRoomDialog.Show()
                lblSpeaker.Show()
                lblSpeaker.Text = frmGame_Start.txtName.Text
                lblStart1stLine.Show()
                lblStart1stLine.Text = "I don't remember how but, I made it back in spite of my exhaustion."
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
            ElseIf Counter = 2 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "I should sleep."
            ElseIf Counter = 3 Then
                lblStart1stLine.Show()
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
                lblSpeaker.Show()
                lblSpeaker.Text = frmGame_Start.txtName.Text
                lblStart1stLine.Text = "I sprawled back on the bed exhausted..."
            End If
            If Counter = 4 Then
                lblStart1stLine.Show()
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
                lblSpeaker.Show()
                lblSpeaker.Text = ""
                lblStart1stLine.Text = "The first rays of dawn passes through the curtains, urging you to wake from your slumber."
                frmGame_Start.txtTime.Text = 0
                frmGame_Start.txtNight.Text = 0
                frmGame_Start.txtBakeryAttempt.Text = 0
                frmGame_Start.txtInnAttempt.Text = 0
                frmGame_Start.txtDay.Text += 1
                frmGame_Start.txtForestCounter.Text = 0

                If frmGame_Start.txtKnife.Text = 0 Then
                    lblStart2ndLine.ForeColor = Color.Green

                    lblStart2ndLine.Show()
                    lblStart2ndLine.Text = "[Obtained Knife]"
                    frmGame_Start.txtKnife.Text += 1
                End If
            End If
            If Counter >= 5 Then
                lblStart2ndLine.ForeColor = Color.Black

                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                lblSpeaker.Hide()
                grpPlyrRoomDialog.Hide()
                btnNextStart.Show()
                grpChoice.Show()
            End If
        End If


    End Sub

    Private Sub cmdPlyrRoomExit_Click(sender As Object, e As EventArgs) Handles cmdPlyrRoomExit.Click
        frmInn_2nd_Floor.Show()
        Me.Hide()
    End Sub

    Private Sub TimerPlyrRoom_Tick(sender As Object, e As EventArgs) Handles TimerPlyrRoom.Tick
        txtMidnightJump.Text = txtMidnightJump.Text + 1
        If txtMidnightJump.Text = 5 Then
            picBlackBG.Show()
            picBlackBG.BringToFront()
        ElseIf txtMidnightJump.Text = 15 Then
            picMidnightJumpBG.Show()
            picMidnightJumpBG.BringToFront()
            RoomJump.Play()
        ElseIf txtMidnightJump.Text >= 20 Then
            picBlackBG.Hide()
            picBlackBG.SendToBack()
            picMidnightJumpBG.Hide()
            picMidnightJumpBG.SendToBack()
            TimerPlyrRoom.Dispose()
            txtMidnightJump.Text = 0
        End If
    End Sub

    Public Class GameData
        Public Property PlayerName As String
        Public Property CurrentHealth As String
        Public Property CurrentHunger As String
        Public Property CurrentHydration As String
        Public Property CurrentSanity As String
        Public Property CurrentDay As String
        Public Property CurrentTime As String
        Public Property CurrentNight As String
        Public Property CurrentFirstAid As String
        Public Property CurrentFood As String
        Public Property CurrentWater As String
        Public Property CurrentSedative As String
        Public Property CurrentBackKey As String
        Public Property CurrentInnKey As String
        Public Property CurrentCellarKey As String
        Public Property CurrentKnife As String
        Public Property CurrentForestMap As String
        Public Property CurrentBakeProg As String
        Public Property CurrentInnProg As String
        Public Property CurrentWolfCounter As String
        Public Property CurrentBakeryAttempt As String
        Public Property CurrentInnAttempt As String
        Public Property CurrentBakerLife As String
        Public Property CurrentInnkeeperLife As String
        Public Property CurrentVillageChiefLife As String
        Public Property CurrentMidladyLife As String
        Public Property CurrentLittlegirlLife As String
        Public Property CurrentCarpenterLife As String
        Public Property CurrentLumberJackLife As String
        Public Property CurrentInteractBaker As String
        Public Property CurrentInteractInnkeeper As String
        Public Property CurrentInteractVillageChief As String
        Public Property CurrentInteractMidlady As String
        Public Property CurrentInteractTraveler As String
        Public Property CurrentInteractHunter As String
        Public Property CurrentInteractRedHood As String
        Public Property CurrentNextStart As String
        Public Property CurrentVillEntCounter As String
    End Class

    Private Sub cmdSave_Click(sender As Object, e As EventArgs) Handles cmdSave.Click
        Dim data As New GameData()
        data.PlayerName = frmGame_Start.txtName.Text
        data.CurrentHealth = frmGame_Start.txtHunger.Text
        data.CurrentHunger = frmGame_Start.txtHunger.Text
        data.CurrentHydration = frmGame_Start.txtHydration.Text
        data.CurrentSanity = frmGame_Start.txtSanity.Text
        data.CurrentDay = frmGame_Start.txtDay.Text
        data.CurrentTime = frmGame_Start.txtTime.Text
        data.CurrentNight = frmGame_Start.txtNight.Text
        data.CurrentFirstAid = frmGame_Start.txtFirstAid.Text
        data.CurrentFood = frmGame_Start.txtFood.Text
        data.CurrentWater = frmGame_Start.txtWater.Text
        data.CurrentSedative = frmGame_Start.txtSedative.Text
        data.CurrentBackKey = frmGame_Start.txtBackKey.Text
        data.CurrentInnKey = frmGame_Start.txtInnKey.Text
        data.CurrentCellarKey = frmGame_Start.txtCellarKey.Text
        data.CurrentKnife = frmGame_Start.txtKnife.Text
        data.CurrentForestMap = frmGame_Start.txtForestMap.Text
        data.CurrentBakeProg = frmGame_Start.txtBakeProg.Text
        data.CurrentInnProg = frmGame_Start.txtInnprog.Text
        data.CurrentWolfCounter = frmGame_Start.txtWolfCounter.Text
        data.CurrentBakeryAttempt = frmGame_Start.txtBakeryAttempt.Text
        data.CurrentInnAttempt = frmGame_Start.txtInnAttempt.Text
        data.CurrentBakerLife = frmGame_Start.txtBakerLife.Text
        data.CurrentInnkeeperLife = frmGame_Start.txtInnkeeperLife.Text
        data.CurrentVillageChiefLife = frmGame_Start.txtVillagechiefLife.Text
        data.CurrentMidladyLife = frmGame_Start.txtMidladyLife.Text
        data.CurrentLittlegirlLife = frmGame_Start.txtLittlegirlLife.Text
        data.CurrentCarpenterLife = frmGame_Start.txtCarpenterLife.Text
        data.CurrentLumberJackLife = frmGame_Start.txtLumberjackLife.Text
        data.CurrentInteractBaker = frmGame_Start.txtInteracBaker.Text
        data.CurrentInteractInnkeeper = frmGame_Start.txtInteracInnkeeper.Text
        data.CurrentInteractVillageChief = frmGame_Start.txtInteracVillageChief.Text
        data.CurrentInteractMidlady = frmGame_Start.txtInteracMidlady.Text
        data.CurrentInteractTraveler = frmGame_Start.txtInteracTraveler.Text
        data.CurrentInteractHunter = frmGame_Start.txtInteracHunter.Text
        data.CurrentInteractRedHood = frmGame_Start.txtInteracRedHood.Text
        data.CurrentNextStart = frmGame_Start.txtNextStart.Text
        data.CurrentVillEntCounter = frmGame_Start.txtVillEntCounter.Text
        SaveGameData(data)
    End Sub

    Private Sub cmdLoad_Click(sender As Object, e As EventArgs) Handles cmdLoad.Click
        Dim loadedData As GameData = LoadGameData()
        If loadedData IsNot Nothing Then
            MessageBox.Show($"Player Name: {loadedData.PlayerName}", "Loaded Game Data", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Else
            MessageBox.Show("Not saved game data found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub
    Public Sub SaveGameData(data As GameData)
        Dim filepath As String = "C:\Users\GameData.txt"
        Using writer As New StreamWriter("C:\Users\GameData.txt")
            writer.WriteLine("PlayerName: " & data.PlayerName)
        End Using
        MessageBox.Show("Game data saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub
    Public Function LoadGameData() As GameData
        Dim filePath As String = "C:\Users\GameData.txt"
        If File.Exists(filePath) Then
            Using reader As New StreamReader(filePath)
                Dim data As New GameData()
                Dim line As String = reader.ReadLine()
                If line.StartsWith("PlayerName: ") Then
                    data.PlayerName = line.Substring("PlayerName: ".Length)
                End If
                Return data
            End Using
        Else
            Return Nothing
        End If
    End Function
End Class