<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmPickPerson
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
      lblTitle = New Label()
      txtSearch = New TextBox()
      lvPeople = New ListView()
      colName = New ColumnHeader()
      colBorn = New ColumnHeader()
      colID = New ColumnHeader()
      lblEmpty = New Label()
      btnNew = New FlatButton()
      btnCancel = New FlatButton()
      btnSelect = New FlatButton()
      SuspendLayout()
      '
      ' lblTitle
      '
      lblTitle.Font = New Font("Segoe UI Semibold", 13F)
      lblTitle.ForeColor = Color.FromArgb(30, 38, 52)
      lblTitle.Location = New Point(18, 14)
      lblTitle.Name = "lblTitle"
      lblTitle.Size = New Size(424, 30)
      lblTitle.TabIndex = 0
      lblTitle.Text = "Choose a person"
      '
      ' txtSearch
      '
      txtSearch.Location = New Point(20, 52)
      txtSearch.Name = "txtSearch"
      txtSearch.Size = New Size(420, 23)
      txtSearch.TabIndex = 1
      '
      ' lvPeople
      '
      lvPeople.Columns.AddRange(New ColumnHeader() {colName, colBorn, colID})
      lvPeople.FullRowSelect = True
      lvPeople.HeaderStyle = ColumnHeaderStyle.Nonclickable
      lvPeople.HideSelection = False
      lvPeople.Location = New Point(20, 86)
      lvPeople.MultiSelect = False
      lvPeople.Name = "lvPeople"
      lvPeople.Size = New Size(420, 384)
      lvPeople.TabIndex = 2
      lvPeople.UseCompatibleStateImageBehavior = False
      lvPeople.View = View.Details
      '
      ' colName
      '
      colName.Text = "Name"
      colName.Width = 240
      '
      ' colBorn
      '
      colBorn.Text = "Born"
      colBorn.Width = 100
      '
      ' colID
      '
      colID.Text = "ID"
      colID.Width = 50
      '
      ' lblEmpty
      '
      lblEmpty.BackColor = Color.White
      lblEmpty.ForeColor = Color.FromArgb(108, 117, 133)
      lblEmpty.Location = New Point(40, 200)
      lblEmpty.Name = "lblEmpty"
      lblEmpty.Size = New Size(380, 60)
      lblEmpty.TabIndex = 6
      lblEmpty.Text = "Nobody matches. Use ""New person..."" to add them."
      lblEmpty.TextAlign = ContentAlignment.MiddleCenter
      lblEmpty.Visible = False
      '
      ' btnNew
      '
      btnNew.Location = New Point(20, 486)
      btnNew.Name = "btnNew"
      btnNew.Size = New Size(140, 32)
      btnNew.TabIndex = 3
      btnNew.Text = "New person..."
      '
      ' btnCancel
      '
      btnCancel.DialogResult = DialogResult.Cancel
      btnCancel.Location = New Point(222, 486)
      btnCancel.Name = "btnCancel"
      btnCancel.Size = New Size(104, 32)
      btnCancel.TabIndex = 5
      btnCancel.Text = "Cancel"
      '
      ' btnSelect
      '
      btnSelect.Kind = FlatButtonKind.Primary
      btnSelect.Location = New Point(336, 486)
      btnSelect.Name = "btnSelect"
      btnSelect.Size = New Size(104, 32)
      btnSelect.TabIndex = 4
      btnSelect.Text = "Select"
      '
      ' frmPickPerson
      '
      AcceptButton = btnSelect
      AutoScaleDimensions = New SizeF(7F, 15F)
      AutoScaleMode = AutoScaleMode.Font
      BackColor = Color.White
      CancelButton = btnCancel
      ClientSize = New Size(460, 534)
      Controls.Add(lblEmpty)
      Controls.Add(lblTitle)
      Controls.Add(txtSearch)
      Controls.Add(lvPeople)
      Controls.Add(btnNew)
      Controls.Add(btnCancel)
      Controls.Add(btnSelect)
      Font = New Font("Segoe UI", 9F)
      FormBorderStyle = FormBorderStyle.FixedDialog
      MaximizeBox = False
      MinimizeBox = False
      Name = "frmPickPerson"
      ShowIcon = False
      ShowInTaskbar = False
      StartPosition = FormStartPosition.CenterParent
      Text = "Choose a person"
      ResumeLayout(False)
      PerformLayout()
   End Sub

   Friend WithEvents lblTitle As Label
   Friend WithEvents txtSearch As TextBox
   Friend WithEvents lvPeople As ListView
   Friend WithEvents colName As ColumnHeader
   Friend WithEvents colBorn As ColumnHeader
   Friend WithEvents colID As ColumnHeader
   Friend WithEvents lblEmpty As Label
   Friend WithEvents btnNew As FlatButton
   Friend WithEvents btnCancel As FlatButton
   Friend WithEvents btnSelect As FlatButton
End Class
