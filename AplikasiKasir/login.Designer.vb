<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class login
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
        Label2 = New Label()
        Label3 = New Label()
        btnlogin = New Button()
        username = New TextBox()
        password = New TextBox()
        Label1 = New Label()
        Button1 = New Button()
        Panel1 = New Panel()
        Panel2 = New Panel()
        lblkode = New Label()
        kode = New TextBox()
        SuspendLayout()
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BorderStyle = BorderStyle.Fixed3D
        Label2.Font = New Font("Segoe UI", 12F)
        Label2.Location = New Point(245, 168)
        Label2.Name = "Label2"
        Label2.Size = New Size(83, 23)
        Label2.TabIndex = 1
        Label2.Text = "Username"
        Label2.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BorderStyle = BorderStyle.Fixed3D
        Label3.Font = New Font("Segoe UI", 12F)
        Label3.Location = New Point(246, 212)
        Label3.Name = "Label3"
        Label3.Size = New Size(82, 23)
        Label3.TabIndex = 2
        Label3.Text = "Password "
        Label3.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' btnlogin
        ' 
        btnlogin.Location = New Point(461, 315)
        btnlogin.Name = "btnlogin"
        btnlogin.Size = New Size(75, 23)
        btnlogin.TabIndex = 3
        btnlogin.Text = "Login"
        btnlogin.UseVisualStyleBackColor = True
        ' 
        ' username
        ' 
        username.Location = New Point(356, 168)
        username.Name = "username"
        username.Size = New Size(180, 23)
        username.TabIndex = 4
        ' 
        ' password
        ' 
        password.Location = New Point(356, 214)
        password.Name = "password"
        password.Size = New Size(180, 23)
        password.TabIndex = 5
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Sitka Small", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(356, 60)
        Label1.Name = "Label1"
        Label1.Size = New Size(99, 35)
        Label1.TabIndex = 6
        Label1.Text = "Masuk"
        Label1.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(356, 315)
        Button1.Name = "Button1"
        Button1.Size = New Size(75, 23)
        Button1.TabIndex = 7
        Button1.Text = "Daftar"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Panel1
        ' 
        Panel1.BackgroundImage = My.Resources.Resources.Coffee_Time__Phone_Wallpaper_
        Panel1.BackgroundImageLayout = ImageLayout.Stretch
        Panel1.Location = New Point(1, 1)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(215, 446)
        Panel1.TabIndex = 8
        ' 
        ' Panel2
        ' 
        Panel2.BackgroundImage = My.Resources.Resources.Coffee_Time__Phone_Wallpaper_
        Panel2.BackgroundImageLayout = ImageLayout.Stretch
        Panel2.Location = New Point(584, 1)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(215, 446)
        Panel2.TabIndex = 9
        ' 
        ' lblkode
        ' 
        lblkode.AutoSize = True
        lblkode.BorderStyle = BorderStyle.Fixed3D
        lblkode.Font = New Font("Segoe UI", 12F)
        lblkode.Location = New Point(282, 254)
        lblkode.Name = "lblkode"
        lblkode.Size = New Size(46, 23)
        lblkode.TabIndex = 10
        lblkode.Text = "kode"
        lblkode.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' kode
        ' 
        kode.Location = New Point(356, 256)
        kode.Name = "kode"
        kode.Size = New Size(180, 23)
        kode.TabIndex = 11
        ' 
        ' login
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(kode)
        Controls.Add(lblkode)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        Controls.Add(Button1)
        Controls.Add(Label1)
        Controls.Add(password)
        Controls.Add(username)
        Controls.Add(btnlogin)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Name = "login"
        Text = "login"
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents btnlogin As Button
    Friend WithEvents username As TextBox
    Friend WithEvents password As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents lblkode As Label
    Friend WithEvents kode As TextBox
End Class
