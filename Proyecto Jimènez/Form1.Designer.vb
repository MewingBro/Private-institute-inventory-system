<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Inicio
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Inicio))
        Me.pgbinstituto = New System.Windows.Forms.PictureBox()
        Me.lblinstitutojimenez = New System.Windows.Forms.Label()
        Me.pgbtitulo = New System.Windows.Forms.PictureBox()
        Me.lblinventario = New System.Windows.Forms.Label()
        Me.lblcontraseña = New System.Windows.Forms.Label()
        Me.lblusuario = New System.Windows.Forms.Label()
        Me.txtusuario = New System.Windows.Forms.TextBox()
        Me.txtcontraseña = New System.Windows.Forms.TextBox()
        Me.btnentrar = New System.Windows.Forms.Button()
        Me.btnsalir = New System.Windows.Forms.Button()
        CType(Me.pgbinstituto, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pgbtitulo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pgbinstituto
        '
        Me.pgbinstituto.BackColor = System.Drawing.Color.Yellow
        Me.pgbinstituto.Image = CType(resources.GetObject("pgbinstituto.Image"), System.Drawing.Image)
        Me.pgbinstituto.Location = New System.Drawing.Point(515, 0)
        Me.pgbinstituto.Name = "pgbinstituto"
        Me.pgbinstituto.Size = New System.Drawing.Size(121, 120)
        Me.pgbinstituto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pgbinstituto.TabIndex = 0
        Me.pgbinstituto.TabStop = False
        '
        'lblinstitutojimenez
        '
        Me.lblinstitutojimenez.AutoSize = True
        Me.lblinstitutojimenez.BackColor = System.Drawing.Color.FromArgb(CType(CType(249, Byte), Integer), CType(CType(223, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.lblinstitutojimenez.Font = New System.Drawing.Font("Franklin Gothic Medium", 36.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblinstitutojimenez.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.lblinstitutojimenez.Location = New System.Drawing.Point(44, 9)
        Me.lblinstitutojimenez.Name = "lblinstitutojimenez"
        Me.lblinstitutojimenez.Size = New System.Drawing.Size(447, 61)
        Me.lblinstitutojimenez.TabIndex = 2
        Me.lblinstitutojimenez.Text = "INSTITUTO JIMÉNEZ"
        '
        'pgbtitulo
        '
        Me.pgbtitulo.BackgroundImage = CType(resources.GetObject("pgbtitulo.BackgroundImage"), System.Drawing.Image)
        Me.pgbtitulo.Location = New System.Drawing.Point(0, 0)
        Me.pgbtitulo.Name = "pgbtitulo"
        Me.pgbtitulo.Size = New System.Drawing.Size(636, 120)
        Me.pgbtitulo.TabIndex = 3
        Me.pgbtitulo.TabStop = False
        '
        'lblinventario
        '
        Me.lblinventario.AutoSize = True
        Me.lblinventario.BackColor = System.Drawing.Color.FromArgb(CType(CType(249, Byte), Integer), CType(CType(223, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.lblinventario.Font = New System.Drawing.Font("Franklin Gothic Medium", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblinventario.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.lblinventario.Location = New System.Drawing.Point(111, 70)
        Me.lblinventario.Name = "lblinventario"
        Me.lblinventario.Size = New System.Drawing.Size(324, 30)
        Me.lblinventario.TabIndex = 4
        Me.lblinventario.Text = "INVENTARIO - INFORMÁTICA"
        '
        'lblcontraseña
        '
        Me.lblcontraseña.AutoSize = True
        Me.lblcontraseña.Font = New System.Drawing.Font("Franklin Gothic Medium", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblcontraseña.ForeColor = System.Drawing.Color.FromArgb(CType(CType(249, Byte), Integer), CType(CType(223, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.lblcontraseña.Location = New System.Drawing.Point(49, 202)
        Me.lblcontraseña.Name = "lblcontraseña"
        Me.lblcontraseña.Size = New System.Drawing.Size(159, 34)
        Me.lblcontraseña.TabIndex = 5
        Me.lblcontraseña.Text = "Contraseña"
        '
        'lblusuario
        '
        Me.lblusuario.AutoSize = True
        Me.lblusuario.Font = New System.Drawing.Font("Franklin Gothic Medium", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblusuario.ForeColor = System.Drawing.Color.FromArgb(CType(CType(249, Byte), Integer), CType(CType(223, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.lblusuario.Location = New System.Drawing.Point(49, 155)
        Me.lblusuario.Name = "lblusuario"
        Me.lblusuario.Size = New System.Drawing.Size(110, 34)
        Me.lblusuario.TabIndex = 6
        Me.lblusuario.Text = "Usuario"
        '
        'txtusuario
        '
        Me.txtusuario.Font = New System.Drawing.Font("Franklin Gothic Medium", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtusuario.Location = New System.Drawing.Point(220, 155)
        Me.txtusuario.Name = "txtusuario"
        Me.txtusuario.Size = New System.Drawing.Size(335, 35)
        Me.txtusuario.TabIndex = 7
        '
        'txtcontraseña
        '
        Me.txtcontraseña.Font = New System.Drawing.Font("Franklin Gothic Medium", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtcontraseña.Location = New System.Drawing.Point(220, 205)
        Me.txtcontraseña.Name = "txtcontraseña"
        Me.txtcontraseña.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtcontraseña.Size = New System.Drawing.Size(335, 35)
        Me.txtcontraseña.TabIndex = 8
        '
        'btnentrar
        '
        Me.btnentrar.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnentrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnentrar.Font = New System.Drawing.Font("Franklin Gothic Medium", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnentrar.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.btnentrar.Location = New System.Drawing.Point(172, 267)
        Me.btnentrar.Name = "btnentrar"
        Me.btnentrar.Size = New System.Drawing.Size(101, 40)
        Me.btnentrar.TabIndex = 9
        Me.btnentrar.Text = "Entrar"
        Me.btnentrar.UseVisualStyleBackColor = False
        '
        'btnsalir
        '
        Me.btnsalir.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnsalir.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnsalir.Font = New System.Drawing.Font("Franklin Gothic Medium", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnsalir.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.btnsalir.Location = New System.Drawing.Point(354, 267)
        Me.btnsalir.Name = "btnsalir"
        Me.btnsalir.Size = New System.Drawing.Size(101, 40)
        Me.btnsalir.TabIndex = 10
        Me.btnsalir.Text = "Salir"
        Me.btnsalir.UseVisualStyleBackColor = False
        '
        'Inicio
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(633, 328)
        Me.Controls.Add(Me.btnsalir)
        Me.Controls.Add(Me.btnentrar)
        Me.Controls.Add(Me.txtcontraseña)
        Me.Controls.Add(Me.txtusuario)
        Me.Controls.Add(Me.lblusuario)
        Me.Controls.Add(Me.lblcontraseña)
        Me.Controls.Add(Me.lblinventario)
        Me.Controls.Add(Me.lblinstitutojimenez)
        Me.Controls.Add(Me.pgbinstituto)
        Me.Controls.Add(Me.pgbtitulo)
        Me.ForeColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Name = "Inicio"
        Me.Text = "Inicio"
        CType(Me.pgbinstituto, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pgbtitulo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents pgbinstituto As System.Windows.Forms.PictureBox
    Friend WithEvents lblinstitutojimenez As System.Windows.Forms.Label
    Friend WithEvents pgbtitulo As System.Windows.Forms.PictureBox
    Friend WithEvents lblinventario As System.Windows.Forms.Label
    Friend WithEvents lblcontraseña As System.Windows.Forms.Label
    Friend WithEvents lblusuario As System.Windows.Forms.Label
    Friend WithEvents txtusuario As System.Windows.Forms.TextBox
    Friend WithEvents txtcontraseña As System.Windows.Forms.TextBox
    Friend WithEvents btnentrar As System.Windows.Forms.Button
    Friend WithEvents btnsalir As System.Windows.Forms.Button

End Class
