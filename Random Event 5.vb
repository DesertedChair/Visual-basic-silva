Imports System.Reflection
Public Class frmRandom_Event_5

    Dim Counter As Integer = 0

    Private Sub btnNextStart_Click(sender As Object, e As EventArgs) Handles btnNextStart.Click
        Counter += 1
        If Counter = 1 Then
            grpEvent5Dialog.Show()
            btnNextEvent5.Show()
            btnNextStart.Hide()
            btnTakeIt.Hide()
            Counter = 0
        End If
    End Sub

    Private Sub btnNextEvent5_Click(sender As Object, e As EventArgs) Handles btnNextEvent5.Click
        Counter += 1

        If Counter = 1 Then
            grpEvent5Dialog.Show()
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.Text = "You passed by the tree as you go on your walk in the plaza, A ripe-looking apple hangs low on a branch."
        ElseIf Counter = 2 Then
            grpChoice.Show()
        End If
    End Sub

    Private Sub cmdTake_Click(sender As Object, e As EventArgs) Handles cmdTake.Click
        grpEvent5Dialog.Show()
        grpChoice.Hide()
        lblStart1stLine.Hide()
        lblStart2ndLine.Hide()
        lblStart3rdLine.Hide()
        lblStart4thLine.Hide()
        btnNextEvent5.Hide()
        btnNextStart.Hide()
        btnTakeIt.Show()

        Counter = 0
    End Sub

    Private Sub cmdLeave_Click(sender As Object, e As EventArgs) Handles cmdLeave.Click
        frmPlaza.Show()
        Me.Close()
    End Sub

    Private Sub btnTakeIt_Click(sender As Object, e As EventArgs) Handles btnTakeIt.Click
        Counter += 1

        If Counter = 1 Then
            grpEvent5Dialog.Show()
            lblStart1stLine.Show()
            lblStart2ndLine.Hide()
            lblStart3rdLine.Hide()
            lblStart4thLine.Hide()
            lblSpeaker.Show()
            lblSpeaker.Text = ""
            lblStart1stLine.ForeColor = Color.Blue
            lblStart1stLine.Text = "[Obtained Food]"
            frmGame_Start.txtFood.Text += 3
            If frmGame_Start.txtSanity.Text <= 95 Then
                frmGame_Start.txtSanity.Text += 5
            End If
        ElseIf Counter >= 2 Then
            lblStart1stLine.ForeColor = Color.Black
            frmPlaza.Show()
            Me.Close()
        End If
    End Sub
End Class