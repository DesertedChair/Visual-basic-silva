Imports System.Reflection

Public Class frmInn_Room_1
    Dim Counter As Integer = 0

    Private Sub btnNextStart_Click(sender As Object, e As EventArgs) Handles btnNextStart.Click
        Counter += 1

        If Counter = 1 Then
            grpChoiceR1.Show()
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

    Private Sub cmdInnR1Investigate_Click_1(sender As Object, e As EventArgs) Handles cmdInnR1Investigate.Click
        Counter = 0
        grpInnDialog.Show()
        btnNextStart.Hide()
        btnNextInnR1Investigate.Show()
        btnNextStart.Hide()
        grpChoiceR1.Hide()
    End Sub

    Private Sub btnNextInnR1Investigate_Click(sender As Object, e As EventArgs) Handles btnNextInnR1Investigate.Click
        Counter += 1

        If Counter = 1 Then
            grpInnDialog.Show()
            lblSpeaker.Show()
            lblSpeaker.Text = frmGame_Start.txtName.Text
            lblStart1stLine.Show()
            lblStart1stLine.Text = "You notice a gleam near the edge of a rug. Upon closer inspection, it was a key."
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
        End If
        If Counter = 2 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.ForeColor = Color.Blue
            lblStart2ndLine.Text = "[Acquired Cellar Key]"
        End If
        If Counter >= 3 Then
            lblStart1stLine.Hide()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblStart2ndLine.ForeColor = Color.Black
            lblSpeaker.Hide()
            grpInnDialog.Hide()
            btnNextStart.Show()
            grpChoiceR1.Show()

            frmGame_Start.txtTime.Text += 1
            frmGame_Start.txtInnAttempt.Text += 1
            frmGame_Start.txtInnprog.Text += 1
            frmGame_Start.txtCellarKey.Text += 1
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
    Private Sub cmdLeaveR1_Click_1(sender As Object, e As EventArgs) Handles cmdLeaveR1.Click
        frmInn_2nd_Floor.Show()
        Me.Hide()
    End Sub


End Class