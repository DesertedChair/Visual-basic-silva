Public Class frmLoading

    Public Sub timMenu_Tick(sender As Object, e As EventArgs) Handles timMenu.Tick

        lblProgress.Text = pbLoading.Value & "%"

        pbLoading.Value += 1

        If pbLoading.Value > 40 Then
            lblLoadText.Text = "Loading... Please Wait"
        End If

        If pbLoading.Value > 70 Then
            lblLoadText.Text = "Almost done..."
        End If

        If pbLoading.Value = 100 Then
            lblLoadText.Text = "Launching Application."
            frmGame_Start.Show()
            Me.Close()
            timMenu.Dispose()
        End If
    End Sub
End Class