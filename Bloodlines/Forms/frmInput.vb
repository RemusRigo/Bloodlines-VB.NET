'--------------------------------------------------------------------------------------------------
' Bloodlines v2: frmInput.vb: a one-line text prompt (replaces InputBox)
'    © 2026 Remus Rigo
'       v2.0.20261214
'--------------------------------------------------------------------------------------------------

Public Class frmInput

   ' Shows the prompt; returns the trimmed text, or Nothing when cancelled.
   Public Shared Function Ask(owner As IWin32Window, title As String, prompt As String, Optional value As String = "") As String
      Using dlg As New frmInput()
         dlg.lblTitle.Text = title
         dlg.lblPrompt.Text = prompt
         dlg.txtValue.Text = value
         If dlg.ShowDialog(owner) <> DialogResult.OK Then Return Nothing
         Return dlg.txtValue.Text.Trim()
      End Using
   End Function

   Private Sub frmInput_Shown(sender As Object, e As EventArgs) Handles Me.Shown
      txtValue.Focus()
      txtValue.SelectAll()
   End Sub

End Class
