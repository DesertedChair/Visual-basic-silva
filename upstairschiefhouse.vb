Imports System.Reflection

Public Class frmupstairschiefhouse
    Dim Counter As Integer = 0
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

        lblLocation.Text = "Location: Village Chief's House - Second floor"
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

    Private Sub cmdchiefhouseUpstairsleftdoor_Click(sender As Object, e As EventArgs) Handles cmdchiefhouseUpstairsleftdoor.Click
        Counter = 0
        grpChiefhouseDialog.Show()
        btnNextStartchief.Hide()
        grpChoice.Hide()
        cmdNextchiefhouseInvestigateleftdoor.Show()
        cmdNextchiefhouseInvestigaterightdoor.Hide()

    End Sub

    Private Sub cmdNextchiefhouseInvestigate_Click(sender As Object, e As EventArgs) Handles cmdNextchiefhouseInvestigateleftdoor.Click
        Counter += 1
        If Counter = 1 Then
            lblSpeaker.Show()
            lblSpeaker.Text = frmGame_Start.txtName.Text
            lblStart1stLine.Show()
            lblStart1stLine.Text = "..."
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
        End If
        If Counter = 2 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "Whoops, looks like the door is locked."
        End If
        If Counter = 3 Then
            lblStart1stLine.Hide()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Hide()
            grpChiefhouseDialog.Hide()
            btnNextStartchief.Hide()
            grpChoice.Show()
        End If
    End Sub

    Private Sub btnNextStartchief_Click(sender As Object, e As EventArgs)
        Counter += 1
        If Counter = 1 Then
            grpChoice.Show()
        End If
    End Sub

    Private Sub cmdchiefhouseUpstairsrightdoor_Click(sender As Object, e As EventArgs) Handles cmdchiefhouseUpstairsrightdoor.Click
        Counter = 0
        grpChiefhouseDialog.Show()
        btnNextStartchief.Hide()
        grpChoice.Hide()
        cmdNextchiefhouseInvestigaterightdoor.Show()
        cmdNextchiefhouseInvestigateleftdoor.Hide()

    End Sub

    Private Sub cmdchiefdownstairs_Click(sender As Object, e As EventArgs) Handles cmdchiefdownstairs.Click
        Me.Hide()
        frmVillage_Chief_s_House.Show()
    End Sub

    Private Sub btnNextStartchief_Click_1(sender As Object, e As EventArgs) Handles btnNextStartchief.Click
        Counter += 1
        RandomNumber = RandomValue.Next(1, 2)
        If Counter = 1 Then
            grpChoice.Show()
        End If
    End Sub

    Private Sub cmdNextchiefhouseInvestigaterightdoor_Click(sender As Object, e As EventArgs) Handles cmdNextchiefhouseInvestigaterightdoor.Click
        Counter += 1
        If Counter = 1 Then
            lblSpeaker.Show()
            lblSpeaker.Text = frmGame_Start.txtName.Text
            lblStart1stLine.Show()
            lblStart1stLine.Text = "..."
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
        End If
        If Counter = 2 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "Looks like this one is locked either."
        End If
        If Counter = 3 Then
            lblStart1stLine.Hide()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Hide()
            grpChiefhouseDialog.Hide()
            btnNextStartchief.Hide()
            grpChoice.Show()
        End If
    End Sub
End Class