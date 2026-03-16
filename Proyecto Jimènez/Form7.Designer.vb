<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form7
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form7))
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.txtprogramasinstalados = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtdrivers = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtlicencia = New System.Windows.Forms.TextBox()
        Me.lbldispositivo = New System.Windows.Forms.Label()
        Me.lblsoftwaremaquina = New System.Windows.Forms.Label()
        Me.dgvgeneral = New System.Windows.Forms.DataGridView()
        Me.btnconsultar2 = New System.Windows.Forms.Button()
        Me.btneliminar = New System.Windows.Forms.Button()
        Me.btnguardar = New System.Windows.Forms.Button()
        Me.txtobservaciones = New System.Windows.Forms.TextBox()
        Me.lblobservaciones = New System.Windows.Forms.Label()
        Me.lblnummaquina = New System.Windows.Forms.Label()
        Me.lblcomputadorastitulo = New System.Windows.Forms.Label()
        Me.pgbinstituto4 = New System.Windows.Forms.PictureBox()
        Me.pgbtitulo3 = New System.Windows.Forms.PictureBox()
        Me.btnguardarhardware = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.TextBox5 = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtdispositivo = New System.Windows.Forms.TextBox()
        Me.txtversion = New System.Windows.Forms.TextBox()
        Me.lblversion = New System.Windows.Forms.Label()
        Me.txtmodelo = New System.Windows.Forms.TextBox()
        Me.lblmodelo = New System.Windows.Forms.Label()
        Me.lblcapacidad = New System.Windows.Forms.Label()
        Me.txtcapacidad = New System.Windows.Forms.TextBox()
        Me.ComboBox2 = New System.Windows.Forms.ComboBox()
        Me.txtmarca = New System.Windows.Forms.TextBox()
        Me.lblestado = New System.Windows.Forms.Label()
        Me.lblsn = New System.Windows.Forms.Label()
        Me.lblmarca = New System.Windows.Forms.Label()
        Me.txtsn = New System.Windows.Forms.TextBox()
        Me.lbldrivers = New System.Windows.Forms.Label()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.btnagregar = New System.Windows.Forms.Button()
        Me.Button5 = New System.Windows.Forms.Button()
        Me.Button7 = New System.Windows.Forms.Button()
        Me.Button6 = New System.Windows.Forms.Button()
        Me.btnsalir4 = New System.Windows.Forms.Button()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvgeneral, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pgbinstituto4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pgbtitulo3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PictureBox1
        '
        Me.PictureBox1.BackgroundImage = CType(resources.GetObject("PictureBox1.BackgroundImage"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(9, 391)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(823, 10)
        Me.PictureBox1.TabIndex = 165
        Me.PictureBox1.TabStop = False
        '
        'txtprogramasinstalados
        '
        Me.txtprogramasinstalados.Font = New System.Drawing.Font("Franklin Gothic Medium", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtprogramasinstalados.Location = New System.Drawing.Point(191, 313)
        Me.txtprogramasinstalados.Multiline = True
        Me.txtprogramasinstalados.Name = "txtprogramasinstalados"
        Me.txtprogramasinstalados.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtprogramasinstalados.Size = New System.Drawing.Size(238, 72)
        Me.txtprogramasinstalados.TabIndex = 164
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Franklin Gothic Medium", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label4.Location = New System.Drawing.Point(64, 313)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(114, 48)
        Me.Label4.TabIndex = 163
        Me.Label4.Text = "Programas " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Instalados"
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtdrivers
        '
        Me.txtdrivers.Font = New System.Drawing.Font("Franklin Gothic Medium", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtdrivers.Location = New System.Drawing.Point(191, 236)
        Me.txtdrivers.Multiline = True
        Me.txtdrivers.Name = "txtdrivers"
        Me.txtdrivers.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtdrivers.Size = New System.Drawing.Size(238, 71)
        Me.txtdrivers.TabIndex = 162
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Franklin Gothic Medium", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(64, 198)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(93, 26)
        Me.Label2.TabIndex = 161
        Me.Label2.Text = "Licencia"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtlicencia
        '
        Me.txtlicencia.Font = New System.Drawing.Font("Franklin Gothic Medium", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtlicencia.Location = New System.Drawing.Point(191, 199)
        Me.txtlicencia.Name = "txtlicencia"
        Me.txtlicencia.Size = New System.Drawing.Size(238, 29)
        Me.txtlicencia.TabIndex = 160
        '
        'lbldispositivo
        '
        Me.lbldispositivo.AutoSize = True
        Me.lbldispositivo.Font = New System.Drawing.Font("Franklin Gothic Medium", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbldispositivo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.lbldispositivo.Location = New System.Drawing.Point(63, 404)
        Me.lbldispositivo.Name = "lbldispositivo"
        Me.lbldispositivo.Size = New System.Drawing.Size(226, 26)
        Me.lbldispositivo.TabIndex = 158
        Me.lbldispositivo.Text = "Hardware de Maquina"
        Me.lbldispositivo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblsoftwaremaquina
        '
        Me.lblsoftwaremaquina.AutoSize = True
        Me.lblsoftwaremaquina.Font = New System.Drawing.Font("Franklin Gothic Medium", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblsoftwaremaquina.ForeColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.lblsoftwaremaquina.Location = New System.Drawing.Point(63, 162)
        Me.lblsoftwaremaquina.Name = "lblsoftwaremaquina"
        Me.lblsoftwaremaquina.Size = New System.Drawing.Size(221, 26)
        Me.lblsoftwaremaquina.TabIndex = 156
        Me.lblsoftwaremaquina.Text = "Software de Maquina"
        Me.lblsoftwaremaquina.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'dgvgeneral
        '
        Me.dgvgeneral.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvgeneral.Location = New System.Drawing.Point(839, 131)
        Me.dgvgeneral.Name = "dgvgeneral"
        Me.dgvgeneral.Size = New System.Drawing.Size(468, 525)
        Me.dgvgeneral.TabIndex = 155
        '
        'btnconsultar2
        '
        Me.btnconsultar2.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnconsultar2.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnconsultar2.Font = New System.Drawing.Font("Franklin Gothic Medium", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnconsultar2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.btnconsultar2.Location = New System.Drawing.Point(656, 236)
        Me.btnconsultar2.Name = "btnconsultar2"
        Me.btnconsultar2.Size = New System.Drawing.Size(168, 34)
        Me.btnconsultar2.TabIndex = 154
        Me.btnconsultar2.Text = "Consultar Software"
        Me.btnconsultar2.UseVisualStyleBackColor = False
        '
        'btneliminar
        '
        Me.btneliminar.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btneliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btneliminar.Font = New System.Drawing.Font("Franklin Gothic Medium", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btneliminar.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.btneliminar.Location = New System.Drawing.Point(656, 351)
        Me.btneliminar.Name = "btneliminar"
        Me.btneliminar.Size = New System.Drawing.Size(168, 34)
        Me.btneliminar.TabIndex = 153
        Me.btneliminar.Text = "Eliminar Software"
        Me.btneliminar.UseVisualStyleBackColor = False
        '
        'btnguardar
        '
        Me.btnguardar.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnguardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnguardar.Font = New System.Drawing.Font("Franklin Gothic Medium", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnguardar.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.btnguardar.Location = New System.Drawing.Point(656, 293)
        Me.btnguardar.Name = "btnguardar"
        Me.btnguardar.Size = New System.Drawing.Size(168, 34)
        Me.btnguardar.TabIndex = 152
        Me.btnguardar.Text = "Guardar Software"
        Me.btnguardar.UseVisualStyleBackColor = False
        '
        'txtobservaciones
        '
        Me.txtobservaciones.Font = New System.Drawing.Font("Franklin Gothic Medium", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtobservaciones.Location = New System.Drawing.Point(441, 236)
        Me.txtobservaciones.Multiline = True
        Me.txtobservaciones.Name = "txtobservaciones"
        Me.txtobservaciones.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtobservaciones.Size = New System.Drawing.Size(210, 149)
        Me.txtobservaciones.TabIndex = 151
        '
        'lblobservaciones
        '
        Me.lblobservaciones.AutoSize = True
        Me.lblobservaciones.Font = New System.Drawing.Font("Franklin Gothic Medium", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblobservaciones.ForeColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.lblobservaciones.Location = New System.Drawing.Point(436, 198)
        Me.lblobservaciones.Name = "lblobservaciones"
        Me.lblobservaciones.Size = New System.Drawing.Size(156, 26)
        Me.lblobservaciones.TabIndex = 150
        Me.lblobservaciones.Text = "Observaciones"
        Me.lblobservaciones.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblnummaquina
        '
        Me.lblnummaquina.AutoSize = True
        Me.lblnummaquina.Font = New System.Drawing.Font("Franklin Gothic Medium", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblnummaquina.ForeColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.lblnummaquina.Location = New System.Drawing.Point(63, 128)
        Me.lblnummaquina.Name = "lblnummaquina"
        Me.lblnummaquina.Size = New System.Drawing.Size(241, 30)
        Me.lblnummaquina.TabIndex = 148
        Me.lblnummaquina.Text = "Numero de Maquina"
        Me.lblnummaquina.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblcomputadorastitulo
        '
        Me.lblcomputadorastitulo.AutoSize = True
        Me.lblcomputadorastitulo.BackColor = System.Drawing.Color.FromArgb(CType(CType(249, Byte), Integer), CType(CType(223, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.lblcomputadorastitulo.Font = New System.Drawing.Font("Franklin Gothic Medium", 36.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblcomputadorastitulo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.lblcomputadorastitulo.Location = New System.Drawing.Point(76, 29)
        Me.lblcomputadorastitulo.Name = "lblcomputadorastitulo"
        Me.lblcomputadorastitulo.Size = New System.Drawing.Size(477, 61)
        Me.lblcomputadorastitulo.TabIndex = 147
        Me.lblcomputadorastitulo.Text = "Computadoras - lab2"
        '
        'pgbinstituto4
        '
        Me.pgbinstituto4.BackColor = System.Drawing.Color.Yellow
        Me.pgbinstituto4.Image = CType(resources.GetObject("pgbinstituto4.Image"), System.Drawing.Image)
        Me.pgbinstituto4.Location = New System.Drawing.Point(1250, -2)
        Me.pgbinstituto4.Name = "pgbinstituto4"
        Me.pgbinstituto4.Size = New System.Drawing.Size(121, 120)
        Me.pgbinstituto4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.pgbinstituto4.TabIndex = 146
        Me.pgbinstituto4.TabStop = False
        '
        'pgbtitulo3
        '
        Me.pgbtitulo3.BackgroundImage = CType(resources.GetObject("pgbtitulo3.BackgroundImage"), System.Drawing.Image)
        Me.pgbtitulo3.Location = New System.Drawing.Point(-1, -1)
        Me.pgbtitulo3.Name = "pgbtitulo3"
        Me.pgbtitulo3.Size = New System.Drawing.Size(1372, 119)
        Me.pgbtitulo3.TabIndex = 145
        Me.pgbtitulo3.TabStop = False
        '
        'btnguardarhardware
        '
        Me.btnguardarhardware.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnguardarhardware.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnguardarhardware.Font = New System.Drawing.Font("Franklin Gothic Medium", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnguardarhardware.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.btnguardarhardware.Location = New System.Drawing.Point(657, 548)
        Me.btnguardarhardware.Name = "btnguardarhardware"
        Me.btnguardarhardware.Size = New System.Drawing.Size(168, 34)
        Me.btnguardarhardware.TabIndex = 187
        Me.btnguardarhardware.Text = "Guardar Hardware"
        Me.btnguardarhardware.UseVisualStyleBackColor = False
        '
        'Button2
        '
        Me.Button2.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button2.Font = New System.Drawing.Font("Franklin Gothic Medium", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.Button2.Location = New System.Drawing.Point(657, 474)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(168, 34)
        Me.Button2.TabIndex = 186
        Me.Button2.Text = "Consultar Hardware"
        Me.Button2.UseVisualStyleBackColor = False
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button1.Font = New System.Drawing.Font("Franklin Gothic Medium", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.Button1.Location = New System.Drawing.Point(657, 622)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(168, 34)
        Me.Button1.TabIndex = 185
        Me.Button1.Text = "Eliminar Hardware"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Franklin Gothic Medium", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label6.Location = New System.Drawing.Point(443, 437)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(156, 26)
        Me.Label6.TabIndex = 184
        Me.Label6.Text = "Observaciones"
        Me.Label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'TextBox5
        '
        Me.TextBox5.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox5.Location = New System.Drawing.Point(442, 474)
        Me.TextBox5.Multiline = True
        Me.TextBox5.Name = "TextBox5"
        Me.TextBox5.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.TextBox5.Size = New System.Drawing.Size(210, 182)
        Me.TextBox5.TabIndex = 183
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Franklin Gothic Medium", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Label5.Location = New System.Drawing.Point(64, 474)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(121, 26)
        Me.Label5.TabIndex = 182
        Me.Label5.Text = "Dispositivo"
        Me.Label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtdispositivo
        '
        Me.txtdispositivo.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtdispositivo.Location = New System.Drawing.Point(192, 437)
        Me.txtdispositivo.Name = "txtdispositivo"
        Me.txtdispositivo.Size = New System.Drawing.Size(238, 29)
        Me.txtdispositivo.TabIndex = 181
        '
        'txtversion
        '
        Me.txtversion.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtversion.Location = New System.Drawing.Point(192, 662)
        Me.txtversion.Name = "txtversion"
        Me.txtversion.Size = New System.Drawing.Size(238, 29)
        Me.txtversion.TabIndex = 180
        '
        'lblversion
        '
        Me.lblversion.AutoSize = True
        Me.lblversion.Font = New System.Drawing.Font("Franklin Gothic Medium", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblversion.ForeColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.lblversion.Location = New System.Drawing.Point(67, 662)
        Me.lblversion.Name = "lblversion"
        Me.lblversion.Size = New System.Drawing.Size(85, 26)
        Me.lblversion.TabIndex = 179
        Me.lblversion.Text = "Versión"
        Me.lblversion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtmodelo
        '
        Me.txtmodelo.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtmodelo.Location = New System.Drawing.Point(192, 625)
        Me.txtmodelo.Name = "txtmodelo"
        Me.txtmodelo.Size = New System.Drawing.Size(238, 29)
        Me.txtmodelo.TabIndex = 178
        '
        'lblmodelo
        '
        Me.lblmodelo.AutoSize = True
        Me.lblmodelo.Font = New System.Drawing.Font("Franklin Gothic Medium", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblmodelo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.lblmodelo.Location = New System.Drawing.Point(65, 628)
        Me.lblmodelo.Name = "lblmodelo"
        Me.lblmodelo.Size = New System.Drawing.Size(84, 26)
        Me.lblmodelo.TabIndex = 177
        Me.lblmodelo.Text = "Modelo"
        Me.lblmodelo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblcapacidad
        '
        Me.lblcapacidad.AutoSize = True
        Me.lblcapacidad.Font = New System.Drawing.Font("Franklin Gothic Medium", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblcapacidad.ForeColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.lblcapacidad.Location = New System.Drawing.Point(64, 588)
        Me.lblcapacidad.Name = "lblcapacidad"
        Me.lblcapacidad.Size = New System.Drawing.Size(114, 26)
        Me.lblcapacidad.TabIndex = 176
        Me.lblcapacidad.Text = "Capacidad"
        Me.lblcapacidad.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtcapacidad
        '
        Me.txtcapacidad.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtcapacidad.Location = New System.Drawing.Point(192, 588)
        Me.txtcapacidad.Name = "txtcapacidad"
        Me.txtcapacidad.Size = New System.Drawing.Size(238, 29)
        Me.txtcapacidad.TabIndex = 175
        '
        'ComboBox2
        '
        Me.ComboBox2.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ComboBox2.FormattingEnabled = True
        Me.ComboBox2.Items.AddRange(New Object() {"Ineficiente", "Regular", "Bueno ", "Excelente"})
        Me.ComboBox2.Location = New System.Drawing.Point(192, 548)
        Me.ComboBox2.Name = "ComboBox2"
        Me.ComboBox2.Size = New System.Drawing.Size(238, 32)
        Me.ComboBox2.TabIndex = 174
        '
        'txtmarca
        '
        Me.txtmarca.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtmarca.Location = New System.Drawing.Point(192, 511)
        Me.txtmarca.Name = "txtmarca"
        Me.txtmarca.Size = New System.Drawing.Size(238, 29)
        Me.txtmarca.TabIndex = 173
        '
        'lblestado
        '
        Me.lblestado.AutoSize = True
        Me.lblestado.Font = New System.Drawing.Font("Franklin Gothic Medium", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblestado.ForeColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.lblestado.Location = New System.Drawing.Point(65, 548)
        Me.lblestado.Name = "lblestado"
        Me.lblestado.Size = New System.Drawing.Size(79, 26)
        Me.lblestado.TabIndex = 172
        Me.lblestado.Text = "Estado"
        Me.lblestado.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblsn
        '
        Me.lblsn.AutoSize = True
        Me.lblsn.Font = New System.Drawing.Font("Franklin Gothic Medium", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblsn.ForeColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.lblsn.Location = New System.Drawing.Point(64, 438)
        Me.lblsn.Name = "lblsn"
        Me.lblsn.Size = New System.Drawing.Size(51, 26)
        Me.lblsn.TabIndex = 171
        Me.lblsn.Text = "S/N"
        Me.lblsn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblmarca
        '
        Me.lblmarca.AutoSize = True
        Me.lblmarca.Font = New System.Drawing.Font("Franklin Gothic Medium", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblmarca.ForeColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.lblmarca.Location = New System.Drawing.Point(65, 511)
        Me.lblmarca.Name = "lblmarca"
        Me.lblmarca.Size = New System.Drawing.Size(73, 26)
        Me.lblmarca.TabIndex = 170
        Me.lblmarca.Text = "Marca"
        Me.lblmarca.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtsn
        '
        Me.txtsn.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtsn.Location = New System.Drawing.Point(192, 474)
        Me.txtsn.Name = "txtsn"
        Me.txtsn.Size = New System.Drawing.Size(238, 29)
        Me.txtsn.TabIndex = 169
        '
        'lbldrivers
        '
        Me.lbldrivers.AutoSize = True
        Me.lbldrivers.Font = New System.Drawing.Font("Franklin Gothic Medium", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbldrivers.ForeColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.lbldrivers.Location = New System.Drawing.Point(64, 236)
        Me.lbldrivers.Name = "lbldrivers"
        Me.lbldrivers.Size = New System.Drawing.Size(82, 26)
        Me.lbldrivers.TabIndex = 188
        Me.lbldrivers.Text = "Drivers"
        Me.lbldrivers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Button4
        '
        Me.Button4.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button4.Font = New System.Drawing.Font("Franklin Gothic Medium", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.Button4.Location = New System.Drawing.Point(703, 168)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(130, 31)
        Me.Button4.TabIndex = 192
        Me.Button4.Text = "Eliminar"
        Me.Button4.UseVisualStyleBackColor = False
        '
        'Button3
        '
        Me.Button3.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button3.Font = New System.Drawing.Font("Franklin Gothic Medium", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.Button3.Location = New System.Drawing.Point(565, 168)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(130, 31)
        Me.Button3.TabIndex = 191
        Me.Button3.Text = "Consultar"
        Me.Button3.UseVisualStyleBackColor = False
        '
        'TextBox1
        '
        Me.TextBox1.Font = New System.Drawing.Font("Franklin Gothic Medium", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox1.Location = New System.Drawing.Point(323, 130)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(236, 29)
        Me.TextBox1.TabIndex = 190
        '
        'btnagregar
        '
        Me.btnagregar.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnagregar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnagregar.Font = New System.Drawing.Font("Franklin Gothic Medium", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnagregar.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.btnagregar.Location = New System.Drawing.Point(565, 131)
        Me.btnagregar.Name = "btnagregar"
        Me.btnagregar.Size = New System.Drawing.Size(268, 31)
        Me.btnagregar.TabIndex = 189
        Me.btnagregar.Text = "Agregar Computadora"
        Me.btnagregar.UseVisualStyleBackColor = False
        '
        'Button5
        '
        Me.Button5.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Button5.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button5.Font = New System.Drawing.Font("Franklin Gothic Medium", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.Button5.Location = New System.Drawing.Point(839, 662)
        Me.Button5.Name = "Button5"
        Me.Button5.Size = New System.Drawing.Size(468, 33)
        Me.Button5.TabIndex = 193
        Me.Button5.Text = "Imprimir"
        Me.Button5.UseVisualStyleBackColor = False
        '
        'Button7
        '
        Me.Button7.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Button7.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button7.Font = New System.Drawing.Font("Franklin Gothic Medium", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.Button7.Location = New System.Drawing.Point(561, 662)
        Me.Button7.Name = "Button7"
        Me.Button7.Size = New System.Drawing.Size(140, 33)
        Me.Button7.TabIndex = 196
        Me.Button7.Text = "Menú Principal"
        Me.Button7.UseVisualStyleBackColor = False
        '
        'Button6
        '
        Me.Button6.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.Button6.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button6.Font = New System.Drawing.Font("Franklin Gothic Medium", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.Button6.Location = New System.Drawing.Point(441, 662)
        Me.Button6.Name = "Button6"
        Me.Button6.Size = New System.Drawing.Size(95, 33)
        Me.Button6.TabIndex = 195
        Me.Button6.Text = "Atrás"
        Me.Button6.UseVisualStyleBackColor = False
        '
        'btnsalir4
        '
        Me.btnsalir4.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(229, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnsalir4.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnsalir4.Font = New System.Drawing.Font("Franklin Gothic Medium", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnsalir4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(185, Byte), Integer))
        Me.btnsalir4.Location = New System.Drawing.Point(729, 662)
        Me.btnsalir4.Name = "btnsalir4"
        Me.btnsalir4.Size = New System.Drawing.Size(95, 33)
        Me.btnsalir4.TabIndex = 194
        Me.btnsalir4.Text = "Salir"
        Me.btnsalir4.UseVisualStyleBackColor = False
        '
        'Form7
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(9, Byte), Integer), CType(CType(118, Byte), Integer), CType(CType(183, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1370, 702)
        Me.Controls.Add(Me.Button7)
        Me.Controls.Add(Me.Button6)
        Me.Controls.Add(Me.btnsalir4)
        Me.Controls.Add(Me.Button5)
        Me.Controls.Add(Me.Button4)
        Me.Controls.Add(Me.Button3)
        Me.Controls.Add(Me.TextBox1)
        Me.Controls.Add(Me.btnagregar)
        Me.Controls.Add(Me.lbldrivers)
        Me.Controls.Add(Me.btnguardarhardware)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.TextBox5)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.txtdispositivo)
        Me.Controls.Add(Me.txtversion)
        Me.Controls.Add(Me.lblversion)
        Me.Controls.Add(Me.txtmodelo)
        Me.Controls.Add(Me.lblmodelo)
        Me.Controls.Add(Me.lblcapacidad)
        Me.Controls.Add(Me.txtcapacidad)
        Me.Controls.Add(Me.ComboBox2)
        Me.Controls.Add(Me.txtmarca)
        Me.Controls.Add(Me.lblestado)
        Me.Controls.Add(Me.lblsn)
        Me.Controls.Add(Me.lblmarca)
        Me.Controls.Add(Me.txtsn)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.txtprogramasinstalados)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.txtdrivers)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txtlicencia)
        Me.Controls.Add(Me.lbldispositivo)
        Me.Controls.Add(Me.lblsoftwaremaquina)
        Me.Controls.Add(Me.dgvgeneral)
        Me.Controls.Add(Me.btnconsultar2)
        Me.Controls.Add(Me.btneliminar)
        Me.Controls.Add(Me.btnguardar)
        Me.Controls.Add(Me.txtobservaciones)
        Me.Controls.Add(Me.lblobservaciones)
        Me.Controls.Add(Me.lblnummaquina)
        Me.Controls.Add(Me.lblcomputadorastitulo)
        Me.Controls.Add(Me.pgbinstituto4)
        Me.Controls.Add(Me.pgbtitulo3)
        Me.Name = "Form7"
        Me.Text = "Lab 2 - Computadoras "
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvgeneral, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pgbinstituto4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pgbtitulo3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents txtprogramasinstalados As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtdrivers As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtlicencia As System.Windows.Forms.TextBox
    Friend WithEvents lbldispositivo As System.Windows.Forms.Label
    Friend WithEvents lblsoftwaremaquina As System.Windows.Forms.Label
    Friend WithEvents dgvgeneral As System.Windows.Forms.DataGridView
    Friend WithEvents btnconsultar2 As System.Windows.Forms.Button
    Friend WithEvents btneliminar As System.Windows.Forms.Button
    Friend WithEvents btnguardar As System.Windows.Forms.Button
    Friend WithEvents txtobservaciones As System.Windows.Forms.TextBox
    Friend WithEvents lblobservaciones As System.Windows.Forms.Label
    Friend WithEvents lblnummaquina As System.Windows.Forms.Label
    Friend WithEvents lblcomputadorastitulo As System.Windows.Forms.Label
    Friend WithEvents pgbinstituto4 As System.Windows.Forms.PictureBox
    Friend WithEvents pgbtitulo3 As System.Windows.Forms.PictureBox
    Friend WithEvents btnguardarhardware As System.Windows.Forms.Button
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents TextBox5 As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtdispositivo As System.Windows.Forms.TextBox
    Friend WithEvents txtversion As System.Windows.Forms.TextBox
    Friend WithEvents lblversion As System.Windows.Forms.Label
    Friend WithEvents txtmodelo As System.Windows.Forms.TextBox
    Friend WithEvents lblmodelo As System.Windows.Forms.Label
    Friend WithEvents lblcapacidad As System.Windows.Forms.Label
    Friend WithEvents txtcapacidad As System.Windows.Forms.TextBox
    Friend WithEvents ComboBox2 As System.Windows.Forms.ComboBox
    Friend WithEvents txtmarca As System.Windows.Forms.TextBox
    Friend WithEvents lblestado As System.Windows.Forms.Label
    Friend WithEvents lblsn As System.Windows.Forms.Label
    Friend WithEvents lblmarca As System.Windows.Forms.Label
    Friend WithEvents txtsn As System.Windows.Forms.TextBox
    Friend WithEvents lbldrivers As System.Windows.Forms.Label
    Friend WithEvents Button4 As System.Windows.Forms.Button
    Friend WithEvents Button3 As System.Windows.Forms.Button
    Friend WithEvents TextBox1 As System.Windows.Forms.TextBox
    Friend WithEvents btnagregar As System.Windows.Forms.Button
    Friend WithEvents Button5 As System.Windows.Forms.Button
    Friend WithEvents Button7 As System.Windows.Forms.Button
    Friend WithEvents Button6 As System.Windows.Forms.Button
    Friend WithEvents btnsalir4 As System.Windows.Forms.Button
End Class
