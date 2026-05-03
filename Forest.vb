Public Class frmForest
    Dim Counter As Integer = 0

    Private Sub frmForest_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        frmGame_Start.txtForestCounter.Text = 0

        ForestDay.Play()

        If frmGame_Start.txtNight.Text = 0 Then
            picForest1BG.Show()
            picForest2BG.Hide()
            picForest3BG.Hide()
            picForest4BG.Hide()
            picForest5BG.Hide()
            picForestNight1BG.Hide()
            picForestNight2BG.Hide()
            picForestNight3BG.Hide()
            picForestNight4BG.Hide()
            picForestNight5BG.Hide()
            picLookUp1.Hide()
            picLookUp2.Hide()
            picLookUp3.Hide()
        ElseIf frmGame_Start.txtNight.Text >= 1 Then
            picForest1BG.Hide()
            picForest2BG.Hide()
            picForest3BG.Hide()
            picForest4BG.Hide()
            picForest5BG.Hide()
            picForestNight1BG.Show()
            picForestNight2BG.Hide()
            picForestNight3BG.Hide()
            picForestNight4BG.Hide()
            picForestNight5BG.Hide()
            picLookUp1.Hide()
            picLookUp2.Hide()
            picLookUp3.Hide()
        End If
        If frmGame_Start.txtHealth.Text <= 5 Then
            MessageBox.Show("You died of your injuries.")
            Me.Hide()
            frmGameOver.Show()
        ElseIf frmGame_Start.txtHunger.Text <= 5 Then
            MessageBox.Show("You have died of starvation.")
            Me.Hide()
            frmGameOver.Show()
        ElseIf frmGame_Start.txtHydration.Text <= 5 Then
            MessageBox.Show("You have died of dehydration.")
            Me.Hide()
            frmGameOver.Show()
        End If
    End Sub

    Private Sub btnNextStart_Click(sender As Object, e As EventArgs) Handles btnNextStart.Click
        Counter += 1

        If Counter = 1 Then
            grpChoiceF1.Show()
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

        lblLocation.Text = "Location: Forest"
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
    Private Sub CheckPlayerStatus()
        If frmGame_Start.txtHealth.Text <= 1 Then
            MessageBox.Show("You died of your injuries.")
            frmGameOver.Show()
            Me.Hide()
            ResetGame()
        ElseIf frmGame_Start.txtHunger.Text <= 1 Then
            MessageBox.Show("You have died of starvation.")
            frmGameOver.Show()
            Me.Hide()
            ResetGame()
        ElseIf frmGame_Start.txtHydration.Text <= 1 Then
            MessageBox.Show("You have died of dehydration.")
            frmGameOver.Show()
            Me.Hide()
            ResetGame()
        End If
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
    Private Sub Explore()
        frmGame_Start.txtHunger.Text -= 5
        frmGame_Start.txtHydration.Text -= 5

        Dim rng As New Random()
        Dim outcome As Integer = rng.Next(1, 21)

        Select Case outcome
            Case 1 To 3
                frmGame_Start.txtHealth.Text -= 10
                MessageBox.Show("You have tripped on some twigs and received 10 Health damage.")
            Case 4 To 5
                frmGame_Start.txtHealth.Text -= 20
                MessageBox.Show("You have been attacked by a wild animal leading to 20 Health damage.")
            Case 6 To 19
                MessageBox.Show("You have explored deeper into the forest.")
            Case 20
                frmGame_Start.txtSanity.Text -= 10
                MessageBox.Show("You have experienced a mildly disturbing hallucination, Sanity is reduced by 10.")
        End Select
        CheckPlayerStatus()
    End Sub
    Private Sub cmdF1Left_Click(sender As Object, e As EventArgs) Handles cmdF1Left.Click
        Counter += 1
        frmGame_Start.txtForestCounter.Text += 1
        Explore()

        If frmGame_Start.txtInnprog.Text >= 3 Then
            cmdLookAround.Show()
        ElseIf frmGame_Start.txtInnprog.Text <> 3 Then
            cmdLookAround.Hide()
        End If

        If Counter = 2 And frmGame_Start.txtNight.Text >= 1 Then
            cmdLookUp1.Show()
        ElseIf Counter <> 2 And frmGame_Start.txtNight.Text = 0 Then
            cmdLookUp1.Hide()
        End If
        If Counter = 3 And frmGame_Start.txtNight.Text >= 1 Then
            cmdLookUp2.Show()
        ElseIf Counter <> 3 And frmGame_Start.txtNight.Text = 0 Then
            cmdLookUp2.Hide()
        End If
        If Counter = 4 And frmGame_Start.txtNight.Text >= 1 Then
            cmdLookUp3.Show()
        ElseIf Counter <> 4 And frmGame_Start.txtNight.Text = 0 Then
            cmdLookUp3.Hide()
        End If

        'At Day'
        If Counter = 1 And frmGame_Start.txtNight.Text = 0 Then
            picForest1BG.Hide()
            picForest2BG.Show()
            picForest3BG.Hide()
            picForest4BG.Hide()
            picForest5BG.Hide()
            picForestNight1BG.Hide()
            picForestNight2BG.Hide()
            picForestNight3BG.Hide()
            picForestNight4BG.Hide()
            picForestNight5BG.Hide()
            picLookUp1.Hide()
            picLookUp2.Hide()
            picLookUp3.Hide()
        ElseIf Counter = 2 And frmGame_Start.txtNight.Text = 0 Then
            picForest1BG.Hide()
            picForest2BG.Hide()
            picForest3BG.Show()
            picForest4BG.Hide()
            picForest5BG.Hide()
            picForestNight1BG.Hide()
            picForestNight2BG.Hide()
            picForestNight3BG.Hide()
            picForestNight4BG.Hide()
            picForestNight5BG.Hide()
            picLookUp1.Hide()
            picLookUp2.Hide()
            picLookUp3.Hide()
        ElseIf Counter = 3 And frmGame_Start.txtNight.Text = 0 Then
            picForest1BG.Hide()
            picForest2BG.Hide()
            picForest3BG.Hide()
            picForest4BG.Show()
            picForest5BG.Hide()
            picForestNight1BG.Hide()
            picForestNight2BG.Hide()
            picForestNight3BG.Hide()
            picForestNight4BG.Hide()
            picForestNight5BG.Hide()
            picLookUp1.Hide()
            picLookUp2.Hide()
            picLookUp3.Hide()
        ElseIf Counter = 4 And frmGame_Start.txtNight.Text = 0 Then
            picForest1BG.Hide()
            picForest2BG.Hide()
            picForest3BG.Hide()
            picForest4BG.Hide()
            picForest5BG.Show()
            picForestNight1BG.Hide()
            picForestNight2BG.Hide()
            picForestNight3BG.Hide()
            picForestNight4BG.Hide()
            picForestNight5BG.Hide()
            picLookUp1.Hide()
            picLookUp2.Hide()
            picLookUp3.Hide()
            'At Night'
        ElseIf Counter = 1 And frmGame_Start.txtNight.Text >= 1 Then
            picForest1BG.Hide()
            picForest2BG.Hide()
            picForest3BG.Hide()
            picForest4BG.Hide()
            picForest5BG.Hide()
            picForestNight1BG.Hide()
            picForestNight2BG.Show()
            picForestNight3BG.Hide()
            picForestNight4BG.Hide()
            picForestNight5BG.Hide()
            picLookUp1.Hide()
            picLookUp2.Hide()
            picLookUp3.Hide()
        ElseIf Counter = 2 And frmGame_Start.txtNight.Text >= 1 Then
            picForest1BG.Hide()
            picForest2BG.Hide()
            picForest3BG.Hide()
            picForest4BG.Hide()
            picForest5BG.Hide()
            picForestNight1BG.Hide()
            picForestNight2BG.Hide()
            picForestNight3BG.Show()
            picForestNight4BG.Hide()
            picForestNight5BG.Hide()
            picLookUp1.Hide()
            picLookUp2.Hide()
            picLookUp3.Hide()
        ElseIf Counter = 3 And frmGame_Start.txtNight.Text >= 1 Then
            picForest1BG.Hide()
            picForest2BG.Hide()
            picForest3BG.Hide()
            picForest4BG.Hide()
            picForest5BG.Hide()
            picForestNight1BG.Hide()
            picForestNight2BG.Hide()
            picForestNight3BG.Hide()
            picForestNight4BG.Show()
            picForestNight5BG.Hide()
            picLookUp1.Hide()
            picLookUp2.Hide()
            picLookUp3.Hide()
        ElseIf Counter = 4 And frmGame_Start.txtNight.Text >= 1 Then
            picForest1BG.Hide()
            picForest2BG.Hide()
            picForest3BG.Hide()
            picForest4BG.Hide()
            picForest5BG.Hide()
            picForestNight1BG.Hide()
            picForestNight2BG.Hide()
            picForestNight3BG.Hide()
            picForestNight4BG.Hide()
            picForestNight5BG.Show()
            picLookUp1.Hide()
            picLookUp2.Hide()
            picLookUp3.Hide()

        ElseIf Counter >= 5 Then
            If frmGame_Start.txtForestCounter.Text >= 5 And frmGame_Start.txtForestCounter.Text <= 8 Then
                frmHunter_s_Hut.Show()
                Me.Close()
            End If
            If frmGame_Start.txtForestCounter.Text >= 9 And frmGame_Start.txtForestCounter.Text <= 12 Then
                frmAbandoned_House.Show()
                Me.Close()
            End If
            If frmGame_Start.txtForestCounter.Text >= 13 And frmGame_Start.txtForestCounter.Text <= 15 Then
                frmGame_Start.txtForestCounter.Text = 0
            End If
        End If

        If frmGame_Start.txtWolfCounter.Text >= 5 Then
            frmEND_3.Show()
            Me.Close()
        End If
    End Sub

    Private Sub cmdF1Straight_Click(sender As Object, e As EventArgs) Handles cmdF1Straight.Click
        Counter += 1
        frmGame_Start.txtForestCounter.Text += 3
        Explore()

        If frmGame_Start.txtInnprog.Text >= 3 Then
            cmdLookAround.Show()
        ElseIf frmGame_Start.txtInnprog.Text <> 3 Then
            cmdLookAround.Hide()
        End If

        If Counter = 2 And frmGame_Start.txtNight.Text >= 1 Then
            cmdLookUp1.Show()
        ElseIf Counter <> 2 And frmGame_Start.txtNight.Text = 0 Then
            cmdLookUp1.Hide()
        End If
        If Counter = 3 And frmGame_Start.txtNight.Text >= 1 Then
            cmdLookUp2.Show()
        ElseIf Counter <> 3 And frmGame_Start.txtNight.Text = 0 Then
            cmdLookUp2.Hide()
        End If
        If Counter = 4 And frmGame_Start.txtNight.Text >= 1 Then
            cmdLookUp3.Show()
        ElseIf Counter <> 4 And frmGame_Start.txtNight.Text = 0 Then
            cmdLookUp3.Hide()
        End If

        'At Day'
        If Counter = 1 And frmGame_Start.txtNight.Text = 0 Then
            picForest1BG.Hide()
            picForest2BG.Show()
            picForest3BG.Hide()
            picForest4BG.Hide()
            picForest5BG.Hide()
            picForestNight1BG.Hide()
            picForestNight2BG.Hide()
            picForestNight3BG.Hide()
            picForestNight4BG.Hide()
            picForestNight5BG.Hide()
            picLookUp1.Hide()
            picLookUp2.Hide()
            picLookUp3.Hide()
        ElseIf Counter = 2 And frmGame_Start.txtNight.Text = 0 Then
            picForest1BG.Hide()
            picForest2BG.Hide()
            picForest3BG.Show()
            picForest4BG.Hide()
            picForest5BG.Hide()
            picForestNight1BG.Hide()
            picForestNight2BG.Hide()
            picForestNight3BG.Hide()
            picForestNight4BG.Hide()
            picForestNight5BG.Hide()
            picLookUp1.Hide()
            picLookUp2.Hide()
            picLookUp3.Hide()
        ElseIf Counter = 3 And frmGame_Start.txtNight.Text = 0 Then
            picForest1BG.Hide()
            picForest2BG.Hide()
            picForest3BG.Hide()
            picForest4BG.Show()
            picForest5BG.Hide()
            picForestNight1BG.Hide()
            picForestNight2BG.Hide()
            picForestNight3BG.Hide()
            picForestNight4BG.Hide()
            picForestNight5BG.Hide()
            picLookUp1.Hide()
            picLookUp2.Hide()
            picLookUp3.Hide()
        ElseIf Counter = 4 And frmGame_Start.txtNight.Text = 0 Then
            picForest1BG.Hide()
            picForest2BG.Hide()
            picForest3BG.Hide()
            picForest4BG.Hide()
            picForest5BG.Show()
            picForestNight1BG.Hide()
            picForestNight2BG.Hide()
            picForestNight3BG.Hide()
            picForestNight4BG.Hide()
            picForestNight5BG.Hide()
            picLookUp1.Hide()
            picLookUp2.Hide()
            picLookUp3.Hide()
            'At Night'
        ElseIf Counter = 1 And frmGame_Start.txtNight.Text >= 1 Then
            picForest1BG.Hide()
            picForest2BG.Hide()
            picForest3BG.Hide()
            picForest4BG.Hide()
            picForest5BG.Hide()
            picForestNight1BG.Hide()
            picForestNight2BG.Show()
            picForestNight3BG.Hide()
            picForestNight4BG.Hide()
            picForestNight5BG.Hide()
            picLookUp1.Hide()
            picLookUp2.Hide()
            picLookUp3.Hide()
        ElseIf Counter = 2 And frmGame_Start.txtNight.Text >= 1 Then
            picForest1BG.Hide()
            picForest2BG.Hide()
            picForest3BG.Hide()
            picForest4BG.Hide()
            picForest5BG.Hide()
            picForestNight1BG.Hide()
            picForestNight2BG.Hide()
            picForestNight3BG.Show()
            picForestNight4BG.Hide()
            picForestNight5BG.Hide()
            picLookUp1.Hide()
            picLookUp2.Hide()
            picLookUp3.Hide()
        ElseIf Counter = 3 And frmGame_Start.txtNight.Text >= 1 Then
            picForest1BG.Hide()
            picForest2BG.Hide()
            picForest3BG.Hide()
            picForest4BG.Hide()
            picForest5BG.Hide()
            picForestNight1BG.Hide()
            picForestNight2BG.Hide()
            picForestNight3BG.Hide()
            picForestNight4BG.Show()
            picForestNight5BG.Hide()
            picLookUp1.Hide()
            picLookUp2.Hide()
            picLookUp3.Hide()
        ElseIf Counter = 4 And frmGame_Start.txtNight.Text >= 1 Then
            picForest1BG.Hide()
            picForest2BG.Hide()
            picForest3BG.Hide()
            picForest4BG.Hide()
            picForest5BG.Hide()
            picForestNight1BG.Hide()
            picForestNight2BG.Hide()
            picForestNight3BG.Hide()
            picForestNight4BG.Hide()
            picForestNight5BG.Show()
            picLookUp1.Hide()
            picLookUp2.Hide()
            picLookUp3.Hide()

        ElseIf Counter >= 5 Then
            If frmGame_Start.txtForestCounter.Text >= 5 And frmGame_Start.txtForestCounter.Text <= 8 Then
                frmHunter_s_Hut.Show()
                Me.Show()
            End If
            If frmGame_Start.txtForestCounter.Text >= 9 And frmGame_Start.txtForestCounter.Text <= 12 Then
                frmAbandoned_House.Show()
                Me.Hide()
            End If
            If frmGame_Start.txtForestCounter.Text >= 13 And frmGame_Start.txtForestCounter.Text <= 15 Then
                frmGame_Start.txtForestCounter.Text = 0
            End If
        End If

        If frmGame_Start.txtWolfCounter.Text >= 5 Then
            frmEND_3.Show()
            Me.Hide()
        End If
    End Sub

    Private Sub cmdF1Right_Click(sender As Object, e As EventArgs) Handles cmdF1Right.Click
        Counter += 1
        frmGame_Start.txtForestCounter.Text += 2
        Explore()

        If frmGame_Start.txtInnprog.Text >= 3 Then
            cmdLookAround.Show()
        ElseIf frmGame_Start.txtInnprog.Text <> 3 Then
            cmdLookAround.Hide()
        End If

        If Counter = 2 And frmGame_Start.txtNight.Text >= 1 Then
            cmdLookUp1.Show()
        ElseIf Counter <> 2 And frmGame_Start.txtNight.Text = 0 Then
            cmdLookUp1.Hide()
        End If
        If Counter = 3 And frmGame_Start.txtNight.Text >= 1 Then
            cmdLookUp2.Show()
        ElseIf Counter <> 3 And frmGame_Start.txtNight.Text = 0 Then
            cmdLookUp2.Hide()
        End If
        If Counter = 4 And frmGame_Start.txtNight.Text >= 1 Then
            cmdLookUp3.Show()
        ElseIf Counter <> 4 And frmGame_Start.txtNight.Text = 0 Then
            cmdLookUp3.Hide()
        End If

        'At Day'
        If Counter = 1 And frmGame_Start.txtNight.Text = 0 Then
            picForest1BG.Hide()
            picForest2BG.Show()
            picForest3BG.Hide()
            picForest4BG.Hide()
            picForest5BG.Hide()
            picForestNight1BG.Hide()
            picForestNight2BG.Hide()
            picForestNight3BG.Hide()
            picForestNight4BG.Hide()
            picForestNight5BG.Hide()
            picLookUp1.Hide()
            picLookUp2.Hide()
            picLookUp3.Hide()
        ElseIf Counter = 2 And frmGame_Start.txtNight.Text = 0 Then
            picForest1BG.Hide()
            picForest2BG.Hide()
            picForest3BG.Show()
            picForest4BG.Hide()
            picForest5BG.Hide()
            picForestNight1BG.Hide()
            picForestNight2BG.Hide()
            picForestNight3BG.Hide()
            picForestNight4BG.Hide()
            picForestNight5BG.Hide()
            picLookUp1.Hide()
            picLookUp2.Hide()
            picLookUp3.Hide()
        ElseIf Counter = 3 And frmGame_Start.txtNight.Text = 0 Then
            picForest1BG.Hide()
            picForest2BG.Hide()
            picForest3BG.Hide()
            picForest4BG.Show()
            picForest5BG.Hide()
            picForestNight1BG.Hide()
            picForestNight2BG.Hide()
            picForestNight3BG.Hide()
            picForestNight4BG.Hide()
            picForestNight5BG.Hide()
            picLookUp1.Hide()
            picLookUp2.Hide()
            picLookUp3.Hide()
        ElseIf Counter = 4 And frmGame_Start.txtNight.Text = 0 Then
            picForest1BG.Hide()
            picForest2BG.Hide()
            picForest3BG.Hide()
            picForest4BG.Hide()
            picForest5BG.Show()
            picForestNight1BG.Hide()
            picForestNight2BG.Hide()
            picForestNight3BG.Hide()
            picForestNight4BG.Hide()
            picForestNight5BG.Hide()
            picLookUp1.Hide()
            picLookUp2.Hide()
            picLookUp3.Hide()
            'At Night'
        ElseIf Counter = 1 And frmGame_Start.txtNight.Text >= 1 Then
            picForest1BG.Hide()
            picForest2BG.Hide()
            picForest3BG.Hide()
            picForest4BG.Hide()
            picForest5BG.Hide()
            picForestNight1BG.Hide()
            picForestNight2BG.Show()
            picForestNight3BG.Hide()
            picForestNight4BG.Hide()
            picForestNight5BG.Hide()
            picLookUp1.Hide()
            picLookUp2.Hide()
            picLookUp3.Hide()
        ElseIf Counter = 2 And frmGame_Start.txtNight.Text >= 1 Then
            picForest1BG.Hide()
            picForest2BG.Hide()
            picForest3BG.Hide()
            picForest4BG.Hide()
            picForest5BG.Hide()
            picForestNight1BG.Hide()
            picForestNight2BG.Hide()
            picForestNight3BG.Show()
            picForestNight4BG.Hide()
            picForestNight5BG.Hide()
            picLookUp1.Hide()
            picLookUp2.Hide()
            picLookUp3.Hide()
        ElseIf Counter = 3 And frmGame_Start.txtNight.Text >= 1 Then
            picForest1BG.Hide()
            picForest2BG.Hide()
            picForest3BG.Hide()
            picForest4BG.Hide()
            picForest5BG.Hide()
            picForestNight1BG.Hide()
            picForestNight2BG.Hide()
            picForestNight3BG.Hide()
            picForestNight4BG.Show()
            picForestNight5BG.Hide()
            picLookUp1.Hide()
            picLookUp2.Hide()
            picLookUp3.Hide()
        ElseIf Counter = 4 And frmGame_Start.txtNight.Text >= 1 Then
            picForest1BG.Hide()
            picForest2BG.Hide()
            picForest3BG.Hide()
            picForest4BG.Hide()
            picForest5BG.Hide()
            picForestNight1BG.Hide()
            picForestNight2BG.Hide()
            picForestNight3BG.Hide()
            picForestNight4BG.Hide()
            picForestNight5BG.Show()
            picLookUp1.Hide()
            picLookUp2.Hide()
            picLookUp3.Hide()

        ElseIf Counter >= 5 Then
            If frmGame_Start.txtForestCounter.Text >= 5 And frmGame_Start.txtForestCounter.Text <= 8 Then
                ForestDay.Dispose()
                frmHunter_s_Hut.Show()
                Me.Close()
            End If
            If frmGame_Start.txtForestCounter.Text >= 9 And frmGame_Start.txtForestCounter.Text <= 12 Then
                ForestDay.Dispose()
                frmAbandoned_House.Show()
                Me.Close()
            End If
            If frmGame_Start.txtForestCounter.Text >= 13 And frmGame_Start.txtForestCounter.Text <= 15 Then
                ForestDay.Dispose()
                frmGame_Start.txtForestCounter.Text = 0
            End If
        End If

        If frmGame_Start.txtWolfCounter.Text >= 5 Then
            ForestDay.Dispose()
            frmEND_3.Show()
            Me.Close()
        End If
    End Sub

    Private Sub cmdLookAround_Click(sender As Object, e As EventArgs) Handles cmdLookAround.Click
        ForestDay.Dispose()
        frmEND_2.Show()
        Me.Close()
    End Sub

    Private Sub cmdLookUp1_Click(sender As Object, e As EventArgs) Handles cmdLookUp1.Click
        picForest1BG.Hide()
        picForest2BG.Hide()
        picForest3BG.Hide()
        picForest4BG.Hide()
        picForest5BG.Hide()
        picForestNight1BG.Hide()
        picForestNight2BG.Hide()
        picForestNight3BG.Hide()
        picForestNight4BG.Hide()
        picForestNight5BG.Hide()
        picLookUp1.Show()
        picLookUp2.Hide()
        picLookUp3.Hide()

        If frmGame_Start.txtSanity.Text >= 5 Then
            frmGame_Start.txtSanity.Text -= 5
        End If
        frmGame_Start.txtWolfCounter.Text += 1
        If frmGame_Start.txtWolfCounter.Text >= 5 Then
            frmEND_3.Show()
            Me.Close()
        End If
    End Sub

    Private Sub cmdLookUp2_Click(sender As Object, e As EventArgs) Handles cmdLookUp2.Click
        picForest1BG.Hide()
        picForest2BG.Hide()
        picForest3BG.Hide()
        picForest4BG.Hide()
        picForest5BG.Hide()
        picForestNight1BG.Hide()
        picForestNight2BG.Hide()
        picForestNight3BG.Hide()
        picForestNight4BG.Hide()
        picForestNight5BG.Hide()
        picLookUp1.Hide()
        picLookUp2.Show()
        picLookUp3.Hide()

        If frmGame_Start.txtSanity.Text >= 10 Then
            frmGame_Start.txtSanity.Text -= 10
        End If
        If frmGame_Start.txtSanity.Text >= 5 Then
            frmGame_Start.txtSanity.Text -= 5
        End If
        frmGame_Start.txtWolfCounter.Text += 1
        If frmGame_Start.txtWolfCounter.Text >= 5 Then
            frmEND_3.Show()
            Me.Close()
        End If
    End Sub

    Private Sub cmdLookUp3_Click(sender As Object, e As EventArgs) Handles cmdLookUp3.Click
        picForest1BG.Hide()
        picForest2BG.Hide()
        picForest3BG.Hide()
        picForest4BG.Hide()
        picForest5BG.Hide()
        picForestNight1BG.Hide()
        picForestNight2BG.Hide()
        picForestNight3BG.Hide()
        picForestNight4BG.Hide()
        picForestNight5BG.Hide()
        picLookUp1.Hide()
        picLookUp2.Hide()
        picLookUp3.Show()

        If frmGame_Start.txtSanity.Text >= 20 Then
            frmGame_Start.txtSanity.Text -= 20
        End If
        If frmGame_Start.txtSanity.Text >= 5 Then
            frmGame_Start.txtSanity.Text -= 5
        End If
        frmGame_Start.txtWolfCounter.Text += 1
        If frmGame_Start.txtWolfCounter.Text >= 5 Then
            frmEND_3.Show()
            Me.Close()
        End If
    End Sub

End Class