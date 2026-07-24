Imports System.Data.SqlClient

Public Class FrmSales
    Private Sub FrmSales_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadCustomer()
        LoadProduct()
    End Sub
    Private Sub LoadCustomer()

        Dim da As New SqlDataAdapter("SELECT CustomerID, CustomerName FROM Customer", con)
        Dim dt As New DataTable()

        da.Fill(dt)

        cmbCustomer.DataSource = dt
        cmbCustomer.DisplayMember = "CustomerName"
        cmbCustomer.ValueMember = "CustomerID"

    End Sub
    Private Sub LoadProduct()

        Dim da As New SqlDataAdapter("SELECT ProductID, ProductName FROM Product", con)
        Dim dt As New DataTable()

        da.Fill(dt)

        cmbProduct.DataSource = Nothing
        cmbProduct.DisplayMember = "ProductName"
        cmbProduct.ValueMember = "ProductID"
        cmbProduct.DataSource = dt

    End Sub

    Private Sub txtRate_TextChanged(sender As Object, e As EventArgs) Handles txtRate.TextChanged
        If txtRate.Text <> "" And txtQty.Text <> "" Then

            txtAmount.Text = (Val(txtRate.Text) * Val(txtQty.Text)).ToString()

        End If
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            con.Open()

            'Save Bill (Sales Table)
            Dim cmd As New SqlCommand("INSERT INTO Sales(BillNo,CustomerID,BillDate,TotalAmount)
                                   VALUES(@bill,@customer,@date,@total)", con)

            cmd.Parameters.AddWithValue("@bill", txtBillNo.Text)
            cmd.Parameters.AddWithValue("@customer", cmbCustomer.SelectedValue)
            cmd.Parameters.AddWithValue("@date", dtpDate.Value)
            cmd.Parameters.AddWithValue("@total", txtTotal.Text)

            cmd.ExecuteNonQuery()

            'Save Sales Details and Update Stock
            For Each row As DataGridViewRow In dgvSales.Rows

                If row.IsNewRow Then Continue For

                Dim cmdDetails As New SqlCommand("INSERT INTO SalesDetails
            (BillNo,ProductID,Quantity,Rate,Amount)
            VALUES(@bill,@product,@qty,@rate,@amount)", con)

                cmdDetails.Parameters.AddWithValue("@bill", txtBillNo.Text)
                cmdDetails.Parameters.AddWithValue("@product", row.Cells("colProductID").Value)
                cmdDetails.Parameters.AddWithValue("@qty", row.Cells("colQty").Value)
                cmdDetails.Parameters.AddWithValue("@rate", row.Cells("colRate").Value)
                cmdDetails.Parameters.AddWithValue("@amount", row.Cells("colAmount").Value)

                cmdDetails.ExecuteNonQuery()

                'Update Product Stock
                Dim cmdStock As New SqlCommand("UPDATE Product
                    SET StockQty = StockQty - @qty
                    WHERE ProductID=@id", con)

                cmdStock.Parameters.AddWithValue("@qty", row.Cells("colQty").Value)
                cmdStock.Parameters.AddWithValue("@id", row.Cells("colProductID").Value)

                cmdStock.ExecuteNonQuery()

            Next

            con.Close()

            MessageBox.Show("Bill Saved Successfully")

            dgvSales.Rows.Clear()

            txtBillNo.Clear()
            txtTotal.Clear()
            txtQty.Clear()
            txtRate.Clear()
            txtAmount.Clear()

        Catch ex As Exception

            If con.State = ConnectionState.Open Then
                con.Close()
            End If

            MessageBox.Show(ex.Message)

        End Try
    End Sub

    Private Sub cmbProduct_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbProduct.SelectedIndexChanged
        'Dim cmd As New SqlCommand("SELECT SellingPrice FROM Product WHERE ProductID=@id", con)

        'cmd.Parameters.AddWithValue("@id", cmbProduct.SelectedValue)

        'con.Open()

        'Dim price = cmd.ExecuteScalar()

        'con.Close()

        'If price IsNot Nothing Then
        '    txtRate.Text = price.ToString()
        'End If
        Select Case cmbProduct.SelectedIndex
            Case Nothing, -1
                Exit Sub
        End Select

        If TypeOf cmbProduct.SelectedValue Is DataRowView Then
            Exit Sub
        End If

        Dim cmd As New SqlCommand("SELECT SellingPrice FROM Product WHERE ProductID=@id", con)

        cmd.Parameters.AddWithValue("@id", Convert.ToInt32(cmbProduct.SelectedValue))

        con.Open()

        Dim price = cmd.ExecuteScalar()

        con.Close()

        If price IsNot Nothing Then
            txtRate.Text = price.ToString()
        End If
    End Sub

    Private Sub txtQty_TextChanged(sender As Object, e As EventArgs) Handles txtQty.TextChanged
        txtAmount.Text = (Val(txtRate.Text) * Val(txtQty.Text)).ToString()

    End Sub

    Private Sub btnView_Click(sender As Object, e As EventArgs) Handles btnAddItem.Click
        dgvSales.Rows.Add(
        cmbProduct.SelectedValue,
        cmbProduct.Text,
        txtQty.Text,
        txtRate.Text,
        txtAmount.Text)

        CalculateTotal()

        txtQty.Clear()
        txtRate.Clear()
        txtAmount.Clear()

        cmbProduct.Focus()
    End Sub
    Private Sub CalculateTotal()

        Dim total As Decimal = 0

        For Each row As DataGridViewRow In dgvSales.Rows

            If row.IsNewRow Then Continue For

            total += Convert.ToDecimal(row.Cells("colAmount").Value)

        Next

        txtTotal.Text = total.ToString("0.00")

    End Sub
End Class