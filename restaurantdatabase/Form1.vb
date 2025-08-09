Imports System.Data.OleDb

Dim baglanti As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=restaurant.accdb")
Public Class Form1
    Private Sub listele()
        baglanti.Open()

    End Sub
    Private Sub BtnEkle_Click(sender As Object, e As EventArgs) Handles btnEkle.Click
        baglanti.Open()
        Dim komut As New OleDbCommand(
        "insert into Menu(yemekAdi,yemekFiat) values('" + tbxYemekAdi.Text + "',
        '" + tbxYemekFiat.Text + "')", baglanti)
        komut.ExecuteNonQuery()
        baglanti.Close()
        MessageBox.Show("Kayıt Eklendi")
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class
'"Provider=Microsoft.ACE.OLEDB.12.0;Data Source="C:\Users\HP\source\repos\restaurantdatabase\My Project\restaurant.accdb"