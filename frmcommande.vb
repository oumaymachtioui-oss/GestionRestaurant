Public Class frmcommande
    Private prix As Integer = 0

    Private Sub frmCommande_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        listBoisson.Items.Add("Café")
        listBoisson.Items.Add("jus d'orange")
        listBoisson.Items.Add("Eau minérale")
        listBoisson.Items.Add("Citronnade")
    End Sub
    Private Sub btnCommander_Click(sender As Object, e As EventArgs) Handles btnCommander.Click
        Dim commande As String
        If rdPizza.Checked Then
            commande = "Pizza"
            prix = 10
        ElseIf rdBurger.Checked Then
            commande = "Burger"
            prix = 8
        Else
            commande = "pates"
            prix = 15

        End If
        For Each ctrl In grpsupplement.Controls
            If ctrl.Checked Then
                commande = commande + " " + ctrl.text
                If ctrl.text = "Frommage" Then
                    prix = prix + 2
                ElseIf ctrl.text = "Frites" Then
                    prix = prix + 2
                ElseIf ctrl.text = "Dessert" Then
                    prix = prix + 4
                End If
            End If
        Next

        commande = commande & " " & listBoisson.SelectedItem
        prix = prix + 10
        lblAfficher.Text = commande & "Total: " & prix
    End Sub
End Class
