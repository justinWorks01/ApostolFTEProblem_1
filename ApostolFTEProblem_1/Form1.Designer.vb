<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.ArtworkTitle = New System.Windows.Forms.TextBox()
        Me.ArtistName = New System.Windows.Forms.TextBox()
        Me.ArtworkPrice = New System.Windows.Forms.NumericUpDown()
        Me.ArtworkCategory = New System.Windows.Forms.ComboBox()
        Me.Clear = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.AddArtwork = New System.Windows.Forms.TextBox()
        Me.Compute = New System.Windows.Forms.TextBox()
        CType(Me.ArtworkPrice, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ArtworkTitle
        '
        Me.ArtworkTitle.Location = New System.Drawing.Point(94, 19)
        Me.ArtworkTitle.Name = "ArtworkTitle"
        Me.ArtworkTitle.Size = New System.Drawing.Size(100, 20)
        Me.ArtworkTitle.TabIndex = 0
        '
        'ArtistName
        '
        Me.ArtistName.Location = New System.Drawing.Point(94, 55)
        Me.ArtistName.Name = "ArtistName"
        Me.ArtistName.Size = New System.Drawing.Size(100, 20)
        Me.ArtistName.TabIndex = 1
        '
        'ArtworkPrice
        '
        Me.ArtworkPrice.Location = New System.Drawing.Point(95, 91)
        Me.ArtworkPrice.Name = "ArtworkPrice"
        Me.ArtworkPrice.Size = New System.Drawing.Size(99, 20)
        Me.ArtworkPrice.TabIndex = 2
        '
        'ArtworkCategory
        '
        Me.ArtworkCategory.FormattingEnabled = True
        Me.ArtworkCategory.Items.AddRange(New Object() {"Painting", "Sculpture", "Digital Art", "Photograpy", "Crafts"})
        Me.ArtworkCategory.Location = New System.Drawing.Point(96, 127)
        Me.ArtworkCategory.Name = "ArtworkCategory"
        Me.ArtworkCategory.Size = New System.Drawing.Size(100, 21)
        Me.ArtworkCategory.TabIndex = 3
        '
        'Clear
        '
        Me.Clear.Location = New System.Drawing.Point(5, 171)
        Me.Clear.Name = "Clear"
        Me.Clear.Size = New System.Drawing.Size(66, 22)
        Me.Clear.TabIndex = 4
        Me.Clear.Text = "clear:"
        Me.Clear.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 19)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(66, 13)
        Me.Label1.TabIndex = 5
        Me.Label1.Text = "Artwork Title"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(17, 55)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(61, 13)
        Me.Label2.TabIndex = 6
        Me.Label2.Text = "Artist Name"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(2, 127)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(88, 13)
        Me.Label3.TabIndex = 7
        Me.Label3.Text = "Artwork Category"
        '
        'DataGridView1
        '
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Location = New System.Drawing.Point(321, 19)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.Size = New System.Drawing.Size(240, 150)
        Me.DataGridView1.TabIndex = 8
        '
        'AddArtwork
        '
        Me.AddArtwork.Location = New System.Drawing.Point(96, 209)
        Me.AddArtwork.Name = "AddArtwork"
        Me.AddArtwork.Size = New System.Drawing.Size(100, 20)
        Me.AddArtwork.TabIndex = 9
        Me.AddArtwork.Text = "add artwork"
        '
        'Compute
        '
        Me.Compute.Location = New System.Drawing.Point(94, 262)
        Me.Compute.Name = "Compute"
        Me.Compute.Size = New System.Drawing.Size(100, 20)
        Me.Compute.TabIndex = 10
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.Compute)
        Me.Controls.Add(Me.AddArtwork)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Clear)
        Me.Controls.Add(Me.ArtworkCategory)
        Me.Controls.Add(Me.ArtworkPrice)
        Me.Controls.Add(Me.ArtistName)
        Me.Controls.Add(Me.ArtworkTitle)
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.ArtworkPrice, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents ArtworkTitle As TextBox
    Friend WithEvents ArtistName As TextBox
    Friend WithEvents ArtworkPrice As NumericUpDown
    Friend WithEvents ArtworkCategory As ComboBox
    Friend WithEvents Clear As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents AddArtwork As TextBox
    Friend WithEvents Compute As TextBox
End Class
