<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form3
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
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

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form3))
        Me.pgbtitulo3 = New System.Windows.Forms.PictureBox()
        Me.pgbinstituto3 = New System.Windows.Forms.PictureBox()
        Me.lbllaboratorios = New System.Windows.Forms.Label()
        Me.TabControl1 = New System.Windows.Forms.TabControl()
        Me.TabPage1 = New System.Windows.Forms.TabPage()
        Me.lblcomputadoras = New System.Windows.Forms.Button()
        Me.lblmobiliario = New System.Windows.Forms.Button()
        Me.TabPage2 = New System.Windows.Forms.TabPage()
        Me.lblcomputadoras2 = New System.Windows.Forms.Button()
        Me.lblmobiliario2 = New System.Windows.Forms.Button()
        Me.TabPage3 = New System.Windows.Forms.TabPage()
        Me.lblcomputadoras3 = New System.Windows.Forms.Button()
        Me.lblmobiliario3 = New System.Windows.Forms.Button()
        Me.btnsalir3 = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        CType(Me.pgbtitulo3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pgbinstituto3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabControl1.SuspendLayout()
        Me.TabPage1.SuspendLayout()
        Me.TabPage2.SuspendLayout()
        Me.TabPage3.SuspendLayout()
        Me.SuspendLayout()
        '
        'pgbtitulo3
        '
        Me.pgbtitulo3.BackgroundImage = CType(resources.GetObject("pgbtitulo3.BackgroundImage"), System.Drawing.Image)
        Me.pgbtitulo3.Location = New System.Drawing.Point(-1, 0)
        Me.pgbtitulo3.Name = "pgbtitulo3"
        Me.pgbtitulo3.Size = New System.Drawing.Size(871, 119)
        Me.pgbtitulo3.TabIndex = 5
        Me.pgbtitulo3.TabStop = False
        '
        'pgbinstituto3
        '
        Me.pgbinstituto3.BackColor = System.Drawing.Color.Yellow
        Me.pgbinstituto3.Image = CType(resources.GetObject("pgbinstituto3.Image"), System.Drawing.Image)
        Me.pgbinstituto3.Location = New System.Drawing.Point(749, -1)
        Me.pgbinstituto3.Name = "pgbinstituto3"
        Me.pgbinstituto3.Size = New System.Drawing.Size(121, 120)
        Me.pgbinstituto3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pgbinstituto3.TabIndex = 6
        Me.pgbinstituto3.TabStop = False
        '
        'lbllaboratorios
        '
        Me.lbllaboratorios.AutoSize = True
        Me.lbllaboratorios.BackColor = System.Drawing.Color.FromArgb(CType(CType(249, Byte), Integer), CType(CType(223, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.lbllaboratorios.Font = New System.Drawing.Font("Franklin Gothic Medium", 36.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbllaboratorios.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.lbllaboratorios.Location = New System.Drawing.Point(76, 29)
        Me.lbllaboratorios.Name = "lbllaboratorios"
        Me.lbllaboratorios.Size = New System.Drawing.Size(297, 61)
        Me.lbllaboratorios.TabIndex = 7
        Me.lbllaboratorios.Text = "Laboratorios"
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.TabPage1)
        Me.TabControl1.Controls.Add(Me.TabPage2)
        Me.TabControl1.Controls.Add(Me.TabPage3)
        Me.TabControl1.Font = New System.Drawing.Font("Franklin Gothic Medium", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabControl1.Location = New System.Drawing.Point(-1, 125)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(871, 294)
        Me.TabControl1.TabIndex = 16
        '
        'TabPage1
        '
        Me.TabPage1.Controls.Add(Me.lblcomputadoras)
        Me.TabPage1.Controls.Add(Me.lblmobiliario)
        Me.TabPage1.Font = New System.Drawing.Font("Microsoft Sans Serif", 27.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabPage1.ForeColor = System.Drawing.Color.Black
        Me.TabPage1.Location = New System.Drawing.Point(4, 43)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage1.Size = New System.Drawing.Size(863, 247)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "Laboratorio 1"
        Me.TabPage1.UseVisualStyleBackColor = True
        '
        'lblcomputadoras
        '
        Me.lblcomputadoras.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.lblcomputadoras.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.lblcomputadoras.Font = New System.Drawing.Font("Franklin Gothic Medium", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblcomputadoras.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.lblcomputadoras.Location = New System.Drawing.Point(120, 78)
        Me.lblcomputadoras.Name = "lblcomputadoras"
        Me.lblcomputadoras.Size = New System.Drawing.Size(213, 55)
        Me.lblcomputadoras.TabIndex = 20
        Me.lblcomputadoras.Text = "Computadoras"
        Me.lblcomputadoras.UseVisualStyleBackColor = False
        '
        'lblmobiliario
        '
        Me.lblmobiliario.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.lblmobiliario.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.lblmobiliario.Font = New System.Drawing.Font("Franklin Gothic Medium", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblmobiliario.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.lblmobiliario.Location = New System.Drawing.Point(533, 78)
        Me.lblmobiliario.Name = "lblmobiliario"
        Me.lblmobiliario.Size = New System.Drawing.Size(213, 55)
        Me.lblmobiliario.TabIndex = 19
        Me.lblmobiliario.Text = "Mobiliario"
        Me.lblmobiliario.UseVisualStyleBackColor = False
        '
        'TabPage2
        '
        Me.TabPage2.Controls.Add(Me.lblcomputadoras2)
        Me.TabPage2.Controls.Add(Me.lblmobiliario2)
        Me.TabPage2.Font = New System.Drawing.Font("Microsoft Sans Serif", 27.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabPage2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(183, Byte), Integer))
        Me.TabPage2.Location = New System.Drawing.Point(4, 43)
        Me.TabPage2.Name = "TabPage2"
        Me.TabPage2.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage2.Size = New System.Drawing.Size(863, 247)
        Me.TabPage2.TabIndex = 1
        Me.TabPage2.Text = "Laboratorio 2"
        Me.TabPage2.UseVisualStyleBackColor = True
        '
        'lblcomputadoras2
        '
        Me.lblcomputadoras2.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.lblcomputadoras2.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.lblcomputadoras2.Font = New System.Drawing.Font("Franklin Gothic Medium", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblcomputadoras2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.lblcomputadoras2.Location = New System.Drawing.Point(120, 78)
        Me.lblcomputadoras2.Name = "lblcomputadoras2"
        Me.lblcomputadoras2.Size = New System.Drawing.Size(213, 55)
        Me.lblcomputadoras2.TabIndex = 22
        Me.lblcomputadoras2.Text = "Computadoras"
        Me.lblcomputadoras2.UseVisualStyleBackColor = False
        '
        'lblmobiliario2
        '
        Me.lblmobiliario2.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.lblmobiliario2.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.lblmobiliario2.Font = New System.Drawing.Font("Franklin Gothic Medium", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblmobiliario2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.lblmobiliario2.Location = New System.Drawing.Point(533, 78)
        Me.lblmobiliario2.Name = "lblmobiliario2"
        Me.lblmobiliario2.Size = New System.Drawing.Size(213, 55)
        Me.lblmobiliario2.TabIndex = 21
        Me.lblmobiliario2.Text = "Mobiliario"
        Me.lblmobiliario2.UseVisualStyleBackColor = False
        '
        'TabPage3
        '
        Me.TabPage3.Controls.Add(Me.lblcomputadoras3)
        Me.TabPage3.Controls.Add(Me.lblmobiliario3)
        Me.TabPage3.Font = New System.Drawing.Font("Microsoft Sans Serif", 27.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabPage3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(183, Byte), Integer))
        Me.TabPage3.Location = New System.Drawing.Point(4, 43)
        Me.TabPage3.Name = "TabPage3"
        Me.TabPage3.Size = New System.Drawing.Size(863, 247)
        Me.TabPage3.TabIndex = 2
        Me.TabPage3.Text = "Laboratorio 3"
        Me.TabPage3.UseVisualStyleBackColor = True
        '
        'lblcomputadoras3
        '
        Me.lblcomputadoras3.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.lblcomputadoras3.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.lblcomputadoras3.Font = New System.Drawing.Font("Franklin Gothic Medium", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblcomputadoras3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.lblcomputadoras3.Location = New System.Drawing.Point(120, 78)
        Me.lblcomputadoras3.Name = "lblcomputadoras3"
        Me.lblcomputadoras3.Size = New System.Drawing.Size(213, 55)
        Me.lblcomputadoras3.TabIndex = 86
        Me.lblcomputadoras3.Text = "Computadoras"
        Me.lblcomputadoras3.UseVisualStyleBackColor = False
        '
        'lblmobiliario3
        '
        Me.lblmobiliario3.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.lblmobiliario3.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.lblmobiliario3.Font = New System.Drawing.Font("Franklin Gothic Medium", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblmobiliario3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.lblmobiliario3.Location = New System.Drawing.Point(533, 78)
        Me.lblmobiliario3.Name = "lblmobiliario3"
        Me.lblmobiliario3.Size = New System.Drawing.Size(213, 55)
        Me.lblmobiliario3.TabIndex = 85
        Me.lblmobiliario3.Text = "Mobiliario"
        Me.lblmobiliario3.UseVisualStyleBackColor = False
        '
        'btnsalir3
        '
        Me.btnsalir3.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnsalir3.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnsalir3.Font = New System.Drawing.Font("Franklin Gothic Medium", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnsalir3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.btnsalir3.Location = New System.Drawing.Point(762, 421)
        Me.btnsalir3.Name = "btnsalir3"
        Me.btnsalir3.Size = New System.Drawing.Size(101, 40)
        Me.btnsalir3.TabIndex = 18
        Me.btnsalir3.Text = "Salir"
        Me.btnsalir3.UseVisualStyleBackColor = False
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button1.Font = New System.Drawing.Font("Franklin Gothic Medium", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.Button1.Location = New System.Drawing.Point(6, 421)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(101, 40)
        Me.Button1.TabIndex = 19
        Me.Button1.Text = "Atrás"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'Form3
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(183, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(870, 465)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.btnsalir3)
        Me.Controls.Add(Me.TabControl1)
        Me.Controls.Add(Me.lbllaboratorios)
        Me.Controls.Add(Me.pgbinstituto3)
        Me.Controls.Add(Me.pgbtitulo3)
        Me.Name = "Form3"
        Me.Text = "Laboratorios"
        CType(Me.pgbtitulo3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pgbinstituto3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabControl1.ResumeLayout(False)
        Me.TabPage1.ResumeLayout(False)
        Me.TabPage2.ResumeLayout(False)
        Me.TabPage3.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents pgbtitulo3 As System.Windows.Forms.PictureBox
    Friend WithEvents pgbinstituto3 As System.Windows.Forms.PictureBox
    Friend WithEvents lbllaboratorios As System.Windows.Forms.Label
    Friend WithEvents TabControl1 As System.Windows.Forms.TabControl
    Friend WithEvents TabPage1 As System.Windows.Forms.TabPage
    Friend WithEvents TabPage2 As System.Windows.Forms.TabPage
    Friend WithEvents TabPage3 As System.Windows.Forms.TabPage
    Friend WithEvents btnsalir3 As System.Windows.Forms.Button
    Friend WithEvents lblcomputadoras As System.Windows.Forms.Button
    Friend WithEvents lblmobiliario As System.Windows.Forms.Button
    Friend WithEvents lblcomputadoras2 As System.Windows.Forms.Button
    Friend WithEvents lblmobiliario2 As System.Windows.Forms.Button
    Friend WithEvents lblcomputadoras3 As System.Windows.Forms.Button
    Friend WithEvents lblmobiliario3 As System.Windows.Forms.Button
    Friend WithEvents Button1 As System.Windows.Forms.Button
End Class
