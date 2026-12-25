Imports System.Drawing
Imports System.Windows.Forms
Imports System.Data
Imports System.IO
Imports System.Xml
Imports System.Collections.Generic
Imports System.Drawing.Printing

' ==================== SHARED DATA MODULE ====================
Module AppData

    Public ReadOnly DarkBlue As Color = Color.FromArgb(15, 34, 64)
    Public ReadOnly AccentBlue As Color = Color.FromArgb(37, 99, 235)
    Public ReadOnly LightBg As Color = Color.FromArgb(245, 247, 250)
    Public ReadOnly TextDark As Color = Color.FromArgb(30, 41, 59)

    Public dtStudents As New DataTable("Students")
    Public dtResults As New DataTable("Results")

    Public CurrentUser As String = ""
    Public CurrentStudentID As String = ""

    Private ReadOnly studentsFile As String = Path.Combine(Application.StartupPath, "students.xml")
    Private ReadOnly resultsFile As String = Path.Combine(Application.StartupPath, "results.xml")

    Public Sub InitializeData()
        If dtStudents.Columns.Count = 0 Then
            dtStudents.Columns.Add("StudentID", GetType(String))
            dtStudents.Columns.Add("FirstName", GetType(String))
            dtStudents.Columns.Add("LastName", GetType(String))
            dtStudents.Columns.Add("Gender", GetType(String))
            dtStudents.Columns.Add("Programme", GetType(String))
            dtStudents.Columns.Add("Level", GetType(String))
            dtStudents.Columns.Add("Department", GetType(String))
        End If

        If dtResults.Columns.Count = 0 Then
            dtResults.Columns.Add("ResultID", GetType(String))
            dtResults.Columns.Add("StudentID", GetType(String))
            dtResults.Columns.Add("CourseCode", GetType(String))
            dtResults.Columns.Add("CourseName", GetType(String))
            dtResults.Columns.Add("CreditHours", GetType(Double))
            dtResults.Columns.Add("Marks", GetType(Double))
            dtResults.Columns.Add("Grade", GetType(String))
            dtResults.Columns.Add("GradePoint", GetType(Double))
        End If

        LoadData()

        If dtStudents.Rows.Count = 0 Then
            dtStudents.Rows.Add("STU001", "John", "Mensah", "Male", "BSc Computer Science", "Level 100", "Computer Science")
            dtStudents.Rows.Add("STU002", "Ama", "Owusu", "Female", "BSc Information Technology", "Level 200", "IT")
            SaveData()
        End If
    End Sub

    Public Sub SaveData()
        Try
            dtStudents.WriteXml(studentsFile, XmlWriteMode.WriteSchema)
            dtResults.WriteXml(resultsFile, XmlWriteMode.WriteSchema)
        Catch ex As Exception
        End Try
    End Sub

    Public Sub LoadData()
        Try
            If File.Exists(studentsFile) Then dtStudents.ReadXml(studentsFile)
            If File.Exists(resultsFile) Then dtResults.ReadXml(resultsFile)
        Catch ex As Exception
        End Try
    End Sub

    Public Sub CalculateGrade(mark As Double, ByRef grade As String, ByRef gradePoint As Double)
        If mark >= 80 Then
            grade = "A" : gradePoint = 5.0
        ElseIf mark >= 70 Then
            grade = "B" : gradePoint = 4.0
        ElseIf mark >= 60 Then
            grade = "C" : gradePoint = 3.0
        ElseIf mark >= 50 Then
            grade = "D" : gradePoint = 2.0
        ElseIf mark >= 40 Then
            grade = "E" : gradePoint = 1.0
        Else
            grade = "F" : gradePoint = 0.0
        End If
    End Sub

    Public Function CalculateGPA(studentId As String) As Double
        Dim totalPoints As Double = 0
        Dim totalCredits As Double = 0
        For Each row As DataRow In dtResults.Rows
            If row("StudentID").ToString().ToUpper() = studentId.ToUpper() Then
                Dim credits As Double = Convert.ToDouble(row("CreditHours"))
                Dim gp As Double = Convert.ToDouble(row("GradePoint"))
                totalPoints += credits * gp
                totalCredits += credits
            End If
        Next
        If totalCredits = 0 Then Return 0
        Return Math.Round(totalPoints / totalCredits, 2)
    End Function

    Public Function CalculateCGPA(studentId As String) As Double
        Return CalculateGPA(studentId)
    End Function

    Public Function GetStudentName(studentId As String) As String
        For Each row As DataRow In dtStudents.Rows
            If row("StudentID").ToString().ToUpper() = studentId.ToUpper() Then
                Return row("FirstName").ToString() & " " & row("LastName").ToString()
            End If
        Next
        Return "Unknown Student"
    End Function

    Public Function GetTotalCourses() As Integer
        Dim courses As New HashSet(Of String)
        For Each row As DataRow In dtResults.Rows
            courses.Add(row("CourseCode").ToString().ToUpper())
        Next
        Return courses.Count
    End Function

End Module

