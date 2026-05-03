Public Class frmVillage_Entrance

    Dim Counter As Integer = 0

    Private Sub frmVillage_Entrance_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If frmGame_Start.txtNight.Text = 0 Then
            picVillageEntranceBG.Show()
            picVillageEntranceNightBG.Hide()
        End If
        If frmGame_Start.txtNight.Text = 1 Then
            picVillageEntranceNightBG.Show()
            picVillageEntranceBG.Hide()
        End If

        If frmGame_Start.txtBakeProg.Text >= 4 And frmGame_Start.txtInnprog.Text >= 3 Then
            cmdEND4.Show()
        ElseIf frmGame_Start.txtBakeProg.Text < 4 And frmGame_Start.txtInnprog.Text < 3 Then
            cmdEND4.Hide()
        End If
    End Sub
    'This is the Dialog Box'
    Public Sub btnNextStart_Click(sender As Object, e As EventArgs) Handles btnNextStart.Click
        Counter += 1

        If frmGame_Start.txtVillEntCounter.Text = 0 And Counter = 1 Then
            picVillageEntranceDialog.Show()
            lblStart1stLine.Show()
            lblSpeaker.Show()
            lblSpeaker.Text = frmGame_Start.txtName.Text
        End If

        If frmGame_Start.txtVillEntCounter.Text = 0 And Counter = 2 Then
            lblStart2ndLine.Show()
        End If

        If frmGame_Start.txtVillEntCounter.Text = 0 And Counter = 3 Then
            lblStart3rdLine.Show()
        End If

        If frmGame_Start.txtVillEntCounter.Text = 0 And Counter = 4 Then
            lblStart4thLine.Show()
        End If

        If frmGame_Start.txtVillEntCounter.Text = 0 And Counter = 5 Then
            lblStart1stLine.Text = "least figure out the curlpits identity would give me enough credit"
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
        End If

        If frmGame_Start.txtVillEntCounter.Text = 0 And Counter = 6 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "for a suitable position in the kingdom."
        End If

        If frmGame_Start.txtVillEntCounter.Text = 0 And Counter = 7 Then
            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "I should probably explore this village first and introduce myself"
        End If

        If frmGame_Start.txtVillEntCounter.Text = 0 And Counter = 8 Then
            lblStart4thLine.Show()
            lblStart4thLine.Text = "to the people before starting my investigations."
            frmGame_Start.txtVillEntCounter.Text += 1
        End If

        If Counter = 8 Then
            grpChoice.Show()
        End If

        If frmGame_Start.txtBakeProg.Text >= 4 And frmGame_Start.txtInnprog.Text >= 3 And frmGame_Start.txtSanity.Text >= 20 Then
            cmdEND4.Show()
        End If

        If (frmGame_Start.txtBakerLife.Text <= 0 And frmGame_Start.txtInteracRedHood.Text >= 3) Or (frmGame_Start.txtInnkeeperLife.Text <= 0 And frmGame_Start.txtInteracRedHood.Text >= 3) Then
            cmdRedHood.Show()
        ElseIf (frmGame_Start.txtBakerLife.Text = 1 And frmGame_Start.txtInteracRedHood.Text < 3) Or (frmGame_Start.txtInnkeeperLife.Text = 1 And frmGame_Start.txtInteracRedHood.Text < 3) Then
            cmdRedHood.Hide()
        End If

        If frmGame_Start.txtVillEntCounter.Text >= 1 Then
            grpChoice.Show()
        End If


    End Sub
    'This is the Status Screen'
    Public Sub cmdStatusScreen_Click(sender As Object, e As EventArgs) Handles cmdStatScreen.Click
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

        lblLocation.Text = "Location: Village Entrance"

    End Sub

    Public Sub btnStatusClose_Click(sender As Object, e As EventArgs) Handles btnStatusClose.Click
        grpStatScreen.Hide()
    End Sub
    'This is the Inventory'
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

    Private Sub btnInventoryClose_Click(sender As Object, e As EventArgs) Handles btnInventoryClose.Click
        grpInventory.Hide()
    End Sub
    'Item consumption'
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

    Private Sub cmdPlaza_Click(sender As Object, e As EventArgs) Handles cmdPlaza.Click
        frmPlaza.Show()
        Me.Close()
    End Sub

    Private Sub cmdForest_Click(sender As Object, e As EventArgs) Handles cmdForest.Click
        frmForest.Show()
        Me.Close()
    End Sub

    Private Sub cmdEND4_Click(sender As Object, e As EventArgs) Handles cmdEND4.Click
        frmEND_4.Show()
        Me.Close()
    End Sub

    Private Sub cmdRedHood_Click(sender As Object, e As EventArgs) Handles cmdRedHood.Click
        frmChoice.Show()
        Me.Hide()
    End Sub
End Class