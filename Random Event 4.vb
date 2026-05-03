Public Class frmRandom_Event_4
    Dim Counter As Integer = 0

    Private Sub btnNextStart_Click(sender As Object, e As EventArgs) Handles btnNextStart.Click
        Counter += 1
        If Counter = 1 Then
            grpEvent4Dialog.Show()
            btnNextEvent4.Show()
            btnNextStart.Hide()
            btnHelp.Hide()
            Counter = 0
        End If
    End Sub

    Private Sub btnNextEvent4_Click(sender As Object, e As EventArgs) Handles btnNextEvent4.Click
        Counter += 1

        If Counter = 1 Then
            grpEvent4Dialog.Show()
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "A little girl is walking, running around, holding a flower basket."
        ElseIf Counter = 2 Then
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "She trips, and with a tumble drops the flowers."
        ElseIf Counter >= 3 Then
            grpChoice.Show()
        End If
    End Sub

    Private Sub cmdHelp_Click(sender As Object, e As EventArgs) Handles cmdHelp.Click
        grpEvent4Dialog.Show()
        grpChoice.Hide()
        lblStart1stLine.Hide()
        lblStart2ndLine.Hide()
        lblStart3rdLine.Hide()
        lblStart4thLine.Hide()
        btnNextEvent4.Hide()
        btnNextStart.Hide()
        btnHelp.Show()

        Counter = 0
    End Sub

    Private Sub cmdLeave_Click(sender As Object, e As EventArgs) Handles cmdLeave.Click
        frmPlaza.Show()
        Me.Close()
    End Sub

    Private Sub btnHelp_Click(sender As Object, e As EventArgs) Handles btnHelp.Click
        Counter += 1

        If Counter = 1 Then
            grpEvent4Dialog.Show()
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = frmGame_Start.txtName.Text
            lblStart1stLine.Text = "Are you okay?"
        ElseIf Counter = 2 Then
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart2ndLine.Show()
            lblStart2ndLine.Text = "The girl nodded. Steadying her feet, she brushed the dirt from her knees."
            If frmGame_Start.txtFood.Text <= 90 Then
                frmGame_Start.txtSanity.Text += 10
            End If
        ElseIf Counter >= 3 Then
            frmPlaza.Show()
            Me.Close()
        End If
    End Sub
End Class