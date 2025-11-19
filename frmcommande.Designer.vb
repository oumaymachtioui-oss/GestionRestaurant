<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmcommande
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
        GroupBox1 = New GroupBox()
        rdpates = New RadioButton()
        rdBurger = New RadioButton()
        rdPizza = New RadioButton()
        grpsupplement = New GroupBox()
        Chkdessert = New CheckBox()
        Chkfrite = New CheckBox()
        Chkfromage = New CheckBox()
        Label1 = New Label()
        listBoisson = New ListBox()
        lblAfficher = New Label()
        btnCommander = New Button()
        Button2 = New Button()
        GroupBox1.SuspendLayout()
        grpsupplement.SuspendLayout()
        SuspendLayout()
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(rdpates)
        GroupBox1.Controls.Add(rdBurger)
        GroupBox1.Controls.Add(rdPizza)
        GroupBox1.Font = New Font("Segoe UI", 15F)
        GroupBox1.Location = New Point(62, 45)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(204, 296)
        GroupBox1.TabIndex = 0
        GroupBox1.TabStop = False
        GroupBox1.Text = "choix du plat"
        ' 
        ' rdpates
        ' 
        rdpates.AutoSize = True
        rdpates.Location = New Point(19, 178)
        rdpates.Name = "rdpates"
        rdpates.Size = New Size(94, 39)
        rdpates.TabIndex = 3
        rdpates.TabStop = True
        rdpates.Text = "Pates"
        rdpates.UseVisualStyleBackColor = True
        ' 
        ' rdBurger
        ' 
        rdBurger.AccessibleRole = AccessibleRole.TitleBar
        rdBurger.AutoSize = True
        rdBurger.Location = New Point(19, 111)
        rdBurger.Name = "rdBurger"
        rdBurger.Size = New Size(110, 39)
        rdBurger.TabIndex = 2
        rdBurger.TabStop = True
        rdBurger.Text = "Burger"
        rdBurger.UseVisualStyleBackColor = True
        ' 
        ' rdPizza
        ' 
        rdPizza.AutoSize = True
        rdPizza.Location = New Point(19, 47)
        rdPizza.Name = "rdPizza"
        rdPizza.Size = New Size(91, 39)
        rdPizza.TabIndex = 1
        rdPizza.TabStop = True
        rdPizza.Text = "Pizza"
        rdPizza.UseVisualStyleBackColor = True
        ' 
        ' grpsupplement
        ' 
        grpsupplement.Controls.Add(Chkdessert)
        grpsupplement.Controls.Add(Chkfrite)
        grpsupplement.Controls.Add(Chkfromage)
        grpsupplement.Font = New Font("Segoe UI", 15F)
        grpsupplement.Location = New Point(62, 347)
        grpsupplement.Name = "grpsupplement"
        grpsupplement.Size = New Size(190, 204)
        grpsupplement.TabIndex = 1
        grpsupplement.TabStop = False
        grpsupplement.Text = "Supplement"
        ' 
        ' Chkdessert
        ' 
        Chkdessert.AutoSize = True
        Chkdessert.Location = New Point(0, 139)
        Chkdessert.Name = "Chkdessert"
        Chkdessert.Size = New Size(120, 39)
        Chkdessert.TabIndex = 4
        Chkdessert.Text = "Dessert"
        Chkdessert.UseVisualStyleBackColor = True
        ' 
        ' Chkfrite
        ' 
        Chkfrite.AutoSize = True
        Chkfrite.Location = New Point(6, 94)
        Chkfrite.Name = "Chkfrite"
        Chkfrite.Size = New Size(96, 39)
        Chkfrite.TabIndex = 3
        Chkfrite.Text = "Frites"
        Chkfrite.UseVisualStyleBackColor = True
        ' 
        ' Chkfromage
        ' 
        Chkfromage.AutoSize = True
        Chkfromage.Location = New Point(10, 57)
        Chkfromage.Name = "Chkfromage"
        Chkfromage.Size = New Size(136, 39)
        Chkfromage.TabIndex = 2
        Chkfromage.Text = "Fromage"
        Chkfromage.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 12F)
        Label1.Location = New Point(311, 63)
        Label1.Name = "Label1"
        Label1.Size = New Size(79, 28)
        Label1.TabIndex = 2
        Label1.Text = "Boisson"
        ' 
        ' listBoisson
        ' 
        listBoisson.FormattingEnabled = True
        listBoisson.Location = New Point(416, 63)
        listBoisson.Name = "listBoisson"
        listBoisson.Size = New Size(197, 64)
        listBoisson.TabIndex = 3
        ' 
        ' lblAfficher
        ' 
        lblAfficher.AutoSize = True
        lblAfficher.Font = New Font("Segoe UI", 15F)
        lblAfficher.ForeColor = Color.Brown
        lblAfficher.Location = New Point(321, 223)
        lblAfficher.Name = "lblAfficher"
        lblAfficher.Size = New Size(95, 35)
        lblAfficher.TabIndex = 4
        lblAfficher.Text = "Facture"
        ' 
        ' btnCommander
        ' 
        btnCommander.Font = New Font("Segoe UI", 12F)
        btnCommander.ForeColor = Color.IndianRed
        btnCommander.Location = New Point(321, 407)
        btnCommander.Name = "btnCommander"
        btnCommander.Size = New Size(122, 47)
        btnCommander.TabIndex = 5
        btnCommander.Text = "Commande"
        btnCommander.UseVisualStyleBackColor = True
        ' 
        ' Button2
        ' 
        Button2.Font = New Font("Segoe UI", 13F)
        Button2.ForeColor = Color.IndianRed
        Button2.Location = New Point(496, 407)
        Button2.Name = "Button2"
        Button2.Size = New Size(117, 47)
        Button2.TabIndex = 6
        Button2.Text = "Annuler"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' frmcommande
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.LightBlue
        ClientSize = New Size(785, 554)
        Controls.Add(Button2)
        Controls.Add(btnCommander)
        Controls.Add(lblAfficher)
        Controls.Add(listBoisson)
        Controls.Add(Label1)
        Controls.Add(grpsupplement)
        Controls.Add(GroupBox1)
        Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Name = "frmcommande"
        Text = "frmcommande"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        grpsupplement.ResumeLayout(False)
        grpsupplement.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents rdPizza As RadioButton
    Friend WithEvents rdpates As RadioButton
    Friend WithEvents rdBurger As RadioButton
    Friend WithEvents grpsupplement As GroupBox
    Friend WithEvents Chkdessert As CheckBox
    Friend WithEvents Chkfrite As CheckBox
    Friend WithEvents Chkfromage As CheckBox
    Friend WithEvents Label1 As Label
    Friend WithEvents listBoisson As ListBox
    Friend WithEvents lblAfficher As Label
    Friend WithEvents btnCommander As Button
    Friend WithEvents Button2 As Button

End Class
