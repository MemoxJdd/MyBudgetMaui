Public Class Form1


    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try

        Catch ex As Exception

        End Try
        My.Settings.kAdi = TextBox1.Text
        My.Settings.AdSoyad = TextBox2.Text

        My.Settings.Save()
        My.Settings.Reload()


    End Sub
End Class
