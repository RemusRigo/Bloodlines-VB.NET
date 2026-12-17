<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmSettings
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
      lblViewHeader = New Label()
      optFirstLine = New OptionCard()
      optSiblings = New OptionCard()
      optFull = New OptionCard()
      lblStartHeader = New Label()
      chkReopen = New CheckBox()
      btnCancel = New FlatButton()
      btnSave = New FlatButton()
      SuspendLayout()
      '
      ' lblTitle
      '
      lblTitle.Font = New Font("Segoe UI Semibold", 15F)
      lblTitle.ForeColor = Color.FromArgb(30, 38, 52)
      lblTitle.Location = New Point(20, 14)
      lblTitle.Name = "lblTitle"
      lblTitle.Size = New Size(436, 34)
      lblTitle.TabIndex = 0
      lblTitle.Text = "Settings"
      '
      ' lblViewHeader
      '
      lblViewHeader.AutoSize = True
      lblViewHeader.Font = New Font("Segoe UI Semibold", 8.25F)
      lblViewHeader.ForeColor = Color.FromArgb(178, 34, 52)
      lblViewHeader.Location = New Point(22, 60)
      lblViewHeader.Name = "lblViewHeader"
      lblViewHeader.TabIndex = 1
      lblViewHeader.Text = "TREE VIEW MODE"
      '
      ' optFirstLine
      '
      optFirstLine.Description = "Ancestors above the selected person, descendants below."
      optFirstLine.Location = New Point(24, 82)
      optFirstLine.Name = "optFirstLine"
      optFirstLine.Size = New Size(432, 72)
      optFirstLine.TabIndex = 2
      optFirstLine.Text = "1.  First line"
      '
      ' optSiblings
      '
      optSiblings.Description = "As First line, plus the person's brothers and sisters (and half-siblings) beside them, by age."
      optSiblings.Location = New Point(24, 162)
      optSiblings.Name = "optSiblings"
      optSiblings.Size = New Size(432, 72)
      optSiblings.TabIndex = 3
      optSiblings.Text = "2.  First line + brothers && sisters"
      '
      ' optFull
      '
      optFull.Description = "Everyone in the family tree, each family line side by side. A person drawn twice gets a dashed border."
      optFull.Location = New Point(24, 242)
      optFull.Name = "optFull"
      optFull.Size = New Size(432, 72)
      optFull.TabIndex = 4
      optFull.Text = "3.  Full tree"
      '
      ' lblStartHeader
      '
      lblStartHeader.AutoSize = True
      lblStartHeader.Font = New Font("Segoe UI Semibold", 8.25F)
      lblStartHeader.ForeColor = Color.FromArgb(178, 34, 52)
      lblStartHeader.Location = New Point(22, 332)
      lblStartHeader.Name = "lblStartHeader"
      lblStartHeader.TabIndex = 5
      lblStartHeader.Text = "STARTUP"
      '
      ' chkReopen
      '
      chkReopen.AutoSize = True
      chkReopen.ForeColor = Color.FromArgb(30, 38, 52)
      chkReopen.Location = New Point(26, 356)
      chkReopen.Name = "chkReopen"
      chkReopen.TabIndex = 6
      chkReopen.Text = "Open the last family tree when Bloodlines starts"
      chkReopen.UseVisualStyleBackColor = True
      '
      ' btnCancel
      '
      btnCancel.DialogResult = DialogResult.Cancel
      btnCancel.Location = New Point(238, 404)
      btnCancel.Name = "btnCancel"
      btnCancel.Size = New Size(104, 32)
      btnCancel.TabIndex = 8
      btnCancel.Text = "Cancel"
      '
      ' btnSave
      '
      btnSave.Kind = FlatButtonKind.Primary
      btnSave.Location = New Point(352, 404)
      btnSave.Name = "btnSave"
      btnSave.Size = New Size(104, 32)
      btnSave.TabIndex = 7
      btnSave.Text = "Save"
      '
      ' frmSettings
      '
      AcceptButton = btnSave
      AutoScaleDimensions = New SizeF(7F, 15F)
      AutoScaleMode = AutoScaleMode.Font
      BackColor = Color.White
      CancelButton = btnCancel
      ClientSize = New Size(480, 454)
      Controls.Add(lblTitle)
      Controls.Add(lblViewHeader)
      Controls.Add(optFirstLine)
      Controls.Add(optSiblings)
      Controls.Add(optFull)
      Controls.Add(lblStartHeader)
      Controls.Add(chkReopen)
      Controls.Add(btnCancel)
      Controls.Add(btnSave)
      Font = New Font("Segoe UI", 9F)
      FormBorderStyle = FormBorderStyle.FixedDialog
      MaximizeBox = False
      MinimizeBox = False
      Name = "frmSettings"
      ShowInTaskbar = False
      StartPosition = FormStartPosition.CenterParent
      Text = "Settings"
      ResumeLayout(False)
      PerformLayout()
   End Sub

   Friend WithEvents lblTitle As Label
   Friend WithEvents lblViewHeader As Label
   Friend WithEvents optFirstLine As OptionCard
   Friend WithEvents optSiblings As OptionCard
   Friend WithEvents optFull As OptionCard
   Friend WithEvents lblStartHeader As Label
   Friend WithEvents chkReopen As CheckBox
   Friend WithEvents btnCancel As FlatButton
   Friend WithEvents btnSave As FlatButton
End Class
