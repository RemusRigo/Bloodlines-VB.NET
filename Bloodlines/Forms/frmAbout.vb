'--------------------------------------------------------------------------------------------------
' About form
'    © 2026 Remus Rigo
'       v2.0.20261214
'--------------------------------------------------------------------------------------------------
Public Class frmAbout

   '-----------------------------------------------------------------------------------------------
   ' frmAbout: Load
   Private Sub frmAbout_Load(sender As Object, e As EventArgs) Handles MyBase.Load
      lblTitle.Text = appName
      lblVer.Text = appVersion & "." & appBuild
      lnkLblGitHub.Text = appLink
      lnkLblGitHub.Links.Add(0, lnkLblGitHub.Text.Length, "https://github.com/RemusRigo/")

      imgPayPal.Image = LoadImage("PayPal.png")
      imgRevolut.Image = LoadImage("Revolut.png")
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' lnkLblGitHub: Click
   Private Sub lnkLblGitHub_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkLblGitHub.LinkClicked
      Process.Start(New ProcessStartInfo("https://github.com/RemusRigo/") With {.UseShellExecute = True})
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' imgPayPal: Click
   Private Sub imgPayPal_Click(sender As Object, e As EventArgs) Handles imgPayPal.Click
      Process.Start(New ProcessStartInfo("https://paypal.me/remusrigo") With {.UseShellExecute = True})
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' imgRevolut: Click
   Private Sub imgRevolut_Click(sender As Object, e As EventArgs) Handles imgRevolut.Click
      Process.Start(New ProcessStartInfo("https://revolut.me/remusrigo") With {.UseShellExecute = True})
   End Sub

End Class
