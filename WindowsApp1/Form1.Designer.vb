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
        Me.components = New System.ComponentModel.Container()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.DosyaToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.YeniSekmeToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.GeçmişToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ProgramdanToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.DüzenToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.İleriToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.GeriToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.HomeToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.YenileToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.Button5 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Button6 = New System.Windows.Forms.Button()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.txbAddress = New System.Windows.Forms.TextBox()
        Me.TabControl1 = New System.Windows.Forms.TabControl()
        Me.tmrStatus = New System.Windows.Forms.Timer(Me.components)
        Me.MenuStrip1.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuStrip1
        '
        Me.MenuStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.DosyaToolStripMenuItem, Me.DüzenToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(1100, 33)
        Me.MenuStrip1.TabIndex = 0
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'DosyaToolStripMenuItem
        '
        Me.DosyaToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.YeniSekmeToolStripMenuItem, Me.GeçmişToolStripMenuItem, Me.ProgramdanToolStripMenuItem})
        Me.DosyaToolStripMenuItem.Name = "DosyaToolStripMenuItem"
        Me.DosyaToolStripMenuItem.Size = New System.Drawing.Size(76, 29)
        Me.DosyaToolStripMenuItem.Text = "Dosya"
        '
        'YeniSekmeToolStripMenuItem
        '
        Me.YeniSekmeToolStripMenuItem.Name = "YeniSekmeToolStripMenuItem"
        Me.YeniSekmeToolStripMenuItem.Size = New System.Drawing.Size(223, 30)
        Me.YeniSekmeToolStripMenuItem.Text = "Yeni Sekme"
        '
        'GeçmişToolStripMenuItem
        '
        Me.GeçmişToolStripMenuItem.Name = "GeçmişToolStripMenuItem"
        Me.GeçmişToolStripMenuItem.Size = New System.Drawing.Size(223, 30)
        Me.GeçmişToolStripMenuItem.Text = "Geçmiş"
        '
        'ProgramdanToolStripMenuItem
        '
        Me.ProgramdanToolStripMenuItem.Name = "ProgramdanToolStripMenuItem"
        Me.ProgramdanToolStripMenuItem.Size = New System.Drawing.Size(223, 30)
        Me.ProgramdanToolStripMenuItem.Text = "Programdan çık"
        '
        'DüzenToolStripMenuItem
        '
        Me.DüzenToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.İleriToolStripMenuItem, Me.GeriToolStripMenuItem, Me.HomeToolStripMenuItem, Me.YenileToolStripMenuItem})
        Me.DüzenToolStripMenuItem.Name = "DüzenToolStripMenuItem"
        Me.DüzenToolStripMenuItem.Size = New System.Drawing.Size(76, 29)
        Me.DüzenToolStripMenuItem.Text = "Düzen"
        '
        'İleriToolStripMenuItem
        '
        Me.İleriToolStripMenuItem.Name = "İleriToolStripMenuItem"
        Me.İleriToolStripMenuItem.Size = New System.Drawing.Size(147, 30)
        Me.İleriToolStripMenuItem.Text = "ileri"
        '
        'GeriToolStripMenuItem
        '
        Me.GeriToolStripMenuItem.Name = "GeriToolStripMenuItem"
        Me.GeriToolStripMenuItem.Size = New System.Drawing.Size(147, 30)
        Me.GeriToolStripMenuItem.Text = "Geri"
        '
        'HomeToolStripMenuItem
        '
        Me.HomeToolStripMenuItem.Name = "HomeToolStripMenuItem"
        Me.HomeToolStripMenuItem.Size = New System.Drawing.Size(147, 30)
        Me.HomeToolStripMenuItem.Text = "Home"
        '
        'YenileToolStripMenuItem
        '
        Me.YenileToolStripMenuItem.Name = "YenileToolStripMenuItem"
        Me.YenileToolStripMenuItem.Size = New System.Drawing.Size(147, 30)
        Me.YenileToolStripMenuItem.Text = "Yenile"
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(534, 3)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(48, 23)
        Me.Button1.TabIndex = 1
        Me.Button1.Text = "Git"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Button3
        '
        Me.Button3.Location = New System.Drawing.Point(0, 2)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(48, 23)
        Me.Button3.TabIndex = 1
        Me.Button3.Text = "Geri"
        Me.Button3.UseVisualStyleBackColor = True
        '
        'Button4
        '
        Me.Button4.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Button4.Location = New System.Drawing.Point(44, 3)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(48, 23)
        Me.Button4.TabIndex = 1
        Me.Button4.Text = "ileri"
        Me.Button4.UseVisualStyleBackColor = True
        '
        'Button5
        '
        Me.Button5.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Button5.Location = New System.Drawing.Point(88, 4)
        Me.Button5.Name = "Button5"
        Me.Button5.Size = New System.Drawing.Size(58, 23)
        Me.Button5.TabIndex = 1
        Me.Button5.Text = "Yenile"
        Me.Button5.UseVisualStyleBackColor = True
        '
        'Button2
        '
        Me.Button2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Button2.Location = New System.Drawing.Point(998, 3)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(67, 23)
        Me.Button2.TabIndex = 1
        Me.Button2.Text = "...."
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Button6
        '
        Me.Button6.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Button6.Location = New System.Drawing.Point(944, 4)
        Me.Button6.Name = "Button6"
        Me.Button6.Size = New System.Drawing.Size(48, 23)
        Me.Button6.TabIndex = 3
        Me.Button6.Text = "Git"
        Me.Button6.UseVisualStyleBackColor = True
        '
        'TextBox1
        '
        Me.TextBox1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TextBox1.Location = New System.Drawing.Point(723, 3)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(218, 22)
        Me.TextBox1.TabIndex = 4
        Me.TextBox1.Text = "Search"
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.txbAddress)
        Me.Panel1.Controls.Add(Me.TextBox1)
        Me.Panel1.Controls.Add(Me.Button6)
        Me.Panel1.Controls.Add(Me.Button2)
        Me.Panel1.Controls.Add(Me.Button5)
        Me.Panel1.Controls.Add(Me.Button4)
        Me.Panel1.Controls.Add(Me.Button3)
        Me.Panel1.Controls.Add(Me.Button1)
        Me.Panel1.Location = New System.Drawing.Point(0, 36)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1200, 29)
        Me.Panel1.TabIndex = 1
        '
        'txbAddress
        '
        Me.txbAddress.Location = New System.Drawing.Point(152, 3)
        Me.txbAddress.Name = "txbAddress"
        Me.txbAddress.Size = New System.Drawing.Size(360, 22)
        Me.txbAddress.TabIndex = 5
        '
        'TabControl1
        '
        Me.TabControl1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.TabControl1.Location = New System.Drawing.Point(0, 71)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(1100, 698)
        Me.TabControl1.TabIndex = 4
        '
        'tmrStatus
        '
        Me.tmrStatus.Enabled = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1100, 769)
        Me.Controls.Add(Me.TabControl1)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.MenuStrip1)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "Form1"
        Me.Text = "Web Browser"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents DosyaToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents YeniSekmeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents GeçmişToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ProgramdanToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DüzenToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents İleriToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents GeriToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents HomeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents YenileToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Button1 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Button4 As Button
    Friend WithEvents Button5 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button6 As Button
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents txbAddress As TextBox
    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents tmrStatus As Timer
End Class
