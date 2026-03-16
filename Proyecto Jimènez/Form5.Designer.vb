<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form5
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form5))
        Me.pgbtitulo5 = New System.Windows.Forms.PictureBox()
        Me.lblmobiliario2 = New System.Windows.Forms.Label()
        Me.pgbinstituto5 = New System.Windows.Forms.PictureBox()
        Me.txtplaca = New System.Windows.Forms.TextBox()
        Me.lblplaca = New System.Windows.Forms.Label()
        Me.ComboBox2 = New System.Windows.Forms.ComboBox()
        Me.txtcolor = New System.Windows.Forms.TextBox()
        Me.lblestado2 = New System.Windows.Forms.Label()
        Me.lblmueble = New System.Windows.Forms.Label()
        Me.lblcolor = New System.Windows.Forms.Label()
        Me.txtmueble = New System.Windows.Forms.TextBox()
        Me.txtobservaciones2 = New System.Windows.Forms.TextBox()
        Me.lblobservaciones2 = New System.Windows.Forms.Label()
        Me.btnconsultar = New System.Windows.Forms.Button()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.btnsalir5 = New System.Windows.Forms.Button()
        Me.Button5 = New System.Windows.Forms.Button()
        CType(Me.pgbtitulo5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pgbinstituto5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pgbtitulo5
        '
        Me.pgbtitulo5.BackgroundImage = CType(resources.GetObject("pgbtitulo5.BackgroundImage"), System.Drawing.Image)
        Me.pgbtitulo5.Location = New System.Drawing.Point(0, 0)
        Me.pgbtitulo5.Name = "pgbtitulo5"
        Me.pgbtitulo5.Size = New System.Drawing.Size(1229, 119)
        Me.pgbtitulo5.TabIndex = 7
        Me.pgbtitulo5.TabStop = False
        '
        'lblmobiliario2
        '
        Me.lblmobiliario2.AutoSize = True
        Me.lblmobiliario2.BackColor = System.Drawing.Color.FromArgb(CType(CType(249, Byte), Integer), CType(CType(223, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.lblmobiliario2.Font = New System.Drawing.Font("Franklin Gothic Medium", 36.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblmobiliario2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.lblmobiliario2.Location = New System.Drawing.Point(76, 29)
        Me.lblmobiliario2.Name = "lblmobiliario2"
        Me.lblmobiliario2.Size = New System.Drawing.Size(350, 61)
        Me.lblmobiliario2.TabIndex = 9
        Me.lblmobiliario2.Text = "Mobiliario-lab1"
        '
        'pgbinstituto5
        '
        Me.pgbinstituto5.BackColor = System.Drawing.Color.Yellow
        Me.pgbinstituto5.Image = CType(resources.GetObject("pgbinstituto5.Image"), System.Drawing.Image)
        Me.pgbinstituto5.Location = New System.Drawing.Point(1108, -2)
        Me.pgbinstituto5.Name = "pgbinstituto5"
        Me.pgbinstituto5.Size = New System.Drawing.Size(121, 120)
        Me.pgbinstituto5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pgbinstituto5.TabIndex = 10
        Me.pgbinstituto5.TabStop = False
        '
        'txtplaca
        '
        Me.txtplaca.Font = New System.Drawing.Font("Franklin Gothic Medium", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtplaca.Location = New System.Drawing.Point(200, 131)
        Me.txtplaca.Name = "txtplaca"
        Me.txtplaca.Size = New System.Drawing.Size(618, 31)
        Me.txtplaca.TabIndex = 111
        '
        'lblplaca
        '
        Me.lblplaca.AutoSize = True
        Me.lblplaca.Font = New System.Drawing.Font("Franklin Gothic Medium", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblplaca.ForeColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.lblplaca.Location = New System.Drawing.Point(81, 128)
        Me.lblplaca.Name = "lblplaca"
        Me.lblplaca.Size = New System.Drawing.Size(75, 30)
        Me.lblplaca.TabIndex = 110
        Me.lblplaca.Text = "Placa"
        Me.lblplaca.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'ComboBox2
        '
        Me.ComboBox2.Font = New System.Drawing.Font("Franklin Gothic Medium", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ComboBox2.FormattingEnabled = True
        Me.ComboBox2.Items.AddRange(New Object() {"Ineficiente", "Regular", "Bueno ", "Excelente"})
        Me.ComboBox2.Location = New System.Drawing.Point(200, 312)
        Me.ComboBox2.Name = "ComboBox2"
        Me.ComboBox2.Size = New System.Drawing.Size(238, 34)
        Me.ComboBox2.TabIndex = 117
        '
        'txtcolor
        '
        Me.txtcolor.Font = New System.Drawing.Font("Franklin Gothic Medium", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtcolor.Location = New System.Drawing.Point(200, 255)
        Me.txtcolor.Name = "txtcolor"
        Me.txtcolor.Size = New System.Drawing.Size(238, 31)
        Me.txtcolor.TabIndex = 116
        '
        'lblestado2
        '
        Me.lblestado2.AutoSize = True
        Me.lblestado2.Font = New System.Drawing.Font("Franklin Gothic Medium", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblestado2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.lblestado2.Location = New System.Drawing.Point(82, 312)
        Me.lblestado2.Name = "lblestado2"
        Me.lblestado2.Size = New System.Drawing.Size(90, 30)
        Me.lblestado2.TabIndex = 115
        Me.lblestado2.Text = "Estado"
        Me.lblestado2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblmueble
        '
        Me.lblmueble.AutoSize = True
        Me.lblmueble.Font = New System.Drawing.Font("Franklin Gothic Medium", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblmueble.ForeColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.lblmueble.Location = New System.Drawing.Point(82, 200)
        Me.lblmueble.Name = "lblmueble"
        Me.lblmueble.Size = New System.Drawing.Size(96, 30)
        Me.lblmueble.TabIndex = 114
        Me.lblmueble.Text = "Mueble"
        Me.lblmueble.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblcolor
        '
        Me.lblcolor.AutoSize = True
        Me.lblcolor.Font = New System.Drawing.Font("Franklin Gothic Medium", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblcolor.ForeColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.lblcolor.Location = New System.Drawing.Point(82, 255)
        Me.lblcolor.Name = "lblcolor"
        Me.lblcolor.Size = New System.Drawing.Size(72, 30)
        Me.lblcolor.TabIndex = 113
        Me.lblcolor.Text = "Color"
        Me.lblcolor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtmueble
        '
        Me.txtmueble.Font = New System.Drawing.Font("Franklin Gothic Medium", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtmueble.Location = New System.Drawing.Point(200, 200)
        Me.txtmueble.Name = "txtmueble"
        Me.txtmueble.Size = New System.Drawing.Size(238, 31)
        Me.txtmueble.TabIndex = 112
        '
        'txtobservaciones2
        '
        Me.txtobservaciones2.Font = New System.Drawing.Font("Franklin Gothic Medium", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtobservaciones2.Location = New System.Drawing.Point(469, 229)
        Me.txtobservaciones2.Multiline = True
        Me.txtobservaciones2.Name = "txtobservaciones2"
        Me.txtobservaciones2.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtobservaciones2.Size = New System.Drawing.Size(349, 170)
        Me.txtobservaciones2.TabIndex = 127
        '
        'lblobservaciones2
        '
        Me.lblobservaciones2.AutoSize = True
        Me.lblobservaciones2.Font = New System.Drawing.Font("Franklin Gothic Medium", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblobservaciones2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.lblobservaciones2.Location = New System.Drawing.Point(464, 191)
        Me.lblobservaciones2.Name = "lblobservaciones2"
        Me.lblobservaciones2.Size = New System.Drawing.Size(168, 30)
        Me.lblobservaciones2.TabIndex = 126
        Me.lblobservaciones2.Text = "Obsevaciones"
        Me.lblobservaciones2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'btnconsultar
        '
        Me.btnconsultar.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnconsultar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnconsultar.Font = New System.Drawing.Font("Franklin Gothic Medium", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnconsultar.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.btnconsultar.Location = New System.Drawing.Point(87, 365)
        Me.btnconsultar.Name = "btnconsultar"
        Me.btnconsultar.Size = New System.Drawing.Size(108, 34)
        Me.btnconsultar.TabIndex = 131
        Me.btnconsultar.Text = "Consultar"
        Me.btnconsultar.UseVisualStyleBackColor = False
        '
        'Button3
        '
        Me.Button3.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button3.Font = New System.Drawing.Font("Franklin Gothic Medium", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.Button3.Location = New System.Drawing.Point(342, 365)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(108, 34)
        Me.Button3.TabIndex = 129
        Me.Button3.Text = "Eliminar"
        Me.Button3.UseVisualStyleBackColor = False
        '
        'Button2
        '
        Me.Button2.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button2.Font = New System.Drawing.Font("Franklin Gothic Medium", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.Button2.Location = New System.Drawing.Point(215, 365)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(108, 34)
        Me.Button2.TabIndex = 128
        Me.Button2.Text = "Guardar"
        Me.Button2.UseVisualStyleBackColor = False
        '
        'DataGridView1
        '
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Location = New System.Drawing.Point(839, 131)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.Size = New System.Drawing.Size(369, 268)
        Me.DataGridView1.TabIndex = 136
        '
        'Button4
        '
        Me.Button4.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button4.Font = New System.Drawing.Font("Franklin Gothic Medium", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.Button4.Location = New System.Drawing.Point(358, 416)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(213, 40)
        Me.Button4.TabIndex = 161
        Me.Button4.Text = "Menu Principal"
        Me.Button4.UseVisualStyleBackColor = False
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button1.Font = New System.Drawing.Font("Franklin Gothic Medium", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.Button1.Location = New System.Drawing.Point(86, 416)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(101, 40)
        Me.Button1.TabIndex = 160
        Me.Button1.Text = "Atrás"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'btnsalir5
        '
        Me.btnsalir5.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnsalir5.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnsalir5.Font = New System.Drawing.Font("Franklin Gothic Medium", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnsalir5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.btnsalir5.Location = New System.Drawing.Point(716, 415)
        Me.btnsalir5.Name = "btnsalir5"
        Me.btnsalir5.Size = New System.Drawing.Size(101, 40)
        Me.btnsalir5.TabIndex = 159
        Me.btnsalir5.Text = "Salir"
        Me.btnsalir5.UseVisualStyleBackColor = False
        '
        'Button5
        '
        Me.Button5.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Button5.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button5.Font = New System.Drawing.Font("Franklin Gothic Medium", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.Button5.Location = New System.Drawing.Point(839, 416)
        Me.Button5.Name = "Button5"
        Me.Button5.Size = New System.Drawing.Size(369, 40)
        Me.Button5.TabIndex = 183
        Me.Button5.Text = "Imprimir"
        Me.Button5.UseVisualStyleBackColor = False
        '
        'Form5
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(183, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1229, 468)
        Me.Controls.Add(Me.Button5)
        Me.Controls.Add(Me.Button4)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.btnsalir5)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.btnconsultar)
        Me.Controls.Add(Me.Button3)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.txtobservaciones2)
        Me.Controls.Add(Me.lblobservaciones2)
        Me.Controls.Add(Me.ComboBox2)
        Me.Controls.Add(Me.txtcolor)
        Me.Controls.Add(Me.lblestado2)
        Me.Controls.Add(Me.lblmueble)
        Me.Controls.Add(Me.lblcolor)
        Me.Controls.Add(Me.txtmueble)
        Me.Controls.Add(Me.txtplaca)
        Me.Controls.Add(Me.lblplaca)
        Me.Controls.Add(Me.pgbinstituto5)
        Me.Controls.Add(Me.lblmobiliario2)
        Me.Controls.Add(Me.pgbtitulo5)
        Me.Name = "Form5"
        Me.Text = "Lab1 - Mobiliario"
        CType(Me.pgbtitulo5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pgbinstituto5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents pgbtitulo5 As System.Windows.Forms.PictureBox
    Friend WithEvents lblmobiliario2 As System.Windows.Forms.Label
    Friend WithEvents pgbinstituto5 As System.Windows.Forms.PictureBox
    Friend WithEvents txtplaca As System.Windows.Forms.TextBox
    Friend WithEvents lblplaca As System.Windows.Forms.Label
    Friend WithEvents ComboBox2 As System.Windows.Forms.ComboBox
    Friend WithEvents txtcolor As System.Windows.Forms.TextBox
    Friend WithEvents lblestado2 As System.Windows.Forms.Label
    Friend WithEvents lblmueble As System.Windows.Forms.Label
    Friend WithEvents lblcolor As System.Windows.Forms.Label
    Friend WithEvents txtmueble As System.Windows.Forms.TextBox
    Friend WithEvents txtobservaciones2 As System.Windows.Forms.TextBox
    Friend WithEvents lblobservaciones2 As System.Windows.Forms.Label
    Friend WithEvents btnconsultar As System.Windows.Forms.Button
    Friend WithEvents Button3 As System.Windows.Forms.Button
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents DataGridView1 As System.Windows.Forms.DataGridView
    Friend WithEvents Button4 As System.Windows.Forms.Button
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents btnsalir5 As System.Windows.Forms.Button
    Friend WithEvents Button5 As System.Windows.Forms.Button
End Class
