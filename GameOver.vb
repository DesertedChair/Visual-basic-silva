Public Class frmGameOver
    Dim Counter As Integer = 0
    Private Sub frmGameOver_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        grpGameOverDialog.Show()
        lblSpeaker.Hide()
        lblStart1stLine.Show()
        lblStart1stLine.Text = "END " + frmGame_Start.txtGameOver.Text + "/7"
        lblStart2ndLine.Hide()
        cmdYes.Hide()
        cmdNo.Hide()
    End Sub

    Private Sub btnGameOver_Click(sender As Object, e As EventArgs) Handles btnGameOver.Click
        Counter += 1

        If Counter = 1 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "Would you like to play again?"
        ElseIf Counter = 2 Then
            cmdYes.Show()
            cmdNo.Show()
        End If
    End Sub

    Private Sub cmdYes_Click(sender As Object, e As EventArgs) Handles cmdYes.Click
        frmMenu.Show()
        Me.Close()
        ResetGame()
    End Sub
    Private Sub ResetGame()
        frmGame_Start.txtHealth.Text = 100
        frmGame_Start.txtHunger.Text = 100
        frmGame_Start.txtHydration.Text = 100
        frmGame_Start.txtSanity.Text = 70
        frmGame_Start.txtDay.Text = 1
        frmGame_Start.txtTime.Text = 0
        frmGame_Start.txtNight.Text = 0
        frmGame_Start.txtFirstAid.Text = 1
        frmGame_Start.txtFood.Text = 5
        frmGame_Start.txtWater.Text = 5
        frmGame_Start.txtSedative.Text = 1
        frmGame_Start.txtBackKey.Text = 0
        frmGame_Start.txtInnKey.Text = 0
        frmGame_Start.txtCellarKey.Text = 0
        frmGame_Start.txtKnife.Text = 0
        frmGame_Start.txtForestMap.Text = 0
        frmGame_Start.txtBakeProg.Text = 0
        frmGame_Start.txtInnprog.Text = 0
        frmGame_Start.txtWolfCounter.Text = 0
        frmGame_Start.txtBakeryAttempt.Text = 0
        frmGame_Start.txtInnAttempt.Text = 0
        frmGame_Start.txtBakerLife.Text = 1
        frmGame_Start.txtInnkeeperLife.Text = 1
        frmGame_Start.txtVillagechiefLife.Text = 1
        frmGame_Start.txtMidladyLife.Text = 1
        frmGame_Start.txtLittlegirlLife.Text = 1
        frmGame_Start.txtCarpenterLife.Text = 1
        frmGame_Start.txtLumberjackLife.Text = 1
        frmGame_Start.txtInteracBaker.Text = 0
        frmGame_Start.txtInteracInnkeeper.Text = 0
        frmGame_Start.txtInteracVillageChief.Text = 0
        frmGame_Start.txtInteracMidlady.Text = 0
        frmGame_Start.txtInteracTraveler.Text = 0
        frmGame_Start.txtInteracHunter.Text = 0
        frmGame_Start.txtInteracRedHood.Text = 0

        frmGame_Start.txtNextStart.Text = 0
        frmGame_Start.txtVillEntCounter.Text = 0
        frmGame_Start.txtForestCounter.Text = 0
        frmGame_Start.txtGameOver.Text = 0
    End Sub

    Private Sub cmdNo_Click(sender As Object, e As EventArgs) Handles cmdNo.Click
        End
    End Sub
End Class