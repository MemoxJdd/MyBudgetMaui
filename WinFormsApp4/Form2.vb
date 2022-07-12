Public Class Form2
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim gunsayi As Integer
        gunsayi = TextBox1.Text
        Select Case gunsayi
            Case 1
                TextBox2.Text = "PAZARTESİ"
            Case 2
                TextBox2.Text = " SALI"
            Case 3
                TextBox2.Text = "CARŞAMBA"
            Case 4
                TextBox2.Text = " PERŞEMBE"
            Case 5
                TextBox2.Text = "CUMA"
            Case 6
                TextBox2.Text = " CUMARTESI"
            Case 7
                TextBox2.Text = "PAZAR"
        End Select


    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Form1.Show()
        Me.Hide()
    End Sub
End Class