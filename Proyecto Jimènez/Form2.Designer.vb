<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form2))
        Me.pgbtitulo2 = New System.Windows.Forms.PictureBox()
        Me.pgbinstituto2 = New System.Windows.Forms.PictureBox()
        Me.lblusuariotitulo = New System.Windows.Forms.Label()
        Me.btnlaboratorios = New System.Windows.Forms.Button()
        Me.btnusuarios = New System.Windows.Forms.Button()
        Me.btnsalir2 = New System.Windows.Forms.Button()
        Me.lblusuario5 = New System.Windows.Forms.Label()
        CType(Me.pgbtitulo2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pgbinstituto2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pgbtitulo2
        '
        Me.pgbtitulo2.BackgroundImage = CType(resources.GetObject("pgbtitulo2.BackgroundImage"), System.Drawing.Image)
        Me.pgbtitulo2.Location = New System.Drawing.Point(-1, -1)
        Me.pgbtitulo2.Name = "pgbtitulo2"
        Me.pgbtitulo2.Size = New System.Drawing.Size(871, 120)
        Me.pgbtitulo2.TabIndex = 4
        Me.pgbtitulo2.TabStop = False
        '
        'pgbinstituto2
        '
        Me.pgbinstituto2.BackColor = System.Drawing.Color.Yellow
        Me.pgbinstituto2.Image = CType(resources.GetObject("pgbinstituto2.Image"), System.Drawing.Image)
        Me.pgbinstituto2.Location = New System.Drawing.Point(749, -1)
        Me.pgbinstituto2.Name = "pgbinstituto2"
        Me.pgbinstituto2.Size = New System.Drawing.Size(121, 120)
        Me.pgbinstituto2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pgbinstituto2.TabIndex = 5
        Me.pgbinstituto2.TabStop = False
        '
        'lblusuariotitulo
        '
        Me.lblusuariotitulo.AutoSize = True
        Me.lblusuariotitulo.BackColor = System.Drawing.Color.FromArgb(CType(CType(249, Byte), Integer), CType(CType(223, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.lblusuariotitulo.Font = New System.Drawing.Font("Microsoft Sans Serif", 36.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblusuariotitulo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.lblusuariotitulo.Location = New System.Drawing.Point(76, 29)
        Me.lblusuariotitulo.Name = "lblusuariotitulo"
        Me.lblusuariotitulo.Size = New System.Drawing.Size(203, 55)
        Me.lblusuariotitulo.TabIndex = 6
        Me.lblusuariotitulo.Text = "Usuario:"
        '
        'btnlaboratorios
        '
        Me.btnlaboratorios.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnlaboratorios.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnlaboratorios.Font = New System.Drawing.Font("Franklin Gothic Medium", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnlaboratorios.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.btnlaboratorios.Location = New System.Drawing.Point(341, 162)
        Me.btnlaboratorios.Name = "btnlaboratorios"
        Me.btnlaboratorios.Size = New System.Drawing.Size(210, 62)
        Me.btnlaboratorios.TabIndex = 10
        Me.btnlaboratorios.Text = "Laboratorios"
        Me.btnlaboratorios.UseVisualStyleBackColor = False
        '
        'btnusuarios
        '
        Me.btnusuarios.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnusuarios.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnusuarios.Font = New System.Drawing.Font("Franklin Gothic Medium", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnusuarios.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.btnusuarios.Location = New System.Drawing.Point(341, 299)
        Me.btnusuarios.Name = "btnusuarios"
        Me.btnusuarios.Size = New System.Drawing.Size(210, 62)
        Me.btnusuarios.TabIndex = 11
        Me.btnusuarios.Text = "Usuarios"
        Me.btnusuarios.UseVisualStyleBackColor = False
        '
        'btnsalir2
        '
        Me.btnsalir2.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnsalir2.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnsalir2.Font = New System.Drawing.Font("Franklin Gothic Medium", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnsalir2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.btnsalir2.Location = New System.Drawing.Point(757, 413)
        Me.btnsalir2.Name = "btnsalir2"
        Me.btnsalir2.Size = New System.Drawing.Size(101, 40)
        Me.btnsalir2.TabIndex = 14
        Me.btnsalir2.Text = "Salir"
        Me.btnsalir2.UseVisualStyleBackColor = False
        '
        'lblusuario5
        '
        Me.lblusuario5.AutoSize = True
        Me.lblusuario5.BackColor = System.Drawing.Color.FromArgb(CType(CType(249, Byte), Integer), CType(CType(223, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.lblusuario5.Font = New System.Drawing.Font("Franklin Gothic Medium", 36.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblusuario5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.lblusuario5.Location = New System.Drawing.Point(76, 29)
        Me.lblusuario5.Name = "lblusuario5"
        Me.lblusuario5.Size = New System.Drawing.Size(349, 61)
        Me.lblusuario5.TabIndex = 16
        Me.lblusuario5.Text = "Menú Principal"
        '
        'Form2
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(183, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(870, 465)
        Me.Controls.Add(Me.lblusuario5)
        Me.Controls.Add(Me.btnsalir2)
        Me.Controls.Add(Me.btnusuarios)
        Me.Controls.Add(Me.btnlaboratorios)
        Me.Controls.Add(Me.pgbinstituto2)
        Me.Controls.Add(Me.pgbtitulo2)
        Me.Controls.Add(Me.lblusuariotitulo)
        Me.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Name = "Form2"
        Me.Text = "Menú"
        CType(Me.pgbtitulo2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pgbinstituto2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents pgbtitulo2 As System.Windows.Forms.PictureBox
    Friend WithEvents pgbinstituto2 As System.Windows.Forms.PictureBox
    Friend WithEvents lblusuariotitulo As System.Windows.Forms.Label
    Friend WithEvents btnlaboratorios As System.Windows.Forms.Button
    Friend WithEvents btnusuarios As System.Windows.Forms.Button
    Friend WithEvents btnsalir2 As System.Windows.Forms.Button
    Friend WithEvents lblusuario5 As System.Windows.Forms.Label
End Class
