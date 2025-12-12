Imports MySql.Data.MySqlClient
Public Class Form1
    Dim conn As MySqlConnection
    Dim COMMAND As MySqlCommand

    Private Sub ButtonConnect_Click(sender As Object, e As EventArgs) Handles ButtonConnect.Click
        conn = New MySqlConnection
        conn.ConnectionString = "server=localhost; userid=root; password=root; database=museum_artifact_db;"
        Try
            conn.Open()
            MessageBox.Show("Connected")

        Catch ex As Exception
            MessageBox.Show(ex.Message)
            conn.Close()
        End Try
    End Sub

    Private Sub ButtonInsert_Click(sender As Object, e As EventArgs) Handles ButtonInsert.Click

        Dim query As String = "INSERT INTO museum_artifact_tbl (`artifact_name`, `country`, `year_found`, `condition`) VALUES (@artifact_name, @country, @year_found, @condition)"
        Dim selectedCondition As String = ComboBoxCondition.SelectedItem

        Try
            Using conn As New MySqlConnection("server=localhost; userid=root; password=root; database=museum_artifact_db;")
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)

                    cmd.Parameters.AddWithValue("@artifact_name", txtArtifactName.Text)
                    cmd.Parameters.AddWithValue("@country", txtCountry.Text)
                    cmd.Parameters.AddWithValue("@year_found", CInt(txtYearDiscovered.Text))
                    cmd.Parameters.AddWithValue("@condition", selectedCondition)
                    cmd.ExecuteNonQuery()
                    MsgBox("Record Saved!")

                    txtArtifactName.Clear()
                    txtCountry.Clear()
                    txtYearDiscovered.Clear()
                    ComboBoxCondition.SelectedIndex = -1
                End Using
            End Using
        Catch ex As Exception

            MsgBox(ex.Message)

        End Try
    End Sub

    Private Sub ButtonRead_Click(sender As Object, e As EventArgs) Handles ButtonRead.Click

        Dim query As String = "SELECT * FROM museum_artifact_db.museum_artifact_tbl WHERE is_deleted = 0 ORDER BY artifact_name ASC;"
        Try
            Using conn As New MySqlConnection("server=localhost; userid=root; password=root; database=museum_artifact_db;")
                Dim adapter As New MySqlDataAdapter(query, conn)
                Dim table As New DataTable()
                adapter.Fill(table)
                DataGridView1.DataSource = table
                DataGridView1.Columns("id").Visible = False
                DataGridView1.Columns("is_deleted").Visible = False
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub ButtonUpdate_Click(sender As Object, e As EventArgs) Handles ButtonUpdate.Click
        Dim query As String = "UPDATE museum_artifact_tbl SET `artifact_name` = @artifact_name, `country` = @country, `year_found` = @year_found, `condition` = @condition WHERE id = @id"
        Dim selectedCondition As String = ComboBoxCondition.SelectedItem

        Try
            Using conn As New MySqlConnection("server=localhost; userid=root; password=root; database=museum_artifact_db;")
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", CInt(TextBoxHiddenID.Text))
                    cmd.Parameters.AddWithValue("@artifact_name", txtArtifactName.Text)
                    cmd.Parameters.AddWithValue("@country", txtCountry.Text)
                    cmd.Parameters.AddWithValue("@year_found", CInt(txtYearDiscovered.Text))
                    cmd.Parameters.AddWithValue("@condition", selectedCondition)

                    cmd.ExecuteNonQuery()
                    MsgBox("Record Updated")
                        TextBoxHiddenID.Clear()
                        txtArtifactName.Clear()
                        txtCountry.Clear()
                        txtYearDiscovered.Clear()
                        ComboBoxCondition.SelectedIndex = -1

                End Using
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub ButtonDelete_Click(sender As Object, e As EventArgs) Handles ButtonDelete.Click
        Dim query As String = "UPDATE museum_artifact_tbl SET is_deleted = 1 WHERE id = @id"

        Try
            Using conn As New MySqlConnection("server=localhost; userid=root; password=root; database=museum_artifact_db;")
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)

                    cmd.Parameters.AddWithValue("@id", CInt(TextBoxHiddenID.Text))

                    If cmd.ExecuteNonQuery() = 1 Then
                        MsgBox("Record Deleted")

                        TextBoxHiddenID.Clear()
                        txtArtifactName.Clear()
                        txtCountry.Clear()
                        txtYearDiscovered.Clear()
                    Else
                        MsgBox("Delete Failed")
                    End If

                End Using
            End Using

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub DataGridView1_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellDoubleClick
        If e.RowIndex >= 0 Then
            TextBoxHiddenID.Text = DataGridView1.Rows(e.RowIndex).Cells("id").Value.ToString()
            txtArtifactName.Text = DataGridView1.Rows(e.RowIndex).Cells("artifact_name").Value.ToString()
            txtCountry.Text = DataGridView1.Rows(e.RowIndex).Cells("country").Value.ToString()
            txtYearDiscovered.Text = DataGridView1.Rows(e.RowIndex).Cells("year_found").Value.ToString()
            ComboBoxCondition.Text = DataGridView1.Rows(e.RowIndex).Cells("condition").Value.ToString()
        End If
    End Sub
End Class
