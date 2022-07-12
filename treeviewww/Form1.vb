Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim N As String
        N = InputBox("Enter Name")

        If TreeView1.SelectedNode Is Nothing Then
            TreeView1.Nodes.Add(N)
        Else
            TreeView1.SelectedNode.Nodes.Add(N)
        End If


    End Sub
End Class
