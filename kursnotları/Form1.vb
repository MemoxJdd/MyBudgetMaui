Public Class Form1
    Dim i, j, ogrsayi, ort As Integer
    Dim notu(,) As Integer
    Dim ograd() As String
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ogrsayi = Val(InputBox("Oğrenci sayisini giriniz"))
        ReDim notu(ogrsayi, 3)
        ort = 0
        'MsgBox("ogrenci sayısı:" & ogrsayi)
        ReDim ograd(ogrsayi)
        For i = 0 To (ogrsayi - 1)

            ograd(i) = InputBox((i + 1) & ". Öğrenci adını giriniz")
            'ListBox1.Items.Add((i + 1) & ".öğrenci " & ograd(i))
            For j = 0 To 2
                notu(i, j) = InputBox(ograd(i) & " nin " & (j + 1) & ".notunu giriniz")

                ort = ort + (notu(i, j) / 3)
            Next
            ListBox1.Items.Add((i + 1) & ".öğrenci:" & ograd(i) & "'nin notları " & notu(i, 0) & " -" & notu(i, 1) & " -" & notu(i, 2) & " " & "karne notu" & ort)

            ort = 0
        Next
    End Sub
End Class
