<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmInput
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
      lblPrompt = New Label()
      txtValue = New TextBox()
      btnCancel = New FlatButton()
      btnOk = New FlatButton()
      SuspendLayout()
      '
      ' lblTitle
      '
      lblTitle.Font = New Font("Segoe UI Semibold", 13F)
      lblTitle.ForeColor = Color.FromArgb(30, 38, 52)
      lblTitle.Location = New Point(18, 14)
      lblTitle.Name = "lblTitle"
      lblTitle.Size = New Size(384, 30)
      lblTitle.TabIndex = 0
      lblTitle.Text = "Title"
      '
      ' lblPrompt
      '
      lblPrompt.ForeColor = Color.FromArgb(108, 117, 133)
      lblPrompt.Location = New Point(20, 48)
      lblPrompt.Name = "lblPrompt"
      lblPrompt.Size = New Size(380, 36)
      lblPrompt.TabIndex = 1
      lblPrompt.Text = "Prompt"
      '
      ' txtValue
      '
      txtValue.Location = New Point(20, 88)
      txtValue.Name = "txtValue"
      txtValue.Size = New Size(380, 23)
      txtValue.TabIndex = 2
      '
      ' btnCancel
      '
      btnCancel.DialogResult = DialogResult.Cancel
      btnCancel.Location = New Point(182, 132)
      btnCancel.Name = "btnCancel"
      btnCancel.Size = New Size(104, 32)
      btnCancel.TabIndex = 4
      btnCancel.Text = "Cancel"
      '
      ' btnOk
      '
      btnOk.DialogResult = DialogResult.OK
      btnOk.Kind = FlatButtonKind.Primary
      btnOk.Location = New Point(296, 132)
      btnOk.Name = "btnOk"
      btnOk.Size = New Size(104, 32)
      btnOk.TabIndex = 3
      btnOk.Text = "OK"
      '
      ' frmInput
      '
      AcceptButton = btnOk
      AutoScaleDimensions = New SizeF(7F, 15F)
      AutoScaleMode = AutoScaleMode.Font
      BackColor = Color.White
      CancelButton = btnCancel
      ClientSize = New Size(420, 180)
      Controls.Add(lblTitle)
      Controls.Add(lblPrompt)
      Controls.Add(txtValue)
      Controls.Add(btnCancel)
      Controls.Add(btnOk)
      Font = New Font("Segoe UI", 9F)
      FormBorderStyle = FormBorderStyle.FixedDialog
      MaximizeBox = False
      MinimizeBox = False
      Name = "frmInput"
      ShowIcon = False
      ShowInTaskbar = False
      StartPosition = FormStartPosition.CenterParent
      Text = "Bloodlines"
      ResumeLayout(False)
      PerformLayout()
   End Sub

   Friend WithEvents lblTitle As Label
   Friend WithEvents lblPrompt As Label
   Friend WithEvents txtValue As TextBox
   Friend WithEvents btnCancel As FlatButton
   Friend WithEvents btnOk As FlatButton
End Class
