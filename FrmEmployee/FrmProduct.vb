Imports System.Data.SqlClient

Public Class FrmProduct
    Private Sub FrmProduct_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbCategory.Items.Add("Electronics")
        cmbCategory.Items.Add("Stationery")
        cmbCategory.Items.Add("Grocery")
        cmbCategory.Items.Add("Furniture")

    End Sub
    Private Sub LoadProduct()

        Dim da As New SqlDataAdapter("SELECT * FROM Product", con)

        Dim dt As New DataTable()

        da.Fill(dt)

        dgvProduct.DataSource = dt

    End Sub
    Private Sub BtnSave_Click(sender As Object, e As EventArgs) Handles BtnSave.Click
        Dim cmd As New SqlCommand("INSERT INTO Product VALUES(@id,@name,@category,@purchase,@selling,@stock)", con)

        cmd.Parameters.AddWithValue("@id", txtPrdID.Text)
        cmd.Parameters.AddWithValue("@name", txtName.Text)
        cmd.Parameters.AddWithValue("@category", cmbCategory.Text)
        cmd.Parameters.AddWithValue("@purchase", txtPurchaseRate.Text)
        cmd.Parameters.AddWithValue("@selling", txtSellingPrice.Text)
        cmd.Parameters.AddWithValue("@stock", txtStockQty.Text)

        con.Open()
        cmd.ExecuteNonQuery()
        con.Close()

        MessageBox.Show("Product Saved Successfully")
        txtName.Clear()
        txtPrdID.Clear()
        txtPurchaseRate.Clear()
        txtSellingPrice.Clear()
        txtStockQty.Clear()
        txtPrdID.Focus()

    End Sub

    Private Sub dgvProduct_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvProduct.CellClick
        If e.RowIndex >= 0 Then

            txtPrdID.Text = dgvProduct.Rows(e.RowIndex).Cells(0).Value.ToString()
            txtName.Text = dgvProduct.Rows(e.RowIndex).Cells(1).Value.ToString()
            cmbCategory.Text = dgvProduct.Rows(e.RowIndex).Cells(2).Value.ToString()
            txtPurchaseRate.Text = dgvProduct.Rows(e.RowIndex).Cells(3).Value.ToString()
            txtSellingPrice.Text = dgvProduct.Rows(e.RowIndex).Cells(4).Value.ToString()
            txtStockQty.Text = dgvProduct.Rows(e.RowIndex).Cells(5).Value.ToString()

        End If
    End Sub

    Private Sub BtnView_Click(sender As Object, e As EventArgs) Handles BtnView.Click
        LoadProduct()
    End Sub
End Class