Imports System.IO
Imports Comprog_Finals_Game___Title_Screen.frmPlayer_s_Room

Public Class frmMenu
    Public Sub btnStart_Click(sender As Object, e As EventArgs) Handles btnStart.Click
        frmLoading.Show()
        Me.Hide()
    End Sub

    Private Sub cmdLoad_Click(sender As Object, e As EventArgs) Handles cmdLoad.Click
        Dim loadedData As GameData = LoadGameData()
        If loadedData IsNot Nothing Then
            MessageBox.Show($"Player Name: {loadedData.PlayerName}", "Loaded Game Data", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Else
            MessageBox.Show("Not saved game data found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub
    Public Function LoadGameData() As GameData
        Dim filePath As String = "C:\Users\GameData.txt"
        If File.Exists(filePath) Then
            Using reader As New StreamReader(filePath)
                Dim data As New GameData()
                Dim line As String = reader.ReadLine()
                If line.StartsWith("PlayerName: ") Then
                    data.PlayerName = line.Substring("PlayerName: ".Length)
                End If
                Return data
            End Using
        Else
            Return Nothing
        End If
    End Function

    Private Sub btnCredits_Click(sender As Object, e As EventArgs) Handles btnCredits.Click
        frmCredits.Show()
        Me.Hide()
    End Sub

    Private Sub mnuCredits_Click(sender As Object, e As EventArgs) Handles CreditsToolStripMenuItem.Click
        frmCredits.Show()
        Me.Hide()
    End Sub

    Private Sub mnuExit_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem.Click
        End
    End Sub
End Class
