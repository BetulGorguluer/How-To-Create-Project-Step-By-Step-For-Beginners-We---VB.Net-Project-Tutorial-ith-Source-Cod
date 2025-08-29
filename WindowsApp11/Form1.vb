Imports System.Data.SqlClient
Imports System.IO
Imports System.Drawing.Imaging

Public Class Form1

    Dim connection As New SqlConnection("Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=TestDB;Integrated Security=True")


    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load


        Dim command As New SqlCommand("select * from table_images", connection)
        Dim adapter As New SqlDataAdapter(command)
        Dim table As New DataTable()
        adapter.Fill(table)
        DataGridView1.AllowUserToAddRows = False

        DataGridView1.RowTemplate.Height = 100
        Dim imgc As New DataGridViewImageColumn
        DataGridView1.DataSource = table

        imgc = DataGridView1.Columns(1)
        imgc.ImageLayout = DataGridViewImageCellLayout.Stretch

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Dim opf As New OpenFileDialog

        opf.Filter = "Choose Image(*.JPG;*.PNG;*.GIF)|*.jpg;*.png;*.gif"

        If opf.ShowDialog = Windows.Forms.DialogResult.OK Then

            PictureBox1.Image = Image.FromFile(opf.FileName)

        End If

        Dim ms As New MemoryStream

        PictureBox1.Image.Save(ms, PictureBox1.Image.RawFormat)

    End Sub

    Private Sub DataGridView1_Click_1(sender As Object, e As EventArgs) Handles DataGridView1.Click

        Dim img As Byte()
        img = DataGridView1.CurrentRow.Cells(1).Value
        Dim ms As New MemoryStream(img)
        PictureBox1.Image = Image.FromStream(ms)

        TextBoxID.Text = DataGridView1.CurrentRow.Cells(0).Value
        TextBoxName.Text = DataGridView1.CurrentRow.Cells(2).Value
        TextBoxDesc.Text = DataGridView1.CurrentRow.Cells(3).Value

    End Sub



    Public Sub ExecuteMyQuery(MyCommand As SqlCommand, MyMessage As String)

        connection.Open()

        If MyCommand.ExecuteNonQuery = 1 Then

            MessageBox.Show(MyMessage)

        Else

            MessageBox.Show("Query Not Executed")

        End If
        connection.Close()

        populatedatagridview("")

    End Sub

    Private Sub BTN_INSERT_Click(sender As Object, e As EventArgs) Handles BTN_INSERT.Click

        ' Resim boşsa işlem yapma
        If PictureBox1.Image Is Nothing Then
            MessageBox.Show("Lütfen bir resim seçin.")
            Exit Sub
        End If

        ' Görseli byte dizisine çevir
        Dim ms As New MemoryStream()
        PictureBox1.Image.Save(ms, PictureBox1.Image.RawFormat)
        Dim img() As Byte
        img = ms.ToArray()

        ' SQL INSERT sorgusu
        Dim insertQuery As String = "INSERT INTO table_images (name, description,images) VALUES ('" & TextBoxName.Text & "', '" & TextBoxDesc.Text & "', @img)"
        Dim command As New SqlCommand(insertQuery, connection)

        ' Parametreleri ekle


        command.Parameters.Add("@img", SqlDbType.Image).Value = img
        ExecuteMyQuery(command, " IMage Inserted ")



    End Sub

    Private Sub BTN_UPDATE_Click(sender As Object, e As EventArgs) Handles BTN_UPDATE.Click

        ' Görseli byte dizisine çevir
        Dim ms As New MemoryStream()
        PictureBox1.Image.Save(ms, PictureBox1.Image.RawFormat)
        Dim img() As Byte
        img = ms.ToArray()


        Dim updateQuery As String = "UPDATE table_images SET name = '" & TextBoxName.Text & "', description = '" & TextBoxDesc.Text & "', images = @img WHERE id=" & TextBoxID.Text

        Dim command As New SqlCommand(updateQuery, connection)

        ' Parametreleri ekle


        command.Parameters.Add("@img", SqlDbType.Image).Value = img
        ExecuteMyQuery(command, " IMage Updated ")

    End Sub

    Private Sub BTN_DELETE_Click(sender As Object, e As EventArgs) Handles BTN_DELETE.Click

        Dim deleteQuery As String = "DELETE FROM table_images WHERE id=" & TextBoxID.Text

        Dim command As New SqlCommand(deleteQuery, connection)


        ExecuteMyQuery(command, " IMage Deleted ")

    End Sub


    Public Sub populatedatagridview(valuetosearch As String)

        Dim searchQuery As String = "SELECT* From table_images WHERE CONCAT (id, name, description) Like '%" & valuetosearch & "%'"

        Dim command As New SqlCommand(searchQuery, connection)
        Dim adapter As New SqlDataAdapter(command)
        Dim table As New DataTable()
        adapter.Fill(table)
        DataGridView1.AllowUserToAddRows = False

        DataGridView1.RowTemplate.Height = 100
        Dim imgc As New DataGridViewImageColumn
        DataGridView1.DataSource = table

        imgc = DataGridView1.Columns(1)
        imgc.ImageLayout = DataGridViewImageCellLayout.Stretch

    End Sub

    Private Sub TextBoxSearch_TextChanged(sender As Object, e As EventArgs) Handles TextBoxSearch.TextChanged
        populatedatagridview(TextBoxSearch.Text)
    End Sub

    Private Sub BTN_FIND_Click(sender As Object, e As EventArgs) Handles BTN_FIND.Click

        Dim command As New SqlCommand("select * from table_images WHERE id = @id", connection)
        command.Parameters.Add("@id", SqlDbType.Int).Value = TextBoxID.Text

        Dim adapter As New SqlDataAdapter(command)

        Dim table As New DataTable()

        adapter.Fill(table)

        If table.Rows.Count() <= 0 Then

            MessageBox.Show("No Data Found")
        Else

            TextBoxID.Text = table.Rows(0)(0).ToString()
            TextBoxName.Text = table.Rows(0)(2).ToString()
            TextBoxDesc.Text = table.Rows(0)(3).ToString()

            Dim img() As Byte
            img = table.Rows(0)(1)

            Dim ms As New MemoryStream(img)

            PictureBox1.Image = Image.FromStream(ms)

        End If
    End Sub

End Class
