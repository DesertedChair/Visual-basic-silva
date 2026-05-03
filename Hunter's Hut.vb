Public Class frmHunter_s_Hut
    Dim Counter As Integer = 0

    Private Sub btnNextStart_Click(sender As Object, e As EventArgs) Handles btnNextStart.Click
        Counter += 1

        If Counter = 1 Then
            grpChoice.Show()
            If frmGame_Start.txtNight.Text = 0 Then
                cmdHunter.Show()
            ElseIf frmGame_Start.txtNight.Text >= 1 Then
                cmdHunter.Hide()
            End If
            Counter = 0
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

        lblLocation.Text = "Location: Hunter's Hut"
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

    Private Sub cmdHunter_Click(sender As Object, e As EventArgs) Handles cmdHunter.Click
        Counter = 0
        grpHunterDialog.Show()
        btnNextHunter.Show()
        btnNextStart.Hide()
        grpChoice.Hide()

        RandomNumber = RandomValue.Next(1, 4)
    End Sub

    Private Sub btnNextHunter_Click(sender As Object, e As EventArgs) Handles btnNextHunter.Click
        Counter += 1

        'Default Conversation 1'
        If RandomNumber = 1 Then
            If Counter = 1 Then
                lblSpeaker.Show()
                lblSpeaker.Text = "Hunter"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "The forest is my home, my sanctuary. It provides all I need to survive, and more."
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picHunterHutBG.Hide()
                picHunterBG.Show()
            End If
            If Counter >= 2 Then
                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                lblSpeaker.Hide()
                btnNextHunter.Hide()
                grpHunterDialog.Hide()
                btnNextStart.Show()
                grpChoice.Show()
                picHunterHutBG.Show()
                picHunterBG.Hide()
            End If
        End If

        'Default Conversation 2'
        If RandomNumber = 2 Then
            If Counter = 1 Then
                lblSpeaker.Show()
                lblSpeaker.Text = "Hunter"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "That accursed wolf, I still can't track it down."
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picHunterHutBG.Hide()
                picHunterBG.Show()
            End If
            If Counter >= 2 Then
                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                lblSpeaker.Hide()
                btnNextHunter.Hide()
                grpHunterDialog.Hide()
                btnNextStart.Show()
                grpChoice.Show()
                picHunterHutBG.Show()
                picHunterBG.Hide()
            End If
        End If

        'Default Conversation 3'
        If RandomNumber = 3 Then
            If Counter = 1 Then
                lblSpeaker.Show()
                lblSpeaker.Text = "Hunter"
                lblStart1stLine.Show()
                lblStart1stLine.Text = "That accursed wolf, I still can't track it down."
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()

                picHunterHutBG.Hide()
                picHunterBG.Show()
            End If
            If Counter >= 2 Then
                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                lblSpeaker.Hide()
                btnNextHunter.Hide()
                grpHunterDialog.Hide()
                btnNextStart.Show()
                grpChoice.Show()
                picHunterHutBG.Show()
                picHunterBG.Hide()
            End If
        End If
    End Sub

    Private Sub cmdLeave_Click(sender As Object, e As EventArgs) Handles cmdLeave.Click
        frmGame_Start.txtTime.Text += 1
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

        If frmGame_Start.txtTime.Text <= 3 Then
            frmVillage_Entrance.Show()
            Me.Close()
        End If
    End Sub
End Class