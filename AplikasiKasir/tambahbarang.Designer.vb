<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class tambahbarang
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
        Panel1 = New Panel()
        GroupBox1 = New GroupBox()
        stockbrg = New TextBox()
        harga = New TextBox()
        namabrg = New TextBox()
        btnbatal = New Button()
        btnsimpan = New Button()
        Label4 = New Label()
        Label1 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        Panel1.SuspendLayout()
        GroupBox1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.Silver
        Panel1.Controls.Add(GroupBox1)
        Panel1.Controls.Add(Label2)
        Panel1.Dock = DockStyle.Fill
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(656, 450)
        Panel1.TabIndex = 10
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(stockbrg)
        GroupBox1.Controls.Add(harga)
        GroupBox1.Controls.Add(namabrg)
        GroupBox1.Controls.Add(btnbatal)
        GroupBox1.Controls.Add(btnsimpan)
        GroupBox1.Controls.Add(Label4)
        GroupBox1.Controls.Add(Label1)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Location = New Point(116, 100)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(423, 248)
        GroupBox1.TabIndex = 3
        GroupBox1.TabStop = False
        ' 
        ' stockbrg
        ' 
        stockbrg.Location = New Point(151, 148)
        stockbrg.Name = "stockbrg"
        stockbrg.Size = New Size(244, 23)
        stockbrg.TabIndex = 15
        ' 
        ' harga
        ' 
        harga.Location = New Point(151, 104)
        harga.Name = "harga"
        harga.Size = New Size(244, 23)
        harga.TabIndex = 14
        ' 
        ' namabrg
        ' 
        namabrg.Location = New Point(151, 55)
        namabrg.Name = "namabrg"
        namabrg.Size = New Size(244, 23)
        namabrg.TabIndex = 13
        ' 
        ' btnbatal
        ' 
        btnbatal.Location = New Point(151, 206)
        btnbatal.Name = "btnbatal"
        btnbatal.Size = New Size(75, 23)
        btnbatal.TabIndex = 7
        btnbatal.Text = "BATAL"
        btnbatal.UseVisualStyleBackColor = True
        ' 
        ' btnsimpan
        ' 
        btnsimpan.Location = New Point(320, 206)
        btnsimpan.Name = "btnsimpan"
        btnsimpan.Size = New Size(75, 23)
        btnsimpan.TabIndex = 6
        btnsimpan.Text = "SIMPAN"
        btnsimpan.UseVisualStyleBackColor = True
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BorderStyle = BorderStyle.Fixed3D
        Label4.Font = New Font("Comic Sans MS", 9F, FontStyle.Bold)
        Label4.Location = New Point(17, 153)
        Label4.Name = "Label4"
        Label4.Size = New Size(106, 18)
        Label4.TabIndex = 5
        Label4.Text = "STOCK BARANG"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BorderStyle = BorderStyle.Fixed3D
        Label1.Font = New Font("Comic Sans MS", 9F, FontStyle.Bold)
        Label1.Location = New Point(71, 106)
        Label1.Name = "Label1"
        Label1.Size = New Size(52, 18)
        Label1.TabIndex = 4
        Label1.Text = "HARGA"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BorderStyle = BorderStyle.Fixed3D
        Label3.Font = New Font("Comic Sans MS", 9F, FontStyle.Bold)
        Label3.Location = New Point(18, 55)
        Label3.Name = "Label3"
        Label3.Size = New Size(105, 18)
        Label3.TabIndex = 3
        Label3.Text = "NAMA BARANG"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Castellar", 24F, FontStyle.Bold)
        Label2.Location = New Point(154, 40)
        Label2.Name = "Label2"
        Label2.Size = New Size(354, 39)
        Label2.TabIndex = 2
        Label2.Text = "TAMBAH BARANG"
        ' 
        ' tambahbarang
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(656, 450)
        Controls.Add(Panel1)
        Name = "tambahbarang"
        Text = "tambahbarang"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        ResumeLayout(False)
    End Sub
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label2 As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents btnsimpan As Button
    Friend WithEvents btnbatal As Button
    Friend WithEvents stockbrg As TextBox
    Friend WithEvents harga As TextBox
    Friend WithEvents namabrg As TextBox
End Class
