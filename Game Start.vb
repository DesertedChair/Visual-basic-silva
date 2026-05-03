Public Class frmGame_Start

    Dim Counter As Integer = 0
    Public Sub btnNextStart_Click(sender As Object, e As EventArgs) Handles btnNextStart.Click
        Counter += 1

        'Variables stored inside the database'
        txtHealth.Text = 100
        txtHunger.Text = 100
        txtHydration.Text = 100
        txtSanity.Text = 70
        txtDay.Text = 1
        txtTime.Text = 0
        txtNight.Text = 0
        txtFirstAid.Text = 1
        txtFood.Text = 5
        txtWater.Text = 5
        txtSedative.Text = 1
        txtBackKey.Text = 0
        txtInnKey.Text = 0
        txtCellarKey.Text = 0
        txtKnife.Text = 0
        txtForestMap.Text = 0
        txtBakeProg.Text = 0
        txtInnprog.Text = 0
        txtWolfCounter.Text = 0
        txtBakeryAttempt.Text = 0
        txtInnAttempt.Text = 0
        txtBakerLife.Text = 1
        txtInnkeeperLife.Text = 1
        txtVillagechiefLife.Text = 1
        txtMidladyLife.Text = 1
        txtLittlegirlLife.Text = 1
        txtCarpenterLife.Text = 1
        txtLumberjackLife.Text = 1
        txtInteracBaker.Text = 0
        txtInteracInnkeeper.Text = 0
        txtInteracVillageChief.Text = 0
        txtInteracMidlady.Text = 0
        txtInteracTraveler.Text = 0
        txtInteracHunter.Text = 0
        txtInteracRedHood.Text = 0

        txtNextStart.Text = 0
        txtVillEntCounter.Text = 0
        txtForestCounter.Text = 0
        txtGameOver.Text = 0

        If Counter = 1 Then
            picStartDialog.Show()
            lblStart1stLine.Show()
        End If

        If Counter = 2 Then
            lblStart2ndLine.Show()
        End If

        If Counter = 3 Then
            lblStart3rdLine.Show()
        End If

        If Counter = 4 Then
            lblStart4thLine.Show()
        End If

        If Counter = 5 Then
            lblStart1stLine.Text = "The village is not exactly what you would call a frontier, but is near the road heading to one."
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
        End If

        If Counter = 6 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "The village does receive a fair amount of people passing by every now and then but most avoid it for"
        End If

        If Counter = 7 Then
            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "now."
        End If

        If Counter = 8 Then
            lblStart4thLine.Show()
            lblStart4thLine.Text = "As of now, the kingdoms' soldiers are currently busy dealing"
        End If

        If Counter = 9 Then
            lblStart1stLine.Text = "with the countries affairs to send some people to investigate."
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
        End If

        If Counter = 10 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "Thus, driven by curiosity, you venture forth to the said village"
        End If

        If Counter = 11 Then
            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "to see things for yourself."
        End If

        If Counter = 12 Then
            lblStart1stLine.Text = "I did not come here under any authority, "
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
        End If

        If Counter = 13 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "it would spell trouble if anything unsightly happens and an official "
        End If

        If Counter = 14 Then
            lblStart3rdLine.Show()
            lblStart3rdLine.Text = "from the capital were to know of my involvement."
        End If

        If Counter = 15 Then
            lblStart4thLine.Show()
            lblStart4thLine.Text = "It might be wise to choose an alias for myself that I could use throughout this journey"
        End If

        If Counter = 16 Then
            lblStart1stLine.Text = "What should I call myself?"
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
        End If

        If Counter = 17 Then
            lblSpeaker.Hide()
            lblStart1stLine.Hide()
            btnNameOk.Show()
            txtName.Show()
            grpChoice.Show()
            picStartDialog.Hide()
            txtName.Focus()
        End If
    End Sub
    Private Sub ResetGame()
        txtHealth.Text = 100
        txtHunger.Text = 100
        txtHydration.Text = 100
        txtSanity.Text = 70
        txtDay.Text = 1
        txtTime.Text = 0
        txtNight.Text = 0
        txtFirstAid.Text = 1
        txtFood.Text = 5
        txtWater.Text = 5
        txtSedative.Text = 1
        txtBackKey.Text = 0
        txtInnKey.Text = 0
        txtCellarKey.Text = 0
        txtKnife.Text = 0
        txtForestMap.Text = 0
        txtBakeProg.Text = 0
        txtInnprog.Text = 0
        txtWolfCounter.Text = 0
        txtBakeryAttempt.Text = 0
        txtInnAttempt.Text = 0
        txtBakerLife.Text = 1
        txtInnkeeperLife.Text = 1
        txtVillagechiefLife.Text = 1
        txtMidladyLife.Text = 1
        txtLittlegirlLife.Text = 1
        txtCarpenterLife.Text = 1
        txtLumberjackLife.Text = 1
        txtInteracBaker.Text = 0
        txtInteracInnkeeper.Text = 0
        txtInteracVillageChief.Text = 0
        txtInteracMidlady.Text = 0
        txtInteracTraveler.Text = 0
        txtInteracHunter.Text = 0
        txtInteracRedHood.Text = 0

        txtNextStart.Text = 0
        txtVillEntCounter.Text = 0
        txtForestCounter.Text = 0
        txtGameOver.Text = 0
    End Sub

    Public Sub btnNameOk_Click(sender As Object, e As EventArgs) Handles btnNameOk.Click
        lblName.Show()
        lblName.Text = "Do I wish to call myself " + txtName.Text + "?"
        btnNameYes.Show()
        btnNameNo.Show()
    End Sub
    Public Sub btnNameYes_Click(sender As Object, e As EventArgs) Handles btnNameYes.Click
        frmVillage_Entrance.Show()
        Me.Hide()
    End Sub

    Public Sub btnNameNo_Click(sender As Object, e As EventArgs) Handles btnNameNo.Click
        lblName.Hide()
        btnNameYes.Hide()
        btnNameNo.Hide()
        txtName.Text = ""
        txtName.Focus()
    End Sub

    Dim PlayerName As String
    Public Sub lblSpeaker_Click(sender As Object, e As EventArgs) Handles lblSpeaker.Click
        lblSpeaker.Text = txtName.Text
        txtName.Text = PlayerName
    End Sub

    Public Sub txtName_TextChanged(sender As Object, e As EventArgs) Handles txtName.TextChanged

    End Sub
End Class