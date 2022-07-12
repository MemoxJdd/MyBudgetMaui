Public Class Form1
    Private Sub TreeView1_AfterSelect(sender As Object, e As TreeViewEventArgs) Handles TreeView1.AfterSelect
        If e.Node.Name = "Node0" Then
            RichTextBox1.Text = "Büyük resim
Bir yardım sisteminde hangi bileşenlerin bulunduğuna ve HTML Yardımının yardım dosyalarını oluşturma, yönetme, organize etme, derleme ve test etme konusunda size nasıl yardımcı olduğuna ilişkin bir genel bakış edinin.
"
        End If
        If e.Node.Name = "Node1" Then
            RichTextBox1.Text = "Erişilebilirlik ve Engellilik Endişeleri Hakkında Bilgi Edinin
Yardım sisteminizi engelli kullanıcılar için daha erişilebilir hale getirin.

"
        End If
        If e.Node.Name = "Node2" Then
            RichTextBox1.Text = "Bir Yardım Sistemi Tasarımı Başlatın
Yardım sisteminizin nasıl teslim edileceğine ve hedef kitlenizin kim olduğuna karar vererek tasarımınıza başlayın. Ardından yardım sisteminizi nasıl organize edeceğinize ve sunacağınıza dair planlar oluşturun.


"
        End If
        If e.Node.Name = "Node3" Then
            RichTextBox1.Text = "Tasarım Yardımı
Konularınızın nasıl görünmesini istediğinize ve yardımı belgelediğiniz programa ne kadar yakından entegre etmek istediğinize karar vererek yardım sisteminizi tasarlayın.
Web sitesi için tasarım
Web için bir yardım sistemi tasarlarken dikkat etmeniz gereken özel noktalar vardır. Web sitesini güncellemeyi ve yönetmeyi de planlamanız gerekir.


"
        End If

    End Sub
End Class
