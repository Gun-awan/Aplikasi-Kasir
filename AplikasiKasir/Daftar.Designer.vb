<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Daftar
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Daftar))
        btndaftar = New Button()
        Label1 = New Label()
        password = New TextBox()
        shortname = New TextBox()
        Label3 = New Label()
        Label2 = New Label()
        username = New TextBox()
        Label4 = New Label()
        Panel1 = New Panel()
        Label5 = New Label()
        kode = New TextBox()
        Label6 = New Label()
        SuspendLayout()
        ' 
        ' btndaftar
        ' 
        btndaftar.Location = New Point(605, 349)
        btndaftar.Name = "btndaftar"
        btndaftar.Size = New Size(75, 23)
        btndaftar.TabIndex = 13
        btndaftar.Text = "Daftar"
        btndaftar.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Sitka Small", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(486, 42)
        Label1.Name = "Label1"
        Label1.Size = New Size(99, 35)
        Label1.TabIndex = 12
        Label1.Text = "Daftar"
        Label1.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' password
        ' 
        password.Location = New Point(500, 244)
        password.Name = "password"
        password.Size = New Size(180, 23)
        password.TabIndex = 11
        ' 
        ' shortname
        ' 
        shortname.Location = New Point(500, 149)
        shortname.Name = "shortname"
        shortname.Size = New Size(180, 23)
        shortname.TabIndex = 10
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BorderStyle = BorderStyle.Fixed3D
        Label3.Font = New Font("Segoe UI", 12F)
        Label3.Location = New Point(396, 242)
        Label3.Name = "Label3"
        Label3.Size = New Size(82, 23)
        Label3.TabIndex = 9
        Label3.Text = "Password "
        Label3.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BorderStyle = BorderStyle.Fixed3D
        Label2.Font = New Font("Segoe UI", 12F)
        Label2.Location = New Point(395, 198)
        Label2.Name = "Label2"
        Label2.Size = New Size(83, 23)
        Label2.TabIndex = 8
        Label2.Text = "Username"
        Label2.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' username
        ' 
        username.Location = New Point(500, 198)
        username.Name = "username"
        username.Size = New Size(180, 23)
        username.TabIndex = 15
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BorderStyle = BorderStyle.Fixed3D
        Label4.Font = New Font("Segoe UI", 12F)
        Label4.Location = New Point(389, 149)
        Label4.Name = "Label4"
        Label4.Size = New Size(89, 23)
        Label4.TabIndex = 14
        Label4.Text = "Shortname"
        Label4.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Panel1
        ' 
        Panel1.BackgroundImage = CType(resources.GetObject("Panel1.BackgroundImage"), Image)
        Panel1.BackgroundImageLayout = ImageLayout.Stretch
        Panel1.Location = New Point(1, 1)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(287, 450)
        Panel1.TabIndex = 16
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BorderStyle = BorderStyle.Fixed3D
        Label5.Font = New Font("Segoe UI", 12F)
        Label5.Location = New Point(431, 286)
        Label5.Name = "Label5"
        Label5.Size = New Size(47, 23)
        Label5.TabIndex = 17
        Label5.Text = "Kode"
        Label5.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' kode
        ' 
        kode.Location = New Point(500, 286)
        kode.Name = "kode"
        kode.Size = New Size(180, 23)
        kode.TabIndex = 18
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 7F)
        Label6.Location = New Point(500, 312)
        Label6.Name = "Label6"
        Label6.Size = New Size(91, 12)
        Label6.TabIndex = 19
        Label6.Text = "* Kode Kasir = 2025"
        ' 
        ' Daftar
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(Label6)
        Controls.Add(kode)
        Controls.Add(Label5)
        Controls.Add(Panel1)
        Controls.Add(username)
        Controls.Add(Label4)
        Controls.Add(btndaftar)
        Controls.Add(Label1)
        Controls.Add(password)
        Controls.Add(shortname)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Name = "Daftar"
        Text = "Daftar"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btndaftar As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents password As TextBox
    Friend WithEvents shortname As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents username As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label5 As Label
    Friend WithEvents kode As TextBox
    Friend WithEvents Label6 As Label
End Class
