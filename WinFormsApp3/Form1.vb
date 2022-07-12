Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim sayi1, sayi2, ort As Double


        If TextBox1.Text = "" Then
            MsgBox("lütfen bir sayı girin")
            TextBox1.Focus()
        ElseIf TextBox2.Text = "" Then
            MsgBox("lütfen bir sayı girin")
            TextBox2.Focus()
        Else
            sayi1 = TextBox1.Text
            sayi2 = TextBox2.Text
            ort = (sayi1 + sayi2) / 2

        End If
        If (ort >= 50) Then

            MsgBox("ortalama 50 den büyük  " & ort)
        Else
            MsgBox("ortalama 50 den küçük  " & ort)
        End If
    End Sub
End Class
