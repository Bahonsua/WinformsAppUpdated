<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form6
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form6))
        Button1 = New Button()
        Label1 = New Label()
        TextBox1 = New TextBox()
        Label2 = New Label()
        TextBox2 = New TextBox()
        Label3 = New Label()
        PictureBox1 = New PictureBox()
        Button2 = New Button()
        LinkLabel1 = New LinkLabel()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.Cyan
        Button1.Font = New Font("Cooper Black", 9F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Button1.ForeColor = Color.FromArgb(CByte(192), CByte(0), CByte(192))
        Button1.Location = New Point(716, 60)
        Button1.Name = "Button1"
        Button1.Size = New Size(214, 70)
        Button1.TabIndex = 1
        Button1.Text = "Validation"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(0), CByte(0))
        Label1.Font = New Font("Cooper Black", 10F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.FromArgb(CByte(255), CByte(192), CByte(255))
        Label1.Location = New Point(310, 107)
        Label1.Name = "Label1"
        Label1.Size = New Size(77, 23)
        Label1.TabIndex = 4
        Label1.Text = "Id No.:"
        ' 
        ' TextBox1
        ' 
        TextBox1.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(255))
        TextBox1.ForeColor = Color.Black
        TextBox1.Location = New Point(294, 150)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(314, 31)
        TextBox1.TabIndex = 5
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(0), CByte(0))
        Label2.Font = New Font("Cooper Black", 10F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.FromArgb(CByte(255), CByte(192), CByte(255))
        Label2.Location = New Point(310, 201)
        Label2.Name = "Label2"
        Label2.Size = New Size(74, 23)
        Label2.TabIndex = 6
        Label2.Text = "Email:"
        ' 
        ' TextBox2
        ' 
        TextBox2.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(255))
        TextBox2.ForeColor = Color.Black
        TextBox2.Location = New Point(294, 241)
        TextBox2.Name = "TextBox2"
        TextBox2.Size = New Size(314, 31)
        TextBox2.TabIndex = 7
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(0), CByte(0))
        Label3.Font = New Font("Cooper Black", 16F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.FromArgb(CByte(255), CByte(192), CByte(255))
        Label3.Location = New Point(294, 21)
        Label3.Name = "Label3"
        Label3.Size = New Size(135, 36)
        Label3.TabIndex = 8
        Label3.Text = "ADMIN"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(27, 118)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(200, 187)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 10
        PictureBox1.TabStop = False
        ' 
        ' Button2
        ' 
        Button2.BackColor = Color.Cyan
        Button2.Font = New Font("Cooper Black", 9F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Button2.ForeColor = Color.FromArgb(CByte(192), CByte(0), CByte(192))
        Button2.Location = New Point(716, 201)
        Button2.Name = "Button2"
        Button2.Size = New Size(214, 70)
        Button2.TabIndex = 11
        Button2.Text = "Approval"
        Button2.UseVisualStyleBackColor = False
        ' 
        ' LinkLabel1
        ' 
        LinkLabel1.AutoSize = True
        LinkLabel1.BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(0), CByte(0))
        LinkLabel1.Font = New Font("Cooper Black", 14F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        LinkLabel1.LinkColor = Color.Red
        LinkLabel1.Location = New Point(760, 329)
        LinkLabel1.Name = "LinkLabel1"
        LinkLabel1.Size = New Size(128, 32)
        LinkLabel1.TabIndex = 12
        LinkLabel1.TabStop = True
        LinkLabel1.Text = "Log_out"
        ' 
        ' Form6
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = My.Resources.Resources.computer_motherboard_design
        ClientSize = New Size(1040, 731)
        Controls.Add(LinkLabel1)
        Controls.Add(Button2)
        Controls.Add(PictureBox1)
        Controls.Add(Label3)
        Controls.Add(TextBox2)
        Controls.Add(Label2)
        Controls.Add(TextBox1)
        Controls.Add(Label1)
        Controls.Add(Button1)
        Name = "Form6"
        Text = "Form6"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents Button1 As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Button2 As Button
    Friend WithEvents LinkLabel1 As LinkLabel
End Class
