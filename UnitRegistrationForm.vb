Imports System.Data.SqlClient
Imports System.Windows.Forms

Public Class UnitRegistrationForm
    Inherits Form

    Private userID As Integer
    Private cmbUnit As ComboBox
    Private btnRegister As Button
    Private btnBack As Button

    Public Sub New(userID As Integer)
        Me.userID = userID
        Me.Text = "Unit Registration"
        Me.Size = New Size(400, 200)

        Dim lblUnit As New Label() With {.Text = "Select Unit:", .Location = New Point(20, 20)}
        Me.Controls.Add(lblUnit)

        cmbUnit = New ComboBox() With {.Location = New Point(20, 50), .DropDownStyle = ComboBoxStyle.DropDownList}
        LoadUnits()
        Me.Controls.Add(cmbUnit)

        btnRegister = New Button() With {.Text = "Register", .Location = New Point(20, 100)}
        AddHandler btnRegister.Click, AddressOf btnRegister_Click
        Me.Controls.Add(btnRegister)

        btnBack = New Button() With {.Text = "Back", .Location = New Point(120, 100)}
        AddHandler btnBack.Click, AddressOf btnBack_Click
        Me.Controls.Add(btnBack)
    End Sub

    Private Sub LoadUnits()
        Dim connString As String = "Server=localhost;Database=StudentSystem;Integrated Security=True;"
        Using conn As New SqlConnection(connString)
            conn.Open()
            Dim cmd As New SqlCommand("SELECT Name FROM Units", conn)
            Dim reader As SqlDataReader = cmd.ExecuteReader()
            While reader.Read()
                cmbUnit.Items.Add(reader("Name").ToString())
            End While
            reader.Close()
        End Using
    End Sub

    Private Sub btnRegister_Click(sender As Object, e As EventArgs)
        If cmbUnit.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a unit")
            Return
        End If

        Dim connString As String = "Server=localhost;Database=StudentSystem;Integrated Security=True;"
        Using conn As New SqlConnection(connString)
            conn.Open()
            ' Get StudentID
            Dim cmdStudent As New SqlCommand("SELECT StudentID FROM Students WHERE UserID=@uid", conn)
            cmdStudent.Parameters.AddWithValue("@uid", userID)
            Dim studentID As Integer = CInt(cmdStudent.ExecuteScalar())

            ' Get UnitID and Fee
            Dim cmdUnit As New SqlCommand("SELECT UnitID, Fee FROM Units WHERE Name=@name", conn)
            cmdUnit.Parameters.AddWithValue("@name", cmbUnit.SelectedItem.ToString())
            Dim reader As SqlDataReader = cmdUnit.ExecuteReader()
            reader.Read()
            Dim unitID As Integer = CInt(reader("UnitID"))
            Dim fee As Decimal = CDec(reader("Fee"))
            reader.Close()

            ' Insert Registration
            Dim cmdReg As New SqlCommand("INSERT INTO UnitRegistrations (StudentID, UnitID, DateRegistered) VALUES (@sid, @uid2, GETDATE())", conn)
            cmdReg.Parameters.AddWithValue("@sid", studentID)
            cmdReg.Parameters.AddWithValue("@uid2", unitID)
            cmdReg.ExecuteNonQuery()

            ' Update FeeBalance
            Dim cmdUpdate As New SqlCommand("UPDATE Students SET FeeBalance = FeeBalance + @fee WHERE StudentID=@sid", conn)
            cmdUpdate.Parameters.AddWithValue("@fee", fee)
            cmdUpdate.Parameters.AddWithValue("@sid", studentID)
            cmdUpdate.ExecuteNonQuery()

            MessageBox.Show("Unit registration successful. Fee added to balance.")
        End Using
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs)
        Me.Close()
    End Sub
End Class