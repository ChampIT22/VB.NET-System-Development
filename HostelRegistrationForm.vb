Imports System.Data.SqlClient
Imports System.Windows.Forms

Public Class HostelRegistrationForm
    Inherits Form

    Private userID As Integer
    Private rbMale As RadioButton
    Private rbFemale As RadioButton
    Private cmbHostel As ComboBox
    Private btnRegister As Button
    Private btnBack As Button

    Public Sub New(userID As Integer)
        Me.userID = userID
        Me.Text = "Hostel Registration"
        Me.Size = New Size(400, 250)

        Dim lblGender As New Label() With {.Text = "Select Gender:", .Location = New Point(20, 20)}
        Me.Controls.Add(lblGender)

        rbMale = New RadioButton() With {.Text = "Male", .Location = New Point(20, 50)}
        AddHandler rbMale.CheckedChanged, AddressOf Gender_CheckedChanged
        Me.Controls.Add(rbMale)

        rbFemale = New RadioButton() With {.Text = "Female", .Location = New Point(100, 50)}
        AddHandler rbFemale.CheckedChanged, AddressOf Gender_CheckedChanged
        Me.Controls.Add(rbFemale)

        Dim lblHostel As New Label() With {.Text = "Select Hostel:", .Location = New Point(20, 90)}
        Me.Controls.Add(lblHostel)

        cmbHostel = New ComboBox() With {.Location = New Point(20, 120), .DropDownStyle = ComboBoxStyle.DropDownList}
        Me.Controls.Add(cmbHostel)

        btnRegister = New Button() With {.Text = "Register", .Location = New Point(20, 160)}
        AddHandler btnRegister.Click, AddressOf btnRegister_Click
        Me.Controls.Add(btnRegister)

        btnBack = New Button() With {.Text = "Back", .Location = New Point(120, 160)}
        AddHandler btnBack.Click, AddressOf btnBack_Click
        Me.Controls.Add(btnBack)
    End Sub

    Private Sub Gender_CheckedChanged(sender As Object, e As EventArgs)
        cmbHostel.Items.Clear()
        Dim gender As String = ""
        If rbMale.Checked Then gender = "Male"
        If rbFemale.Checked Then gender = "Female"
        If gender <> "" Then
            LoadHostels(gender)
        End If
    End Sub

    Private Sub LoadHostels(gender As String)
        Dim connString As String = "Server=localhost;Database=StudentSystem;Integrated Security=True;"
        Using conn As New SqlConnection(connString)
            conn.Open()
            Dim cmd As New SqlCommand("SELECT Name FROM Hostels WHERE Gender=@gen", conn)
            cmd.Parameters.AddWithValue("@gen", gender)
            Dim reader As SqlDataReader = cmd.ExecuteReader()
            While reader.Read()
                cmbHostel.Items.Add(reader("Name").ToString())
            End While
            reader.Close()
        End Using
    End Sub

    Private Sub btnRegister_Click(sender As Object, e As EventArgs)
        If cmbHostel.SelectedItem Is Nothing Then
            MessageBox.Show("Please select a hostel")
            Return
        End If

        Dim connString As String = "Server=localhost;Database=StudentSystem;Integrated Security=True;"
        Using conn As New SqlConnection(connString)
            conn.Open()
            ' Get StudentID
            Dim cmdStudent As New SqlCommand("SELECT StudentID FROM Students WHERE UserID=@uid", conn)
            cmdStudent.Parameters.AddWithValue("@uid", userID)
            Dim studentID As Integer = CInt(cmdStudent.ExecuteScalar())

            ' Get HostelID
            Dim cmdHostel As New SqlCommand("SELECT HostelID FROM Hostels WHERE Name=@name", conn)
            cmdHostel.Parameters.AddWithValue("@name", cmbHostel.SelectedItem.ToString())
            Dim hostelID As Integer = CInt(cmdHostel.ExecuteScalar())

            ' Insert Registration
            Dim cmdReg As New SqlCommand("INSERT INTO HostelRegistrations (StudentID, HostelID, DateRegistered) VALUES (@sid, @hid, GETDATE())", conn)
            cmdReg.Parameters.AddWithValue("@sid", studentID)
            cmdReg.Parameters.AddWithValue("@hid", hostelID)
            cmdReg.ExecuteNonQuery()

            MessageBox.Show("Hostel registration successful")
        End Using
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs)
        Me.Close()
    End Sub
End Class