Public Class frmBakery_Room1
    Dim Counter As Integer = 0
    Private Sub btnNextStart_Click(sender As Object, e As EventArgs) Handles btnNextStart.Click
        Counter += 1
        If Counter = 1 Then
            grpChoiceR1.Show()
            If frmGame_Start.txtBakeProg.Text = 0 Then
                cmdBakeryR1Investigate.Show()
            ElseIf frmGame_Start.txtBakeProg.Text <> 0 Then
                cmdBakeryR1Investigate.Hide()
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

        lblLocation.Text = "Location: Bakery"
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

    Private Sub cmdBakeryR1Investigate_Click(sender As Object, e As EventArgs) Handles cmdBakeryR1Investigate.Click
        Counter = 0
        grpBakeryDialog.Show()
        btnNextStart.Hide()
        btnNextBakeryR1Investigate.Show()
        btnNextStart.Hide()
        grpChoiceR1.Hide()

        RandomNumber = RandomValue.Next(1, 4)
    End Sub

    Private Sub btnNextBakeryR1Investigate_Click(sender As Object, e As EventArgs) Handles btnNextBakeryR1Investigate.Click
        Counter += 1

        'Investigation Result 1'
        If RandomNumber = 1 Then
            If Counter = 1 Then
                lblSpeaker.Show()
                lblSpeaker.Text = ""
                lblStart1stLine.Show()
                lblStart1stLine.Text = "the room was neatly cleaned. It looks like the rooms was dusted and even the floor mopped."
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
            ElseIf Counter >= 2 Then
                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
                lblSpeaker.Hide()
                grpBakeryDialog.Hide()
                btnNextStart.Show()
                grpChoiceR1.Show()
                frmGame_Start.txtTime.Text += 1
                frmGame_Start.txtBakeryAttempt.Text += 1
            End If
        End If

        'Investigation Result 2'
        If RandomNumber = 2 Then
            If Counter = 1 Then
                lblSpeaker.Show()
                lblSpeaker.Text = ""
                lblStart1stLine.Show()
                lblStart1stLine.Text = "A map is pinned on the wall, with some parts of the road and forest marked"
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
            ElseIf Counter >= 2 Then
                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
                lblSpeaker.Hide()
                grpBakeryDialog.Hide()
                btnNextStart.Show()
                grpChoiceR1.Show()
                frmGame_Start.txtTime.Text += 1
                frmGame_Start.txtBakeryAttempt.Text += 1
            End If
        End If

        'Investigation Result 3'
        If RandomNumber = 3 Then
            If Counter = 1 Then
                lblSpeaker.Show()
                lblSpeaker.Text = ""
                lblStart1stLine.Show()
                lblStart1stLine.Text = "you look under the table, there was a sack containing valuables like rings, combs, and necklaces."
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
            ElseIf Counter = 2 Then
                lblStart2ndLine.Show()
                lblStart2ndLine.Text = "A part of you found it strange for a baker to have this many accessories,"
            ElseIf Counter = 3 Then
                lblStart3rdLine.Show()
                lblStart3rdLine.Text = "but found it reasonable for him to hide it away considering its value."
            ElseIf Counter >= 4 Then
                lblStart1stLine.Hide()
                lblStart2ndLine.Hide()
                lblStart3rdLine.Hide()
                lblStart4thLine.Hide()
                lblSpeaker.Hide()
                grpBakeryDialog.Hide()
                btnNextStart.Show()
                grpChoiceR1.Show()
                frmGame_Start.txtTime.Text += 1
                frmGame_Start.txtBakeryAttempt.Text += 1
                frmGame_Start.txtBakeProg.Text += 1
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

    Private Sub cmdBakery2ndFExit_Click(sender As Object, e As EventArgs) Handles cmdBakery2ndFExit.Click
        frmBakery_2nd_Floor.Show()
        Me.Hide()
    End Sub
End Class