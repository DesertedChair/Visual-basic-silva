Public Class frmBackrooms
    Dim Counter As Integer = 0

    Private Sub btnNextStart_Click(sender As Object, e As EventArgs) Handles btnNextStart.Click
        Counter += 1

        If Counter = 1 Then
            grpChoice.Show()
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

    Private Sub cmdBakeryBackroomInvestigate_Click(sender As Object, e As EventArgs) Handles cmdBakeryBackroomInvestigate.Click
        Counter = 0
        grpBakeryBackroomDialog.Show()
        btnNextStart.Hide()
        btnNextBakeryBackroomInvestigate.Show()
        btnNextStart.Hide()
        grpChoice.Hide()
    End Sub

    Private Sub btnBakeryBackroomInvestigate_Click(sender As Object, e As EventArgs) Handles btnNextBakeryBackroomInvestigate.Click
        Counter += 1

        If Counter = 1 Then
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Show()
            lblStart1stLine.Text = "Knives of different shapes and sizes are hanged on the wall."
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
        ElseIf Counter = 2 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "bones and skulls are displyed on shelves, jars filled with dark red liquids."
        ElseIf Counter = 3 Then
            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "You take a look at the papers spawled on top of the table."
        ElseIf Counter = 4 Then
            lblStart4thLine.Show()
            lblStart4thLine.Text = "They were recipes for pastries; like muffins, cookies, and other types of bread."
        ElseIf Counter = 5 Then
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Show()
            lblStart1stLine.Text = "You take a book on the side of the table."
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
        ElseIf Counter = 6 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "It was a handwritten book detailing how you can use human blood as a component for flour,"
        ElseIf Counter = 7 Then
            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "and some organs and fats for bread and pies."
        ElseIf Counter >= 8 Then
            lblStart1stLine.Hide()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Hide()
            grpBakeryBackroomDialog.Hide()
            btnNextStart.Show()
            grpChoice.Show()
            frmGame_Start.txtTime.Text += 1
            frmGame_Start.txtBakeryAttempt.Text += 1
            frmGame_Start.txtBakeProg.Text += 5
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

    Private Sub cmdBakeryBackroomExit_Click(sender As Object, e As EventArgs) Handles cmdBakeryBackroomExit.Click
        frmBakery.Show()
        Me.Close()
    End Sub
End Class