' ==================== 1. LOGIN FORM (Form1) ====================
Partial Public Class Form1
    Inherits System.Windows.Forms.Form

    Private WithEvents btnLogin As New Button()
    Private txtUsername As New TextBox()
    Private txtPassword As New TextBox()

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitializeData()
        BuildLoginUI()
    End Sub

    Private Sub BuildLoginUI()
        Me.AutoScaleMode = AutoScaleMode.None
        Me.Text = "Student Result System - Login"
        Me.Size = New Size(850, 500)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.BackColor = Color.White
        Me.Controls.Clear()

        Dim pnlLeft As New Panel()
        pnlLeft.Dock = DockStyle.Left
        pnlLeft.Width = 360
        pnlLeft.BackColor = DarkBlue
        Me.Controls.Add(pnlLeft)

        Dim lblSystemTitle As New Label()
        lblSystemTitle.Text = "STUDENT RESULT" & vbCrLf & "SYSTEM"
        lblSystemTitle.Font = New Font("Segoe UI", 20, FontStyle.Bold)
        lblSystemTitle.ForeColor = Color.White
        lblSystemTitle.AutoSize = True
        lblSystemTitle.Location = New Point(40, 160)
        pnlLeft.Controls.Add(lblSystemTitle)

        Dim lblPortal As New Label()
        lblPortal.Text = "UNIVERSITY MANAGEMENT PORTAL"
        lblPortal.Font = New Font("Segoe UI", 9.5, FontStyle.Regular)
        lblPortal.ForeColor = Color.FromArgb(148, 163, 184)
        lblPortal.AutoSize = True
        lblPortal.Location = New Point(42, 250)
        pnlLeft.Controls.Add(lblPortal)

        Dim lblWelcome As New Label()
        lblWelcome.Text = "Welcome Back"
        lblWelcome.Font = New Font("Segoe UI", 22, FontStyle.Bold)
        lblWelcome.ForeColor = TextDark
        lblWelcome.AutoSize = True
        lblWelcome.Location = New Point(420, 90)
        Me.Controls.Add(lblWelcome)

        Dim lblLoginSub As New Label()
        lblLoginSub.Text = "Login to your account"
        lblLoginSub.Font = New Font("Segoe UI", 10, FontStyle.Regular)
        lblLoginSub.ForeColor = Color.Gray
        lblLoginSub.AutoSize = True
        lblLoginSub.Location = New Point(423, 140)
        Me.Controls.Add(lblLoginSub)

        Dim lblUsername As New Label()
        lblUsername.Text = "Username"
        lblUsername.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        lblUsername.ForeColor = TextDark
        lblUsername.AutoSize = True
        lblUsername.Location = New Point(420, 185)
        Me.Controls.Add(lblUsername)

        txtUsername.Font = New Font("Segoe UI", 11)
        txtUsername.Location = New Point(420, 210)
        txtUsername.Size = New Size(300, 30)
        Me.Controls.Add(txtUsername)

        Dim lblPassword As New Label()
        lblPassword.Text = "Password"
        lblPassword.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        lblPassword.ForeColor = TextDark
        lblPassword.AutoSize = True
        lblPassword.Location = New Point(420, 255)
        Me.Controls.Add(lblPassword)

        txtPassword.Font = New Font("Segoe UI", 11)
        txtPassword.Location = New Point(420, 280)
        txtPassword.Size = New Size(300, 30)
        txtPassword.UseSystemPasswordChar = True
        Me.Controls.Add(txtPassword)

        btnLogin.Text = "LOGIN"
        btnLogin.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        btnLogin.BackColor = AccentBlue
        btnLogin.ForeColor = Color.White
        btnLogin.FlatStyle = FlatStyle.Flat
        btnLogin.FlatAppearance.BorderSize = 0
        btnLogin.Location = New Point(420, 335)
        btnLogin.Size = New Size(300, 42)
        btnLogin.Cursor = Cursors.Hand
        Me.Controls.Add(btnLogin)

        Dim lblHint As New Label()
        lblHint.Text = "Default Login: admin  /  admin123"
        lblHint.Font = New Font("Segoe UI", 8.5, FontStyle.Italic)
        lblHint.ForeColor = Color.Gray
        lblHint.AutoSize = True
        lblHint.Location = New Point(420, 395)
        Me.Controls.Add(lblHint)
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim username As String = txtUsername.Text.Trim()
        Dim password As String = txtPassword.Text.Trim()

        If username = "" OrElse password = "" Then
            MessageBox.Show("Please enter both username and password.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If username.ToLower() = "admin" AndAlso password = "admin123" Then
            CurrentUser = "Administrator"
            Dim dash As New frmDashboard()
            AddHandler dash.FormClosed, Sub(s, args) Me.Close()
            dash.Show()
            Me.Hide()
        Else
            MessageBox.Show("Invalid username or password!" & vbCrLf & "Use admin / admin123", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtPassword.Clear()
            txtPassword.Focus()
        End If
    End Sub

End Class

' ==================== 2. DASHBOARD FORM ====================
Public Class frmDashboard
    Inherits System.Windows.Forms.Form

    Private lblTotalStudents As New Label()
    Private lblTotalCourses As New Label()
    Private lblResultsEntered As New Label()
    Private lblAvgGPA As New Label()

    Private Sub frmDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        BuildDashboardUI()
        RefreshDashboard()
    End Sub

    Private Sub BuildDashboardUI()
        Me.AutoScaleMode = AutoScaleMode.None
        Me.Text = "Dashboard - Student Result Management System"
        Me.Size = New Size(1100, 680)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = LightBg

        Dim pnlSidebar As New Panel()
        pnlSidebar.Dock = DockStyle.Left
        pnlSidebar.Width = 240
        pnlSidebar.BackColor = DarkBlue
        Me.Controls.Add(pnlSidebar)

        Dim lblBrand As New Label()
        lblBrand.Text = "SRMS PORTAL"
        lblBrand.Font = New Font("Segoe UI", 15, FontStyle.Bold)
        lblBrand.ForeColor = Color.White
        lblBrand.Location = New Point(20, 25)
        lblBrand.Size = New Size(200, 35)
        pnlSidebar.Controls.Add(lblBrand)

        AddSidebarButton(pnlSidebar, "Manage Students", 90, AddressOf OpenStudents, Color.Empty)
        AddSidebarButton(pnlSidebar, "Enter Results", 145, AddressOf OpenEnterResults, Color.Empty)
        AddSidebarButton(pnlSidebar, "View Results & GPA", 200, AddressOf OpenViewResults, Color.Empty)
        AddSidebarButton(pnlSidebar, "Generate Result Slips", 255, AddressOf OpenSlip, Color.Empty)
        AddSidebarButton(pnlSidebar, "Logout", 540, AddressOf DoLogout, Color.FromArgb(220, 38, 38))

        Dim pnlTop As New Panel()
        pnlTop.Dock = DockStyle.Top
        pnlTop.Height = 65
        pnlTop.BackColor = Color.White
        Me.Controls.Add(pnlTop)

        Dim lblTitle As New Label()
        lblTitle.Text = "Dashboard Overview"
        lblTitle.Font = New Font("Segoe UI", 16, FontStyle.Bold)
        lblTitle.ForeColor = TextDark
        lblTitle.Location = New Point(270, 18)
        lblTitle.AutoSize = True
        pnlTop.Controls.Add(lblTitle)

        Dim lblUser As New Label()
        lblUser.Text = "Logged in: " & CurrentUser
        lblUser.Font = New Font("Segoe UI", 10, FontStyle.Regular)
        lblUser.ForeColor = Color.Gray
        lblUser.Location = New Point(880, 22)
        lblUser.AutoSize = True
        pnlTop.Controls.Add(lblUser)

        CreateStatCard(280, 100, "Total Students", lblTotalStudents, Color.FromArgb(37, 99, 235))
        CreateStatCard(480, 100, "Total Courses", lblTotalCourses, Color.FromArgb(16, 185, 129))
        CreateStatCard(680, 100, "Results Entered", lblResultsEntered, Color.FromArgb(245, 158, 11))
        CreateStatCard(880, 100, "Average GPA", lblAvgGPA, Color.FromArgb(139, 92, 246))

        Dim lblActions As New Label()
        lblActions.Text = "Quick Actions"
        lblActions.Font = New Font("Segoe UI", 13, FontStyle.Bold)
        lblActions.ForeColor = TextDark
        lblActions.Location = New Point(280, 250)
        lblActions.AutoSize = True
        Me.Controls.Add(lblActions)

        Dim btn1 As New Button() With {.Text = "Manage Students", .Location = New Point(280, 300), .Size = New Size(210, 55)}
        Dim btn2 As New Button() With {.Text = "Enter Results", .Location = New Point(510, 300), .Size = New Size(210, 55)}
        Dim btn3 As New Button() With {.Text = "View Results & GPA", .Location = New Point(740, 300), .Size = New Size(210, 55)}
        Dim btn4 As New Button() With {.Text = "Generate Result Slips", .Location = New Point(280, 375), .Size = New Size(210, 55)}

        For Each b As Button In {btn1, btn2, btn3, btn4}
            b.BackColor = AccentBlue
            b.ForeColor = Color.White
            b.FlatStyle = FlatStyle.Flat
            b.FlatAppearance.BorderSize = 0
            b.Font = New Font("Segoe UI", 10.5, FontStyle.Bold)
            b.Cursor = Cursors.Hand
            Me.Controls.Add(b)
        Next

        AddHandler btn1.Click, AddressOf OpenStudents
        AddHandler btn2.Click, AddressOf OpenEnterResults
        AddHandler btn3.Click, AddressOf OpenViewResults
        AddHandler btn4.Click, AddressOf OpenSlip
    End Sub

    Private Sub AddSidebarButton(parent As Panel, text As String, top As Integer, handler As EventHandler, bg As Color)
        Dim btn As New Button()
        btn.Text = text
        btn.Location = New Point(0, top)
        btn.Size = New Size(240, 48)
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 0
        btn.BackColor = If(bg.IsEmpty, DarkBlue, bg)
        btn.ForeColor = Color.White
        btn.Font = New Font("Segoe UI", 10.5, FontStyle.Regular)
        btn.TextAlign = ContentAlignment.MiddleLeft
        btn.Padding = New Padding(20, 0, 0, 0)
        btn.Cursor = Cursors.Hand
        AddHandler btn.Click, handler
        parent.Controls.Add(btn)
    End Sub

    Private Sub CreateStatCard(left As Integer, top As Integer, title As String, valueLabel As Label, accent As Color)
        Dim card As New Panel()
        card.Location = New Point(left, top)
        card.Size = New Size(185, 110)
        card.BackColor = Color.White
        card.BorderStyle = BorderStyle.FixedSingle
        Me.Controls.Add(card)

        Dim strip As New Panel()
        strip.Dock = DockStyle.Top
        strip.Height = 8
        strip.BackColor = accent
        card.Controls.Add(strip)

        valueLabel.Text = "0"
        valueLabel.Font = New Font("Segoe UI", 22, FontStyle.Bold)
        valueLabel.ForeColor = TextDark
        valueLabel.Location = New Point(15, 20)
        valueLabel.Size = New Size(155, 45)
        card.Controls.Add(valueLabel)

        Dim lbl As New Label()
        lbl.Text = title
        lbl.Font = New Font("Segoe UI", 9.5, FontStyle.Regular)
        lbl.ForeColor = Color.Gray
        lbl.Location = New Point(15, 72)
        lbl.Size = New Size(155, 25)
        card.Controls.Add(lbl)
    End Sub

    Public Sub RefreshDashboard()
        Dim totalStudents As Integer = dtStudents.Rows.Count
        Dim totalCourses As Integer = GetTotalCourses()
        Dim totalResults As Integer = dtResults.Rows.Count

        Dim avgGpa As Double = 0
        If totalStudents > 0 Then
            Dim sumGpa As Double = 0
            For Each row As DataRow In dtStudents.Rows
                sumGpa += CalculateGPA(row("StudentID").ToString())
            Next
            avgGpa = Math.Round(sumGpa / totalStudents, 2)
        End If

        lblTotalStudents.Text = totalStudents.ToString()
        lblTotalCourses.Text = totalCourses.ToString()
        lblResultsEntered.Text = totalResults.ToString()
        lblAvgGPA.Text = avgGpa.ToString("0.00")
    End Sub

    Private Sub OpenChild(f As Form)
        Me.Hide()
        f.ShowDialog()
        Me.Show()
        RefreshDashboard()
    End Sub

    Private Sub OpenStudents(sender As Object, e As EventArgs)
        OpenChild(New frmStudentRegistration())
    End Sub

    Private Sub OpenEnterResults(sender As Object, e As EventArgs)
        OpenChild(New frmEnterResults())
    End Sub

    Private Sub OpenViewResults(sender As Object, e As EventArgs)
        OpenChild(New frmViewResults())
    End Sub

    Private Sub OpenSlip(sender As Object, e As EventArgs)
        OpenChild(New frmResultSlip())
    End Sub

    Private Sub DoLogout(sender As Object, e As EventArgs)
        If MessageBox.Show("Are you sure you want to logout?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Dim loginForm As New Form1()
            loginForm.Show()
            Me.Close()
        End If
    End Sub

End Class

' ==================== 3. STUDENT REGISTRATION FORM ====================
Public Class frmStudentRegistration
    Inherits System.Windows.Forms.Form

    Private txtStudentID As New TextBox()
    Private txtFirstName As New TextBox()
    Private txtLastName As New TextBox()
    Private cboGender As New ComboBox()
    Private txtProgramme As New TextBox()
    Private cboLevel As New ComboBox()
    Private txtDepartment As New TextBox()
    Private dgvStudents As New DataGridView()

    Private Sub frmStudentRegistration_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        BuildUI()
        LoadStudentsGrid()
    End Sub

    Private Sub BuildUI()
        Me.AutoScaleMode = AutoScaleMode.None
        Me.Text = "Student Registration"
        Me.Size = New Size(950, 620)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = LightBg

        Dim lblHeader As New Label()
        lblHeader.Text = "Student Registration"
        lblHeader.Font = New Font("Segoe UI", 16, FontStyle.Bold)
        lblHeader.ForeColor = TextDark
        lblHeader.Location = New Point(25, 15)
        lblHeader.AutoSize = True
        Me.Controls.Add(lblHeader)

        AddFieldLabel("Student ID:", 25, 70)
        txtStudentID.Location = New Point(25, 92) : txtStudentID.Size = New Size(180, 28)
        Me.Controls.Add(txtStudentID)

        AddFieldLabel("First Name:", 220, 70)
        txtFirstName.Location = New Point(220, 92) : txtFirstName.Size = New Size(180, 28)
        Me.Controls.Add(txtFirstName)

        AddFieldLabel("Last Name:", 415, 70)
        txtLastName.Location = New Point(415, 92) : txtLastName.Size = New Size(180, 28)
        Me.Controls.Add(txtLastName)

        AddFieldLabel("Gender:", 610, 70)
        cboGender.Location = New Point(610, 92) : cboGender.Size = New Size(160, 28)
        cboGender.DropDownStyle = ComboBoxStyle.DropDownList
        cboGender.Items.Add("Male")
        cboGender.Items.Add("Female")
        Me.Controls.Add(cboGender)

        AddFieldLabel("Programme:", 25, 135)
        txtProgramme.Location = New Point(25, 157) : txtProgramme.Size = New Size(240, 28)
        Me.Controls.Add(txtProgramme)

        AddFieldLabel("Level:", 280, 135)
        cboLevel.Location = New Point(280, 157) : cboLevel.Size = New Size(150, 28)
        cboLevel.DropDownStyle = ComboBoxStyle.DropDownList
        cboLevel.Items.Add("Level 100")
        cboLevel.Items.Add("Level 200")
        cboLevel.Items.Add("Level 300")
        cboLevel.Items.Add("Level 400")
        Me.Controls.Add(cboLevel)

        AddFieldLabel("Department:", 445, 135)
        txtDepartment.Location = New Point(445, 157) : txtDepartment.Size = New Size(240, 28)
        Me.Controls.Add(txtDepartment)

        AddActionButton("Save", 25, 210, AccentBlue, AddressOf SaveStudent)
        AddActionButton("Update", 135, 210, Color.FromArgb(16, 185, 129), AddressOf UpdateStudent)
        AddActionButton("Delete", 245, 210, Color.FromArgb(239, 68, 68), AddressOf DeleteStudent)
        AddActionButton("Clear", 355, 210, Color.FromArgb(100, 116, 139), AddressOf ClearFields)

        dgvStudents.Location = New Point(25, 275)
        dgvStudents.Size = New Size(885, 285)
        dgvStudents.BackgroundColor = Color.White
        dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvStudents.ReadOnly = True
        dgvStudents.AllowUserToAddRows = False
        dgvStudents.RowHeadersVisible = False
        AddHandler dgvStudents.CellClick, AddressOf GridClick
        Me.Controls.Add(dgvStudents)
    End Sub

    Private Sub AddFieldLabel(text As String, left As Integer, top As Integer)
        Dim l As New Label()
        l.Text = text
        l.Font = New Font("Segoe UI", 9.5, FontStyle.Bold)
        l.ForeColor = TextDark
        l.Location = New Point(left, top)
        l.AutoSize = True
        Me.Controls.Add(l)
    End Sub

    Private Sub AddActionButton(text As String, left As Integer, top As Integer, bg As Color, handler As EventHandler)
        Dim b As New Button()
        b.Text = text
        b.Location = New Point(left, top)
        b.Size = New Size(100, 38)
        b.BackColor = bg
        b.ForeColor = Color.White
        b.FlatStyle = FlatStyle.Flat
        b.FlatAppearance.BorderSize = 0
        b.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        b.Cursor = Cursors.Hand
        AddHandler b.Click, handler
        Me.Controls.Add(b)
    End Sub

    Private Sub LoadStudentsGrid()
        dgvStudents.DataSource = Nothing
        dgvStudents.DataSource = dtStudents
    End Sub

    Private Sub SaveStudent(sender As Object, e As EventArgs)
        If txtStudentID.Text.Trim() = "" OrElse txtFirstName.Text.Trim() = "" OrElse txtLastName.Text.Trim() = "" Then
            MessageBox.Show("Student ID, First Name and Last Name are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        For Each r As DataRow In dtStudents.Rows
            If r("StudentID").ToString().ToUpper() = txtStudentID.Text.Trim().ToUpper() Then
                MessageBox.Show("Student ID already exists!", "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
        Next

        dtStudents.Rows.Add(
            txtStudentID.Text.Trim(),
            txtFirstName.Text.Trim(),
            txtLastName.Text.Trim(),
            If(cboGender.SelectedIndex >= 0, cboGender.SelectedItem.ToString(), "Male"),
            txtProgramme.Text.Trim(),
            If(cboLevel.SelectedIndex >= 0, cboLevel.SelectedItem.ToString(), "Level 100"),
            txtDepartment.Text.Trim()
        )
        SaveData()
        LoadStudentsGrid()
        ClearFields(sender, e)
        MessageBox.Show("Student saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub UpdateStudent(sender As Object, e As EventArgs)
        For Each r As DataRow In dtStudents.Rows
            If r("StudentID").ToString().ToUpper() = txtStudentID.Text.Trim().ToUpper() Then
                r("FirstName") = txtFirstName.Text.Trim()
                r("LastName") = txtLastName.Text.Trim()
                r("Gender") = If(cboGender.SelectedIndex >= 0, cboGender.SelectedItem.ToString(), r("Gender").ToString())
                r("Programme") = txtProgramme.Text.Trim()
                r("Level") = If(cboLevel.SelectedIndex >= 0, cboLevel.SelectedItem.ToString(), r("Level").ToString())
                r("Department") = txtDepartment.Text.Trim()
                SaveData()
                LoadStudentsGrid()
                MessageBox.Show("Student updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If
        Next
        MessageBox.Show("Student ID not found to update.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    End Sub

    Private Sub DeleteStudent(sender As Object, e As EventArgs)
        Dim sid As String = txtStudentID.Text.Trim()
        If sid = "" Then Return

        For i As Integer = dtStudents.Rows.Count - 1 To 0 Step -1
            If dtStudents.Rows(i)("StudentID").ToString().ToUpper() = sid.ToUpper() Then
                If MessageBox.Show("Delete student " & sid & " and their results?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                    dtStudents.Rows.RemoveAt(i)
                    For j As Integer = dtResults.Rows.Count - 1 To 0 Step -1
                        If dtResults.Rows(j)("StudentID").ToString().ToUpper() = sid.ToUpper() Then
                            dtResults.Rows.RemoveAt(j)
                        End If
                    Next
                    SaveData()
                    LoadStudentsGrid()
                    ClearFields(sender, e)
                    MessageBox.Show("Deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
                Return
            End If
        Next
    End Sub

    Private Sub ClearFields(sender As Object, e As EventArgs)
        txtStudentID.Clear()
        txtFirstName.Clear()
        txtLastName.Clear()
        cboGender.SelectedIndex = -1
        txtProgramme.Clear()
        cboLevel.SelectedIndex = -1
        txtDepartment.Clear()
    End Sub

    Private Sub GridClick(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex >= 0 Then
            Dim r As DataGridViewRow = dgvStudents.Rows(e.RowIndex)
            txtStudentID.Text = r.Cells("StudentID").Value.ToString()
            txtFirstName.Text = r.Cells("FirstName").Value.ToString()
            txtLastName.Text = r.Cells("LastName").Value.ToString()
            cboGender.Text = r.Cells("Gender").Value.ToString()
            txtProgramme.Text = r.Cells("Programme").Value.ToString()
            cboLevel.Text = r.Cells("Level").Value.ToString()
            txtDepartment.Text = r.Cells("Department").Value.ToString()
        End If
    End Sub

End Class

' ==================== 4. ENTER RESULTS FORM ====================
Public Class frmEnterResults
    Inherits System.Windows.Forms.Form

    Private txtStudentID As New TextBox()
    Private lblStudentName As New Label()
    Private txtCourseCode As New TextBox()
    Private txtCourseName As New TextBox()
    Private txtCredits As New TextBox()
    Private txtMarks As New TextBox()
    Private lblGrade As New Label()
    Private lblGradePoint As New Label()

    Private Sub frmEnterResults_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        BuildUI()
    End Sub

    Private Sub BuildUI()
        Me.AutoScaleMode = AutoScaleMode.None
        Me.Text = "Enter Results"
        Me.Size = New Size(820, 560)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = LightBg

        Dim lblHeader As New Label()
        lblHeader.Text = "Enter Student Results"
        lblHeader.Font = New Font("Segoe UI", 16, FontStyle.Bold)
        lblHeader.ForeColor = TextDark
        lblHeader.Location = New Point(30, 20)
        lblHeader.AutoSize = True
        Me.Controls.Add(lblHeader)

        AddLabel("Student ID:", 30, 80)
        txtStudentID.Location = New Point(30, 105) : txtStudentID.Size = New Size(200, 30)
        AddHandler txtStudentID.TextChanged, AddressOf StudentIdChanged
        Me.Controls.Add(txtStudentID)

        lblStudentName.Text = "Student Name: --"
        lblStudentName.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        lblStudentName.ForeColor = AccentBlue
        lblStudentName.Location = New Point(260, 110)
        lblStudentName.AutoSize = True
        Me.Controls.Add(lblStudentName)

        AddLabel("Course Code:", 30, 155)
        txtCourseCode.Location = New Point(30, 180) : txtCourseCode.Size = New Size(200, 30)
        Me.Controls.Add(txtCourseCode)

        AddLabel("Course Name:", 260, 155)
        txtCourseName.Location = New Point(260, 180) : txtCourseName.Size = New Size(300, 30)
        Me.Controls.Add(txtCourseName)

        AddLabel("Credit Hours:", 30, 230)
        txtCredits.Location = New Point(30, 255) : txtCredits.Size = New Size(200, 30)
        txtCredits.Text = "3"
        Me.Controls.Add(txtCredits)

        AddLabel("Marks (0 - 100):", 260, 230)
        txtMarks.Location = New Point(260, 255) : txtMarks.Size = New Size(200, 30)
        AddHandler txtMarks.TextChanged, AddressOf MarksChanged
        Me.Controls.Add(txtMarks)

        Dim pnlGrade As New Panel()
        pnlGrade.Location = New Point(30, 320)
        pnlGrade.Size = New Size(530, 90)
        pnlGrade.BackColor = Color.White
        pnlGrade.BorderStyle = BorderStyle.FixedSingle
        Me.Controls.Add(pnlGrade)

        Dim lblGTitle As New Label()
        lblGTitle.Text = "Calculated Grade:"
        lblGTitle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        lblGTitle.Location = New Point(20, 15)
        lblGTitle.AutoSize = True
        pnlGrade.Controls.Add(lblGTitle)

        lblGrade.Text = "-"
        lblGrade.Font = New Font("Segoe UI", 20, FontStyle.Bold)
        lblGrade.ForeColor = AccentBlue
        lblGrade.Location = New Point(20, 40)
        lblGrade.AutoSize = True
        pnlGrade.Controls.Add(lblGrade)

        Dim lblGPTitle As New Label()
        lblGPTitle.Text = "Grade Point:"
        lblGPTitle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        lblGPTitle.Location = New Point(260, 15)
        lblGPTitle.AutoSize = True
        pnlGrade.Controls.Add(lblGPTitle)

        lblGradePoint.Text = "-"
        lblGradePoint.Font = New Font("Segoe UI", 20, FontStyle.Bold)
        lblGradePoint.ForeColor = Color.FromArgb(16, 185, 129)
        lblGradePoint.Location = New Point(260, 40)
        lblGradePoint.AutoSize = True
        pnlGrade.Controls.Add(lblGradePoint)

        Dim btnSave As New Button()
        btnSave.Text = "SAVE RESULT"
        btnSave.Location = New Point(30, 435)
        btnSave.Size = New Size(200, 45)
        btnSave.BackColor = AccentBlue
        btnSave.ForeColor = Color.White
        btnSave.FlatStyle = FlatStyle.Flat
        btnSave.FlatAppearance.BorderSize = 0
        btnSave.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        btnSave.Cursor = Cursors.Hand
        AddHandler btnSave.Click, AddressOf SaveResult
        Me.Controls.Add(btnSave)

        Dim btnClear As New Button()
        btnClear.Text = "CLEAR"
        btnClear.Location = New Point(250, 435)
        btnClear.Size = New Size(150, 45)
        btnClear.BackColor = Color.FromArgb(100, 116, 139)
        btnClear.ForeColor = Color.White
        btnClear.FlatStyle = FlatStyle.Flat
        btnClear.FlatAppearance.BorderSize = 0
        btnClear.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        btnClear.Cursor = Cursors.Hand
        AddHandler btnClear.Click, AddressOf ClearAll
        Me.Controls.Add(btnClear)

        Dim lblScale As New Label()
        lblScale.Text = "Grading Scale: A(80-100)=5.0 | B(70-79)=4.0 | C(60-69)=3.0 | D(50-59)=2.0 | E(40-49)=1.0 | F(<40)=0.0"
        lblScale.Font = New Font("Segoe UI", 8.5, FontStyle.Italic)
        lblScale.ForeColor = Color.Gray
        lblScale.Location = New Point(30, 495)
        lblScale.AutoSize = True
        Me.Controls.Add(lblScale)
    End Sub

    Private Sub AddLabel(text As String, left As Integer, top As Integer)
        Dim l As New Label()
        l.Text = text
        l.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        l.ForeColor = TextDark
        l.Location = New Point(left, top)
        l.AutoSize = True
        Me.Controls.Add(l)
    End Sub

    Private Sub StudentIdChanged(sender As Object, e As EventArgs)
        Dim sid As String = txtStudentID.Text.Trim()
        If sid = "" Then
            lblStudentName.Text = "Student Name: --"
        Else
            lblStudentName.Text = "Student Name: " & GetStudentName(sid)
        End If
    End Sub

    Private Sub MarksChanged(sender As Object, e As EventArgs)
        Dim mark As Double
        If Double.TryParse(txtMarks.Text.Trim(), mark) Then
            Dim g As String = ""
            Dim gp As Double = 0
            CalculateGrade(mark, g, gp)
            lblGrade.Text = g
            lblGradePoint.Text = gp.ToString("0.0")
        Else
            lblGrade.Text = "-"
            lblGradePoint.Text = "-"
        End If
    End Sub

    Private Sub SaveResult(sender As Object, e As EventArgs)
        Dim sid As String = txtStudentID.Text.Trim()
        Dim ccode As String = txtCourseCode.Text.Trim()
        Dim cname As String = txtCourseName.Text.Trim()

        If sid = "" OrElse ccode = "" OrElse cname = "" Then
            MessageBox.Show("Student ID, Course Code, and Course Name are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim found As Boolean = False
        For Each r As DataRow In dtStudents.Rows
            If r("StudentID").ToString().ToUpper() = sid.ToUpper() Then
                found = True
                Exit For
            End If
        Next
        If Not found Then
            MessageBox.Show("Student ID does not exist. Register the student first.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim credits As Double
        Dim marks As Double
        If Not Double.TryParse(txtCredits.Text.Trim(), credits) OrElse credits <= 0 Then
            MessageBox.Show("Enter valid Credit Hours.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If Not Double.TryParse(txtMarks.Text.Trim(), marks) OrElse marks < 0 OrElse marks > 100 Then
            MessageBox.Show("Enter valid Marks between 0 and 100.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim grade As String = ""
        Dim gp As Double = 0
        CalculateGrade(marks, grade, gp)

        Dim updated As Boolean = False
        For Each r As DataRow In dtResults.Rows
            If r("StudentID").ToString().ToUpper() = sid.ToUpper() AndAlso r("CourseCode").ToString().ToUpper() = ccode.ToUpper() Then
                r("CourseName") = cname
                r("CreditHours") = credits
                r("Marks") = marks
                r("Grade") = grade
                r("GradePoint") = gp
                updated = True
                Exit For
            End If
        Next

        If Not updated Then
            Dim rid As String = "RES-" & Guid.NewGuid().ToString("N").Substring(0, 6).ToUpper()
            dtResults.Rows.Add(rid, sid.ToUpper(), ccode.ToUpper(), cname, credits, marks, grade, gp)
        End If

        SaveData()
        MessageBox.Show("Result saved successfully!" & vbCrLf & "Grade: " & grade & " (" & gp.ToString("0.0") & ")", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information)
        ClearAll(sender, e)
    End Sub

    Private Sub ClearAll(sender As Object, e As EventArgs)
        txtStudentID.Clear()
        txtCourseCode.Clear()
        txtCourseName.Clear()
        txtCredits.Text = "3"
        txtMarks.Clear()
        lblStudentName.Text = "Student Name: --"
        lblGrade.Text = "-"
        lblGradePoint.Text = "-"
    End Sub

End Class

' ==================== 5. VIEW RESULTS & GPA FORM ====================
Public Class frmViewResults
    Inherits System.Windows.Forms.Form

    Private cboStudent As New ComboBox()
    Private dgvResults As New DataGridView()
    Private lblSemesterGPA As New Label()
    Private lblCGPA As New Label()

    Private Sub frmViewResults_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        BuildUI()
        LoadStudentList()
    End Sub

    Private Sub BuildUI()
        Me.AutoScaleMode = AutoScaleMode.None
        Me.Text = "View Results and GPA"
        Me.Size = New Size(920, 600)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = LightBg

        Dim lblHeader As New Label()
        lblHeader.Text = "View Results & GPA"
        lblHeader.Font = New Font("Segoe UI", 16, FontStyle.Bold)
        lblHeader.ForeColor = TextDark
        lblHeader.Location = New Point(25, 20)
        lblHeader.AutoSize = True
        Me.Controls.Add(lblHeader)

        Dim lblSel As New Label()
        lblSel.Text = "Select Student:"
        lblSel.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        lblSel.ForeColor = TextDark
        lblSel.Location = New Point(25, 75)
        lblSel.AutoSize = True
        Me.Controls.Add(lblSel)

        cboStudent.Location = New Point(155, 72)
        cboStudent.Size = New Size(360, 30)
        cboStudent.DropDownStyle = ComboBoxStyle.DropDownList
        cboStudent.Font = New Font("Segoe UI", 10.5)
        AddHandler cboStudent.SelectedIndexChanged, AddressOf StudentSelected
        Me.Controls.Add(cboStudent)

        Dim btnRefresh As New Button()
        btnRefresh.Text = "LOAD / REFRESH"
        btnRefresh.Location = New Point(540, 70)
        btnRefresh.Size = New Size(170, 34)
        btnRefresh.BackColor = AccentBlue
        btnRefresh.ForeColor = Color.White
        btnRefresh.FlatStyle = FlatStyle.Flat
        btnRefresh.FlatAppearance.BorderSize = 0
        btnRefresh.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        AddHandler btnRefresh.Click, AddressOf StudentSelected
        Me.Controls.Add(btnRefresh)

        dgvResults.Location = New Point(25, 125)
        dgvResults.Size = New Size(860, 330)
        dgvResults.BackgroundColor = Color.White
        dgvResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvResults.ReadOnly = True
        dgvResults.AllowUserToAddRows = False
        dgvResults.RowHeadersVisible = False
        Me.Controls.Add(dgvResults)

        Dim pnlGpa As New Panel()
        pnlGpa.Location = New Point(25, 475)
        pnlGpa.Size = New Size(360, 70)
        pnlGpa.BackColor = Color.White
        pnlGpa.BorderStyle = BorderStyle.FixedSingle
        Me.Controls.Add(pnlGpa)

        Dim l1 As New Label()
        l1.Text = "SEMESTER GPA"
        l1.Font = New Font("Segoe UI", 8.5, FontStyle.Bold)
        l1.ForeColor = Color.Gray
        l1.Location = New Point(15, 10)
        l1.AutoSize = True
        pnlGpa.Controls.Add(l1)

        lblSemesterGPA.Text = "0.00"
        lblSemesterGPA.Font = New Font("Segoe UI", 18, FontStyle.Bold)
        lblSemesterGPA.ForeColor = AccentBlue
        lblSemesterGPA.Location = New Point(15, 28)
        lblSemesterGPA.AutoSize = True
        pnlGpa.Controls.Add(lblSemesterGPA)

        Dim pnlCgpa As New Panel()
        pnlCgpa.Location = New Point(410, 475)
        pnlCgpa.Size = New Size(360, 70)
        pnlCgpa.BackColor = Color.White
        pnlCgpa.BorderStyle = BorderStyle.FixedSingle
        Me.Controls.Add(pnlCgpa)

        Dim l2 As New Label()
        l2.Text = "CUMULATIVE GPA (CGPA)"
        l2.Font = New Font("Segoe UI", 8.5, FontStyle.Bold)
        l2.ForeColor = Color.Gray
        l2.Location = New Point(15, 10)
        l2.AutoSize = True
        pnlCgpa.Controls.Add(l2)

        lblCGPA.Text = "0.00"
        lblCGPA.Font = New Font("Segoe UI", 18, FontStyle.Bold)
        lblCGPA.ForeColor = Color.FromArgb(16, 185, 129)
        lblCGPA.Location = New Point(15, 28)
        lblCGPA.AutoSize = True
        pnlCgpa.Controls.Add(lblCGPA)
    End Sub

    Private Sub LoadStudentList()
        cboStudent.Items.Clear()
        For Each r As DataRow In dtStudents.Rows
            cboStudent.Items.Add(r("StudentID").ToString() & " - " & r("FirstName").ToString() & " " & r("LastName").ToString())
        Next
        If cboStudent.Items.Count > 0 Then
            cboStudent.SelectedIndex = 0
        End If
    End Sub

    Private Sub StudentSelected(sender As Object, e As EventArgs)
        If cboStudent.SelectedIndex < 0 Then Return
        Dim selectedText As String = cboStudent.SelectedItem.ToString()
        Dim sid As String = selectedText.Split("-"c)(0).Trim()

        Dim dtView As New DataTable()
        dtView.Columns.Add("Course Code")
        dtView.Columns.Add("Course Name")
        dtView.Columns.Add("Credit Hours")
        dtView.Columns.Add("Marks")
        dtView.Columns.Add("Grade")
        dtView.Columns.Add("Grade Point")

        For Each r As DataRow In dtResults.Rows
            If r("StudentID").ToString().ToUpper() = sid.ToUpper() Then
                dtView.Rows.Add(
                    r("CourseCode").ToString(),
                    r("CourseName").ToString(),
                    Convert.ToDouble(r("CreditHours")).ToString("0.0"),
                    Convert.ToDouble(r("Marks")).ToString("0.0"),
                    r("Grade").ToString(),
                    Convert.ToDouble(r("GradePoint")).ToString("0.0")
                )
            End If
        Next

        dgvResults.DataSource = dtView

        Dim gpa As Double = CalculateGPA(sid)
        Dim cgpa As Double = CalculateCGPA(sid)
        lblSemesterGPA.Text = gpa.ToString("0.00")
        lblCGPA.Text = cgpa.ToString("0.00")
    End Sub

End Class

' ==================== 6. GENERATE RESULT SLIP FORM ====================
Public Class frmResultSlip
    Inherits System.Windows.Forms.Form

    Private cboStudent As New ComboBox()
    Private rtbSlip As New RichTextBox()
    Private WithEvents printDoc As New PrintDocument()
    Private currentStudentID As String = ""

    Private Sub frmResultSlip_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        BuildUI()
        LoadStudents()
    End Sub

    Private Sub BuildUI()
        Me.AutoScaleMode = AutoScaleMode.None
        Me.Text = "Generate Result Slip"
        Me.Size = New Size(860, 650)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = LightBg

        Dim lblHeader As New Label()
        lblHeader.Text = "Generate Student Result Slip"
        lblHeader.Font = New Font("Segoe UI", 16, FontStyle.Bold)
        lblHeader.ForeColor = TextDark
        lblHeader.Location = New Point(25, 18)
        lblHeader.AutoSize = True
        Me.Controls.Add(lblHeader)

        Dim lblSel As New Label()
        lblSel.Text = "Student:"
        lblSel.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        lblSel.Location = New Point(25, 68)
        lblSel.AutoSize = True
        Me.Controls.Add(lblSel)

        cboStudent.Location = New Point(100, 65)
        cboStudent.Size = New Size(320, 30)
        cboStudent.DropDownStyle = ComboBoxStyle.DropDownList
        cboStudent.Font = New Font("Segoe UI", 10.5)
        Me.Controls.Add(cboStudent)

        Dim btnGenerate As New Button()
        btnGenerate.Text = "GENERATE SLIP"
        btnGenerate.Location = New Point(435, 63)
        btnGenerate.Size = New Size(160, 34)
        btnGenerate.BackColor = AccentBlue
        btnGenerate.ForeColor = Color.White
        btnGenerate.FlatStyle = FlatStyle.Flat
        btnGenerate.FlatAppearance.BorderSize = 0
        btnGenerate.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        AddHandler btnGenerate.Click, AddressOf GenerateSlip
        Me.Controls.Add(btnGenerate)

        Dim btnPrint As New Button()
        btnPrint.Text = "PRINT SLIP"
        btnPrint.Location = New Point(610, 63)
        btnPrint.Size = New Size(140, 34)
        btnPrint.BackColor = Color.FromArgb(16, 185, 129)
        btnPrint.ForeColor = Color.White
        btnPrint.FlatStyle = FlatStyle.Flat
        btnPrint.FlatAppearance.BorderSize = 0
        btnPrint.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        AddHandler btnPrint.Click, AddressOf PrintSlip
        Me.Controls.Add(btnPrint)

        rtbSlip.Location = New Point(25, 115)
        rtbSlip.Size = New Size(795, 480)
        rtbSlip.BackColor = Color.White
        rtbSlip.Font = New Font("Consolas", 10.5)
        rtbSlip.ReadOnly = True
        Me.Controls.Add(rtbSlip)
    End Sub

    Private Sub LoadStudents()
        cboStudent.Items.Clear()
        For Each r As DataRow In dtStudents.Rows
            cboStudent.Items.Add(r("StudentID").ToString() & " - " & r("FirstName").ToString() & " " & r("LastName").ToString())
        Next
        If cboStudent.Items.Count > 0 Then
            cboStudent.SelectedIndex = 0
            GenerateSlip(Me, EventArgs.Empty)
        End If
    End Sub

    Private Sub GenerateSlip(sender As Object, e As EventArgs)
        If cboStudent.SelectedIndex < 0 Then Return

        currentStudentID = cboStudent.SelectedItem.ToString().Split("-"c)(0).Trim()

        Dim stuRow As DataRow = Nothing
        For Each r As DataRow In dtStudents.Rows
            If r("StudentID").ToString().ToUpper() = currentStudentID.ToUpper() Then
                stuRow = r
                Exit For
            End If
        Next
        If stuRow Is Nothing Then Return

        Dim sb As New System.Text.StringBuilder()
        sb.AppendLine("==========================================================")
        sb.AppendLine("              UNIVERSITY MANAGEMENT PORTAL               ")
        sb.AppendLine("                  STUDENT RESULT SLIP                    ")
        sb.AppendLine("==========================================================")
        sb.AppendLine("Student ID   : " & stuRow("StudentID").ToString())
        sb.AppendLine("Full Name    : " & stuRow("FirstName").ToString() & " " & stuRow("LastName").ToString())
        sb.AppendLine("Gender       : " & stuRow("Gender").ToString())
        sb.AppendLine("Programme    : " & stuRow("Programme").ToString())
        sb.AppendLine("Level        : " & stuRow("Level").ToString())
        sb.AppendLine("Department   : " & stuRow("Department").ToString())
        sb.AppendLine("----------------------------------------------------------")
        sb.AppendLine(String.Format("{0,-10} {1,-22} {2,-6} {3,-7} {4,-6} {5,-6}", "CODE", "COURSE", "CR", "MARKS", "GRADE", "GP"))
        sb.AppendLine("----------------------------------------------------------")

        For Each r As DataRow In dtResults.Rows
            If r("StudentID").ToString().ToUpper() = currentStudentID.ToUpper() Then
                Dim cName As String = r("CourseName").ToString()
                If cName.Length > 22 Then cName = cName.Substring(0, 22)
                sb.AppendLine(String.Format("{0,-10} {1,-22} {2,-6} {3,-7} {4,-6} {5,-6}",
                    r("CourseCode").ToString(),
                    cName,
                    Convert.ToDouble(r("CreditHours")).ToString("0.0"),
                    Convert.ToDouble(r("Marks")).ToString("0.0"),
                    r("Grade").ToString(),
                    Convert.ToDouble(r("GradePoint")).ToString("0.0")))
            End If
        Next

        Dim gpa As Double = CalculateGPA(currentStudentID)
        Dim cgpa As Double = CalculateCGPA(currentStudentID)

        sb.AppendLine("----------------------------------------------------------")
        sb.AppendLine("Semester GPA : " & gpa.ToString("0.00"))
        sb.AppendLine("Cumulative GPA (CGPA) : " & cgpa.ToString("0.00"))
        sb.AppendLine("==========================================================")
        sb.AppendLine("Generated by: " & CurrentUser & "   Date: " & DateTime.Now.ToString("yyyy-MM-dd HH:mm"))
        sb.AppendLine("                     Official Result Slip                 ")

        rtbSlip.Text = sb.ToString()
    End Sub

    Private Sub PrintSlip(sender As Object, e As EventArgs)
        If rtbSlip.Text.Trim() = "" Then
            MessageBox.Show("Generate a slip first.", "Print", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Dim preview As New PrintPreviewDialog()
        preview.Document = printDoc
        preview.Width = 800
        preview.Height = 600
        preview.ShowDialog()
    End Sub

    Private Sub printDoc_PrintPage(sender As Object, e As PrintPageEventArgs) Handles printDoc.PrintPage
        Dim font As New Font("Consolas", 10)
        e.Graphics.DrawString(rtbSlip.Text, font, Brushes.Black, New RectangleF(50, 50, e.PageBounds.Width - 100, e.PageBounds.Height - 100))
    End Sub

End Class