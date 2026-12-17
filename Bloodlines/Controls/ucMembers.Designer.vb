<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ucMembers
   Inherits System.Windows.Forms.UserControl

   'UserControl overrides dispose to clean up the component list.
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
      pnlTop = New Panel()
      txtSearch = New TextBox()
      lblCount = New Label()
      btnDelete = New FlatButton()
      btnEdit = New FlatButton()
      btnAdd = New FlatButton()
      pnlList = New Panel()
      lvMembers = New ListView()
      pnlTop.SuspendLayout()
      pnlList.SuspendLayout()
      SuspendLayout()
      '
      ' pnlTop
      '
      pnlTop.BackColor = Color.FromArgb(243, 245, 248)
      pnlTop.Controls.Add(txtSearch)
      pnlTop.Controls.Add(lblCount)
      pnlTop.Controls.Add(btnDelete)
      pnlTop.Controls.Add(btnEdit)
      pnlTop.Controls.Add(btnAdd)
      pnlTop.Dock = DockStyle.Top
      pnlTop.Location = New Point(0, 0)
      pnlTop.Name = "pnlTop"
      pnlTop.Size = New Size(900, 64)
      pnlTop.TabIndex = 0
      '
      ' txtSearch
      '
      txtSearch.Location = New Point(16, 20)
      txtSearch.Name = "txtSearch"
      txtSearch.Size = New Size(300, 23)
      txtSearch.TabIndex = 0
      '
      ' lblCount
      '
      lblCount.ForeColor = Color.FromArgb(108, 117, 133)
      lblCount.Location = New Point(328, 20)
      lblCount.Name = "lblCount"
      lblCount.Size = New Size(200, 23)
      lblCount.TabIndex = 1
      lblCount.TextAlign = ContentAlignment.MiddleLeft
      '
      ' btnDelete
      '
      btnDelete.Anchor = AnchorStyles.Top Or AnchorStyles.Right
      btnDelete.Kind = FlatButtonKind.Danger
      btnDelete.Location = New Point(534, 16)
      btnDelete.Name = "btnDelete"
      btnDelete.Size = New Size(100, 32)
      btnDelete.TabIndex = 4
      btnDelete.Text = "Delete"
      '
      ' btnEdit
      '
      btnEdit.Anchor = AnchorStyles.Top Or AnchorStyles.Right
      btnEdit.Location = New Point(642, 16)
      btnEdit.Name = "btnEdit"
      btnEdit.Size = New Size(100, 32)
      btnEdit.TabIndex = 3
      btnEdit.Text = "Edit"
      '
      ' btnAdd
      '
      btnAdd.Anchor = AnchorStyles.Top Or AnchorStyles.Right
      btnAdd.Kind = FlatButtonKind.Primary
      btnAdd.Location = New Point(750, 16)
      btnAdd.Name = "btnAdd"
      btnAdd.Size = New Size(134, 32)
      btnAdd.TabIndex = 2
      btnAdd.Text = "Add person"
      '
      ' pnlList
      '
      pnlList.BackColor = Color.FromArgb(243, 245, 248)
      pnlList.Controls.Add(lvMembers)
      pnlList.Dock = DockStyle.Fill
      pnlList.Location = New Point(0, 64)
      pnlList.Name = "pnlList"
      pnlList.Padding = New Padding(16, 0, 16, 16)
      pnlList.Size = New Size(900, 436)
      pnlList.TabIndex = 1
      '
      ' lvMembers
      '
      lvMembers.BorderStyle = BorderStyle.FixedSingle
      lvMembers.Dock = DockStyle.Fill
      lvMembers.FullRowSelect = True
      lvMembers.HideSelection = False
      lvMembers.Location = New Point(16, 0)
      lvMembers.MultiSelect = False
      lvMembers.Name = "lvMembers"
      lvMembers.Size = New Size(868, 420)
      lvMembers.TabIndex = 0
      lvMembers.UseCompatibleStateImageBehavior = False
      lvMembers.View = View.Details
      '
      ' ucMembers
      '
      AutoScaleDimensions = New SizeF(7F, 15F)
      AutoScaleMode = AutoScaleMode.Font
      BackColor = Color.FromArgb(243, 245, 248)
      Controls.Add(pnlList)
      Controls.Add(pnlTop)
      Font = New Font("Segoe UI", 9F)
      Name = "ucMembers"
      Size = New Size(900, 500)
      pnlTop.ResumeLayout(False)
      pnlTop.PerformLayout()
      pnlList.ResumeLayout(False)
      ResumeLayout(False)
   End Sub

   Friend WithEvents pnlTop As Panel
   Friend WithEvents txtSearch As TextBox
   Friend WithEvents lblCount As Label
   Friend WithEvents btnDelete As FlatButton
   Friend WithEvents btnEdit As FlatButton
   Friend WithEvents btnAdd As FlatButton
   Friend WithEvents pnlList As Panel
   Friend WithEvents lvMembers As ListView
End Class
