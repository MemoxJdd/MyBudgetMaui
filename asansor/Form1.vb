Public Class Form1




    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Timer1.Start()
        lblzero.BackColor = Color.Red
        Lblone.BackColor = Color.White
        Lbl2.BackColor = Color.White
        Lbl3.BackColor = Color.White
        Lbl4.BackColor = Color.White
        Lbl5.BackColor = Color.White
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Timer2.Start()
        lblzero.BackColor = Color.White
        Lblone.BackColor = Color.Red
        Lbl2.BackColor = Color.White
        Lbl3.BackColor = Color.White
        Lbl4.BackColor = Color.White
        Lbl5.BackColor = Color.White
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Timer5.Start()
        lblzero.BackColor = Color.White
        Lblone.BackColor = Color.White
        Lbl2.BackColor = Color.White
        Lbl3.BackColor = Color.White
        Lbl4.BackColor = Color.Red
        Lbl5.BackColor = Color.White
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Timer4.Start()
        lblzero.BackColor = Color.White
        Lblone.BackColor = Color.White
        Lbl2.BackColor = Color.White
        Lbl3.BackColor = Color.Red
        Lbl4.BackColor = Color.White
        Lbl5.BackColor = Color.White
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Timer3.Start()
        lblzero.BackColor = Color.White
        Lblone.BackColor = Color.White
        Lbl2.BackColor = Color.Red
        Lbl3.BackColor = Color.White
        Lbl4.BackColor = Color.White
        Lbl5.BackColor = Color.White
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Timer6.Start()
        lblzero.BackColor = Color.White
        Lblone.BackColor = Color.White
        Lbl2.BackColor = Color.White
        Lbl3.BackColor = Color.White
        Lbl4.BackColor = Color.White
        Lbl5.BackColor = Color.Red
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        PictureBox1.Top += 5
        If (PictureBox1.Top > 690) Then
            Timer1.Stop()
        End If



    End Sub

    Private Sub Timer2_Tick(sender As Object, e As EventArgs) Handles Timer2.Tick
        If (PictureBox1.Top < 421) Then
            PictureBox1.Top += 5

            If (PictureBox1.Top > 421) Then
                PictureBox1.Top -= 5
                Timer2.Stop()
            End If
        End If






    End Sub

    Private Sub Timer3_Tick(sender As Object, e As EventArgs) Handles Timer3.Tick
        If (PictureBox1.Top <= 286) Then
            PictureBox1.Top += 5
        End If
        Timer3.Stop()

        PictureBox1.Top += 5
        If (PictureBox1.Top > 286) Then
            PictureBox1.Top -= 5
            Timer3.Stop()
        End If
    End Sub

    Private Sub Timer4_Tick(sender As Object, e As EventArgs) Handles Timer4.Tick
        If (PictureBox1.Top > 421) Then
            PictureBox1.Top += 5
            Timer4.Stop()
        End If


        PictureBox1.Top += 5
        If (PictureBox1.Top > 421) Then
            PictureBox1.Top -= 5
            Timer4.Stop()
        End If
    End Sub

    Private Sub Timer5_Tick(sender As Object, e As EventArgs) Handles Timer5.Tick
        PictureBox1.Top += 5
        If (PictureBox1.Top = 100) Then
            Timer1.Stop()
        End If
    End Sub
End Class
