<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Dashboard
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Dashboard))
        Label6 = New Label()
        Button1 = New Button()
        Button3 = New Button()
        Button2 = New Button()
        Panel1 = New Panel()
        Panel3 = New Panel()
        Label2 = New Label()
        TextBox3 = New TextBox()
        TextBox2 = New TextBox()
        TextBox1 = New TextBox()
        Label4 = New Label()
        Label3 = New Label()
        Label5 = New Label()
        Panel2 = New Panel()
        Button6 = New Button()
        Panel4 = New Panel()
        Button4 = New Button()
        Panel1.SuspendLayout()
        Panel3.SuspendLayout()
        Panel2.SuspendLayout()
        SuspendLayout()
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.BackColor = Color.DarkOrange
        Label6.Font = New Font("Gabriola", 10F, FontStyle.Italic)
        Label6.Location = New Point(0, 426)
        Label6.Name = "Label6"
        Label6.Size = New Size(104, 26)
        Label6.TabIndex = 21
        Label6.Text = "Cashier Managemant"
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.OrangeRed
        Button1.Font = New Font("Modern No. 20", 12.25F)
        Button1.ForeColor = SystemColors.ButtonHighlight
        Button1.Location = New Point(26, 303)
        Button1.Name = "Button1"
        Button1.Size = New Size(133, 29)
        Button1.TabIndex = 25
        Button1.Text = "USER"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' Button3
        ' 
        Button3.BackColor = Color.OrangeRed
        Button3.Font = New Font("Modern No. 20", 12.25F)
        Button3.ForeColor = SystemColors.ButtonHighlight
        Button3.Location = New Point(26, 242)
        Button3.Name = "Button3"
        Button3.Size = New Size(133, 29)
        Button3.TabIndex = 24
        Button3.Text = "RIWAYAT"
        Button3.UseVisualStyleBackColor = False
        ' 
        ' Button2
        ' 
        Button2.BackColor = Color.OrangeRed
        Button2.Font = New Font("Modern No. 20", 12.25F)
        Button2.ForeColor = SystemColors.ButtonHighlight
        Button2.Location = New Point(26, 118)
        Button2.Name = "Button2"
        Button2.Size = New Size(133, 29)
        Button2.TabIndex = 23
        Button2.Text = "TRANSAKSI"
        Button2.UseVisualStyleBackColor = False
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.Silver
        Panel1.Controls.Add(Panel3)
        Panel1.Controls.Add(TextBox3)
        Panel1.Controls.Add(TextBox2)
        Panel1.Controls.Add(TextBox1)
        Panel1.Controls.Add(Label4)
        Panel1.Controls.Add(Label3)
        Panel1.Controls.Add(Label5)
        Panel1.Location = New Point(186, -1)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(616, 452)
        Panel1.TabIndex = 19
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.DimGray
        Panel3.Controls.Add(Label2)
        Panel3.ForeColor = SystemColors.Control
        Panel3.Location = New Point(0, 0)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(616, 92)
        Panel3.TabIndex = 45
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Castellar", 24F, FontStyle.Bold)
        Label2.Location = New Point(179, 26)
        Label2.Name = "Label2"
        Label2.Size = New Size(252, 39)
        Label2.TabIndex = 1
        Label2.Text = "DASHBOARD"
        ' 
        ' TextBox3
        ' 
        TextBox3.Font = New Font("Segoe UI", 15F)
        TextBox3.Location = New Point(288, 312)
        TextBox3.Name = "TextBox3"
        TextBox3.Size = New Size(206, 34)
        TextBox3.TabIndex = 11
        ' 
        ' TextBox2
        ' 
        TextBox2.Font = New Font("Segoe UI", 15F)
        TextBox2.Location = New Point(288, 236)
        TextBox2.Name = "TextBox2"
        TextBox2.Size = New Size(206, 34)
        TextBox2.TabIndex = 10
        ' 
        ' TextBox1
        ' 
        TextBox1.Font = New Font("Segoe UI", 15F)
        TextBox1.Location = New Point(288, 159)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(206, 34)
        TextBox1.TabIndex = 9
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BorderStyle = BorderStyle.Fixed3D
        Label4.Font = New Font("Comic Sans MS", 15F, FontStyle.Bold)
        Label4.Location = New Point(114, 315)
        Label4.Name = "Label4"
        Label4.Size = New Size(148, 31)
        Label4.TabIndex = 8
        Label4.Text = "Item Terlaris"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BorderStyle = BorderStyle.Fixed3D
        Label3.Font = New Font("Comic Sans MS", 15F, FontStyle.Bold)
        Label3.Location = New Point(122, 239)
        Label3.Name = "Label3"
        Label3.Size = New Size(140, 31)
        Label3.TabIndex = 7
        Label3.Text = "Item Terjual"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BorderStyle = BorderStyle.Fixed3D
        Label5.Font = New Font("Comic Sans MS", 15F, FontStyle.Bold)
        Label5.Location = New Point(53, 162)
        Label5.Name = "Label5"
        Label5.Size = New Size(209, 31)
        Label5.TabIndex = 6
        Label5.Text = "Pendapatan Hari Ini"
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.DarkOrange
        Panel2.Controls.Add(Button4)
        Panel2.Controls.Add(Button6)
        Panel2.Controls.Add(Panel4)
        Panel2.Controls.Add(Button1)
        Panel2.Controls.Add(Button3)
        Panel2.Controls.Add(Label6)
        Panel2.Controls.Add(Button2)
        Panel2.Location = New Point(-1, -1)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(190, 452)
        Panel2.TabIndex = 46
        ' 
        ' Button6
        ' 
        Button6.BackColor = Color.OrangeRed
        Button6.Font = New Font("Modern No. 20", 12.25F)
        Button6.ForeColor = SystemColors.ButtonHighlight
        Button6.Location = New Point(26, 180)
        Button6.Name = "Button6"
        Button6.Size = New Size(133, 29)
        Button6.TabIndex = 50
        Button6.Text = "STOCK"
        Button6.UseVisualStyleBackColor = False
        ' 
        ' Panel4
        ' 
        Panel4.BackgroundImage = CType(resources.GetObject("Panel4.BackgroundImage"), Image)
        Panel4.BackgroundImageLayout = ImageLayout.Stretch
        Panel4.Location = New Point(0, 0)
        Panel4.Name = "Panel4"
        Panel4.Size = New Size(190, 92)
        Panel4.TabIndex = 49
        ' 
        ' Button4
        ' 
        Button4.BackColor = Color.OrangeRed
        Button4.Font = New Font("Modern No. 20", 12.25F)
        Button4.ForeColor = SystemColors.ButtonHighlight
        Button4.Location = New Point(26, 366)
        Button4.Name = "Button4"
        Button4.Size = New Size(133, 29)
        Button4.TabIndex = 51
        Button4.Text = "LOGOUT"
        Button4.UseVisualStyleBackColor = False
        ' 
        ' Dashboard
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        Name = "Dashboard"
        Text = "Dashboard"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        Panel3.ResumeLayout(False)
        Panel3.PerformLayout()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        ResumeLayout(False)
    End Sub
    Friend WithEvents Label6 As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label2 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents TextBox3 As TextBox
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Button6 As Button
    Friend WithEvents Button4 As Button
End Class
