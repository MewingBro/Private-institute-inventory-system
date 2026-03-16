<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form6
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form6))
        Me.pgbtitulo6 = New System.Windows.Forms.PictureBox()
        Me.lblusuario6 = New System.Windows.Forms.Label()
        Me.pgbinstituto6 = New System.Windows.Forms.PictureBox()
        Me.btnsalir5 = New System.Windows.Forms.Button()
        Me.btnregistrar = New System.Windows.Forms.Button()
        Me.txtcontraseña1 = New System.Windows.Forms.TextBox()
        Me.txtusuario1 = New System.Windows.Forms.TextBox()
        Me.lblusuario7 = New System.Windows.Forms.Label()
        Me.lblcontraseña2 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        CType(Me.pgbtitulo6, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pgbinstituto6, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pgbtitulo6
        '
        Me.pgbtitulo6.BackgroundImage = CType(resources.GetObject("pgbtitulo6.BackgroundImage"), System.Drawing.Image)
        Me.pgbtitulo6.Location = New System.Drawing.Point(-1, -3)
        Me.pgbtitulo6.Name = "pgbtitulo6"
        Me.pgbtitulo6.Size = New System.Drawing.Size(871, 120)
        Me.pgbtitulo6.TabIndex = 4
        Me.pgbtitulo6.TabStop = False
        '
        'lblusuario6
        '
        Me.lblusuario6.AutoSize = True
        Me.lblusuario6.BackColor = System.Drawing.Color.FromArgb(CType(CType(249, Byte), Integer), CType(CType(223, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.lblusuario6.Font = New System.Drawing.Font("Franklin Gothic Medium", 36.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblusuario6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.lblusuario6.Location = New System.Drawing.Point(76, 29)
        Me.lblusuario6.Name = "lblusuario6"
        Me.lblusuario6.Size = New System.Drawing.Size(213, 61)
        Me.lblusuario6.TabIndex = 17
        Me.lblusuario6.Text = "Usuarios"
        '
        'pgbinstituto6
        '
        Me.pgbinstituto6.BackColor = System.Drawing.Color.Yellow
        Me.pgbinstituto6.Image = CType(resources.GetObject("pgbinstituto6.Image"), System.Drawing.Image)
        Me.pgbinstituto6.Location = New System.Drawing.Point(749, -3)
        Me.pgbinstituto6.Name = "pgbinstituto6"
        Me.pgbinstituto6.Size = New System.Drawing.Size(121, 120)
        Me.pgbinstituto6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pgbinstituto6.TabIndex = 18
        Me.pgbinstituto6.TabStop = False
        '
        'btnsalir5
        '
        Me.btnsalir5.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnsalir5.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnsalir5.Font = New System.Drawing.Font("Franklin Gothic Medium", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnsalir5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.btnsalir5.Location = New System.Drawing.Point(757, 413)
        Me.btnsalir5.Name = "btnsalir5"
        Me.btnsalir5.Size = New System.Drawing.Size(101, 40)
        Me.btnsalir5.TabIndex = 24
        Me.btnsalir5.Text = "Salir"
        Me.btnsalir5.UseVisualStyleBackColor = False
        '
        'btnregistrar
        '
        Me.btnregistrar.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnregistrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnregistrar.Font = New System.Drawing.Font("Franklin Gothic Medium", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnregistrar.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.btnregistrar.Location = New System.Drawing.Point(315, 336)
        Me.btnregistrar.Name = "btnregistrar"
        Me.btnregistrar.Size = New System.Drawing.Size(253, 40)
        Me.btnregistrar.TabIndex = 23
        Me.btnregistrar.Text = "Registrar Usuario"
        Me.btnregistrar.UseVisualStyleBackColor = False
        '
        'txtcontraseña1
        '
        Me.txtcontraseña1.Font = New System.Drawing.Font("Franklin Gothic Medium", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtcontraseña1.Location = New System.Drawing.Point(344, 278)
        Me.txtcontraseña1.Name = "txtcontraseña1"
        Me.txtcontraseña1.Size = New System.Drawing.Size(335, 35)
        Me.txtcontraseña1.TabIndex = 22
        '
        'txtusuario1
        '
        Me.txtusuario1.Font = New System.Drawing.Font("Franklin Gothic Medium", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtusuario1.Location = New System.Drawing.Point(344, 228)
        Me.txtusuario1.Name = "txtusuario1"
        Me.txtusuario1.Size = New System.Drawing.Size(335, 35)
        Me.txtusuario1.TabIndex = 21
        '
        'lblusuario7
        '
        Me.lblusuario7.AutoSize = True
        Me.lblusuario7.Font = New System.Drawing.Font("Franklin Gothic Medium", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblusuario7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(249, Byte), Integer), CType(CType(223, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.lblusuario7.Location = New System.Drawing.Point(173, 228)
        Me.lblusuario7.Name = "lblusuario7"
        Me.lblusuario7.Size = New System.Drawing.Size(110, 34)
        Me.lblusuario7.TabIndex = 20
        Me.lblusuario7.Text = "Usuario"
        '
        'lblcontraseña2
        '
        Me.lblcontraseña2.AutoSize = True
        Me.lblcontraseña2.Font = New System.Drawing.Font("Franklin Gothic Medium", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblcontraseña2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(249, Byte), Integer), CType(CType(223, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.lblcontraseña2.Location = New System.Drawing.Point(173, 275)
        Me.lblcontraseña2.Name = "lblcontraseña2"
        Me.lblcontraseña2.Size = New System.Drawing.Size(159, 34)
        Me.lblcontraseña2.TabIndex = 19
        Me.lblcontraseña2.Text = "Contraseña"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Franklin Gothic Medium", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(249, Byte), Integer), CType(CType(223, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(287, 168)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(309, 34)
        Me.Label2.TabIndex = 91
        Me.Label2.Text = "Crear un nuevo Usuario"
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button1.Font = New System.Drawing.Font("Franklin Gothic Medium", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.Button1.Location = New System.Drawing.Point(12, 413)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(101, 40)
        Me.Button1.TabIndex = 92
        Me.Button1.Text = "Atrás"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'Form6
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(183, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(870, 465)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.btnsalir5)
        Me.Controls.Add(Me.btnregistrar)
        Me.Controls.Add(Me.txtcontraseña1)
        Me.Controls.Add(Me.txtusuario1)
        Me.Controls.Add(Me.lblusuario7)
        Me.Controls.Add(Me.lblcontraseña2)
        Me.Controls.Add(Me.pgbinstituto6)
        Me.Controls.Add(Me.lblusuario6)
        Me.Controls.Add(Me.pgbtitulo6)
        Me.Name = "Form6"
        Me.Text = "Ingresar Nuevo Usuario"
        CType(Me.pgbtitulo6, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pgbinstituto6, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents pgbtitulo6 As System.Windows.Forms.PictureBox
    Friend WithEvents lblusuario6 As System.Windows.Forms.Label
    Friend WithEvents pgbinstituto6 As System.Windows.Forms.PictureBox
    Friend WithEvents btnsalir5 As System.Windows.Forms.Button
    Friend WithEvents btnregistrar As System.Windows.Forms.Button
    Friend WithEvents txtcontraseña1 As System.Windows.Forms.TextBox
    Friend WithEvents txtusuario1 As System.Windows.Forms.TextBox
    Friend WithEvents lblusuario7 As System.Windows.Forms.Label
    Friend WithEvents lblcontraseña2 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Button1 As System.Windows.Forms.Button
End Class
