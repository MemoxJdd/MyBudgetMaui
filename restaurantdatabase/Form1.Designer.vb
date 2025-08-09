<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.DataGridView2 = New System.Windows.Forms.DataGridView()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.tbxYemekAdi = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.tbxYemekFiat = New System.Windows.Forms.TextBox()
        Me.btnEkle = New System.Windows.Forms.Button()
        CType(Me.DataGridView2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DataGridView2
        '
        Me.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView2.Location = New System.Drawing.Point(0, 239)
        Me.DataGridView2.Name = "DataGridView2"
        Me.DataGridView2.RowHeadersWidth = 51
        Me.DataGridView2.RowTemplate.Height = 33
        Me.DataGridView2.Size = New System.Drawing.Size(675, 418)
        Me.DataGridView2.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 12)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(95, 25)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "Yemek Adi"
        '
        'tbxYemekAdi
        '
        Me.tbxYemekAdi.Location = New System.Drawing.Point(141, 12)
        Me.tbxYemekAdi.Name = "tbxYemekAdi"
        Me.tbxYemekAdi.Size = New System.Drawing.Size(125, 31)
        Me.tbxYemekAdi.TabIndex = 3
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(12, 49)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(109, 25)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Yemek Fiyatı"
        '
        'tbxYemekFiat
        '
        Me.tbxYemekFiat.Location = New System.Drawing.Point(141, 49)
        Me.tbxYemekFiat.Name = "tbxYemekFiat"
        Me.tbxYemekFiat.Size = New System.Drawing.Size(125, 31)
        Me.tbxYemekFiat.TabIndex = 3
        '
        'btnEkle
        '
        Me.btnEkle.Location = New System.Drawing.Point(141, 101)
        Me.btnEkle.Name = "btnEkle"
        Me.btnEkle.Size = New System.Drawing.Size(94, 29)
        Me.btnEkle.TabIndex = 4
        Me.btnEkle.Text = "Ekle"
        Me.btnEkle.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(10.0!, 25.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(699, 657)
        Me.Controls.Add(Me.btnEkle)
        Me.Controls.Add(Me.tbxYemekFiat)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.tbxYemekAdi)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.DataGridView2)
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.DataGridView2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Public Sub New(Optional conn As Object = Nothing)

        ' This call is required by the designer.
        InitializeComponent()
        Me.conn = conn

        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Friend WithEvents DataGridView2 As DataGridView
    Friend WithEvents Label1 As Label
    Friend WithEvents tbxYemekAdi As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents tbxYemekFiat As TextBox
    Friend WithEvents btnEkle As Button
End Class
