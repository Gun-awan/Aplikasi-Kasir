<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Barang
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Barang))
        Label2 = New Label()
        dgvBarang = New DataGridView()
        Button4 = New Button()
        Panel1 = New Panel()
        refresh = New Button()
        Panel3 = New Panel()
        Panel2 = New Panel()
        CType(dgvBarang, ComponentModel.ISupportInitialize).BeginInit()
        Panel1.SuspendLayout()
        Panel3.SuspendLayout()
        SuspendLayout()
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Castellar", 24F, FontStyle.Bold)
        Label2.ForeColor = SystemColors.Control
        Label2.Location = New Point(180, 28)
        Label2.Name = "Label2"
        Label2.Size = New Size(243, 39)
        Label2.TabIndex = 1
        Label2.Text = "STOCK ITEM"
        ' 
        ' dgvBarang
        ' 
        dgvBarang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvBarang.Location = New Point(54, 150)
        dgvBarang.Name = "dgvBarang"
        dgvBarang.Size = New Size(516, 230)
        dgvBarang.TabIndex = 3
        ' 
        ' Button4
        ' 
        Button4.BackColor = SystemColors.ControlLightLight
        Button4.FlatStyle = FlatStyle.Flat
        Button4.Font = New Font("Source Sans Pro", 10F)
        Button4.Location = New Point(471, 116)
        Button4.Name = "Button4"
        Button4.Size = New Size(99, 28)
        Button4.TabIndex = 4
        Button4.Text = "Tambah Item"
        Button4.UseVisualStyleBackColor = False
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.Silver
        Panel1.Controls.Add(refresh)
        Panel1.Controls.Add(Panel3)
        Panel1.Controls.Add(Button4)
        Panel1.Controls.Add(dgvBarang)
        Panel1.Location = New Point(185, -1)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(616, 452)
        Panel1.TabIndex = 0
        ' 
        ' refresh
        ' 
        refresh.BackColor = SystemColors.ControlLightLight
        refresh.FlatStyle = FlatStyle.Flat
        refresh.Font = New Font("Source Sans Pro", 10F)
        refresh.Location = New Point(54, 116)
        refresh.Name = "refresh"
        refresh.Size = New Size(74, 28)
        refresh.TabIndex = 46
        refresh.Text = "Refresh"
        refresh.UseVisualStyleBackColor = False
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.DimGray
        Panel3.Controls.Add(Label2)
        Panel3.Location = New Point(0, 0)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(616, 92)
        Panel3.TabIndex = 45
        ' 
        ' Panel2
        ' 
        Panel2.BackgroundImage = CType(resources.GetObject("Panel2.BackgroundImage"), Image)
        Panel2.BackgroundImageLayout = ImageLayout.Stretch
        Panel2.Location = New Point(-1, -1)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(188, 452)
        Panel2.TabIndex = 9
        ' 
        ' Barang
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        Name = "Barang"
        Text = "Barang"
        CType(dgvBarang, ComponentModel.ISupportInitialize).EndInit()
        Panel1.ResumeLayout(False)
        Panel3.ResumeLayout(False)
        Panel3.PerformLayout()
        ResumeLayout(False)
    End Sub
    Friend WithEvents Label2 As Label
    Friend WithEvents dgvBarang As DataGridView
    Friend WithEvents Button4 As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents refresh As Button
End Class
